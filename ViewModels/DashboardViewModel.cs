namespace FundManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public decimal TotalFundCollected { get; set; }
        public decimal TotalDonationSpent { get; set; }
        public decimal CurrentBalance => TotalFundCollected - TotalDonationSpent;
        public List<MonthlyData> MonthlyFunds { get; set; } = new();
        public List<MonthlyData> MonthlyDonations { get; set; } = new();
        public List<RecentFund> RecentFunds { get; set; } = new();
        public List<RecentDonation> RecentDonations { get; set; } = new();
        public object RecentActivities { get; internal set; }
    }
}
