// Repositories/PinfoDiseaseRepository.cs
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PinfoDiseaseRepository : IPinfoDiseaseRepository
    {
        private readonly MyDbContext _context;
        public PinfoDiseaseRepository(MyDbContext context) => _context = context;

        public async Task<int> CountDiseasesAsync(string? keyword)
        {
            var query = BaseQuery(keyword);
            return await query.CountAsync();
        }

        public async Task<List<PinfoDisease>> GetDiseasesAsync(string? keyword, int page, int pageSize)
        {
            var query = BaseQuery(keyword);
            return await query
                .OrderBy(d => d.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<string>> GetSuggestionsAsync(string queryText)
        {
            return await _context.PinfoDiseases
                .Where(d => d.Name.Contains(queryText))
                .Select(d => d.Name)
                .Distinct()
                .Take(10)
                .ToListAsync();
        }

        private IQueryable<PinfoDisease> BaseQuery(string? keyword)
        {
            var query = _context.PinfoDiseases.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(d => d.Name.Contains(keyword));
            return query;
        }
    }
}
