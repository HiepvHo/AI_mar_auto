using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public enum CampaignStatus
    {
        Draft,
        Scheduled,
        Running,
        Paused,
        Completed,
        Cancelled
    }

    public enum CampaignType
    {
        Email,
        SMS,
        Social,
        Mixed
    }

    public class Campaign
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [Required]
        [StringLength(300)]
        public string Subject { get; set; } = string.Empty;
        
        public string? HtmlContent { get; set; }
        public string? PlainTextContent { get; set; }
        
        public CampaignStatus Status { get; set; } = CampaignStatus.Draft;
        
        // Scheduling
        public DateTime? ScheduledAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // AI fields
        public string? AiGeneratedContent { get; set; }
        public double? PredictedOpenRate { get; set; }
        public DateTime? OptimalSendTime { get; set; }
        public string? AiPrompt { get; set; }
        public bool IsAiGenerated { get; set; } = false;
        
        // Statistics
        public int TotalRecipients { get; set; } = 0;
        public int SentCount { get; set; } = 0;
        public int DeliveredCount { get; set; } = 0;
        public int OpenedCount { get; set; } = 0;
        public int ClickedCount { get; set; } = 0;
        public int UnsubscribedCount { get; set; } = 0;
        public int BounceCount { get; set; } = 0;
        
        // Email settings
        public string? FromEmail { get; set; }
        public string? FromName { get; set; }
        public string? ReplyToEmail { get; set; }
        
        // Foreign key
        public string UserId { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ApplicationUser? User { get; set; }
        public virtual ICollection<CampaignContact> CampaignContacts { get; set; } = new List<CampaignContact>();
        public virtual ICollection<EmailTracking> EmailTrackings { get; set; } = new List<EmailTracking>();
        
        // Calculated properties
        public double OpenRate => SentCount > 0 ? (double)OpenedCount / SentCount * 100 : 0;
        public double ClickRate => SentCount > 0 ? (double)ClickedCount / SentCount * 100 : 0;
        public double UnsubscribeRate => SentCount > 0 ? (double)UnsubscribedCount / SentCount * 100 : 0;
        public double BounceRate => SentCount > 0 ? (double)BounceCount / SentCount * 100 : 0;
    }
} 