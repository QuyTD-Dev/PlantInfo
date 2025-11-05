// Services/ITagService.cs
using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface ITagService
    {
        Task<(List<PinfoTag> Tags, int TotalPages)> GetTagsAsync(string? keyword, int currentPage, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
