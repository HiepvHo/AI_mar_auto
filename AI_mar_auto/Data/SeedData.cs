using AI_mar_auto.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AI_mar_auto.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if we already have data
            if (context.Users.Any())
            {
                return; // Database has been seeded
            }

            // Create sample user
            var user = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com",
                CompanyName = "Sample Marketing Corp",
                EmailConfirmed = true,
                IsActive = true
            };

            await userManager.CreateAsync(user, "Admin123!");
            var userId = user.Id;

            // Create sample contacts
            var contacts = new List<Contact>
            {
                new Contact
                {
                    Email = "john.doe@example.com",
                    FirstName = "John",
                    LastName = "Doe",
                    Company = "Tech Solutions Inc",
                    Phone = "+1-555-0101",
                    Tags = "[\"prospect\", \"tech\"]",
                    UserId = userId,
                    TotalEmailsReceived = 5,
                    TotalOpens = 3,
                    TotalClicks = 1,
                    LastEngagement = DateTime.UtcNow.AddDays(-2)
                },
                new Contact
                {
                    Email = "jane.smith@example.com",
                    FirstName = "Jane",
                    LastName = "Smith",
                    Company = "Marketing Pros",
                    Phone = "+1-555-0102",
                    Tags = "[\"customer\", \"premium\"]",
                    UserId = userId,
                    TotalEmailsReceived = 10,
                    TotalOpens = 8,
                    TotalClicks = 4,
                    LastEngagement = DateTime.UtcNow.AddDays(-1)
                },
                new Contact
                {
                    Email = "bob.wilson@example.com",
                    FirstName = "Bob",
                    LastName = "Wilson",
                    Company = "StartupXYZ",
                    Phone = "+1-555-0103",
                    Tags = "[\"lead\", \"startup\"]",
                    UserId = userId,
                    TotalEmailsReceived = 2,
                    TotalOpens = 1,
                    TotalClicks = 0,
                    LastEngagement = DateTime.UtcNow.AddDays(-7)
                },
                new Contact
                {
                    Email = "alice.brown@example.com",
                    FirstName = "Alice",
                    LastName = "Brown",
                    Company = "Enterprise Corp",
                    Phone = "+1-555-0104",
                    Tags = "[\"enterprise\", \"decision-maker\"]",
                    UserId = userId,
                    TotalEmailsReceived = 15,
                    TotalOpens = 12,
                    TotalClicks = 6,
                    LastEngagement = DateTime.UtcNow.AddHours(-6)
                },
                new Contact
                {
                    Email = "mike.johnson@example.com",
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Company = "Local Business",
                    Phone = "+1-555-0105",
                    Tags = "[\"small-business\", \"local\"]",
                    UserId = userId,
                    TotalEmailsReceived = 3,
                    TotalOpens = 2,
                    TotalClicks = 1,
                    LastEngagement = DateTime.UtcNow.AddDays(-3)
                }
            };

            context.Contacts.AddRange(contacts);
            await context.SaveChangesAsync();

            // Create sample email templates
            var templates = new List<EmailTemplate>
            {
                new EmailTemplate
                {
                    Name = "Welcome Email",
                    Description = "Welcome new subscribers",
                    HtmlContent = @"
                        <h2>Welcome to our community!</h2>
                        <p>Hi [FirstName],</p>
                        <p>Thank you for joining us. We're excited to have you on board!</p>
                        <p>Best regards,<br/>The Team</p>",
                    Category = "Onboarding",
                    IsAiGenerated = false,
                    UserId = userId,
                    UsageCount = 5,
                    LastUsedAt = DateTime.UtcNow.AddDays(-2)
                },
                new EmailTemplate
                {
                    Name = "Product Launch",
                    Description = "Announce new product launch",
                    HtmlContent = @"
                        <h2>🚀 New Product Launch!</h2>
                        <p>Hi [FirstName],</p>
                        <p>We're thrilled to announce our latest product that will revolutionize your workflow.</p>
                        <p><strong>Key Features:</strong></p>
                        <ul>
                            <li>Advanced automation</li>
                            <li>AI-powered insights</li>
                            <li>Seamless integration</li>
                        </ul>
                        <p><a href='#' style='background: #007cba; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Learn More</a></p>",
                    Category = "Product",
                    IsAiGenerated = true,
                    AiPrompt = "Create a product launch email for a new automation tool",
                    UserId = userId,
                    UsageCount = 2,
                    LastUsedAt = DateTime.UtcNow.AddDays(-1)
                },
                new EmailTemplate
                {
                    Name = "Newsletter Template",
                    Description = "Monthly newsletter template",
                    HtmlContent = @"
                        <h2>Monthly Newsletter</h2>
                        <p>Hi [FirstName],</p>
                        <p>Here's what's happening this month:</p>
                        <h3>Industry Updates</h3>
                        <p>Latest trends and insights from our industry experts.</p>
                        <h3>Tips & Tricks</h3>
                        <p>Productivity tips to help you get more done.</p>
                        <h3>Upcoming Events</h3>
                        <p>Don't miss our upcoming webinars and workshops.</p>",
                    Category = "Newsletter",
                    IsAiGenerated = false,
                    UserId = userId,
                    UsageCount = 8,
                    LastUsedAt = DateTime.UtcNow.AddDays(-10)
                }
            };

            context.EmailTemplates.AddRange(templates);
            await context.SaveChangesAsync();

            // Create sample campaigns
            var campaigns = new List<Campaign>
            {
                new Campaign
                {
                    Name = "Welcome Campaign",
                    Description = "Onboarding series for new subscribers",
                    Subject = "Welcome to our community!",
                    HtmlContent = templates[0].HtmlContent,
                    Status = CampaignStatus.Completed,
                    SentAt = DateTime.UtcNow.AddDays(-5),
                    TotalRecipients = 3,
                    SentCount = 3,
                    DeliveredCount = 3,
                    OpenedCount = 2,
                    ClickedCount = 1,
                    FromEmail = "noreply@example.com",
                    FromName = "Marketing Team",
                    UserId = userId,
                    IsAiGenerated = false
                },
                new Campaign
                {
                    Name = "Product Launch Campaign",
                    Description = "Announce new AI automation tool",
                    Subject = "🚀 Revolutionary AI Tool - Early Access",
                    HtmlContent = templates[1].HtmlContent,
                    Status = CampaignStatus.Completed,
                    SentAt = DateTime.UtcNow.AddDays(-2),
                    TotalRecipients = 5,
                    SentCount = 5,
                    DeliveredCount = 4,
                    OpenedCount = 3,
                    ClickedCount = 2,
                    FromEmail = "product@example.com",
                    FromName = "Product Team",
                    UserId = userId,
                    IsAiGenerated = true,
                    AiPrompt = "Create a product launch campaign for AI automation tool",
                    PredictedOpenRate = 25.5
                },
                new Campaign
                {
                    Name = "Monthly Newsletter - December",
                    Description = "December 2024 newsletter",
                    Subject = "Year-end insights and 2025 predictions",
                    HtmlContent = templates[2].HtmlContent,
                    Status = CampaignStatus.Draft,
                    ScheduledAt = DateTime.UtcNow.AddDays(3),
                    TotalRecipients = 0,
                    FromEmail = "newsletter@example.com",
                    FromName = "Editorial Team",
                    UserId = userId,
                    IsAiGenerated = false
                }
            };

            context.Campaigns.AddRange(campaigns);
            await context.SaveChangesAsync();

            // Create contact segments
            var segments = new List<ContactSegment>
            {
                new ContactSegment
                {
                    Name = "High Engagement",
                    Description = "Contacts with high open and click rates",
                    Criteria = "{\"totalOpens\": {\">=\": 5}, \"totalClicks\": {\">=\": 2}}",
                    ContactCount = 2,
                    IsAiGenerated = false,
                    AutoUpdate = true,
                    UserId = userId,
                    LastCalculatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new ContactSegment
                {
                    Name = "Enterprise Prospects",
                    Description = "Large company decision makers",
                    Criteria = "{\"tags\": {\"contains\": \"enterprise\"}}",
                    ContactCount = 1,
                    IsAiGenerated = true,
                    AiPrompt = "Create segment for enterprise prospects",
                    AutoUpdate = true,
                    UserId = userId,
                    LastCalculatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new ContactSegment
                {
                    Name = "Recent Signups",
                    Description = "Contacts who joined in the last 30 days",
                    Criteria = "{\"createdAt\": {\">=\": \"30 days ago\"}}",
                    ContactCount = 5,
                    IsAiGenerated = false,
                    AutoUpdate = true,
                    UserId = userId,
                    LastCalculatedAt = DateTime.UtcNow.AddMinutes(-30)
                }
            };

            context.ContactSegments.AddRange(segments);
            await context.SaveChangesAsync();

            // Create some sample email tracking data
            var trackingData = new List<EmailTracking>
            {
                new EmailTracking
                {
                    Type = EmailTrackingType.Sent,
                    EventData = "Email sent to john.doe@example.com",
                    Timestamp = DateTime.UtcNow.AddDays(-2),
                    CampaignId = campaigns[0].Id,
                    ContactId = contacts[0].Id,
                    MessageId = "msg_001"
                },
                new EmailTracking
                {
                    Type = EmailTrackingType.Open,
                    EventData = "Email opened",
                    Timestamp = DateTime.UtcNow.AddDays(-2).AddHours(2),
                    CampaignId = campaigns[0].Id,
                    ContactId = contacts[0].Id,
                    MessageId = "msg_001",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                    IpAddress = "192.168.1.100"
                },
                new EmailTracking
                {
                    Type = EmailTrackingType.Click,
                    EventData = "Link clicked",
                    Timestamp = DateTime.UtcNow.AddDays(-2).AddHours(3),
                    CampaignId = campaigns[0].Id,
                    ContactId = contacts[0].Id,
                    MessageId = "msg_001",
                    ClickUrl = "https://example.com/welcome",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                    IpAddress = "192.168.1.100"
                }
            };

            context.EmailTrackings.AddRange(trackingData);
            await context.SaveChangesAsync();

            Console.WriteLine("Database seeded successfully!");
        }
    }
} 