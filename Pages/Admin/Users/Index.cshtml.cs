// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using PlantInfo.Models;
// using Microsoft.EntityFrameworkCore;

// namespace PlantInfo.Pages.Admin.Users
// {
//     [Authorize(Roles = "super_admin")]
//     public class IndexModel : PageModel
//     {
//         private readonly UserManager<PinfoUser> _userManager;

//         public IndexModel(UserManager<PinfoUser> userManager)
//         {
//             _userManager = userManager;
//         }

//         public List<AdminUserViewModel> AdminUsers { get; set; } = new();

//         public SelectList RoleOptions { get; set; } = default!;

//         [BindProperty(SupportsGet = true)]
//         public string? SelectedRole { get; set; }

//         [BindProperty(SupportsGet = true)]
//         public string? SelectedStatus { get; set; }

//         [BindProperty(SupportsGet = true)]
//         public string? SearchEmail { get; set; }

//         // Thuộc tính cho phân trang
//         [BindProperty(SupportsGet = true)]
//         public int CurrentPage { get; set; } = 1;
//         public int PageSize { get; set; } = 10;
//         public int TotalPages { get; set; }

//         public class AdminUserViewModel
//         {
//             public string Email { get; set; } = string.Empty;
//             public List<string> Roles { get; set; } = new();
//             public DateTime CreatedAt { get; set; }
//             public DateTimeOffset? LockoutEnd { get; set; }
//         }
//         public async Task OnGetAsync()
//         {
//             var allUsers = _userManager.Users.ToList();

//             var allRoles = allUsers
//                 .SelectMany(u => _userManager.GetRolesAsync(u).Result)
//                 .Distinct()
//                 .Where(r => r != "super_admin")
//                 .ToList();

//             RoleOptions = new SelectList(allRoles);

//             foreach (var user in allUsers)
//             {
//                 var roles = await _userManager.GetRolesAsync(user);
//                 if (roles.Any(r => r != "super_admin"))
//                 {
//                     bool matchRole = string.IsNullOrEmpty(SelectedRole) || roles.Contains(SelectedRole);
//                     bool matchEmail = string.IsNullOrEmpty(SearchEmail) || user.Email.Contains(SearchEmail, StringComparison.OrdinalIgnoreCase);
//                     bool matchStatus = SelectedStatus switch
//                     {
//                         "active" => user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow,
//                         "locked" => user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow,
//                         _ => true
//                     };

//                     if (matchRole && matchEmail && matchStatus)
//                     {
//                         AdminUsers.Add(new AdminUserViewModel
//                         {
//                             Email = user.Email,
//                             Roles = roles.ToList(),
//                             CreatedAt = user.CreatedAt,
//                             LockoutEnd = user.LockoutEnd
//                         });
//                     }
//                 }
//             }
//         }

//         public async Task<IActionResult> OnPostToggleLockAsync(string email)
//         {
//             var user = await _userManager.FindByEmailAsync(email);
//             if (user == null)
//             {
//                 TempData["Error"] = $"Không tìm thấy tài khoản '{email}'.";
//                 return RedirectToPage();
//             }

//             if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
//             {
//                 user.LockoutEnd = null;
//                 TempData["Success"] = $"Đã mở khóa tài khoản '{email}'.";
//             }
//             else
//             {
//                 user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(1);
//                 TempData["Success"] = $"Đã khóa tài khoản '{email}' trong 1 năm.";
//             }

//             await _userManager.UpdateAsync(user);
//             return RedirectToPage();
//         }

//         public async Task<IActionResult> OnPostResetPasswordAsync(string email)
//         {
//             var user = await _userManager.FindByEmailAsync(email);
//             if (user == null)
//             {
//                 TempData["Error"] = $"Không tìm thấy tài khoản '{email}'.";
//                 return RedirectToPage();
//             }

//             var token = await _userManager.GeneratePasswordResetTokenAsync(user);
//             var result = await _userManager.ResetPasswordAsync(user, token, "Admin@123");

//             if (result.Succeeded)
//             {
//                 TempData["Success"] = $"Đã đặt lại mật khẩu cho '{email}' thành 'Admin@123'.";
//             }
//             else
//             {
//                 TempData["Error"] = $"Lỗi khi đặt lại mật khẩu: {string.Join(", ", result.Errors.Select(e => e.Description))}";
//             }

//             return RedirectToPage();
//         }
//     }
// }
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using Microsoft.EntityFrameworkCore;

namespace PlantInfo.Pages.Admin.Users
{
    [Authorize(Roles = "super_admin")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<PinfoUser> _userManager;

        public IndexModel(UserManager<PinfoUser> userManager)
        {
            _userManager = userManager;
        }

        // Các thuộc tính không thay đổi
        public List<AdminUserViewModel> AdminUsers { get; set; } = new();
        public SelectList RoleOptions { get; set; } = default!;
        [BindProperty(SupportsGet = true)]
        public string? SelectedRole { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? SelectedStatus { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? SearchEmail { get; set; }
        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 3;
        public int TotalPages { get; set; }

        public class AdminUserViewModel
        {
            public string Email { get; set; } = string.Empty;
            public List<string> Roles { get; set; } = new();
            public DateTime CreatedAt { get; set; }
            public DateTimeOffset? LockoutEnd { get; set; }
        }

        // <<< PHẦN ĐƯỢC SỬA LỖI VÀ TỐI ƯU HÓA >>>
        public async Task<IActionResult> OnGetAsync()
        {
            // Chỉ tải RoleOptions cho lần tải trang đầu tiên
            if (RoleOptions == null || !RoleOptions.Any())
            {
                // === BẮT ĐẦU SỬA LỖI ===
                // Bước 1: Lấy tất cả người dùng về bộ nhớ
                var allUsersForRoles = await _userManager.Users.ToListAsync();
                
                // Bước 2: Lặp qua người dùng trong bộ nhớ để lấy vai trò
                var allRolesList = new List<string>();
                foreach (var user in allUsersForRoles)
                {
                    allRolesList.AddRange(await _userManager.GetRolesAsync(user));
                }

                // Bây giờ mới lọc trên danh sách các vai trò đã có trong bộ nhớ
                var distinctRoles = allRolesList
                                    .Distinct()
                                    .Where(r => r != "super_admin")
                                    .ToList();

                RoleOptions = new SelectList(distinctRoles);
                // === KẾT THÚC SỬA LỖI ===
            }

            // 1. Bắt đầu truy vấn với các bộ lọc có thể dịch sang SQL
            IQueryable<PinfoUser> query = _userManager.Users;

            if (!string.IsNullOrEmpty(SearchEmail))
            {
                query = query.Where(u => u.Email.Contains(SearchEmail));
            }

            if (!string.IsNullOrEmpty(SelectedStatus))
            {
                if (SelectedStatus == "active")
                {
                    query = query.Where(u => u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow);
                }
                else if (SelectedStatus == "locked")
                {
                    query = query.Where(u => u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow);
                }
            }

            // 2. Lấy dữ liệu từ CSDL
            var usersFromDb = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();

            // 3. Thực hiện các bộ lọc phức tạp (như vai trò) trong bộ nhớ
            var filteredUsers = new List<PinfoUser>();
            foreach (var user in usersFromDb)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("super_admin")) continue;
                if (!string.IsNullOrEmpty(SelectedRole) && !roles.Contains(SelectedRole)) continue;
                
                filteredUsers.Add(user);
            }

            // 4. Thực hiện phân trang trên danh sách đã được lọc hoàn chỉnh
            var totalItems = filteredUsers.Count;
            TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            var pagedUsers = filteredUsers.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();

            // 5. Chuyển đổi sang ViewModel
            foreach (var user in pagedUsers)
            {
                AdminUsers.Add(new AdminUserViewModel
                {
                    Email = user.Email,
                    Roles = (await _userManager.GetRolesAsync(user)).ToList(),
                    CreatedAt = user.CreatedAt,
                    LockoutEnd = user.LockoutEnd
                });
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Partial("_UserListPartial", this);
            }

            return Page();
        }
        
        // Các phương thức OnPost... không thay đổi, chúng đã đúng
        public async Task<IActionResult> OnPostToggleLockAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return new JsonResult(new { success = false, message = $"Không tìm thấy tài khoản '{email}'." });
            }

            string message;
            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                message = $"Đã mở khóa tài khoản '{email}'.";
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(1));
                message = $"Đã khóa tài khoản '{email}' trong 1 năm.";
            }

            return new JsonResult(new { success = true, message });
        }
        
        public async Task<IActionResult> OnPostResetPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return new JsonResult(new { success = false, message = $"Không tìm thấy tài khoản '{email}'." });
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, "Admin@123");

            if (result.Succeeded)
            {
                return new JsonResult(new { success = true, message = $"Đã đặt lại mật khẩu cho '{email}' thành 'Admin@123'." });
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new JsonResult(new { success = false, message = $"Lỗi khi đặt lại mật khẩu: {errors}" });
            }
        }
    }
}