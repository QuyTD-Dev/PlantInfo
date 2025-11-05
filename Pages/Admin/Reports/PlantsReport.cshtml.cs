using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Data;
using PlantInfo.Models.Reports;

namespace PlantInfo.Pages.Reports
{
    [AllowAnonymous]
    public class PlantsReportModel : PageModel
    {
        private readonly MyDbContext _context;

        public PlantsReportModel(MyDbContext context)
        {
            _context = context;
        }

        public JsonResult OnGet()
        {
            var result = _context.PinfoPlants
                .Select(p => new PlantReportItem
                {
                    PlantId = p.PlantId,
                    ScientificName = p.ScientificName,
                    CommonName = p.CommonName,
                    GrowthTypeName = p.GrowthType != null ? p.GrowthType.Name : "",
                    CreatedByUserName = p.CreatedByNavigation != null ? p.CreatedByNavigation.UserName : "",
                    CreatedAt = p.CreatedAt
                })
                .ToList();

            return new JsonResult(result);
        }
    }
}