using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Categories
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        public IndexModel(ICategoryService categoryService) => _categoryService = categoryService;

        public List<PinfoCategory> Categories { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9;

        public async Task OnGetAsync()
        {
            var result = await _categoryService.GetCategoriesAsync(Keyword, CurrentPage, PageSize);
            Categories = result.Categories;
            TotalPages = result.TotalPages;
        }

        public async Task<IActionResult> OnGetCategoryListPartialAsync()
        {
            var result = await _categoryService.GetCategoriesAsync(Keyword, CurrentPage, PageSize);
            Categories = result.Categories;
            TotalPages = result.TotalPages;
            return Partial("_CategoryListPartial", this);
        }
        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            var suggestions = await _categoryService.GetSuggestionsAsync(query);
            return new JsonResult(suggestions);
        }
    }
}


// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.EntityFrameworkCore;
// using PlantInfo.Data;
// using PlantInfo.Models;

// namespace PlantInfo.Pages.Enduser.Categories
// {
//     public class IndexModel : PageModel
//     {
//         private readonly MyDbContext _context;

//         public IndexModel(MyDbContext context) => _context = context;

//         public List<PinfoCategory> Categories { get; set; } = new();

//         [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
//         [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

//         public int TotalPages { get; set; }
//         public int PageSize { get; set; } = 9;

//         public async Task OnGetAsync()
//         {
//             await LoadDataAsync();
//         }

//         public async Task<IActionResult> OnGetCategoryListPartialAsync()
//         {
//             await LoadDataAsync();
//             return Partial("_CategoryListPartial", this);
//         }

//         private async Task LoadDataAsync()
//         {
//             var query = _context.PinfoCategories.AsQueryable();

//             if (!string.IsNullOrWhiteSpace(Keyword))
//                 query = query.Where(c => c.Name.Contains(Keyword));

//             var total = await query.CountAsync();
//             TotalPages = (int)Math.Ceiling(total / (double)PageSize);
//             CurrentPage = Math.Max(1, CurrentPage);

//             Categories = await query
//                 .OrderBy(c => c.Name)
//                 .Skip((CurrentPage - 1) * PageSize)
//                 .Take(PageSize)
//                 .ToListAsync();
//         }

//         // Handler cho autocomplete suggestions
//         [IgnoreAntiforgeryToken]
//         public async Task<IActionResult> OnGetSuggestionsAsync(string query)
//         {
//             if (string.IsNullOrWhiteSpace(query))
//                 return new JsonResult(new List<string>());

//             var suggestions = await _context.PinfoCategories
//                 .Where(c => c.Name.Contains(query))
//                 .Select(c => c.Name)
//                 .Distinct()
//                 .Take(10)
//                 .ToListAsync();

//             return new JsonResult(suggestions);
//         }
//     }
// }