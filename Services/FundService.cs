using FundManagementSystem.Data;
using FundManagementSystem.Helpers;
using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.Extensions;

namespace FundManagementSystem.Services
{
    public class FundService : IFundService
    {
        private readonly AppDbContext _ctx;
        public FundService(AppDbContext ctx) => _ctx = ctx;

        public async Task<IPagedList<Fund>> GetFundsAsync(int? userId, DateTime? from, DateTime? to, int page, int pageSize)
        {
            var q = _ctx.Funds.Include(f => f.User).AsQueryable();
            if (userId.HasValue) q = q.Where(f => f.UserId == userId.Value);
            if (from.HasValue) q = q.Where(f => f.Date >= from.Value);
            if (to.HasValue) q = q.Where(f => f.Date <= to.Value);

            var list = await q.OrderByDescending(f => f.Date).ToListAsync();
            return list.ToPagedList(page, pageSize);
        }

        public async Task<Fund?> GetByIdAsync(int id) =>
            await _ctx.Funds.Include(f => f.User).FirstOrDefaultAsync(f => f.Id == id);

        public async Task<Fund> CreateAsync(FundViewModel vm, string webRootPath)
        {
            var fund = new Fund { UserId = vm.UserId, Amount = vm.Amount, PaymentNote = vm.PaymentNote, Date = vm.Date };
            if (vm.PaymentImageFile != null)
            {
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.PaymentImageFile, "funds", webRootPath);
                if (ok) fund.PaymentImage = path;
            }
            _ctx.Funds.Add(fund);
            await _ctx.SaveChangesAsync();
            return fund;
        }

        public async Task<bool> UpdateAsync(FundViewModel vm, string webRootPath)
        {
            var fund = await _ctx.Funds.FindAsync(vm.Id);
            if (fund == null) return false;
            fund.UserId = vm.UserId; fund.Amount = vm.Amount;
            fund.PaymentNote = vm.PaymentNote; fund.Date = vm.Date;
            if (vm.PaymentImageFile != null)
            {
                ImageHelper.DeleteImage(fund.PaymentImage, webRootPath);
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.PaymentImageFile, "funds", webRootPath);
                if (ok) fund.PaymentImage = path;
            }
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id, string webRootPath)
        {
            var fund = await _ctx.Funds.FindAsync(id);
            if (fund == null) return false;
            ImageHelper.DeleteImage(fund.PaymentImage, webRootPath);
            _ctx.Funds.Remove(fund);
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalAsync() => await _ctx.Funds.SumAsync(f => f.Amount);

        public async Task<List<MonthlyData>> GetMonthlyDataAsync(int year)
        {
            var data = await _ctx.Funds
                .Where(f => f.Date.Year == year)
                .GroupBy(f => f.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(f => f.Amount) })
                .ToListAsync();

            return Enumerable.Range(1, 12).Select(m => new MonthlyData
            {
                Month = new DateTime(year, m, 1).ToString("MMM"),
                Amount = data.FirstOrDefault(d => d.Month == m)?.Total ?? 0
            }).ToList();
        }
    }
}
