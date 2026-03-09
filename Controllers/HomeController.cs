using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FundManagementSystem.Data;
using FundManagementSystem.Services;
using FundManagementSystem.ViewModels;

namespace FundManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _ctx;
        private readonly IFundService _fundSvc;
        private readonly IDonationService _donSvc;

        public HomeController(AppDbContext ctx, IFundService fundSvc, IDonationService donSvc)
        {
            _ctx = ctx; _fundSvc = fundSvc; _donSvc = donSvc;
        }

        public async Task<IActionResult> Index()
        {
            var year = DateTime.Now.Year;
            var vm = new DashboardViewModel
            {
                TotalUsers = await _ctx.Users.CountAsync(),
                TotalFundCollected = await _fundSvc.GetTotalAsync(),
                TotalDonationSpent = await _donSvc.GetTotalAsync(),
                MonthlyFunds = await _fundSvc.GetMonthlyDataAsync(year),
                MonthlyDonations = await _donSvc.GetMonthlyDataAsync(year),
                RecentFunds = await _ctx.Funds.Include(f => f.User)
                    .OrderByDescending(f => f.Date).Take(5)
                    .Select(f => new RecentFund { UserName = f.User!.Name, Amount = f.Amount, Date = f.Date })
                    .ToListAsync(),
                RecentDonations = await _ctx.Donations
                    .OrderByDescending(d => d.Date).Take(5)
                    .Select(d => new RecentDonation { Title = d.Title, Amount = d.Amount, Date = d.Date })
                    .ToListAsync()
            };
            return View(vm);
        }
    }
}
