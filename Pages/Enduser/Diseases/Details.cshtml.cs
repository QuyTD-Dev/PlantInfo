using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Diseases
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _context;

        public DetailsModel(MyDbContext context) => _context = context;

        public PinfoDisease? Disease { get; set; }
        public List<PinfoPlant> Plants { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Disease = await _context.PinfoDiseases.FindAsync(id);
            if (Disease == null) return NotFound();

            Plants = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Diseases)
                .Where(p => p.IsActive && p.Diseases.Any(pd => pd.DiseaseId == id))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}
