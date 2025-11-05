// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.EntityFrameworkCore;
// using PlantInfo.Data;
// using PlantInfo.Models;

// namespace PlantInfo.Pages.Enduser
// {
//     public class IndexModel : PageModel
//     {
//         private readonly MyDbContext _context;

//         public IndexModel(MyDbContext context)
//         {
//             _context = context;
//         }

//         public List<PinfoPlant> HighlightedPlants { get; set; } = new();
//         public List<PinfoPlant> PlantSuggestions { get; set; } = new();

//         public async Task OnGetAsync()
//         {
//             HighlightedPlants = await _context.PinfoPlants
//                 .Include(p => p.PinfoPlantImages)
//                 .Include(p => p.Categories)
//                 .Include(p => p.Tags)
//                 .Where(p => p.IsActive)
//                 .OrderByDescending(p => p.CreatedAt)
//                 // .Take(6)
//                 .ToListAsync();

//             PlantSuggestions = await _context.PinfoPlants
//                 .Include(p => p.PinfoPlantImages)
//                 .Where(p => p.IsActive)
//                 .OrderBy(p => p.CommonName)
//                 .Take(20)
//                 .ToListAsync();
//         }
//     }
// }

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser
{
    public class IndexModel : PageModel
    {
        private readonly MyDbContext _context;
        private readonly IFavoriteService _favoriteService;
        private readonly ISearchHistoryService _searchHistoryService;
        private readonly ICommentService _commentService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(MyDbContext context,
                          IFavoriteService favoriteService,
                          ISearchHistoryService searchHistoryService,
                          ICommentService commentService,
                          ILogger<IndexModel> logger)
        {
            _context = context;
            _favoriteService = favoriteService;
            _searchHistoryService = searchHistoryService;
            _commentService = commentService;
            _logger = logger;
        }

        public List<PinfoPlant> HighlightedPlants { get; set; } = new();
        public List<PinfoPlant> PlantSuggestions { get; set; } = new();

        // Thêm mới
        public List<PinfoPlant> FavoritePlants { get; set; } = new();
        public List<PinfoSearchHistory> RecentSearches { get; set; } = new();
        public List<PinfoComment> RecentComments { get; set; } = new();

        [BindProperty]
        public string Keyword { get; set; }

        public async Task OnGetAsync(string? search)
        {
            // Cây nổi bật
            HighlightedPlants = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            // Gợi ý
            PlantSuggestions = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Where(p => p.IsActive)
                .OrderBy(p => p.CommonName)
                .Take(20)
                .ToListAsync();

            //Load thêm dữ liệu cho enduser nếu đã login
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdStr = User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value;
                if (int.TryParse(userIdStr, out int userId))
                {
                    // Lưu lịch sử tìm kiếm nếu có từ khóa
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        await _searchHistoryService.SaveSearchHistoryAsync(userId, search);
                    }

                    FavoritePlants = await _favoriteService.GetUserFavoritesAsync(userId);
                    RecentSearches = await _searchHistoryService.GetRecentSearchesAsync(userId, 10);
                }
            }

            //Bình luận mới nhất (không phụ thuộc login)
            RecentComments = await _commentService.GetRecentCommentsAsync(10);
        }

        // Handler cho AJAX POST
        public async Task<IActionResult> OnPostSaveSearchHistoryAsync()
        {
            using (var reader = new StreamReader(Request.Body))
            {
                var body = await reader.ReadToEndAsync();
                var data = System.Text.Json.JsonDocument.Parse(body);
                var keyword = data.RootElement.GetProperty("keyword").GetString();

                // Log để debug
                _logger.LogInformation("Received keyword: {Keyword}", keyword);
                _logger.LogInformation("IsAuthenticated: {IsAuthenticated}", User.Identity.IsAuthenticated);

                if (!User.Identity.IsAuthenticated || string.IsNullOrWhiteSpace(keyword))
                    return new JsonResult(new { success = false, error = "Not authenticated" });
                if (string.IsNullOrWhiteSpace(keyword))
                    return new JsonResult(new { success = false, error = "Keyword empty" });

                var userIdStr = User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value;
                Console.WriteLine("userIdStr: " + userIdStr);

                if (int.TryParse(userIdStr, out int userId))
                {
                    await _searchHistoryService.SaveSearchHistoryAsync(userId, keyword);
                    return new JsonResult(new { success = true });
                }
            }
            return new JsonResult(new { success = false });
        }
    }
}
