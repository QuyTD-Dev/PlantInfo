using PlantInfo.Models;

public interface ICommentRepository
{
    Task<List<PinfoComment>> GetRecentCommentsAsync(int take = 10);
    Task AddCommentAsync(PinfoComment comment);
    Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId);
    Task<PinfoComment?> GetCommentByIdAsync(int commentId);
    Task EditCommentAsync(PinfoComment comment);
    Task DeleteCommentAsync(int commentId);
}