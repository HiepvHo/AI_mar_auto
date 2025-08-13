using AI_mar_auto.Data;
using AI_mar_auto.Models;
using AI_mar_auto.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace AI_mar_auto.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await Dashboard();
            }

            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            
            var dashboardData = new DashboardViewModel
            {
                TotalContacts = await _context.Contacts.CountAsync(c => c.UserId == userId),
                ActiveContacts = await _context.Contacts.CountAsync(c => c.UserId == userId && c.IsActive),
                SubscribedContacts = await _context.Contacts.CountAsync(c => c.UserId == userId && c.IsSubscribed),
                
                TotalCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId),
                ActiveCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId && c.Status == CampaignStatus.Running),
                CompletedCampaigns = await _context.Campaigns.CountAsync(c => c.UserId == userId && c.Status == CampaignStatus.Completed),
                
                TotalEmailsSent = await _context.EmailTrackings.CountAsync(et => et.Contact != null && et.Contact.UserId == userId && et.Type == EmailTrackingType.Sent),
                EmailsOpened = await _context.EmailTrackings.CountAsync(et => et.Contact != null && et.Contact.UserId == userId && et.Type == EmailTrackingType.Open),
                EmailsClicked = await _context.EmailTrackings.CountAsync(et => et.Contact != null && et.Contact.UserId == userId && et.Type == EmailTrackingType.Click)
            };

            // Calculate rates
            if (dashboardData.TotalEmailsSent > 0)
            {
                dashboardData.OpenRate = (double)dashboardData.EmailsOpened / dashboardData.TotalEmailsSent * 100;
                dashboardData.ClickRate = (double)dashboardData.EmailsClicked / dashboardData.TotalEmailsSent * 100;
            }

            // Recent campaigns
            dashboardData.RecentCampaigns = await _context.Campaigns
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync();

            // Recent contacts
            dashboardData.RecentContacts = await _context.Contacts
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync();

            // Email activity for chart (last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            dashboardData.EmailActivity = await _context.EmailTrackings
                .Where(et => et.Contact != null && et.Contact.UserId == userId && et.Timestamp >= thirtyDaysAgo && et.Type == EmailTrackingType.Sent)
                .GroupBy(et => et.Timestamp.Date)
                .Select(g => new EmailActivityData 
                { 
                    Date = g.Key, 
                    Count = g.Count() 
                })
                .OrderBy(e => e.Date)
                .ToListAsync();

            // Recent activity
            var recentTracking = await _context.EmailTrackings
                .Where(et => et.Contact != null && et.Contact.UserId == userId)
                .OrderByDescending(et => et.Timestamp)
                .Take(10)
                .Include(et => et.Contact)
                .ToListAsync();

            dashboardData.RecentActivity = recentTracking.Select(et => new RecentActivityItem
            {
                Type = et.Type.ToString(),
                Description = $"{et.Type} - {et.Contact?.Email ?? "Unknown"}",
                Timestamp = et.Timestamp
            }).ToList();

            return View("Dashboard", dashboardData);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
