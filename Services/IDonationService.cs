using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using X.PagedList;

namespace FundManagementSystem.Services
{
    public interface IDonationService
    {
        Task<IPagedList<Donation>> GetDonationsAsync(DateTime? from, DateTime? to, int page, int pageSize);
        Task<Donation?> GetByIdAsync(int id);
        Task<Donation> CreateAsync(DonationViewModel vm, string webRootPath);
        Task<bool> UpdateAsync(DonationViewModel vm, string webRootPath);
        Task<bool> DeleteAsync(int id, string webRootPath);
        Task<decimal> GetTotalAsync();
        Task<List<MonthlyData>> GetMonthlyDataAsync(int year);
    }
}
