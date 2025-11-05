// Pages/Admin/Plants/Index.cshtml.cs
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Admin.Plants
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly MyDbContext _db;
        private readonly IPlantService _plantService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(MyDbContext db, IPlantService plantService, ILogger<IndexModel> logger)
        {
            _db = db;
            _plantService = plantService;
            _logger = logger;
        }


        public List<PinfoPlant> Plants { get; set; } = new();
        public int TotalPages { get; set; }
        // public int PageNumber { get; set; }

        [BindProperty(SupportsGet = true)] public string? ScientificName { get; set; }
        [BindProperty(SupportsGet = true)] public string? CommonName { get; set; }
        [BindProperty(SupportsGet = true)] public string? Family { get; set; }
        [BindProperty(SupportsGet = true)] public int? GrowthTypeId { get; set; }
        [BindProperty(SupportsGet = true)] public bool? IsActive { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

        [BindProperty(SupportsGet = true)] public string? Origin { get; set; }
        [BindProperty(SupportsGet = true)] public string? Genus { get; set; }
        [BindProperty(SupportsGet = true)] public string? Species { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? CreatedFrom { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? CreatedTo { get; set; }
        [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
        [BindProperty(SupportsGet = true)] public int? TagId { get; set; }
        [BindProperty(SupportsGet = true)] public int? DiseaseId { get; set; }
        [BindProperty(SupportsGet = true)] public int? CreatedBy { get; set; }

        [BindProperty(SupportsGet = true)] public List<int> SelectedTagIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> SelectedDiseaseIds { get; set; } = new();
        // Nếu muốn multi-select danh mục:
        [BindProperty(SupportsGet = true)] public List<int> SelectedCategoryIds { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? TooltipKeyword { get; set; }

        public SelectList UserOptions { get; set; } = default!;
        public MultiSelectList TagOptions { get; set; } = default!;
        public MultiSelectList DiseaseOptions { get; set; } = default!;
        public MultiSelectList CategoryOptions { get; set; } = default!;
        public SelectList GrowthTypeOptions { get; set; } = default!;

        // Optional: delete from index
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var ok = await _plantService.DeleteAsync(id);
            if (!ok) return NotFound();
            return RedirectToPage();
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnGetTablePartialAsync()
        {
            await LoadDataAsync();
            return Partial("_PlantTablePartial", this);
        }

        // private async Task LoadDataAsync()
        // {
        //     const int pageSize = 10;
        //     CurrentPage = Math.Max(CurrentPage, 1);

        //     // Lấy dữ liệu dropdown với kiểm tra null
        //     var growthTypes = await _plantService.GetGrowthTypesAsync() ?? new List<PinfoGrowthType>();
        //     GrowthTypeOptions = new SelectList(growthTypes, "GrowthTypeId", "Name", GrowthTypeId);

        //     var categories = await _plantService.GetCategoriesAsync() ?? new List<PinfoCategory>();
        //     CategoryOptions = new MultiSelectList(categories, "CategoryId", "Name", SelectedCategoryIds);

        //     var tags = await _plantService.GetTagsAsync() ?? new List<PinfoTag>();
        //     TagOptions = new MultiSelectList(tags, "TagId", "Name", SelectedTagIds);

        //     var diseases = await _plantService.GetDiseasesAsync() ?? new List<PinfoDisease>();
        //     DiseaseOptions = new MultiSelectList(diseases, "DiseaseId", "Name", SelectedDiseaseIds);

        //     // var users = await _plantService.GetUsersAsync() ?? new List<PinfoUser>();
        //     // UserOptions = new SelectList(users, "Id", "Username", CreatedBy);

        //     // Truy vấn dữ liệu cây trồng
        //     var (items, total) = await _plantService.SearchAsync(
        //         scientificName: ScientificName,
        //         commonName: CommonName,
        //         family: Family,
        //         origin: Origin,
        //         genus: Genus,
        //         species: Species,
        //         growthTypeId: GrowthTypeId,
        //         isActive: IsActive,
        //         createdBy: CreatedBy,
        //         createdFrom: CreatedFrom,
        //         createdTo: CreatedTo,
        //         categoryId: CategoryId,
        //         selectedTagIds: SelectedTagIds,
        //         selectedDiseaseIds: SelectedDiseaseIds,
        //         page: CurrentPage,
        //         pageSize: pageSize);

        //     Plants = items ?? new List<PinfoPlant>();
        //     TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        // }

        private async Task LoadDataAsync()
        {
            const int pageSize = 10;
            CurrentPage = Math.Max(CurrentPage, 1);

            // Lấy dữ liệu dropdown với kiểm tra null
            var growthTypes = await _plantService.GetGrowthTypesAsync() ?? new List<PinfoGrowthType>();
            GrowthTypeOptions = new SelectList(growthTypes, "GrowthTypeId", "Name", GrowthTypeId);

            var categories = await _plantService.GetCategoriesAsync() ?? new List<PinfoCategory>();
            CategoryOptions = new MultiSelectList(categories, "CategoryId", "Name", SelectedCategoryIds);

            var tags = await _plantService.GetTagsAsync() ?? new List<PinfoTag>();
            TagOptions = new MultiSelectList(tags, "TagId", "Name", SelectedTagIds);

            var diseases = await _plantService.GetDiseasesAsync() ?? new List<PinfoDisease>();
            DiseaseOptions = new MultiSelectList(diseases, "DiseaseId", "Name", SelectedDiseaseIds);

            // var users = await _plantService.GetUsersAsync() ?? new List<PinfoUser>();
            // UserOptions = new SelectList(users, "Id", "Username", CreatedBy);

            // Truy vấn dữ liệu cây trồng
            var (items, total) = await _plantService.SearchAsync(
                scientificName: ScientificName,
                commonName: CommonName,
                family: Family,
                origin: Origin,
                genus: Genus,
                species: Species,
                growthTypeId: GrowthTypeId,
                isActive: IsActive,
                createdBy: CreatedBy,
                createdFrom: CreatedFrom,
                createdTo: CreatedTo,
                categoryId: SelectedCategoryIds,
                selectedTagIds: SelectedTagIds,
                selectedDiseaseIds: SelectedDiseaseIds,
                page: CurrentPage,
                pageSize: pageSize);

            Plants = items ?? new List<PinfoPlant>();
            TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        }


        public async Task<IActionResult> OnGetSuggestionsAsync(string query, string field)
        {
            if (string.IsNullOrWhiteSpace(query)) return new JsonResult(new List<string>());

            var suggestions = field switch
            {
                "ScientificName" => await _db.PinfoPlants
                    .Where(p => p.ScientificName.Contains(query))
                    .Select(p => p.ScientificName)
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                "CommonName" => await _db.PinfoPlants
                    // .Where(p => p.CommonName.Contains(query))
                    .Where(p => p.CommonName != null && p.CommonName.Contains(query))
                    .Select(p => p.CommonName)
                    .OfType<string>()
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                "Genus" => await _db.PinfoPlants
                    .Where(p => p.Taxonomy != null && p.Taxonomy.Genus != null && p.Taxonomy.Genus.Contains(query))
                    .Select(p => p.Taxonomy.Genus)
                    .OfType<string>()
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                "Family" => await _db.PinfoPlants
                    .Where(p => p.Taxonomy != null && p.Taxonomy.Family != null && p.Taxonomy.Family.Contains(query))
                    .Select(p => p.Taxonomy.Family)
                    .OfType<string>()
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                "Species" => await _db.PinfoPlants
                    .Where(p => p.Taxonomy != null && p.Taxonomy.Species != null && p.Taxonomy.Species.Contains(query))
                    .Select(p => p.Taxonomy.Species)
                    .OfType<string>()
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                "Origin" => await _db.PinfoPlants
                    .Where(p => p.Origin != null && p.Origin.Contains(query))
                    .Select(p => p.Origin)
                    .OfType<string>()
                    .Distinct()
                    .Take(10)
                    .ToListAsync(),

                _ => new List<string>()
            };

            return new JsonResult(suggestions);
        }

        // public async Task<IActionResult> OnGetExportCsvAsync()
        // {
        //     _logger.LogInformation("User {User} requested Export CSV with filters: ScientificName={ScientificName}, CommonName={CommonName}, Family={Family}, Origin={Origin}, Genus={Genus}, Species={Species}, GrowthTypeId={GrowthTypeId}, IsActive={IsActive}, CreatedBy={CreatedBy}, CreatedFrom={CreatedFrom}, CreatedTo={CreatedTo}, CategoryId={CategoryId}, SelectedTagIds={SelectedTagIds}, SelectedDiseaseIds={SelectedDiseaseIds}",
        //     User?.Identity?.Name ?? "Anonymous",
        //     ScientificName, CommonName, Family, Origin, Genus, Species, GrowthTypeId, IsActive, CreatedBy, CreatedFrom, CreatedTo, CategoryId,
        //     string.Join(",", SelectedTagIds ?? new List<int>()),
        //     string.Join(",", SelectedDiseaseIds ?? new List<int>())
        //     );
        //     // Lấy dữ liệu áp dụng các filter hiện có (không phân trang, lấy tất cả)
        //     var (plants, _) = await _plantService.SearchAsync(
        //         scientificName: ScientificName,
        //         commonName: CommonName,
        //         family: Family,
        //         origin: Origin,
        //         genus: Genus,
        //         species: Species,
        //         growthTypeId: GrowthTypeId,
        //         isActive: IsActive,
        //         createdBy: CreatedBy,
        //         createdFrom: CreatedFrom,
        //         createdTo: CreatedTo,
        //         categoryId: CategoryId,
        //         selectedTagIds: SelectedTagIds,
        //         selectedDiseaseIds: SelectedDiseaseIds,
        //         page: 1,
        //         pageSize: int.MaxValue
        //     );

        //     // Header, tuỳ theo dữ liệu bạn muốn export
        //     var builder = new StringBuilder();
        //     builder.AppendLine("ScientificName,CommonName,Origin,Family,Genus,Species,GrowthType,Status,Categories,Tags,Diseases");

        //     foreach (var plant in plants)
        //     {
        //         // Ghép các danh mục, tags, diseases thành chuỗi phân cách bằng ;
        //         var categoryNames = plant.Categories != null ? string.Join(";", plant.Categories.Select(c => c.Name)) : "";
        //         var tagNames = plant.Tags != null ? string.Join(";", plant.Tags.Select(t => t.Name)) : "";
        //         var diseaseNames = plant.Diseases != null ? string.Join(";", plant.Diseases.Select(d => d.Name)) : "";

        //         builder.AppendLine(string.Join(",", new string[] {
        //     EscapeCsv(plant.ScientificName),
        //     EscapeCsv(plant.CommonName),
        //     EscapeCsv(plant.Origin),
        //     EscapeCsv(plant.Taxonomy?.Family),
        //     EscapeCsv(plant.Taxonomy?.Genus),
        //     EscapeCsv(plant.Taxonomy?.Species),
        //     EscapeCsv(plant.GrowthType?.Name),
        //     plant.IsActive ? "Active" : "Inactive",
        //     EscapeCsv(categoryNames),
        //     EscapeCsv(tagNames),
        //     EscapeCsv(diseaseNames)
        // }));
        //     }

        //     var bytes = Encoding.UTF8.GetBytes(builder.ToString());
        //     return File(bytes, "text/csv", "Plants.csv");
        // }

        public async Task<IActionResult> OnGetExportCsvAsync()
        {
            _logger.LogInformation("User {User} requested Export CSV with filters: ScientificName={ScientificName}, CommonName={CommonName}, Family={Family}, Origin={Origin}, Genus={Genus}, Species={Species}, GrowthTypeId={GrowthTypeId}, IsActive={IsActive}, CreatedBy={CreatedBy}, CreatedFrom={CreatedFrom}, CreatedTo={CreatedTo}, CategoryId={CategoryId}, SelectedTagIds={SelectedTagIds}, SelectedDiseaseIds={SelectedDiseaseIds}",
            User?.Identity?.Name ?? "Anonymous",
            ScientificName, CommonName, Family, Origin, Genus, Species, GrowthTypeId, IsActive, CreatedBy, CreatedFrom, CreatedTo, CategoryId,
            string.Join(",", SelectedTagIds ?? new List<int>()),
            string.Join(",", SelectedDiseaseIds ?? new List<int>())
            );
            // Lấy dữ liệu áp dụng các filter hiện có (không phân trang, lấy tất cả)
            var (plants, _) = await _plantService.SearchAsync(
                scientificName: ScientificName,
                commonName: CommonName,
                family: Family,
                origin: Origin,
                genus: Genus,
                species: Species,
                growthTypeId: GrowthTypeId,
                isActive: IsActive,
                createdBy: CreatedBy,
                createdFrom: CreatedFrom,
                createdTo: CreatedTo,
                categoryId: SelectedCategoryIds,
                selectedTagIds: SelectedTagIds,
                selectedDiseaseIds: SelectedDiseaseIds,
                page: 1,
                pageSize: int.MaxValue
            );

            // Header, tuỳ theo dữ liệu bạn muốn export
            var builder = new StringBuilder();
            builder.AppendLine("ScientificName,CommonName,Origin,Family,Genus,Species,GrowthType,Status,Categories,Tags,Diseases");

            foreach (var plant in plants)
            {
                // Ghép các danh mục, tags, diseases thành chuỗi phân cách bằng ;
                var categoryNames = plant.Categories != null ? string.Join(";", plant.Categories.Select(c => c.Name)) : "";
                var tagNames = plant.Tags != null ? string.Join(";", plant.Tags.Select(t => t.Name)) : "";
                var diseaseNames = plant.Diseases != null ? string.Join(";", plant.Diseases.Select(d => d.Name)) : "";

                builder.AppendLine(string.Join(",", new string[] {
            EscapeCsv(plant.ScientificName),
            EscapeCsv(plant.CommonName),
            EscapeCsv(plant.Origin),
            EscapeCsv(plant.Taxonomy?.Family),
            EscapeCsv(plant.Taxonomy?.Genus),
            EscapeCsv(plant.Taxonomy?.Species),
            EscapeCsv(plant.GrowthType?.Name),
            plant.IsActive ? "Active" : "Inactive",
            EscapeCsv(categoryNames),
            EscapeCsv(tagNames),
            EscapeCsv(diseaseNames)
        }));
            }

            var bytes = Encoding.UTF8.GetBytes(builder.ToString());
            return File(bytes, "text/csv", "Plants.csv");
        }

        // Hàm hỗ trợ, để tránh lỗi CSV khi có dấu phẩy, xuống dòng...
        private string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            value = value.Replace("\"", "\"\"");
            if (value.Contains(",") || value.Contains("\n") || value.Contains("\""))
                return $"\"{value}\"";
            else
                return value;
        }

        // public async Task<IActionResult> OnGetExportExcelAsync()
        // {
        //     var (plants, _) = await _plantService.SearchAsync(
        //         scientificName: ScientificName,
        //         commonName: CommonName,
        //         family: Family,
        //         origin: Origin,
        //         genus: Genus,
        //         species: Species,
        //         growthTypeId: GrowthTypeId,
        //         isActive: IsActive,
        //         createdBy: CreatedBy,
        //         createdFrom: CreatedFrom,
        //         createdTo: CreatedTo,
        //         categoryId: CategoryId,
        //         selectedTagIds: SelectedTagIds,
        //         selectedDiseaseIds: SelectedDiseaseIds,
        //         page: 1,
        //         pageSize: int.MaxValue
        //     );

        //     using (var workbook = new ClosedXML.Excel.XLWorkbook())
        //     {
        //         var ws = workbook.Worksheets.Add("Plants");
        //         // Header
        //         ws.Cell(1, 1).Value = "Scientific Name";
        //         ws.Cell(1, 2).Value = "Common Name";
        //         ws.Cell(1, 3).Value = "Origin";
        //         ws.Cell(1, 4).Value = "Family";
        //         ws.Cell(1, 5).Value = "Genus";
        //         ws.Cell(1, 6).Value = "Species";
        //         ws.Cell(1, 7).Value = "Growth Type";
        //         ws.Cell(1, 8).Value = "Status";
        //         ws.Cell(1, 9).Value = "Categories";
        //         ws.Cell(1, 10).Value = "Tags";
        //         ws.Cell(1, 11).Value = "Diseases";

        //         int row = 2;
        //         foreach (var plant in plants)
        //         {
        //             ws.Cell(row, 1).Value = plant.ScientificName;
        //             ws.Cell(row, 2).Value = plant.CommonName;
        //             ws.Cell(row, 3).Value = plant.Origin;
        //             ws.Cell(row, 4).Value = plant.Taxonomy?.Family;
        //             ws.Cell(row, 5).Value = plant.Taxonomy?.Genus;
        //             ws.Cell(row, 6).Value = plant.Taxonomy?.Species;
        //             ws.Cell(row, 7).Value = plant.GrowthType?.Name;
        //             ws.Cell(row, 8).Value = plant.IsActive ? "Active" : "Inactive";
        //             ws.Cell(row, 9).Value = plant.Categories != null ? string.Join("; ", plant.Categories.Select(c => c.Name)) : "";
        //             ws.Cell(row, 10).Value = plant.Tags != null ? string.Join("; ", plant.Tags.Select(t => t.Name)) : "";
        //             ws.Cell(row, 11).Value = plant.Diseases != null ? string.Join("; ", plant.Diseases.Select(d => d.Name)) : "";
        //             row++;
        //         }

        //         using (var stream = new MemoryStream())
        //         {
        //             workbook.SaveAs(stream);
        //             return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Plants.xlsx");
        //         }
        //     }
        // }

        public async Task<IActionResult> OnGetExportExcelAsync()
        {
            var (plants, _) = await _plantService.SearchAsync(
                scientificName: ScientificName,
                commonName: CommonName,
                family: Family,
                origin: Origin,
                genus: Genus,
                species: Species,
                growthTypeId: GrowthTypeId,
                isActive: IsActive,
                createdBy: CreatedBy,
                createdFrom: CreatedFrom,
                createdTo: CreatedTo,
                categoryId: SelectedCategoryIds,
                selectedTagIds: SelectedTagIds,
                selectedDiseaseIds: SelectedDiseaseIds,
                page: 1,
                pageSize: int.MaxValue
            );

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Plants");
                // Header
                ws.Cell(1, 1).Value = "Scientific Name";
                ws.Cell(1, 2).Value = "Common Name";
                ws.Cell(1, 3).Value = "Origin";
                ws.Cell(1, 4).Value = "Family";
                ws.Cell(1, 5).Value = "Genus";
                ws.Cell(1, 6).Value = "Species";
                ws.Cell(1, 7).Value = "Growth Type";
                ws.Cell(1, 8).Value = "Status";
                ws.Cell(1, 9).Value = "Categories";
                ws.Cell(1, 10).Value = "Tags";
                ws.Cell(1, 11).Value = "Diseases";

                int row = 2;
                foreach (var plant in plants)
                {
                    ws.Cell(row, 1).Value = plant.ScientificName;
                    ws.Cell(row, 2).Value = plant.CommonName;
                    ws.Cell(row, 3).Value = plant.Origin;
                    ws.Cell(row, 4).Value = plant.Taxonomy?.Family;
                    ws.Cell(row, 5).Value = plant.Taxonomy?.Genus;
                    ws.Cell(row, 6).Value = plant.Taxonomy?.Species;
                    ws.Cell(row, 7).Value = plant.GrowthType?.Name;
                    ws.Cell(row, 8).Value = plant.IsActive ? "Active" : "Inactive";
                    ws.Cell(row, 9).Value = plant.Categories != null ? string.Join("; ", plant.Categories.Select(c => c.Name)) : "";
                    ws.Cell(row, 10).Value = plant.Tags != null ? string.Join("; ", plant.Tags.Select(t => t.Name)) : "";
                    ws.Cell(row, 11).Value = plant.Diseases != null ? string.Join("; ", plant.Diseases.Select(d => d.Name)) : "";
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Plants.xlsx");
                }
            }
        }
    }
}
