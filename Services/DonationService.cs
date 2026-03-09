using FundManagementSystem.Data;
using FundManagementSystem.Helpers;
using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.EF;
using X.PagedList.Extensions;

namespace FundManagementSystem.Services
{
    public class DonationService : IDonationService
    {
        private readonly AppDbContext _ctx;
        public DonationService(AppDbContext ctx) => _ctx = ctx;

        public async Task<IPagedList<Donation>> GetDonationsAsync(DateTime? from, DateTime? to, int page, int pageSize)
        {
            var q = _ctx.Donations.AsQueryable();
            if (from.HasValue) q = q.Where(d => d.Date >= from.Value);
            if (to.HasValue) q = q.Where(d => d.Date <= to.Value);

            var list = await q.OrderByDescending(d => d.Date).ToListAsync();
            return list.ToPagedList(page, pageSize);
        }

        public async Task<Donation?> GetByIdAsync(int id) => await _ctx.Donations.FindAsync(id);

        public async Task<Donation> CreateAsync(DonationViewModel vm, string webRootPath)
        {
            var don = new Donation { Title = vm.Title, Description = vm.Description, Amount = vm.Amount, Date = vm.Date };
            if (vm.ImageFile != null)
            {
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.ImageFile, "donations", webRootPath);
                if (ok) don.Image = path;
            }
            _ctx.Donations.Add(don);
            await _ctx.SaveChangesAsync();
            return don;
        }

        public async Task<bool> UpdateAsync(DonationViewModel vm, string webRootPath)
        {
            var don = await _ctx.Donations.FindAsync(vm.Id);
            if (don == null) return false;
            don.Title = vm.Title; don.Description = vm.Description;
            don.Amount = vm.Amount; don.Date = vm.Date;
            if (vm.ImageFile != null)
            {
                ImageHelper.DeleteImage(don.Image, webRootPath);
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.ImageFile, "donations", webRootPath);
                if (ok) don.Image = path;
            }
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id, string webRootPath)
        {
            var don = await _ctx.Donations.FindAsync(id);
            if (don == null) return false;
            ImageHelper.DeleteImage(don.Image, webRootPath);
            _ctx.Donations.Remove(don);
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalAsync() => await _ctx.Donations.SumAsync(d => d.Amount);

        public async Task<List<MonthlyData>> GetMonthlyDataAsync(int year)
        {
            var data = await _ctx.Donations
                .Where(d => d.Date.Year == year)
                .GroupBy(d => d.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(d => d.Amount) })
                .ToListAsync();

            return Enumerable.Range(1, 12).Select(m => new MonthlyData
            {
                Month = new DateTime(year, m, 1).ToString("MMM"),
                Amount = data.FirstOrDefault(d => d.Month == m)?.Total ?? 0
            }).ToList();
        }
    }
}
