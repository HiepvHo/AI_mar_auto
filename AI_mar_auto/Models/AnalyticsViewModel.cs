using AI_mar_auto.Models;

namespace AI_mar_auto.Models
{
    // ViewModels for Analytics
    public class AnalyticsViewModel
    {
        // Contact Stats
        public int TotalContacts { get; set; }
        public int ActiveContacts { get; set; }
        public int SubscribedContacts { get; set; }
        
        // Campaign Stats
        public int TotalCampaigns { get; set; }
        public int ActiveCampaigns { get; set; }
        public int CompletedCampaigns { get; set; }
        
        // Email Stats
        public int TotalEmailsSent { get; set; }
        public int EmailsOpened { get; set; }
        public int EmailsClicked { get; set; }
        public int EmailsBounced { get; set; }
        
        // Template Stats
        public int TotalTemplates { get; set; }
        public int ActiveTemplates { get; set; }
        
        // Segment Stats
        public int TotalSegments { get; set; }
        public int ActiveSegments { get; set; }
        
        // Recent Activity
        public List<Campaign> RecentCampaigns { get; set; } = new();
        public List<Contact> RecentContacts { get; set; } = new();
        
        // Chart Data
        public List<MonthlyData> MonthlyContactGrowth { get; set; } = new();
        public List<CampaignPerformanceData> CampaignPerformance { get; set; } = new();
        public EmailEngagementData EmailEngagementRates { get; set; } = new();
        
        // Calculated Properties
        public double ContactGrowthRate => TotalContacts > 0 ? (double)ActiveContacts / TotalContacts * 100 : 0;
        public double SubscriptionRate => TotalContacts > 0 ? (double)SubscribedContacts / TotalContacts * 100 : 0;
        public double CampaignSuccessRate => TotalCampaigns > 0 ? (double)CompletedCampaigns / TotalCampaigns * 100 : 0;
        public double EmailOpenRate => TotalEmailsSent > 0 ? (double)EmailsOpened / TotalEmailsSent * 100 : 0;
        public double EmailClickRate => TotalEmailsSent > 0 ? (double)EmailsClicked / TotalEmailsSent * 100 : 0;
    }

    public class MonthlyData
    {
        public string Month { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    public class CampaignPerformanceData
    {
        public string CampaignName { get; set; } = string.Empty;
        public int EmailsSent { get; set; }
        public int EmailsOpened { get; set; }
        public int EmailsClicked { get; set; }
    }

    public class EmailEngagementData
    {
        public double OpenRate { get; set; }
        public double ClickRate { get; set; }
        public double BounceRate { get; set; }
        public double DeliveryRate { get; set; }
    }
} 