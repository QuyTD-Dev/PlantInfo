using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PlantInfo.Pages.Reports
{
    public class ViewReportModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? ReportName { get; set; }
        public void OnGet()
        {
        }
    }
}