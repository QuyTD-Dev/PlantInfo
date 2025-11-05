using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Care
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _context;
        private readonly IAiCareService _aiCareService;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(MyDbContext context, IAiCareService aiCareService, ILogger<DetailsModel> logger)
        {
            _context = context;
            _aiCareService = aiCareService;
            _logger = logger;
        }

        public PinfoPlant Plant { get; set; } = new();
        public string ImageUrl { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Plant = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.PinfoCareInstructions)
                .FirstOrDefaultAsync(p => p.PlantId == id && p.IsActive);

            if (Plant == null) return NotFound();

            var image = Plant.PinfoPlantImages.FirstOrDefault();
            ImageUrl = image?.FileType == "url" ? image.FilePath : Url.Content(image?.FilePath ?? "");

            return Page();
        }

        // Handler để gọi AI
        public async Task<IActionResult> OnPostAskAiAsync(string plantName, string question)
        {
            _logger.LogInformation("Nhận được yêu cầu tư vấn AI cho cây '{PlantName}' với câu hỏi: '{Question}'", plantName, question);

            if (string.IsNullOrWhiteSpace(plantName) || string.IsNullOrWhiteSpace(question))
            {
                _logger.LogWarning("Yêu cầu tư vấn AI không hợp lệ do thiếu thông tin.");
                return new JsonResult(new { success = false, message = "Tên cây và câu hỏi không được để trống." });
            }

            // Gọi service để lấy lời khuyên
            var advice = await _aiCareService.GetAiCareAdviceAsync(plantName, question);

            return new JsonResult(new { success = true, message = advice });
        }
    }
}
