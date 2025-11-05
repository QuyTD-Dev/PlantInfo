using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Taxonomy
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ITaxonomyService _taxonomyService;
        public IndexModel(ITaxonomyService taxonomyService) => _taxonomyService = taxonomyService;

        public List<PinfoTaxonomy> Taxonomies { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9;

        public async Task OnGetAsync()
        {
            var result = await _taxonomyService.GetTaxonomiesAsync(Keyword, CurrentPage, PageSize);
            Taxonomies = result.Taxonomies;
            TotalPages = result.TotalPages;
        }

        public async Task<IActionResult> OnGetTaxonomyListPartialAsync()
        {
            var result = await _taxonomyService.GetTaxonomiesAsync(Keyword, CurrentPage, PageSize);
            Taxonomies = result.Taxonomies;
            TotalPages = result.TotalPages;
            return Partial("_TaxonomyListPartial", this);
        }

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            var suggestions = await _taxonomyService.GetSuggestionsAsync(query);
            return new JsonResult(suggestions);
        }
    }
}


// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.EntityFrameworkCore;
// using PlantInfo.Data;
// using PlantInfo.Models;

// namespace PlantInfo.Pages.Enduser.Taxonomy
// {
//     public class IndexModel : PageModel
//     {
//         private readonly MyDbContext _context;

//         public IndexModel(MyDbContext context) => _context = context;

//         public List<PinfoTaxonomy> Taxonomies { get; set; } = new();

//         [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
//         [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

//         public int TotalPages { get; set; }
//         public int PageSize { get; set; } = 9;

//         public async Task OnGetAsync()
//         {
//             await LoadDataAsync();
//         }

//         public async Task<IActionResult> OnGetTaxonomyListPartialAsync()
//         {
//             await LoadDataAsync();
//             return Partial("_TaxonomyListPartial", this);
//         }

//         private async Task LoadDataAsync()
//         {
//             var query = _context.PinfoTaxonomies.AsQueryable();

//             if (!string.IsNullOrWhiteSpace(Keyword))
//                 query = query.Where(t =>
//                     t.Family.Contains(Keyword) ||
//                     t.Genus.Contains(Keyword) ||
//                     t.Class.Contains(Keyword));

//             var total = await query.CountAsync();
//             TotalPages = (int)Math.Ceiling(total / (double)PageSize);
//             CurrentPage = Math.Max(1, CurrentPage);

//             Taxonomies = await query
//                 .OrderBy(t => t.Family)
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

//             var suggestions = await _context.PinfoTaxonomies
//                 .Where(t => t.Family.Contains(query) ||
//                             t.Genus.Contains(query) ||
//                             t.Class.Contains(query))
//                 .Select(t => t.Family)
//                 .Union(_context.PinfoTaxonomies.Where(t => t.Genus.Contains(query)).Select(t => t.Genus))
//                 .Union(_context.PinfoTaxonomies.Where(t => t.Class.Contains(query)).Select(t => t.Class))
//                 .Distinct()
//                 .Take(10)
//                 .ToListAsync();

//             return new JsonResult(suggestions);
//         }
//     }
// }