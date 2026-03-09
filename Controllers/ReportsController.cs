using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FundManagementSystem.Data;
using FundManagementSystem.Services;
using ClosedXML.Excel;

namespace FundManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _ctx;
        private readonly IUserService _userSvc;

        public ReportsController(AppDbContext ctx, IUserService userSvc)
        {
            _ctx = ctx; _userSvc = userSvc;
        }

        public async Task<IActionResult> Fund(DateTime? from, DateTime? to)
        {
            var q = _ctx.Funds.Include(f => f.User).AsQueryable();
            if (from.HasValue) q = q.Where(f => f.Date >= from.Value);
            if (to.HasValue) q = q.Where(f => f.Date <= to.Value);
            ViewBag.From = from?.ToString("yyyy-MM-dd"); ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Total = await q.SumAsync(f => f.Amount);
            return View(await q.OrderByDescending(f => f.Date).ToListAsync());
        }

        public async Task<IActionResult> Donation(DateTime? from, DateTime? to)
        {
            var q = _ctx.Donations.AsQueryable();
            if (from.HasValue) q = q.Where(d => d.Date >= from.Value);
            if (to.HasValue) q = q.Where(d => d.Date <= to.Value);
            ViewBag.From = from?.ToString("yyyy-MM-dd"); ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Total = await q.SumAsync(d => d.Amount);
            return View(await q.OrderByDescending(d => d.Date).ToListAsync());
        }

        public async Task<IActionResult> UserFund(int? userId)
        {
            var users = await _userSvc.GetAllAsync();
            ViewBag.Users = new SelectList(users, "Id", "Name", userId);
            if (userId.HasValue)
            {
                var user = await _ctx.Users.Include(u => u.Funds).FirstOrDefaultAsync(u => u.Id == userId);
                ViewBag.User = user;
                ViewBag.Total = user?.Funds.Sum(f => f.Amount) ?? 0;
                return View(user?.Funds.OrderByDescending(f => f.Date).ToList());
            }
            return View(null as object);
        }

        public async Task<IActionResult> Monthly(int? year)
        {
            year ??= DateTime.Now.Year;
            ViewBag.Year = year;
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 3, 5).ToList();
            var funds = await _ctx.Funds.Where(f => f.Date.Year == year)
                .GroupBy(f => f.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(f => f.Amount) }).ToListAsync();
            var donations = await _ctx.Donations.Where(d => d.Date.Year == year)
                .GroupBy(d => d.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(d => d.Amount) }).ToListAsync();
            var data = Enumerable.Range(1, 12).Select(m => new
            {
                Month = new DateTime(year.Value, m, 1).ToString("MMMM"),
                Fund = funds.FirstOrDefault(f => f.Month == m)?.Total ?? 0,
                Donation = donations.FirstOrDefault(d => d.Month == m)?.Total ?? 0
            }).ToList();
            return View(data);
        }

        public async Task<IActionResult> ExportFundsExcel(DateTime? from, DateTime? to)
        {
            var q = _ctx.Funds.Include(f => f.User).AsQueryable();
            if (from.HasValue) q = q.Where(f => f.Date >= from.Value);
            if (to.HasValue) q = q.Where(f => f.Date <= to.Value);
            var data = await q.OrderByDescending(f => f.Date).ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Fund Report");
            ws.Cell(1, 1).Value = "Fund Collection Report";
            ws.Range(1, 1, 1, 5).Merge().Style.Font.Bold = true;
            ws.Row(1).Style.Font.FontSize = 16;
            string[] headers = { "#", "Member", "Amount (BDT)", "Note", "Date" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(2, i + 1).Value = headers[i];
                ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.DarkGreen;
                ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(2, i + 1).Style.Font.Bold = true;
            }
            int row = 3;
            foreach (var f in data)
            {
                ws.Cell(row, 1).Value = row - 2;
                ws.Cell(row, 2).Value = f.User?.Name;
                ws.Cell(row, 3).Value = f.Amount;
                ws.Cell(row, 4).Value = f.PaymentNote;
                ws.Cell(row, 5).Value = f.Date.ToString("dd/MM/yyyy");
                row++;
            }
            ws.Cell(row, 2).Value = "TOTAL";
            ws.Cell(row, 2).Style.Font.Bold = true;
            ws.Cell(row, 3).Value = data.Sum(f => f.Amount);
            ws.Cell(row, 3).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"FundReport_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        public async Task<IActionResult> ExportDonationsExcel(DateTime? from, DateTime? to)
        {
            var q = _ctx.Donations.AsQueryable();
            if (from.HasValue) q = q.Where(d => d.Date >= from.Value);
            if (to.HasValue) q = q.Where(d => d.Date <= to.Value);
            var data = await q.OrderByDescending(d => d.Date).ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Donation Report");
            ws.Cell(1, 1).Value = "Donation / Expense Report";
            ws.Range(1, 1, 1, 4).Merge().Style.Font.Bold = true;
            ws.Row(1).Style.Font.FontSize = 16;
            string[] headers = { "#", "Title", "Amount (BDT)", "Date" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(2, i + 1).Value = headers[i];
                ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.DarkBlue;
                ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(2, i + 1).Style.Font.Bold = true;
            }
            int row = 3;
            foreach (var d in data)
            {
                ws.Cell(row, 1).Value = row - 2;
                ws.Cell(row, 2).Value = d.Title;
                ws.Cell(row, 3).Value = d.Amount;
                ws.Cell(row, 4).Value = d.Date.ToString("dd/MM/yyyy");
                row++;
            }
            ws.Cell(row, 2).Value = "TOTAL";
            ws.Cell(row, 2).Style.Font.Bold = true;
            ws.Cell(row, 3).Value = data.Sum(d => d.Amount);
            ws.Cell(row, 3).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"DonationReport_{DateTime.Now:yyyyMMdd}.xlsx");
        }
    }
}
