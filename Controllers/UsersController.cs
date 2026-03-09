using Microsoft.AspNetCore.Mvc;
using FundManagementSystem.Services;
using FundManagementSystem.ViewModels;

namespace FundManagementSystem.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService _svc;
        private readonly IWebHostEnvironment _env;

        public UsersController(IUserService svc, IWebHostEnvironment env)
        {
            _svc = svc; _env = env;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            ViewBag.Search = search;
            var users = await _svc.GetUsersAsync(search, page, 10);
            return View(users);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _svc.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create() => View(new UserViewModel { JoinDate = DateTime.Today });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _svc.CreateAsync(vm, _env.WebRootPath);
            TempData["Success"] = "User created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await _svc.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(new UserViewModel
            {
                Id = user.Id, Name = user.Name, Phone = user.Phone,
                Address = user.Address, ProfileImage = user.ProfileImage, JoinDate = user.JoinDate
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (!await _svc.UpdateAsync(vm, _env.WebRootPath)) return NotFound();
            TempData["Success"] = "User updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _svc.DeleteAsync(id, _env.WebRootPath);
            TempData["Success"] = "User deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
