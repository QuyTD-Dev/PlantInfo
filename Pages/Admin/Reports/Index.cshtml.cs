using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Services;
using Microsoft.AspNetCore.Hosting;

namespace PlantInfo.Pages.Reports
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly IReportService _reportService;
        private readonly IWebHostEnvironment _env;

        public IndexModel(IReportService reportService, IWebHostEnvironment env)
        {
            _reportService = reportService;
            _env = env;
        }

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public List<string> ReportNames { get; set; } = new();
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 5;
        public void OnGet()
        {
            var reportsPath = Path.Combine(_env.WebRootPath, "Reports"); // Đúng thư mục public
            if (Directory.Exists(reportsPath))
            {
                var files = Directory.GetFiles(reportsPath, "*.rdlx-json")
                                     .Select(Path.GetFileNameWithoutExtension);

                if (!string.IsNullOrEmpty(Search))
                {
                    files = files.Where(f => f.Contains(Search, StringComparison.OrdinalIgnoreCase));
                }

                var allReportNames = files.ToList();
                TotalPages = (int)Math.Ceiling(allReportNames.Count / (double)PageSize);
                // Phân trang
                ReportNames = allReportNames
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();
            }
        }

        // Hàm export excel giữ nguyên
        public async Task<IActionResult> OnGetExportExcel(string reportName)
        {
            try
            {
                var bytes = await _reportService.ExportToExcelAsync(reportName);
                return File(bytes, "application/vnd.ms-excel", $"{reportName}.xls");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "ExportExcel failed: " + ex.Message);
            }
        }
    }
}