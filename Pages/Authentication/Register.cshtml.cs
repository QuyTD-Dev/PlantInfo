using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using PlantInfo.Models;

namespace PlantInfo.Pages.Authentication
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<PinfoUser> _userManager;
        private readonly SignInManager<PinfoUser> _signInManager;

        public RegisterModel(UserManager<PinfoUser> userManager, SignInManager<PinfoUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email không được để trống.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Mật khẩu không được để trống.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Xác nhận mật khẩu không được để trống.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public bool IsSuccess { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return Page();
            }

            var user = new PinfoUser
            {
                UserName = Username,
                Email = Email,
                EmailConfirmed = true, // tuỳ bạn có muốn xác nhận email hay không
                CreatedAt = DateTime.UtcNow,
                Role = "enduser"
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "enduser");
                await _signInManager.SignInAsync(user, isPersistent: false);
                IsSuccess = true;
                return RedirectToPage("/Enduser/Index");
            }

            ErrorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
            return Page();
        }
    }
}
