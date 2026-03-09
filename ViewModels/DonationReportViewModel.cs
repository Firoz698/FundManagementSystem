using FundManagementSystem.Models;

namespace FundManagementSystem.ViewModels
{
    public class DonationReportViewModel
    {
        public List<Donation> Donations { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? SearchTerm { get; set; }
    }
}
