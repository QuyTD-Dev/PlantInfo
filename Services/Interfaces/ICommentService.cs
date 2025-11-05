using PlantInfo.Models;
public interface ICommentService
{
    Task<List<PinfoComment>> GetRecentCommentsAsync(int take = 10);
    Task AddCommentAsync(int userId, int plantId, string content, int? rating);
    Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId);
    Task EditCommentAsync(int commentId, string newContent, int? newRating);
    Task DeleteCommentAsync(int commentId);
    Task<PinfoComment?> GetCommentByIdAsync(int commentId);
}