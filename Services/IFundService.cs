using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using X.PagedList;

namespace FundManagementSystem.Services
{
    public interface IFundService
    {
        Task<IPagedList<Fund>> GetFundsAsync(int? userId, DateTime? from, DateTime? to, int page, int pageSize);
        Task<Fund?> GetByIdAsync(int id);
        Task<Fund> CreateAsync(FundViewModel vm, string webRootPath);
        Task<bool> UpdateAsync(FundViewModel vm, string webRootPath);
        Task<bool> DeleteAsync(int id, string webRootPath);
        Task<decimal> GetTotalAsync();
        Task<List<MonthlyData>> GetMonthlyDataAsync(int year);
    }
}
