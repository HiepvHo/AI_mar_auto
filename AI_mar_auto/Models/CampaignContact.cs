namespace AI_mar_auto.Models
{
    public class CampaignContact
    {
        public int CampaignId { get; set; }
        public int ContactId { get; set; }
        
        // Tracking timestamps
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; set; }
        public DateTime? OpenedAt { get; set; }
        public DateTime? ClickedAt { get; set; }
        public DateTime? UnsubscribedAt { get; set; }
        public DateTime? BouncedAt { get; set; }
        
        // Status flags
        public bool IsSent { get; set; } = false;
        public bool IsOpened { get; set; } = false;
        public bool IsClicked { get; set; } = false;
        public bool IsUnsubscribed { get; set; } = false;
        public bool IsBounced { get; set; } = false;
        
        // Engagement metrics
        public int OpenCount { get; set; } = 0; // Multiple opens
        public int ClickCount { get; set; } = 0; // Multiple clicks
        
        // Error tracking
        public string? ErrorMessage { get; set; }
        public string? BounceReason { get; set; }
        
        // Navigation properties
        public virtual Campaign Campaign { get; set; } = null!;
        public virtual Contact Contact { get; set; } = null!;
    }
} 