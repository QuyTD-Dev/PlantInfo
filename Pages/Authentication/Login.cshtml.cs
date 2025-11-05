using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using PlantInfo.Models;

namespace PlantInfo.Pages.Authentication
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<PinfoUser> _signInManager;
        private readonly UserManager<PinfoUser> _userManager;

        public LoginModel(SignInManager<PinfoUser> signInManager, UserManager<PinfoUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email hoặc tên đăng nhập không được để trống.")]
        public string? EmailOrUsername { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Mật khẩu không được để trống.")]
        public string? Password { get; set; }

        [BindProperty]
        public bool RememberMe { get; set; }

        public string? ErrorMessage { get; set; }
        public bool IsSuccess { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .FirstOrDefault()?.ErrorMessage;
                return Page();
            }

            // Xác định xem người dùng nhập email hay username
            PinfoUser? user = null;
            if (new EmailAddressAttribute().IsValid(EmailOrUsername))
            {
                // Nếu là email
                user = await _userManager.FindByEmailAsync(EmailOrUsername!);
            }
            else
            {
                // Nếu là username
                user = await _userManager.FindByNameAsync(EmailOrUsername!);
            }

            if (user == null)
            {
                ErrorMessage = "Tài khoản không tồn tại.";
                return Page();
            }

            // Đăng nhập bằng username (Identity yêu cầu username ở tham số đầu tiên)
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                Password!,
                RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                // Lưu thông tin vào Session
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.UserName ?? "");
                var roles = await _userManager.GetRolesAsync(user);
                HttpContext.Session.SetString("UserRole", roles.FirstOrDefault() ?? "");

                IsSuccess = true;
                if (roles.Contains("super_admin") || roles.Contains("content_admin") || roles.Contains("report_admin"))
                {
                    return RedirectToPage("/Admin/Dashboard/Index");
                }
                else if (roles.Contains("enduser"))
                {
                    return RedirectToPage("/Enduser/Index");
                }
                else
                {
                    return RedirectToPage("/Index");
                }
            }

            if (result.IsLockedOut)
            {
                ErrorMessage = "Tài khoản đã bị khóa do đăng nhập sai nhiều lần.";
                return Page();
            }

            if (result.RequiresTwoFactor)
            {
                return RedirectToPage("/Authentication/LoginWith2fa", new { RememberMe });
            }

            ErrorMessage = "Tên đăng nhập/Email hoặc mật khẩu không đúng!";
            return Page();
        }
    }
}
