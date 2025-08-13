using AI_mar_auto.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AI_mar_auto.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<CampaignContact> CampaignContacts { get; set; }
        public DbSet<EmailTracking> EmailTrackings { get; set; }
        public DbSet<ContactSegment> ContactSegments { get; set; }
        public DbSet<ContactSegmentMember> ContactSegmentMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure CampaignContact many-to-many relationship
            builder.Entity<CampaignContact>()
                .HasKey(cc => new { cc.CampaignId, cc.ContactId });

            builder.Entity<CampaignContact>()
                .HasOne(cc => cc.Campaign)
                .WithMany(c => c.CampaignContacts)
                .HasForeignKey(cc => cc.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CampaignContact>()
                .HasOne(cc => cc.Contact)
                .WithMany(c => c.CampaignContacts)
                .HasForeignKey(cc => cc.ContactId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure ContactSegmentMember many-to-many relationship
            builder.Entity<ContactSegmentMember>()
                .HasKey(csm => new { csm.ContactSegmentId, csm.ContactId });

            builder.Entity<ContactSegmentMember>()
                .HasOne(csm => csm.ContactSegment)
                .WithMany(cs => cs.ContactSegmentMembers)
                .HasForeignKey(csm => csm.ContactSegmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ContactSegmentMember>()
                .HasOne(csm => csm.Contact)
                .WithMany(c => c.ContactSegmentMembers)
                .HasForeignKey(csm => csm.ContactId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure Contact relationships
            builder.Entity<Contact>()
                .HasOne(c => c.User)
                .WithMany(u => u.Contacts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Campaign relationships
            builder.Entity<Campaign>()
                .HasOne(c => c.User)
                .WithMany(u => u.Campaigns)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure EmailTemplate relationships
            builder.Entity<EmailTemplate>()
                .HasOne(et => et.User)
                .WithMany(u => u.EmailTemplates)
                .HasForeignKey(et => et.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure ContactSegment relationships
            builder.Entity<ContactSegment>()
                .HasOne(cs => cs.User)
                .WithMany(u => u.ContactSegments)
                .HasForeignKey(cs => cs.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure EmailTracking relationships
            builder.Entity<EmailTracking>()
                .HasOne(et => et.Campaign)
                .WithMany(c => c.EmailTrackings)
                .HasForeignKey(et => et.CampaignId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<EmailTracking>()
                .HasOne(et => et.Contact)
                .WithMany(c => c.EmailTrackings)
                .HasForeignKey(et => et.ContactId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure indexes for better performance
            builder.Entity<Contact>()
                .HasIndex(c => c.Email)
                .IsUnique();

            builder.Entity<Contact>()
                .HasIndex(c => c.UserId);

            builder.Entity<Contact>()
                .HasIndex(c => c.LastEngagement);

            builder.Entity<Campaign>()
                .HasIndex(c => c.UserId);

            builder.Entity<Campaign>()
                .HasIndex(c => c.Status);

            builder.Entity<Campaign>()
                .HasIndex(c => c.ScheduledAt);

            builder.Entity<EmailTemplate>()
                .HasIndex(et => et.UserId);

            builder.Entity<EmailTemplate>()
                .HasIndex(et => et.Category);

            builder.Entity<EmailTracking>()
                .HasIndex(et => et.MessageId);

            builder.Entity<EmailTracking>()
                .HasIndex(et => et.Type);

            builder.Entity<EmailTracking>()
                .HasIndex(et => et.Timestamp);

            builder.Entity<ContactSegment>()
                .HasIndex(cs => cs.UserId);

            // Configure decimal precision for rates
            builder.Entity<Campaign>()
                .Property(c => c.PredictedOpenRate)
                .HasPrecision(5, 2);

            // Configure text length for large content fields
            builder.Entity<Campaign>()
                .Property(c => c.HtmlContent)
                .HasColumnType("ntext");

            builder.Entity<Campaign>()
                .Property(c => c.PlainTextContent)
                .HasColumnType("ntext");

            builder.Entity<Campaign>()
                .Property(c => c.AiGeneratedContent)
                .HasColumnType("ntext");

            builder.Entity<EmailTemplate>()
                .Property(et => et.HtmlContent)
                .HasColumnType("ntext");

            builder.Entity<ContactSegment>()
                .Property(cs => cs.Criteria)
                .HasColumnType("ntext");
        }
    }
} 