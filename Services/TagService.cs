// Services/TagService.cs
using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class TagService : ITagService
    {
        private readonly IPinfoTagRepository _repo;
        public TagService(IPinfoTagRepository repo) => _repo = repo;

        public async Task<(List<PinfoTag> Tags, int TotalPages)> GetTagsAsync(string? keyword, int currentPage, int pageSize)
        {
            var total = await _repo.CountTagsAsync(keyword);
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            currentPage = Math.Max(1, currentPage);

            var tags = await _repo.GetTagsAsync(keyword, currentPage, pageSize);
            return (tags, totalPages);
        }

        public Task<List<string>> GetSuggestionsAsync(string query)
            => _repo.GetSuggestionsAsync(query);
    }
}
