using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Plants
{
    public class IndexModel : PageModel
    {
        private readonly MyDbContext _context;

        public IndexModel(MyDbContext context) => _context = context;

        public List<PinfoPlant> Plants { get; set; } = new();
        public List<PinfoCategory> Categories { get; set; } = new();
        public List<PinfoTag> Tags { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
        [BindProperty(SupportsGet = true)] public int? TagId { get; set; }

        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9; 
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

          public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnGetPlantListPartialAsync()
        {
            await LoadDataAsync();
            return Partial("_PlantListPartial", this);
        }

        public async Task LoadDataAsync()
        {
            Categories = await _context.PinfoCategories.ToListAsync();
            Tags = await _context.PinfoTags.ToListAsync();

            var query = _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Keyword))
                query = query.Where(p => p.CommonName.Contains(Keyword) || p.ScientificName.Contains(Keyword));

            if (CategoryId.HasValue)
                query = query.Where(p => p.Categories.Any(c => c.CategoryId == CategoryId));

            if (TagId.HasValue)
                query = query.Where(p => p.Tags.Any(t => t.TagId == TagId));

            // Plants = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

            // Đếm tổng số cây phù hợp
            var total = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(total / (double)PageSize);
            CurrentPage = Math.Max(1, CurrentPage); 

            // Lấy danh sách theo trang
            Plants = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
