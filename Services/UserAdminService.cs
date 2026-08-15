using CicekSepeti.DTOs.Admin;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Services
{
    public class UserAdminService : IUserAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderRepository _orderRepository;

        public UserAdminService(
            UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository)
        {
            _userManager = userManager;
            _orderRepository = orderRepository;
        }

        public async Task<List<UserListDto>> GetAllAsync()
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync();
            var orderCounts = await _orderRepository.GetOrderCountByUserAsync();

            var list = new List<UserListDto>();
            foreach (var u in users)
            {
                list.Add(new UserListDto
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    IsAdmin = await _userManager.IsInRoleAsync(u, "Admin"),
                    OrderCount = orderCounts.GetValueOrDefault(u.Id, 0)
                });
            }
            return list.OrderByDescending(x => x.IsAdmin).ThenBy(x => x.Email).ToList();
        }

        public async Task<UserListDto?> GetByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var orderCounts = await _orderRepository.GetOrderCountByUserAsync();
            return new UserListDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                IsAdmin = await _userManager.IsInRoleAsync(user, "Admin"),
                OrderCount = orderCounts.GetValueOrDefault(user.Id, 0)
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "Kullanici bulunamadi.");

            // Admin kullanici silinemesin (kendini kilitlememek icin)
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return (false, "Admin kullanici silinemez.");

            // Silince siparisler kalir, FK SET NULL sayesinde UserId bosalir
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return (false, string.Join("; ", result.Errors.Select(e => e.Description)));

            return (true, null);
        }
    }
}
