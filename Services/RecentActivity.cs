
namespace FundManagementSystem.Services
{
    internal class RecentActivity
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Icon { get; set; }
        public string BadgeClass { get; set; }
    }
}