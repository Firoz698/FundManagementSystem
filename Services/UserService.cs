using FundManagementSystem.Data;
using FundManagementSystem.Helpers;
using FundManagementSystem.Models;
using FundManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.Extensions;

namespace FundManagementSystem.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _ctx;
        public UserService(AppDbContext ctx) => _ctx = ctx;

        public async Task<IPagedList<User>> GetUsersAsync(string? search, int page, int pageSize)
        {
            var query = _ctx.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u => u.Name.Contains(search) || u.Phone.Contains(search));

            var list = await query.OrderBy(u => u.Name).ToListAsync();
            return list.ToPagedList(page, pageSize);
        }

        public async Task<User?> GetByIdAsync(int id) =>
            await _ctx.Users.Include(u => u.Funds).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<List<User>> GetAllAsync() =>
            await _ctx.Users.OrderBy(u => u.Name).ToListAsync();

        public async Task<User> CreateAsync(UserViewModel vm, string webRootPath)
        {
            var user = new User
            {
                Name = vm.Name, Phone = vm.Phone,
                Address = vm.Address, JoinDate = vm.JoinDate
            };
            if (vm.ProfileImageFile != null)
            {
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.ProfileImageFile, "users", webRootPath);
                if (ok) user.ProfileImage = path;
            }
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(UserViewModel vm, string webRootPath)
        {
            var user = await _ctx.Users.FindAsync(vm.Id);
            if (user == null) return false;
            user.Name = vm.Name; user.Phone = vm.Phone;
            user.Address = vm.Address; user.JoinDate = vm.JoinDate;
            if (vm.ProfileImageFile != null)
            {
                ImageHelper.DeleteImage(user.ProfileImage, webRootPath);
                var (ok, path, _) = await ImageHelper.UploadImageAsync(vm.ProfileImageFile, "users", webRootPath);
                if (ok) user.ProfileImage = path;
            }
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id, string webRootPath)
        {
            var user = await _ctx.Users.FindAsync(id);
            if (user == null) return false;
            ImageHelper.DeleteImage(user.ProfileImage, webRootPath);
            _ctx.Users.Remove(user);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
