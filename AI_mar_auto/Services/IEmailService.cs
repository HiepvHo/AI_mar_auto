using AI_mar_auto.Models;

namespace AI_mar_auto.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string content, string? fromEmail = null, string? fromName = null);
        Task<bool> SendBulkEmailAsync(List<Contact> contacts, string subject, string content, string? fromEmail = null, string? fromName = null);
        Task<bool> SendCampaignEmailAsync(Campaign campaign, List<Contact> contacts);
        Task<EmailTracking> LogEmailAsync(string toEmail, string subject, string content, int? campaignId = null, int? contactId = null);
        Task UpdateEmailTrackingAsync(string messageId, EmailTrackingType trackingType, DateTime? eventTime = null, string? eventData = null);
    }
} 