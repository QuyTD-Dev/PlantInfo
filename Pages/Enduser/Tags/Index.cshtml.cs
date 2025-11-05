using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Tags
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ITagService _tagService;
        public IndexModel(ITagService tagService) => _tagService = tagService;

        public List<PinfoTag> Tags { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 9;

        public async Task OnGetAsync()
        {
            var result = await _tagService.GetTagsAsync(Keyword, CurrentPage, PageSize);
            Tags = result.Tags;
            TotalPages = result.TotalPages;
        }

        public async Task<IActionResult> OnGetTagListPartialAsync()
        {
            var result = await _tagService.GetTagsAsync(Keyword, CurrentPage, PageSize);
            Tags = result.Tags;
            TotalPages = result.TotalPages;
            return Partial("_TagListPartial", this);
        }

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            var suggestions = await _tagService.GetSuggestionsAsync(query);
            return new JsonResult(suggestions);
        }
    }
}


// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.EntityFrameworkCore;
// using PlantInfo.Data;
// using PlantInfo.Models;

// namespace PlantInfo.Pages.Enduser.Tags
// {
//     public class IndexModel : PageModel
//     {
//         private readonly MyDbContext _context;

//         public IndexModel(MyDbContext context) => _context = context;

//         public List<PinfoTag> Tags { get; set; } = new();

//         [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
//         [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;

//         public int TotalPages { get; set; }
//         public int PageSize { get; set; } = 9;

//         public async Task OnGetAsync()
//         {
//             await LoadDataAsync();
//         }

//         public async Task<IActionResult> OnGetTagListPartialAsync()
//         {
//             await LoadDataAsync();
//             return Partial("_TagListPartial", this);
//         }

//         private async Task LoadDataAsync()
//         {
//             var query = _context.PinfoTags.AsQueryable();

//             if (!string.IsNullOrWhiteSpace(Keyword))
//                 query = query.Where(t => t.Name.Contains(Keyword));

//             var total = await query.CountAsync();
//             TotalPages = (int)Math.Ceiling(total / (double)PageSize);
//             CurrentPage = Math.Max(1, CurrentPage);

//             Tags = await query
//                 .OrderBy(t => t.Name)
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

//             var suggestions = await _context.PinfoTags
//                 .Where(t => t.Name.Contains(query))
//                 .Select(t => t.Name)
//                 .Distinct()
//                 .Take(10)
//                 .ToListAsync();

//             return new JsonResult(suggestions);
//         }
//     }
// }