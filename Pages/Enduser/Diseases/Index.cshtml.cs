using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Diseases
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly IDiseaseService _diseaseService;
        public IndexModel(IDiseaseService diseaseService) => _diseaseService = diseaseService;

        public List<PinfoDisease> Diseases { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9;

        public async Task OnGetAsync()
        {
            var result = await _diseaseService.GetDiseasesAsync(Keyword, CurrentPage, PageSize);
            Diseases = result.Diseases;
            TotalPages = result.TotalPages;
        }

        public async Task<IActionResult> OnGetDiseaseListPartialAsync()
        {
            var result = await _diseaseService.GetDiseasesAsync(Keyword, CurrentPage, PageSize);
            Diseases = result.Diseases;
            TotalPages = result.TotalPages;
            return Partial("_DiseaseListPartial", this);
        }

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            var suggestions = await _diseaseService.GetSuggestionsAsync(query);
            return new JsonResult(suggestions);
        }
    }
}


// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.EntityFrameworkCore;
// using PlantInfo.Data;
// using PlantInfo.Models;

// namespace PlantInfo.Pages.Enduser.Diseases
// {
//     public class IndexModel : PageModel
//     {
//         private readonly MyDbContext _context;

//         public IndexModel(MyDbContext context) => _context = context;

//         public List<PinfoDisease> Diseases { get; set; } = new();

//         [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
//         [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

//         public int TotalPages { get; set; }
//         public int PageSize { get; set; } = 9;

//         public async Task OnGetAsync()
//         {
//             await LoadDataAsync();
//         }

//         public async Task<IActionResult> OnGetDiseaseListPartialAsync()
//         {
//             await LoadDataAsync();
//             return Partial("_DiseaseListPartial", this);
//         }

//         private async Task LoadDataAsync()
//         {
//             var query = _context.PinfoDiseases.AsQueryable();

//             if (!string.IsNullOrWhiteSpace(Keyword))
//                 query = query.Where(d => d.Name.Contains(Keyword));

//             var total = await query.CountAsync();
//             TotalPages = (int)Math.Ceiling(total / (double)PageSize);
//             CurrentPage = Math.Max(1, CurrentPage);

//             Diseases = await query
//                 .OrderBy(d => d.Name)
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

//             var suggestions = await _context.PinfoDiseases
//                 .Where(d => d.Name.Contains(query))
//                 .Select(d => d.Name)
//                 .Distinct()
//                 .Take(10)
//                 .ToListAsync();

//             return new JsonResult(suggestions);
//         }
//     }
// }