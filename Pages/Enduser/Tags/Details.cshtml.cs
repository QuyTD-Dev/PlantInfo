using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Tags
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _context;

        public DetailsModel(MyDbContext context) => _context = context;

        public PinfoTag Tag { get; set; } = new();
        public List<PinfoPlant> Plants { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Tag = await _context.PinfoTags.FindAsync(id);
            if (Tag == null) return NotFound();

            Plants = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Tags)
                .Where(p => p.IsActive && p.Tags.Any(t => t.TagId == id))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}
