using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PlantInfo.Services;
using System;
using System.IO;
using System.Threading.Tasks;


namespace PlantInfo.Pages.Enduser.Search
{
    public class IdentifyModel : PageModel
    {
        private readonly IPlantIdentifierService _identifierService;
        private readonly ILogger<IdentifyModel> _logger;

        public IdentifyModel(IPlantIdentifierService identifierService, ILogger<IdentifyModel> logger)
        {
            _identifierService = identifierService;
            _logger = logger;
        }

        [BindProperty]
        public IFormFile UploadedImage { get; set; }

        public string? AnalysisResult { get; private set; }
        public string? ImagePreviewUrl { get; private set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedImage == null || UploadedImage.Length == 0)
            {
                ModelState.AddModelError("UploadedImage", "Vui lòng chọn một file ảnh.");
                return Page();
            }

            _logger.LogInformation("Nhận được file '{FileName}', kích thước {Size} bytes.", UploadedImage.FileName, UploadedImage.Length);
            Console.WriteLine($"[CONSOLE LOG] Nhận được file: {UploadedImage.FileName}");

            byte[] imageBytes;
            using (var memoryStream = new MemoryStream())
            {
                await UploadedImage.CopyToAsync(memoryStream);
                imageBytes = memoryStream.ToArray();
            }

            // Tạo ảnh preview để hiển thị lại cho người dùng
            ImagePreviewUrl = $"data:{UploadedImage.ContentType};base64,{Convert.ToBase64String(imageBytes)}";

            // Gọi service để nhận dạng
            AnalysisResult = await _identifierService.IdentifyPlantAsync(imageBytes, UploadedImage.ContentType);

            return Page();
        }
    }
}