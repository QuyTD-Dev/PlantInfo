using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;

namespace PlantInfo.Pages.Enduser.Care
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ICareService _careService;
        public IndexModel(ICareService careService) => _careService = careService;

        public List<PinfoPlant> Plants { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 6;

        public async Task OnGetAsync()
        {
            var result = await _careService.GetPlantsAsync(Keyword, CurrentPage, PageSize);
            Plants = result.Plants;
            TotalPages = result.TotalPages;
        }

        public async Task<IActionResult> OnGetCareListPartialAsync()
        {
            var result = await _careService.GetPlantsAsync(Keyword, CurrentPage, PageSize);
            Plants = result.Plants;
            TotalPages = result.TotalPages;
            return Partial("_CareListPartial", this);
        }

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            var suggestions = await _careService.GetSuggestionsAsync(query);
            return new JsonResult(suggestions);
        }
    }
}

