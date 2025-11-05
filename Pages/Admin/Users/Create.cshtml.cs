using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PlantInfo.Pages.Admin.Users
{
    [Authorize(Roles = "super_admin")]
    public class CreateModel : PageModel
    {
        private readonly UserManager<PinfoUser> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(UserManager<PinfoUser> userManager, RoleManager<IdentityRole<int>> roleManager, ILogger<CreateModel> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public SelectList AvailableRoles { get; set; } = default!;

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(100, MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Required]
            public string RoleName { get; set; } = string.Empty;
        }

        public async Task OnGetAsync()
        {
            var roles = await _roleManager.Roles
                .Select(r => r.Name)
                .Where(r => r != "super_admin")
                .ToListAsync();

            AvailableRoles = new SelectList(roles);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await OnGetAsync();

            if (!ModelState.IsValid)
                return Page();

            var existingUser = await _userManager.FindByEmailAsync(Input.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "Email đã tồn tại.");
                return Page();
            }

            var newUser = new PinfoUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow,
                Role = Input.RoleName
            };

            var result = await _userManager.CreateAsync(newUser, Input.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            if (!await _roleManager.RoleExistsAsync(Input.RoleName))
                await _roleManager.CreateAsync(new IdentityRole<int>(Input.RoleName));

            await _userManager.AddToRoleAsync(newUser, Input.RoleName);

            TempData["Success"] = $"Tài khoản '{Input.Email}' đã được tạo với vai trò '{Input.RoleName}'.";
            return RedirectToPage("Index");
        }
    }
}
