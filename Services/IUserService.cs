using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using X.PagedList;

namespace FundManagementSystem.Services
{
    public interface IUserService
    {
        Task<IPagedList<User>> GetUsersAsync(string? search, int page, int pageSize);
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(UserViewModel vm, string webRootPath);
        Task<bool> UpdateAsync(UserViewModel vm, string webRootPath);
        Task<bool> DeleteAsync(int id, string webRootPath);
        Task<List<User>> GetAllAsync();
    }
}
