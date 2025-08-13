using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public class ContactSegment
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public string Criteria { get; set; } = string.Empty; // JSON criteria for filtering
        
        public bool IsAiGenerated { get; set; } = false;
        
        public string? AiPrompt { get; set; } // Original prompt used to generate this segment
        
        public int ContactCount { get; set; } = 0; // Cached count for performance
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastCalculatedAt { get; set; }
        
        // Segment settings
        public bool IsActive { get; set; } = true;
        public bool AutoUpdate { get; set; } = true; // Automatically recalculate contacts
        
        // Foreign key
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual ICollection<ContactSegmentMember> ContactSegmentMembers { get; set; } = new List<ContactSegmentMember>();
    }
    
    // Junction table for Contact-Segment many-to-many relationship
    public class ContactSegmentMember
    {
        public int ContactSegmentId { get; set; }
        public int ContactId { get; set; }
        
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ContactSegment ContactSegment { get; set; } = null!;
        public virtual Contact Contact { get; set; } = null!;
    }
} 