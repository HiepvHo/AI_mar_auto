using AI_mar_auto.Data;
using AI_mar_auto.Models;
using Microsoft.EntityFrameworkCore;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace AI_mar_auto.Services
{
    public class EmailService : IEmailService
    {
        private readonly ISendGridClient _sendGridClient;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            ISendGridClient sendGridClient,
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _sendGridClient = sendGridClient;
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string content, string? fromEmail = null, string? fromName = null)
        {
            try
            {
                var from = new EmailAddress(
                    fromEmail ?? _configuration["SendGrid:FromEmail"],
                    fromName ?? _configuration["SendGrid:FromName"]);

                var to = new EmailAddress(toEmail, toName);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, content, content);

                var response = await _sendGridClient.SendEmailAsync(msg);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"Email sent successfully to {toEmail}");
                    return true;
                }
                else
                {
                    var responseBody = await response.Body.ReadAsStringAsync();
                    _logger.LogError($"Failed to send email to {toEmail}. Status: {response.StatusCode}, Body: {responseBody}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception occurred while sending email to {toEmail}");
                return false;
            }
        }

        public async Task<bool> SendBulkEmailAsync(List<Contact> contacts, string subject, string content, string? fromEmail = null, string? fromName = null)
        {
            var tasks = contacts.Select(contact => 
                SendEmailAsync(contact.Email, contact.FullName, subject, content, fromEmail, fromName));

            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> SendCampaignEmailAsync(Campaign campaign, List<Contact> contacts)
        {
            if (string.IsNullOrEmpty(campaign.Subject) || string.IsNullOrEmpty(campaign.HtmlContent))
            {
                _logger.LogError($"Campaign {campaign.Id} missing required email fields");
                return false;
            }

            var successCount = 0;
            var totalCount = contacts.Count;

            foreach (var contact in contacts)
            {
                var emailTracking = await LogEmailAsync(
                    contact.Email,
                    campaign.Subject,
                    campaign.HtmlContent,
                    campaign.Id,
                    contact.Id);

                var success = await SendEmailAsync(
                    contact.Email,
                    contact.FullName,
                    campaign.Subject,
                    campaign.HtmlContent,
                    campaign.FromEmail,
                    campaign.FromName);

                if (success)
                {
                    successCount++;
                    emailTracking.Type = EmailTrackingType.Sent;
                    
                    // Update campaign contact status
                    var campaignContact = await _context.CampaignContacts
                        .FirstOrDefaultAsync(cc => cc.CampaignId == campaign.Id && cc.ContactId == contact.Id);
                    
                    if (campaignContact != null)
                    {
                        campaignContact.IsSent = true;
                        campaignContact.SentAt = DateTime.UtcNow;
                    }

                    // Update contact engagement
                    contact.TotalEmailsReceived++;
                    contact.LastEngagement = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }

            // Update campaign statistics
            campaign.SentCount += successCount;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Campaign {campaign.Id}: Sent {successCount}/{totalCount} emails");
            return successCount == totalCount;
        }

        public async Task<EmailTracking> LogEmailAsync(string toEmail, string subject, string content, int? campaignId = null, int? contactId = null)
        {
            var emailTracking = new EmailTracking
            {
                Type = EmailTrackingType.Sent,
                EventData = $"Email sent to {toEmail}",
                Timestamp = DateTime.UtcNow,
                CampaignId = campaignId,
                ContactId = contactId
            };

            _context.EmailTrackings.Add(emailTracking);
            await _context.SaveChangesAsync();

            return emailTracking;
        }

        public async Task UpdateEmailTrackingAsync(string messageId, EmailTrackingType trackingType, DateTime? eventTime = null, string? eventData = null)
        {
            var emailTracking = await _context.EmailTrackings
                .FirstOrDefaultAsync(et => et.MessageId == messageId);

            if (emailTracking != null)
            {
                // Create new tracking record for this event
                var newTracking = new EmailTracking
                {
                    Type = trackingType,
                    EventData = eventData,
                    Timestamp = eventTime ?? DateTime.UtcNow,
                    MessageId = messageId,
                    CampaignId = emailTracking.CampaignId,
                    ContactId = emailTracking.ContactId
                };

                _context.EmailTrackings.Add(newTracking);

                // Update contact engagement if contact exists
                if (emailTracking.ContactId.HasValue)
                {
                    var contact = await _context.Contacts.FindAsync(emailTracking.ContactId.Value);
                    if (contact != null)
                    {
                        switch (trackingType)
                        {
                            case EmailTrackingType.Open:
                                contact.TotalOpens++;
                                contact.LastEngagement = eventTime ?? DateTime.UtcNow;
                                break;
                            case EmailTrackingType.Click:
                                contact.TotalClicks++;
                                contact.LastEngagement = eventTime ?? DateTime.UtcNow;
                                break;
                        }
                    }
                }

                // Update campaign contact if exists
                if (emailTracking.CampaignId.HasValue && emailTracking.ContactId.HasValue)
                {
                    var campaignContact = await _context.CampaignContacts
                        .FirstOrDefaultAsync(cc => cc.CampaignId == emailTracking.CampaignId && cc.ContactId == emailTracking.ContactId);

                    if (campaignContact != null)
                    {
                        switch (trackingType)
                        {
                            case EmailTrackingType.Open:
                                campaignContact.IsOpened = true;
                                campaignContact.OpenedAt = eventTime ?? DateTime.UtcNow;
                                campaignContact.OpenCount++;
                                break;
                            case EmailTrackingType.Click:
                                campaignContact.IsClicked = true;
                                campaignContact.ClickedAt = eventTime ?? DateTime.UtcNow;
                                campaignContact.ClickCount++;
                                break;
                            case EmailTrackingType.Unsubscribe:
                                campaignContact.IsUnsubscribed = true;
                                campaignContact.UnsubscribedAt = eventTime ?? DateTime.UtcNow;
                                break;
                            case EmailTrackingType.Bounce:
                                campaignContact.IsBounced = true;
                                campaignContact.BouncedAt = eventTime ?? DateTime.UtcNow;
                                break;
                        }
                    }
                }

                await _context.SaveChangesAsync();
            }
        }
    }
} 