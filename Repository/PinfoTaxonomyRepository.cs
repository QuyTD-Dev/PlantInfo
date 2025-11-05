using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PinfoTaxonomyRepository : IPinfoTaxonomyRepository
    {
        private readonly MyDbContext _context;
        public PinfoTaxonomyRepository(MyDbContext context) => _context = context;

        public async Task<int> CountTaxonomiesAsync(string? keyword)
        {
            var query = BaseQuery(keyword);
            return await query.CountAsync();
        }

        public async Task<List<PinfoTaxonomy>> GetTaxonomiesAsync(string? keyword, int page, int pageSize)
        {
            var query = BaseQuery(keyword);
            return await query
                .OrderBy(t => t.Family)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<string>> GetSuggestionsAsync(string queryText)
        {
            var suggestions = await _context.PinfoTaxonomies
                .Where(t => t.Family != null && t.Genus != null && t.Class != null && (t.Family.Contains(queryText) ||
                            t.Genus.Contains(queryText) ||
                            t.Class.Contains(queryText)))
                .Select(t => t.Family)
                .Union(_context.PinfoTaxonomies.Where(t => t.Genus != null && t.Genus.Contains(queryText)).Select(t => t.Genus))
                .Union(_context.PinfoTaxonomies.Where(t => t.Class != null && t.Class.Contains(queryText)).Select(t => t.Class))
                .OfType<string>()
                .Distinct()
                .Take(10)
                .ToListAsync();

            return suggestions;
        }

        private IQueryable<PinfoTaxonomy> BaseQuery(string? keyword)
        {
            var query = _context.PinfoTaxonomies.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(t => t.Family != null && t.Genus != null && t.Class != null &&
                    (t.Family.Contains(keyword) ||
                    t.Genus.Contains(keyword) ||
                    t.Class.Contains(keyword)));
            }
            return query;
        }
    }
}
