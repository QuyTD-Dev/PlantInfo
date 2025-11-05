using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Admin.Plants
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _db;

        public DetailsModel(MyDbContext db)
        {
            _db = db;
        }

        public PinfoPlant? Plant { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Plant = await _db.PinfoPlants
                .Include(p => p.GrowthType)
                .Include(p => p.Taxonomy)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.Diseases)
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.PinfoCareInstructions)
                .FirstOrDefaultAsync(p => p.PlantId == id);

            if (Plant == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
