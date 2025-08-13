using System.Net;
using System.Net.Mail;
using AI_mar_auto.Data;
using AI_mar_auto.Models;
using Microsoft.EntityFrameworkCore;

namespace AI_mar_auto.Services
{
    public class GmailSmtpService : IEmailService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GmailSmtpService> _logger;
        private readonly IConfiguration _configuration;

        public GmailSmtpService(
            ApplicationDbContext context,
            ILogger<GmailSmtpService> logger,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string content, string? fromEmail = null, string? fromName = null)
        {
            try
            {
                var smtpEmail = _configuration["Gmail:Email"] ?? "hohiep0704@gmail.com";
                var smtpPassword = _configuration["Gmail:AppPassword"] ?? "";
                
                if (string.IsNullOrEmpty(smtpPassword))
                {
                    _logger.LogWarning("Gmail App Password not configured. Simulating email send.");
                    _logger.LogInformation($"[SIMULATED GMAIL SEND]");
                    _logger.LogInformation($"To: {toName} <{toEmail}>");
                    _logger.LogInformation($"From: {fromName ?? "AI Marketing Auto"} <{fromEmail ?? smtpEmail}>");
                    _logger.LogInformation($"Subject: {subject}");
                    _logger.LogInformation($"Content: {content}");
                    _logger.LogInformation($"===============================");
                    await Task.Delay(100);
                    return true;
                }

                using (var client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpEmail, smtpPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail ?? smtpEmail, fromName ?? "AI Marketing Auto"),
                        Subject = subject,
                        Body = content,
                        IsBodyHtml = false // Plain text email
                    };

                    mailMessage.To.Add(new MailAddress(toEmail, toName));

                    await client.SendMailAsync(mailMessage);
                    
                    _logger.LogInformation($"Email sent successfully to {toEmail} via Gmail SMTP");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {toEmail} via Gmail SMTP");
                return false;
            }
        }

        public async Task<bool> SendBulkEmailAsync(List<Contact> contacts, string subject, string content, string? fromEmail = null, string? fromName = null)
        {
            var successCount = 0;
            foreach (var contact in contacts)
            {
                var success = await SendEmailAsync(contact.Email, contact.FullName, subject, content, fromEmail, fromName);
                if (success) successCount++;
                
                // Add delay between emails to avoid rate limiting
                await Task.Delay(1000);
            }
            
            _logger.LogInformation($"Bulk email send completed: {successCount}/{contacts.Count} successful");
            return successCount == contacts.Count;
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

            _logger.LogInformation($"Starting to send campaign {campaign.Id} to {totalCount} contacts via Gmail SMTP");

            foreach (var contact in contacts)
            {
                var emailTracking = await LogEmailAsync(
                    contact.Email,
                    campaign.Subject,
                    campaign.HtmlContent,
                    campaign.Id,
                    contact.Id);

                // Personalize content
                var personalizedContent = campaign.HtmlContent
                    .Replace("[Name]", contact.FullName)
                    .Replace("[FirstName]", contact.FirstName ?? contact.Email)
                    .Replace("[LastName]", contact.LastName ?? "")
                    .Replace("[Company]", contact.Company ?? "");

                var success = await SendEmailAsync(
                    contact.Email,
                    contact.FullName,
                    campaign.Subject,
                    personalizedContent,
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
                
                // Add delay between emails
                await Task.Delay(2000);
            }

            // Update campaign statistics
            campaign.SentCount += successCount;
            campaign.DeliveredCount += successCount; // Assume SMTP success means delivered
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

                await _context.SaveChangesAsync();
            }
        }
    }
} 