using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using System.ComponentModel.DataAnnotations;

namespace PlantInfo.Pages.Admin.Account
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        private readonly UserManager<PinfoUser> _userManager;

        public ProfileModel(UserManager<PinfoUser> userManager)
        {
            _userManager = userManager;
        }

        public PinfoUser CurrentUser { get; set; } = default!;
        public List<string> Roles { get; set; } = new();

        [BindProperty]
        public ChangePasswordModel Input { get; set; } = new();

        public class ChangePasswordModel
        {
            [Required]
            [DataType(DataType.Password)]
            public string CurrentPassword { get; set; } = string.Empty;

            [Required]
            [StringLength(100, MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string NewPassword { get; set; } = string.Empty;

            [Required]
            [Compare("NewPassword")]
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public async Task OnGetAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                CurrentUser = currentUser;
                Roles = (await _userManager.GetRolesAsync(currentUser)).ToList();
            }
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return BadRequest(new[] { "Không tìm thấy người dùng." });

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(errors);
            }

            var result = await _userManager.ChangePasswordAsync(currentUser, Input.CurrentPassword, Input.NewPassword);
            if (result.Succeeded)
                return new JsonResult(new { success = true });

            var identityErrors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(identityErrors);
        }
    }
}
