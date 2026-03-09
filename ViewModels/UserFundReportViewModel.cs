using FundManagementSystem.Models;

namespace FundManagementSystem.ViewModels
{
    public class UserFundReportViewModel
    {
        public User? User { get; set; }
        public List<Fund> Funds { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }
}
