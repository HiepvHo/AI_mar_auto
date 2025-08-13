using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public class Contact
    {
        public int Id { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? FirstName { get; set; }
        
        [StringLength(100)]
        public string? LastName { get; set; }
        
        [StringLength(200)]
        public string? Company { get; set; }
        
        [StringLength(20)]
        public string? Phone { get; set; }
        
        public string? Tags { get; set; } // JSON array of tags
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Engagement data
        public int TotalEmailsReceived { get; set; } = 0;
        public int TotalOpens { get; set; } = 0;
        public int TotalClicks { get; set; } = 0;
        public DateTime? LastEngagement { get; set; }
        
        // Status flags
        public bool IsSubscribed { get; set; } = true;
        public bool IsActive { get; set; } = true;
        
        // Foreign key
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual ICollection<CampaignContact> CampaignContacts { get; set; } = new List<CampaignContact>();
        public virtual ICollection<EmailTracking> EmailTrackings { get; set; } = new List<EmailTracking>();
        public virtual ICollection<ContactSegmentMember> ContactSegmentMembers { get; set; } = new List<ContactSegmentMember>();
        
        // Calculated properties
        public string FullName => $"{FirstName} {LastName}".Trim();
        public double EngagementRate => TotalEmailsReceived > 0 ? (double)(TotalOpens + TotalClicks) / TotalEmailsReceived : 0;
    }
} 