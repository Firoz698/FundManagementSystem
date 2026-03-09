using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FundManagementSystem.ViewModels
{
    public class DonationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }

        [Display(Name = "Image")]
        public IFormFile? ImageFile { get; set; }
        public string? Image { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;
    }
}
