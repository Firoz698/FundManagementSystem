using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FundManagementSystem.ViewModels
{
    public class FundViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a member")]
        [Display(Name = "Member")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }

        [Display(Name = "Payment Receipt")]
        public IFormFile? PaymentImageFile { get; set; }
        public string? PaymentImage { get; set; }

        [StringLength(500)]
        [Display(Name = "Payment Note")]
        public string? PaymentNote { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;
    }
}
