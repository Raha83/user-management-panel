using ManagementPanel.Models;
using ManagementPanel.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ManagementPanel.Services.UserServices
{
    public class UserRole
    {
        private readonly UserManager<User> _userManager;
        public UserRole(UserManager<User> userManager)
        {
            _userManager = userManager;
        }
        public async Task<List<UserRoleViewModel>> GetUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var result = new List<UserRoleViewModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    Email = user.Email!,
                    Roles = roles
                });
            }
            return result;
        }
    }
}