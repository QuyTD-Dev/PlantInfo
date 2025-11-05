using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Admin.Plants
{
    public class AddModel : PageModel, IPlantFormModel
    {
        private readonly MyDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AddModel> _logger;
        private readonly GeminiPlantInfoService _geminiService;

        public AddModel(MyDbContext db, IWebHostEnvironment env, ILogger<AddModel> logger, GeminiPlantInfoService geminiService)
        {
            _db = db;
            _env = env;
            _logger = logger;
            _geminiService = geminiService;
        }

        [BindProperty] public PinfoPlant Plant { get; set; } = new();
        [BindProperty] public List<string> SelectedCategoryIds { get; set; } = new();
        [BindProperty] public List<string> SelectedTagIds { get; set; } = new();
        [BindProperty] public List<string> SelectedDiseaseIds { get; set; } = new();
        [BindProperty] public List<IFormFile> UploadImages { get; set; } = new();
        [BindProperty] public List<string> ImageUrls { get; set; } = new();
        [BindProperty] public List<PinfoCareInstruction> CareInstructions { get; set; } = new();

        public SelectList GrowthTypeOptions { get; set; } = default!;
        public MultiSelectList CategoryOptions { get; set; } = default!;
        public MultiSelectList TagOptions { get; set; } = default!;
        public MultiSelectList DiseaseOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadOptionsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                foreach (var kv in ModelState)
                {
                    foreach (var err in kv.Value.Errors)
                    {
                        _logger.LogError($"{kv.Key}: {err.ErrorMessage}");
                    }
                }
                await LoadOptionsAsync();
                return Page();
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            Plant.CreatedAt = DateTime.UtcNow;
            Plant.UpdatedAt = DateTime.UtcNow;
            Plant.CreatedBy = userId ?? 0;

            if (Plant.Taxonomy == null)
                Plant.Taxonomy = new PinfoTaxonomy();

            _db.PinfoPlants.Add(Plant);
            await _db.SaveChangesAsync(); // để có PlantId

            // Gán liên kết
            Plant.Categories = await GetEntitiesAsync<PinfoCategory>(SelectedCategoryIds);
            Plant.Tags = await GetEntitiesAsync<PinfoTag>(SelectedTagIds);
            Plant.Diseases = await GetEntitiesAsync<PinfoDisease>(SelectedDiseaseIds);

            // Ảnh từ URL
            foreach (var url in ImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
            {
                Plant.PinfoPlantImages.Add(new PinfoPlantImage
                {
                    PlantId = Plant.PlantId,
                    FilePath = url.Trim(),
                    FileName = Path.GetFileName(url),
                    FileType = "url",
                    FileSize = 0,
                    UploadedAt = DateTime.UtcNow
                });
            }

            // Ảnh từ file
            foreach (var file in UploadImages.Where(f => f.Length > 0))
            {
                var dir = Path.Combine(_env.WebRootPath, "uploads", "plants", Plant.PlantId.ToString());
                Directory.CreateDirectory(dir);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(dir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);

                Plant.PinfoPlantImages.Add(new PinfoPlantImage
                {
                    PlantId = Plant.PlantId,
                    FilePath = $"/uploads/plants/{Plant.PlantId}/{fileName}",
                    FileName = file.FileName,
                    FileType = file.ContentType,
                    FileSize = (int)file.Length,
                    UploadedAt = DateTime.UtcNow
                });
            }

            // Hướng dẫn chăm sóc
            foreach (var ci in CareInstructions.Where(c => !string.IsNullOrWhiteSpace(c.Content)))
            {
                Plant.PinfoCareInstructions.Add(new PinfoCareInstruction
                {
                    PlantId = Plant.PlantId,
                    Content = ci.Content,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            _logger.LogInformation("Đã thêm cây mới PlantId = {PlantId}", Plant.PlantId);
            return RedirectToPage("Details", new { id = Plant.PlantId });
        }

        private async Task<List<T>> GetEntitiesAsync<T>(List<string> values) where T : class, INameEntity, new()
        {
            var result = new List<T>();
            foreach (var val in values.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                if (int.TryParse(val, out int id))
                {
                    var entity = await _db.Set<T>().FindAsync(id);
                    if (entity != null) result.Add(entity);
                }
                else
                {
                    var newEntity = new T { Name = val.Trim() };
                    _db.Set<T>().Add(newEntity);
                    result.Add(newEntity);
                }
            }
            return result;
        }

        private async Task LoadOptionsAsync()
        {
            GrowthTypeOptions = new SelectList(await _db.PinfoGrowthTypes.ToListAsync(), "GrowthTypeId", "Name");
            CategoryOptions = new MultiSelectList(await _db.PinfoCategories.ToListAsync(), "CategoryId", "Name");
            TagOptions = new MultiSelectList(await _db.PinfoTags.ToListAsync(), "TagId", "Name");
            DiseaseOptions = new MultiSelectList(await _db.PinfoDiseases.ToListAsync(), "DiseaseId", "Name");
        }

        public async Task<IActionResult> OnPostGenerateInfoAsync([FromForm] string plantName)
        {
            _logger.LogInformation("--- [HANDLER START] Handler 'OnPostGenerateInfoAsync' ĐÃ ĐƯỢỢC GỌI ---");
            _logger.LogInformation("[HANDLER] Nhận được tên cây: {PlantName}", plantName);
            if (string.IsNullOrWhiteSpace(plantName))
            {
                _logger.LogWarning("[HANDLER] Tên cây trống, trả về lỗi BadRequest.");
                return new BadRequestObjectResult("Tên cây không được để trống.");
            }

            var result = await _geminiService.GeneratePlantInfoAsync(plantName);

            if (result == null)
            {
                _logger.LogError("[HANDLER] Service Gemini trả về null. Lỗi có thể xảy ra ở service.");
                return new NotFoundObjectResult("Không thể tạo dữ liệu từ AI. Vui lòng thử lại.");
            }

            _logger.LogInformation("--- [HANDLER END] Trả về JSON thành công ---");
            return new JsonResult(result);
        }
    }

    public interface INameEntity
    {
        string Name { get; set; }
    }
}
