using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ManagementPanel.ViewModels;
using ManagementPanel.Services.UserServices;
using Microsoft.AspNetCore.Identity;
using ManagementPanel.Models;
using Microsoft.EntityFrameworkCore;

namespace ManagementPanel.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly UserRole _userService;
        private readonly UserManager<User> _userManager;
        public IndexModel(UserRole userServices, UserManager<User> userManager)
        {
            _userService = userServices;
            _userManager = userManager;
        }

        public List<UserRoleViewModel> UserRoles { get; set; } = new();
        public List<User> Users { get; set; } = new() { };
        public async Task<IActionResult> OnGetAsync()
        {
            Users = await _userManager.Users.ToListAsync();
            UserRoles = await _userService.GetUsersAsync();

            return Page();
        }
    }
}