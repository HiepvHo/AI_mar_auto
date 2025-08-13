using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public class EmailTemplate
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public string HtmlContent { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? PreviewImage { get; set; } // URL or path to preview image
        
        [StringLength(100)]
        public string? Category { get; set; }
        
        public bool IsAiGenerated { get; set; } = false;
        
        public string? AiPrompt { get; set; } // Original prompt used to generate this template
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Usage statistics
        public int UsageCount { get; set; } = 0;
        public DateTime? LastUsedAt { get; set; }
        
        // Template settings
        public bool IsPublic { get; set; } = false; // Can be shared with other users
        public bool IsActive { get; set; } = true;
        
        // Foreign key
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ApplicationUser User { get; set; } = null!;
    }
} 