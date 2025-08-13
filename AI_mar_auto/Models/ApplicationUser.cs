using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AI_mar_auto.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(200)]
        public string? CompanyName { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime? LastLoginAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
        public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();
        public virtual ICollection<EmailTemplate> EmailTemplates { get; set; } = new List<EmailTemplate>();
        public virtual ICollection<ContactSegment> ContactSegments { get; set; } = new List<ContactSegment>();
    }
} 