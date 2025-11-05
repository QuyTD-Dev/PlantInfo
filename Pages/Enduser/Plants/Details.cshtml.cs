using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;
using PlantInfo.Pages.Enduser.AI;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Plants
{
    [IgnoreAntiforgeryToken]
    public class DetailsModel : PageModel
    {
        private readonly ICommentService _commentService;
        private readonly IFavoriteService _favoriteService;
        private readonly IPlantImageService _imageService;
        private readonly IPlantService _plantService;
        private readonly ILogger<DetailsModel> _logger;
        private readonly ILogger<CommentModerationService> _moderationLogger;
        private readonly CommentModerationService _moderationService;
        private readonly IConfiguration _configuration;


        public DetailsModel(IPlantService plantService, ICommentService commentService, IFavoriteService favoriteService, IPlantImageService imageService, ILogger<DetailsModel> logger, ILogger<CommentModerationService> moderationLogger, IConfiguration configuration)
        {
            _plantService = plantService;
            _commentService = commentService;
            _favoriteService = favoriteService;
            _imageService = imageService;
            _logger = logger;
            _moderationLogger = moderationLogger;
            _configuration = configuration;
            _moderationService = new CommentModerationService(_moderationLogger, _configuration);
        }

        public PinfoPlant Plant { get; set; } = new();
        public string ImageUrl { get; set; } = "";
        public List<PinfoComment> Comments { get; set; } = new();
        public List<PinfoPlantImage> Images { get; set; } = new();
        public int FavoriteCount { get; set; }
        public bool IsFavorite { get; set; }


        [BindProperty] public string NewComment { get; set; } = "";
        [BindProperty] public int? Rating { get; set; }

        public int CurrentUserId { get; set; }
        public bool IsAdmin { get; set; }

        public string ModerationWarning { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Plant = await _plantService.GetByIdAsync(id);
            // Plant = await _context.PinfoPlants
            //     .Include(p => p.PinfoPlantImages)
            //     .Include(p => p.Categories)
            //     .Include(p => p.Tags)
            //     .Include(p => p.PinfoCareInstructions)
            //     .Include(p => p.Diseases)
            //     .FirstOrDefaultAsync(p => p.PlantId == id && p.IsActive);

            if (Plant == null) return NotFound();

            var image = Plant.PinfoPlantImages.FirstOrDefault();
            ImageUrl = image?.FileType == "url" ? image.FilePath : Url.Content(image?.FilePath ?? "");

            Comments = await _commentService.GetCommentsByPlantAsync(id);
            FavoriteCount = await _favoriteService.CountFavoritesAsync(id);
            Images = await _imageService.GetImagesByPlantIdAsync(id);
            if (!Images.Any()) return NotFound();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.Claims.First(c => c.Type.Contains("nameidentifier")).Value);
                IsFavorite = await _favoriteService.IsFavoriteAsync(userId, id);
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                CurrentUserId = int.Parse(User.Claims.First(c => c.Type.Contains("nameidentifier")).Value);
                IsAdmin = User.IsInRole("Admin"); // hoặc tự kiểm tra quyền admin
            }
            else
            {
                CurrentUserId = 0;
                IsAdmin = false;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAddFavoriteAsync(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Authentication/Login");
            var userId = int.Parse(User.Claims.First(c => c.Type.Contains("nameidentifier")).Value);
            await _favoriteService.AddFavoriteAsync(userId, id);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostAddCommentAsync(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Authentication/Login");
            var userId = int.Parse(User.Claims.First(c => c.Type.Contains("nameidentifier")).Value);

            _logger.LogInformation("Kiểm duyệt bình luận cho userId {UserId} trên plantId {PlantId}: {Comment}", userId, id, NewComment);

            var result = await _moderationService.ModerateAsync(NewComment);

            if (!result.safe)
            {
                ModerationWarning = $"Bình luận bị từ chối bởi AI kiểm duyệt!<br>Lý do: {string.Join(", ", result.reasons)}<br>Gợi ý: {result.suggestion}";
                _logger.LogWarning("Bình luận bị từ chối: {Warning}", ModerationWarning);

                // --- Load lại dữ liệu cần thiết ---
                Plant = await _plantService.GetByIdAsync(id);
                var image = Plant?.PinfoPlantImages?.FirstOrDefault();
                ImageUrl = image?.FileType == "url" ? image.FilePath : Url.Content(image?.FilePath ?? "");
                Comments = await _commentService.GetCommentsByPlantAsync(id);
                FavoriteCount = await _favoriteService.CountFavoritesAsync(id);
                Images = await _imageService.GetImagesByPlantIdAsync(id);

                if (User.Identity?.IsAuthenticated == true)
                {
                    IsFavorite = await _favoriteService.IsFavoriteAsync(userId, id);
                    CurrentUserId = userId;
                    IsAdmin = User.IsInRole("Admin");
                }
                else
                {
                    CurrentUserId = 0;
                    IsAdmin = false;
                }

                return Page();
            }
            _logger.LogInformation("Bình luận được phép đăng cho userId {UserId} trên plantId {PlantId}", userId, id);

            await _commentService.AddCommentAsync(userId, id, NewComment, Rating);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteCommentAsync(int id, int commentId)
        {
            await _commentService.DeleteCommentAsync(commentId);
            return RedirectToPage(new { id });
        }


        public PinfoComment EditComment { get; set; }
        // public async Task<IActionResult> OnGetEditCommentAsync(int id, int commentId)
        // {
        //     EditComment = await _commentService.GetCommentByIdAsync(commentId);
        //     return Page();
        // }

        public async Task<IActionResult> OnPostEditCommentAsync(int id, int commentId, string newContent, int newRating)
        {
            try
            {
                await _commentService.EditCommentAsync(commentId, newContent, newRating);
                // Quay lại trang chi tiết sau khi sửa
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi sửa bình luận: " + ex.Message);
                // Bạn có thể reload lại dữ liệu nếu cần
                return Page();
            }
        }

    }

}
