// Repositories/PinfoTagRepository.cs
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PinfoTagRepository : IPinfoTagRepository
    {
        private readonly MyDbContext _context;
        public PinfoTagRepository(MyDbContext context) => _context = context;

        public async Task<int> CountTagsAsync(string? keyword)
        {
            var query = BaseQuery(keyword);
            return await query.CountAsync();
        }

        public async Task<List<PinfoTag>> GetTagsAsync(string? keyword, int page, int pageSize)
        {
            var query = BaseQuery(keyword);
            return await query
                .OrderBy(t => t.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<string>> GetSuggestionsAsync(string queryText)
        {
            return await _context.PinfoTags
                .Where(t => t.Name.Contains(queryText))
                .Select(t => t.Name)
                .Distinct()
                .Take(10)
                .ToListAsync();
        }

        private IQueryable<PinfoTag> BaseQuery(string? keyword)
        {
            var query = _context.PinfoTags.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(t => t.Name.Contains(keyword));
            return query;
        }
    }
}
