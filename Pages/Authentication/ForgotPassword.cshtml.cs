using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using PlantInfo.Models;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace PlantInfo.Pages.Authentication
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<PinfoUser> _userManager;
        private readonly IEmailSender _emailSender; // Service gửi email

        public ForgotPasswordModel(UserManager<PinfoUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email không được để trống.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        public string? Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Vui lòng nhập email hợp lệ.";
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                // Không tiết lộ thông tin user có tồn tại hay không
                Message = "Nếu email tồn tại, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu.";
                return Page();
            }

            // Tạo token reset password
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Tạo link reset password
            var resetLink = Url.Page(
                "/Authentication/ResetPassword",
                pageHandler: null,
                values: new { email = Email, token = token },
                protocol: Request.Scheme);

            // Gửi email
            var subject = "PlantInfo - Reset your password";
            var body = $@"
                <p>Xin chào {user.UserName},</p>
                <p>Bạn vừa yêu cầu đặt lại mật khẩu cho tài khoản PlantInfo.</p>
                <p>Vui lòng click vào link dưới đây để đặt lại mật khẩu:</p>
                <p><a href='{resetLink}'>Đặt lại mật khẩu</a></p>
                <p>Nếu bạn không yêu cầu, vui lòng bỏ qua email này.</p>";

            await _emailSender.SendEmailAsync(Email, subject, body);

            Message = "Nếu email tồn tại, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu.";
            return Page();
        }
    }
}
