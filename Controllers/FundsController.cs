using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FundManagementSystem.Services;
using FundManagementSystem.ViewModels;

namespace FundManagementSystem.Controllers
{
    public class FundsController : Controller
    {
        private readonly IFundService _svc;
        private readonly IUserService _userSvc;
        private readonly IWebHostEnvironment _env;

        public FundsController(IFundService svc, IUserService userSvc, IWebHostEnvironment env)
        {
            _svc = svc; _userSvc = userSvc; _env = env;
        }

        private async Task PopulateUsers(int? selected = null)
        {
            var users = await _userSvc.GetAllAsync();
            ViewBag.Users = new SelectList(users, "Id", "Name", selected);
        }

        public async Task<IActionResult> Index(int? userId, DateTime? from, DateTime? to, int page = 1)
        {
            await PopulateUsers(userId);
            ViewBag.UserId = userId; ViewBag.From = from?.ToString("yyyy-MM-dd"); ViewBag.To = to?.ToString("yyyy-MM-dd");
            var funds = await _svc.GetFundsAsync(userId, from, to, page, 10);
            return View(funds);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateUsers();
            return View(new FundViewModel { Date = DateTime.Today });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FundViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateUsers(vm.UserId); return View(vm); }
            await _svc.CreateAsync(vm, _env.WebRootPath);
            TempData["Success"] = "Fund entry added successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var fund = await _svc.GetByIdAsync(id);
            if (fund == null) return NotFound();
            await PopulateUsers(fund.UserId);
            return View(new FundViewModel
            {
                Id = fund.Id, UserId = fund.UserId, Amount = fund.Amount,
                PaymentImage = fund.PaymentImage, PaymentNote = fund.PaymentNote, Date = fund.Date
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FundViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateUsers(vm.UserId); return View(vm); }
            if (!await _svc.UpdateAsync(vm, _env.WebRootPath)) return NotFound();
            TempData["Success"] = "Fund entry updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _svc.DeleteAsync(id, _env.WebRootPath);
            TempData["Success"] = "Fund entry deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
