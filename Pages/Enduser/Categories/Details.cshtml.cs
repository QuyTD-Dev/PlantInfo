using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Pages.Enduser.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly MyDbContext _context;

        public DetailsModel(MyDbContext context) => _context = context;

        public PinfoCategory Category { get; set; } = new();
        public List<PinfoPlant> Plants { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Category = await _context.PinfoCategories.FindAsync(id);
            if (Category == null) return NotFound();

            Plants = await _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.Categories)
                .Where(p => p.IsActive && p.Categories.Any(c => c.CategoryId == id))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}
