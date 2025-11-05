using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Taxonomy
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _context;

        public DetailsModel(MyDbContext context) => _context = context;

        public PinfoTaxonomy? Taxonomy { get; set; } 
        public List<PinfoPlant> Plants { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Taxonomy = await _context.PinfoTaxonomies.FindAsync(id);
            if (Taxonomy == null) return NotFound();

            Plants = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Where(p => p.IsActive && p.TaxonomyId == id)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}
