using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public enum EmailTrackingType
    {
        Sent,
        Delivered,
        Open,
        Click,
        Unsubscribe,
        Bounce,
        SpamReport,
        Deferred
    }

    public class EmailTracking
    {
        public int Id { get; set; }
        
        public EmailTrackingType Type { get; set; }
        
        [StringLength(255)]
        public string? EventData { get; set; } // JSON data for additional event info
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        // Event details
        [StringLength(500)]
        public string? UserAgent { get; set; }
        
        [StringLength(45)]
        public string? IpAddress { get; set; }
        
        [StringLength(500)]
        public string? ClickUrl { get; set; } // For click events
        
        [StringLength(200)]
        public string? BounceReason { get; set; } // For bounce events
        
        // External tracking
        [StringLength(100)]
        public string? MessageId { get; set; } // SendGrid message ID
        
        [StringLength(100)]
        public string? EventId { get; set; } // Unique event ID
        
        // Foreign keys
        public int? CampaignId { get; set; }
        public int? ContactId { get; set; }
        
        // Navigation properties
        public virtual Campaign? Campaign { get; set; }
        public virtual Contact? Contact { get; set; }
    }
} 