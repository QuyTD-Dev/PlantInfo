using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using PlantInfo.Models;

namespace PlantInfo.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<PinfoUser> _signInManager;

        public LogoutModel(SignInManager<PinfoUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _signInManager.SignOutAsync();

            // Xoá session nếu có
            HttpContext.Session.Clear();

            return RedirectToPage("/Enduser/Index");
        }
    }
}
