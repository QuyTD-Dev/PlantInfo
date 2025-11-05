using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PinfoCategoryRepository : IPinfoCategoryRepository
    {
        private readonly MyDbContext _context;
        public PinfoCategoryRepository(MyDbContext context) => _context = context;

        public async Task<int> CountCategoriesAsync(string? keyword)
        {
            var query = BaseQuery(keyword);
            return await query.CountAsync();
        }

        public async Task<List<PinfoCategory>> GetCategoriesAsync(string? keyword, int page, int pageSize)
        {
            var query = BaseQuery(keyword);
            return await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<string>> GetSuggestionsAsync(string queryText)
        {
            return await _context.PinfoCategories
                .Where(c => c.Name.Contains(queryText))
                .Select(c => c.Name)
                .Distinct()
                .Take(10)
                .ToListAsync();
        }

        private IQueryable<PinfoCategory> BaseQuery(string? keyword)
        {
            var query = _context.PinfoCategories.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(c => c.Name.Contains(keyword));
            return query;
        }
    }
}
