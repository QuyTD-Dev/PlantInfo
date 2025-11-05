using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PlantInfo.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace PlantInfo.Pages.Enduser.Search
{
    public class SearchByDescriptionModel : PageModel
    {
        private readonly IPlantIdentifierService _identifierService;
        private readonly ILogger<SearchByDescriptionModel> _logger;

        public SearchByDescriptionModel(IPlantIdentifierService identifierService, ILogger<SearchByDescriptionModel> logger)
        {
            _identifierService = identifierService;
            _logger = logger;
        }

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập mô tả cho cây bạn muốn tìm.")]
        [MinLength(10, ErrorMessage = "Mô tả cần có ít nhất 10 ký tự để AI có thể phân tích.")]
        public string Description { get; set; }

        public string SearchResult { get; private set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _logger.LogInformation("Bắt đầu tìm kiếm cây với mô tả: '{Description}'", Description);

            // Gọi phương thức mới trong service
            SearchResult = await _identifierService.SuggestPlantsFromDescriptionAsync(Description);

            return Page();
        }
    }
}