using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Admin.Plants
{
    public class EditModel : PageModel, IPlantFormModel 
    {
        private readonly MyDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<EditModel> _logger;

        public EditModel(MyDbContext db, IWebHostEnvironment env, ILogger<EditModel> logger)
        {
            _db = db;
            _env = env;
            _logger = logger;
        }

        [BindProperty] public PinfoPlant Plant { get; set; } = default!;

        [BindProperty] public List<string> SelectedCategoryIds { get; set; } = new();
        [BindProperty] public List<string> SelectedTagIds { get; set; } = new();
        [BindProperty] public List<string> SelectedDiseaseIds { get; set; } = new();

        [BindProperty] public List<IFormFile> UploadImages { get; set; } = new();
        [BindProperty] public List<string> ImageUrls { get; set; } = new();
        [BindProperty] public List<int> RemoveImageIds { get; set; } = new();

        [BindProperty] public List<PinfoCareInstruction> CareInstructions { get; set; } = new();

        public SelectList GrowthTypeOptions { get; set; } = default!;
        public MultiSelectList CategoryOptions { get; set; } = default!;
        public MultiSelectList TagOptions { get; set; } = default!;
        public MultiSelectList DiseaseOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            _logger.LogInformation("GET Edit Plant id={Id}", id);

            Plant = await _db.PinfoPlants
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.Diseases)
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.PinfoCareInstructions)
                .Include(p => p.Taxonomy)
                .FirstOrDefaultAsync(p => p.PlantId == id);

            if (Plant == null)
            {
                _logger.LogWarning("Plant id={Id} not found on GET", id);
                return NotFound();
            }

            SelectedCategoryIds = Plant.Categories.Select(c => c.CategoryId.ToString()).ToList();
            SelectedTagIds = Plant.Tags.Select(t => t.TagId.ToString()).ToList();
            SelectedDiseaseIds = Plant.Diseases.Select(d => d.DiseaseId.ToString()).ToList();
            CareInstructions = Plant.PinfoCareInstructions.ToList();

            await LoadOptionsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("POST Edit PlantId nhận từ form = {PlantId}", Plant?.PlantId);
            _logger.LogInformation("ModelState.IsValid = {IsValid}", ModelState.IsValid);

            if (!ModelState.IsValid)
            {
                foreach (var kvp in ModelState)
                {
                    foreach (var err in kvp.Value.Errors)
                    {
                        _logger.LogWarning("Validation error: Field = {Field}, Error = {Error}",
                            kvp.Key, err.ErrorMessage);
                    }
                }
                await LoadOptionsAsync();
                return Page();
            }

            var existing = await _db.PinfoPlants
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.Diseases)
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.PinfoCareInstructions)
                .FirstOrDefaultAsync(p => p.PlantId == Plant.PlantId);

            if (existing == null)
            {
                _logger.LogWarning("Không tìm thấy Plant với PlantId = {PlantId}", Plant.PlantId);
                return NotFound();
            }

            // Cập nhật các trường cơ bản
            // _db.Entry(existing).CurrentValues.SetValues(Plant);
            // existing.UpdatedAt = DateTime.UtcNow;

            // Cập nhật các trường cơ bản
            existing.ScientificName = Plant.ScientificName;
            existing.CommonName = Plant.CommonName;
            existing.Description = Plant.Description;
            existing.Origin = Plant.Origin;
            existing.TooltipText = Plant.TooltipText;
            existing.IsActive = Plant.IsActive;
            existing.GrowthTypeId = Plant.GrowthTypeId;

            // Cập nhật taxonomy
            if (existing.Taxonomy == null)
            {
                existing.Taxonomy = new PinfoTaxonomy(); // Hoặc kiểu phù hợp với model của bạn
            }
            existing.Taxonomy.Kingdom = Plant.Taxonomy?.Kingdom;
            existing.Taxonomy.Phylum = Plant.Taxonomy?.Phylum;
            existing.Taxonomy.Class = Plant.Taxonomy?.Class;
            existing.Taxonomy.Order = Plant.Taxonomy?.Order;
            existing.Taxonomy.Family = Plant.Taxonomy?.Family;
            existing.Taxonomy.Genus = Plant.Taxonomy?.Genus;
            existing.Taxonomy.Species = Plant.Taxonomy?.Species;
            // Created Info

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                existing.CreatedBy = userId.Value;
            }
            else
            {
                _logger.LogWarning("Không tìm thấy UserId trong session.");
            }

            // Cập nhật thời gian sửa
            existing.UpdatedAt = DateTime.UtcNow;


            // Categories
            var categories = new List<PinfoCategory>();
            foreach (var val in SelectedCategoryIds.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                if (int.TryParse(val, out int id))
                {
                    var cat = await _db.PinfoCategories.FindAsync(id);
                    if (cat != null) categories.Add(cat);
                }
                else
                {
                    var newCat = new PinfoCategory { Name = val.Trim() };
                    _db.PinfoCategories.Add(newCat);
                    categories.Add(newCat);
                }
            }
            existing.Categories = categories;

            // Tags
            var tags = new List<PinfoTag>();
            foreach (var val in SelectedTagIds.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                if (int.TryParse(val, out int id))
                {
                    var tag = await _db.PinfoTags.FindAsync(id);
                    if (tag != null) tags.Add(tag);
                }
                else
                {
                    var newTag = new PinfoTag { Name = val.Trim() };
                    _db.PinfoTags.Add(newTag);
                    tags.Add(newTag);
                }
            }
            existing.Tags = tags;

            // Diseases
            var diseases = new List<PinfoDisease>();
            foreach (var val in SelectedDiseaseIds.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                if (int.TryParse(val, out int id))
                {
                    var dis = await _db.PinfoDiseases.FindAsync(id);
                    if (dis != null) diseases.Add(dis);
                }
                else
                {
                    var newDis = new PinfoDisease { Name = val.Trim() };
                    _db.PinfoDiseases.Add(newDis);
                    diseases.Add(newDis);
                }
            }
            existing.Diseases = diseases;

            // Xóa ảnh được chọn
            if (RemoveImageIds.Any())
            {
                var removeImgs = existing.PinfoPlantImages
                    .Where(i => RemoveImageIds.Contains(i.ImageId)).ToList();
                foreach (var img in removeImgs)
                {
                    if (!string.Equals(img.FileType, "url", StringComparison.OrdinalIgnoreCase))
                    {
                        var fullPath = Path.Combine(_env.WebRootPath, img.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);
                    }
                }
                _db.PinfoPlantImages.RemoveRange(removeImgs);
            }

            // Thêm ảnh từ file upload
            if (UploadImages != null && UploadImages.Any(f => f.Length > 0))
            {
                foreach (var file in UploadImages.Where(f => f.Length > 0))
                {
                    var dir = Path.Combine(_env.WebRootPath, "uploads", "plants", existing.PlantId.ToString());
                    Directory.CreateDirectory(dir);
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(dir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    existing.PinfoPlantImages.Add(new PinfoPlantImage
                    {
                        PlantId = existing.PlantId,
                        FilePath = $"/uploads/plants/{existing.PlantId}/{fileName}",
                        FileName = file.FileName,
                        FileType = file.ContentType,
                        FileSize = (int)file.Length,
                        UploadedAt = DateTime.UtcNow
                    });
                }
            }

            // Thêm ảnh từ URL
            if (ImageUrls != null && ImageUrls.Any(u => !string.IsNullOrWhiteSpace(u)))
            {
                foreach (var url in ImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
                {
                    existing.PinfoPlantImages.Add(new PinfoPlantImage
                    {
                        PlantId = existing.PlantId,
                        FilePath = url.Trim(),
                        FileName = Path.GetFileName(url),
                        FileType = "url",
                        FileSize = 0,
                        UploadedAt = DateTime.UtcNow
                    });
                }
            }

            // Cập nhật Care Instructions
            _db.PinfoCareInstructions.RemoveRange(existing.PinfoCareInstructions);

            foreach (var ci in CareInstructions.Where(c => !string.IsNullOrWhiteSpace(c.Content)))
            {
                // Gán FK để EF Core biết liên kết với Plant hiện tại
                ci.PlantId = existing.PlantId;

                existing.PinfoCareInstructions.Add(new PinfoCareInstruction
                {
                    PlantId = ci.PlantId,
                    Content = ci.Content,
                    CreatedAt = DateTime.UtcNow
                });
            }


            await _db.SaveChangesAsync();
            _logger.LogInformation("Đã lưu thay đổi cho PlantId = {PlantId}", existing.PlantId);

            return RedirectToPage("Details", new { id = existing.PlantId });
        }

        private async Task LoadOptionsAsync()
        {
            GrowthTypeOptions = new SelectList(
                await _db.PinfoGrowthTypes.ToListAsync(),
                "GrowthTypeId",
                "Name",
                Plant.GrowthTypeId
            );

            CategoryOptions = new MultiSelectList(
                await _db.PinfoCategories.ToListAsync(),
                "CategoryId",
                "Name",
                SelectedCategoryIds
            );

            TagOptions = new MultiSelectList(
                await _db.PinfoTags.ToListAsync(),
                "TagId",
                "Name",
                SelectedTagIds
            );

            DiseaseOptions = new MultiSelectList(
                await _db.PinfoDiseases.ToListAsync(),
                "DiseaseId",
                "Name",
                SelectedDiseaseIds
            );
        }
    }
}
