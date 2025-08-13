using AI_mar_auto.Models;

namespace AI_mar_auto.Models.ViewModels
{
    public class DashboardViewModel
    {
        // Contact Statistics
        public int TotalContacts { get; set; }
        public int ActiveContacts { get; set; }
        public int SubscribedContacts { get; set; }

        // Campaign Statistics
        public int TotalCampaigns { get; set; }
        public int ActiveCampaigns { get; set; }
        public int CompletedCampaigns { get; set; }

        // Email Statistics
        public int TotalEmailsSent { get; set; }
        public int EmailsOpened { get; set; }
        public int EmailsClicked { get; set; }
        public double OpenRate { get; set; }
        public double ClickRate { get; set; }

        // Recent Data
        public List<Campaign> RecentCampaigns { get; set; } = new List<Campaign>();
        public List<Contact> RecentContacts { get; set; } = new List<Contact>();
        public List<EmailActivityData> EmailActivity { get; set; } = new List<EmailActivityData>();
        public List<RecentActivityItem> RecentActivity { get; set; } = new List<RecentActivityItem>();
    }

    public class EmailActivityData
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }

    public class RecentActivityItem
    {
        public string Type { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Timestamp { get; set; }
    }
} 