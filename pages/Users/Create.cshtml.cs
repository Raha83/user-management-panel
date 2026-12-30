using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ManagementPanel.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ManagementPanel.Pages.Users
{
    public class CreateModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        public CreateModel(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public CreateInput Input { get; set; } = default!;

        [BindProperty]
        public List<string> SelectedRoles { get; set; } = null!;

        public List<SelectListItem> RoleOptions { get; set; } = null!;
        public class CreateInput
        {
            [Display(Name = "First name")]
            public string? FName { get; set; }

            [Display(Name = "Last name")]
            public string? LName { get; set; }

            [Required(ErrorMessage = "Please enter email")]
            [Display(Name = "Email")]
            [EmailAddress(ErrorMessage = "Email format is incorrect")]
            public string Email { get; set; } = string.Empty;

            [Display(Name = "Phone number")]
            [DataType(DataType.PhoneNumber)]
            [RegularExpression(@"^[0-9]{11}", ErrorMessage = "Phone number should contain 11 digits")]
            public string? PhoneNumber { get; set; }

            [Required(ErrorMessage = "Please enter password")]
            [Display(Name = "Password")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please repeat password")]
            [Display(Name = "Confirm password")]
            [DataType(DataType.Password)]
            [Compare(nameof(Password), ErrorMessage = "Password does not match with the repeat of it")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Display(Name = "Profile image")]
            [DataType(DataType.ImageUrl, ErrorMessage = "File format is incorrect")]
            public IFormFile? ProfileImage { get; set; }

            [Display(Name = "Active")]
            public bool IsActive { get; set; }
        }

        public async Task OnGetAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            RoleOptions = roles.Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Name
            }).ToList();

            SelectedRoles = new List<string> { "User" };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                var checkEmail = await _userManager.FindByEmailAsync(Input.Email);
                if (checkEmail is not null && checkEmail.EmailConfirmed)
                {
                    ModelState.AddModelError(string.Empty, "This user already exists");
                    return Page();
                }

                string? imagePath = null;
                if (Input.ProfileImage is { Length: > 0 })
                {
                    var allowedExtensions = new[] { ".jpg", ".png", ".jpeg", ".webp" };
                    var extension = Path.GetExtension(Input.ProfileImage.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError(string.Empty, "Only image files are allowed");
                        return Page();
                    }
                    else
                    {
                        var fileName = Guid.NewGuid() + Path.GetExtension(Input.ProfileImage.FileName);
                        var path = Path.Combine("wwwroot/uploads/profiles", fileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        using var stream = new FileStream(path, FileMode.Create);
                        await Input.ProfileImage.CopyToAsync(stream);
                        imagePath = $"/uploads/profiles/{fileName}";
                    }
                }

                var user = new User
                {
                    FName = Input.FName,
                    LName = Input.LName,
                    Email = Input.Email,
                    EmailConfirmed = true,
                    PhoneNumber = Input.PhoneNumber,
                    UserName = Input.Email,
                    ProfileImage = imagePath,
                    IsActive = Input.IsActive
                };

                var result = await _userManager.CreateAsync(user, Input.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRolesAsync(user, SelectedRoles);
                    await _userManager.AddClaimsAsync(user, new List<Claim>
                {
                    new Claim("FName",user.FName ?? ""),
                    new Claim("LName",user.LName ?? ""),
                    new Claim("Profile",user.ProfileImage ?? "")
                });

                    return RedirectToPage("/Users/Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }
        }
    }
}
