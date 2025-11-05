using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Search
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly MyDbContext _context;

        public IndexModel(MyDbContext context) => _context = context;

        public List<PinfoPlant> Plants { get; set; } = new();
        public List<PinfoCategory> Categories { get; set; } = new();
        public List<PinfoTag> Tags { get; set; } = new();
        public List<PinfoGrowthType> GrowthTypes { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
        [BindProperty(SupportsGet = true)] public int? TagId { get; set; }
        [BindProperty(SupportsGet = true)] public int? GrowthTypeId { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9;

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnGetSearchListPartialAsync()
        {
            await LoadDataAsync();
            return Partial("_SearchListPartial", this);
        }

        private async Task LoadDataAsync()
        {
            Categories = await _context.PinfoCategories.ToListAsync();
            Tags = await _context.PinfoTags.ToListAsync();
            GrowthTypes = await _context.PinfoGrowthTypes.ToListAsync();

            var query = _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.GrowthType)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Keyword))
                query = query.Where(p => p.CommonName != null && (p.CommonName.Contains(Keyword) || p.ScientificName.Contains(Keyword)));

            if (CategoryId.HasValue)
                query = query.Where(p => p.Categories.Any(c => c.CategoryId == CategoryId));

            if (TagId.HasValue)
                query = query.Where(p => p.Tags.Any(t => t.TagId == TagId));

            if (GrowthTypeId.HasValue)
                query = query.Where(p => p.GrowthTypeId == GrowthTypeId);

            var total = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(total / (double)PageSize);
            CurrentPage = Math.Max(1, CurrentPage);

            Plants = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new JsonResult(new List<string>());

            var suggestions = await _context.PinfoPlants
                .Where(p => p.IsActive &&
                            (p.CommonName != null && (p.CommonName.Contains(query) || p.ScientificName.Contains(query))))
                .Select(p => p.CommonName)
                .Union(_context.PinfoPlants.Where(p => p.IsActive && p.ScientificName.Contains(query)).Select(p => p.ScientificName))
                .Distinct()
                .Take(10)
                .ToListAsync();

            return new JsonResult(suggestions);
        }
    }
}