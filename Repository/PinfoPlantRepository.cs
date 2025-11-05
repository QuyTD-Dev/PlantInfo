using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PinfoPlantRepository : IPinfoPlantRepository
    {
        private readonly MyDbContext _context;
        public PinfoPlantRepository(MyDbContext context) => _context = context;

        public async Task<int> CountPlantsAsync(string? keyword)
        {
            var query = BaseQuery(keyword);
            return await query.CountAsync();
        }

        public async Task<List<PinfoPlant>> GetPlantsAsync(string? keyword, int page, int pageSize)
        {
            var query = BaseQuery(keyword);
            return await query
                .OrderBy(p => p.CommonName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<string>> GetSuggestionsAsync(string queryText)
        {
            return await _context.PinfoPlants
                .Where(p => p.IsActive && p.PinfoCareInstructions != null && p.CommonName != null &&
                            (p.CommonName.Contains(queryText) || p.ScientificName.Contains(queryText)))
                .Select(p => p.CommonName)
                .OfType<string>()
                .Distinct()
                .Take(10)
                .ToListAsync();
        }

        private IQueryable<PinfoPlant> BaseQuery(string? keyword)
        {
            var query = _context.PinfoPlants
                .Include(p => p.PinfoPlantImages)
                .Include(p => p.PinfoCareInstructions)
                .Where(p => p.IsActive && p.PinfoCareInstructions != null)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.CommonName != null && (p.CommonName.Contains(keyword) || p.ScientificName.Contains(keyword)));

            return query;
        }
    }
}
