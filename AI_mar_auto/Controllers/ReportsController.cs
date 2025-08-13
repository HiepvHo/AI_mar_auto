using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AI_mar_auto.Data;
using AI_mar_auto.Models;

namespace AI_mar_auto.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<ReportsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Reports
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            // Get analytics data
            var viewModel = new AnalyticsViewModel
            {
                // Contact Analytics
                TotalContacts = await _context.Contacts.CountAsync(c => c.UserId == userId),
                ActiveContacts = await _context.Contacts.CountAsync(c => c.UserId == userId && c.IsActive),
                SubscribedContacts = await _context.Contacts.CountAsync(c => c.UserId == userId && c.IsSubscribed),
                
                // Campaign Analytics
                TotalCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId),
                ActiveCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId && c.Status == CampaignStatus.Running),
                CompletedCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId && c.Status == CampaignStatus.Completed),
                
                // Email Analytics
                TotalEmailsSent = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId),
                EmailsOpened = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Open),
                EmailsClicked = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Click),
                EmailsBounced = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Bounce),
                
                // Template Analytics
                TotalTemplates = await _context.EmailTemplates.CountAsync(t => t.UserId == userId),
                ActiveTemplates = await _context.EmailTemplates.CountAsync(t => t.UserId == userId && t.IsActive),
                
                // Segment Analytics
                TotalSegments = await _context.ContactSegments.CountAsync(s => s.UserId == userId),
                ActiveSegments = await _context.ContactSegments.CountAsync(s => s.UserId == userId && s.IsActive),
                
                // Recent Activity
                RecentCampaigns = await _context.Campaigns
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                
                RecentContacts = await _context.Contacts
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5)
                    .ToListAsync(),

                // Performance data for charts
                MonthlyContactGrowth = await GetMonthlyContactGrowth(userId),
                CampaignPerformance = await GetCampaignPerformance(userId),
                EmailEngagementRates = await GetEmailEngagementRates(userId)
            };

            return View(viewModel);
        }

        private async Task<List<MonthlyData>> GetMonthlyContactGrowth(string userId)
        {
            var data = new List<MonthlyData>();
            var now = DateTime.Now;
            
            for (int i = 11; i >= 0; i--)
            {
                var date = now.AddMonths(-i);
                var startOfMonth = new DateTime(date.Year, date.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                
                var count = await _context.Contacts
                    .CountAsync(c => c.UserId == userId && 
                               c.CreatedAt >= startOfMonth && 
                               c.CreatedAt <= endOfMonth);
                
                data.Add(new MonthlyData
                {
                    Month = date.ToString("MMM yyyy"),
                    Value = count
                });
            }
            
            return data;
        }

        private async Task<List<CampaignPerformanceData>> GetCampaignPerformance(string userId)
        {
            var campaigns = await _context.Campaigns
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(10)
                .Select(c => new CampaignPerformanceData
                {
                    CampaignName = c.Name,
                    EmailsSent = _context.CampaignContacts.Count(cc => cc.CampaignId == c.Id && cc.IsSent),
                    EmailsOpened = _context.CampaignContacts.Count(cc => cc.CampaignId == c.Id && cc.IsOpened),
                    EmailsClicked = _context.CampaignContacts.Count(cc => cc.CampaignId == c.Id && cc.IsClicked)
                })
                .ToListAsync();
            
            return campaigns;
        }

        private async Task<EmailEngagementData> GetEmailEngagementRates(string userId)
        {
            var totalSent = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId);
            var totalOpened = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Open);
            var totalClicked = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Click);
            var totalBounced = await _context.EmailTrackings.CountAsync(e => e.Campaign!.UserId == userId && e.Type == EmailTrackingType.Bounce);
            
            return new EmailEngagementData
            {
                OpenRate = totalSent > 0 ? (double)totalOpened / totalSent * 100 : 0,
                ClickRate = totalSent > 0 ? (double)totalClicked / totalSent * 100 : 0,
                BounceRate = totalSent > 0 ? (double)totalBounced / totalSent * 100 : 0,
                DeliveryRate = totalSent > 0 ? (double)(totalSent - totalBounced) / totalSent * 100 : 0
            };
        }
    }
} 