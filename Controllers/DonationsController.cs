using Microsoft.AspNetCore.Mvc;
using FundManagementSystem.Services;
using FundManagementSystem.ViewModels;

namespace FundManagementSystem.Controllers
{
    public class DonationsController : Controller
    {
        private readonly IDonationService _svc;
        private readonly IWebHostEnvironment _env;

        public DonationsController(IDonationService svc, IWebHostEnvironment env)
        {
            _svc = svc; _env = env;
        }

        public async Task<IActionResult> Index(DateTime? from, DateTime? to, int page = 1)
        {
            ViewBag.From = from?.ToString("yyyy-MM-dd"); ViewBag.To = to?.ToString("yyyy-MM-dd");
            var donations = await _svc.GetDonationsAsync(from, to, page, 10);
            return View(donations);
        }

        public IActionResult Create() => View(new DonationViewModel { Date = DateTime.Today });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonationViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _svc.CreateAsync(vm, _env.WebRootPath);
            TempData["Success"] = "Donation added successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var don = await _svc.GetByIdAsync(id);
            if (don == null) return NotFound();
            return View(new DonationViewModel
            {
                Id = don.Id, Title = don.Title, Description = don.Description,
                Amount = don.Amount, Image = don.Image, Date = don.Date
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DonationViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (!await _svc.UpdateAsync(vm, _env.WebRootPath)) return NotFound();
            TempData["Success"] = "Donation updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _svc.DeleteAsync(id, _env.WebRootPath);
            TempData["Success"] = "Donation deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}
