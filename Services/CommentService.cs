using PlantInfo.Models;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repo;
    public CommentService(ICommentRepository repo) => _repo = repo;

    public Task<List<PinfoComment>> GetRecentCommentsAsync(int take = 10)
        => _repo.GetRecentCommentsAsync(take);

    public async Task AddCommentAsync(int userId, int plantId, string content, int? rating)
    {
        var comment = new PinfoComment
        {
            EnduserId = userId,
            PlantId = plantId,
            Content = content,
            Rating = rating,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.AddCommentAsync(comment);
    }

    public Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId)
        => _repo.GetCommentsByPlantAsync(plantId);

    public async Task EditCommentAsync(int commentId, string newContent, int? newRating)
    {
        var comment = await _repo.GetCommentByIdAsync(commentId);
        if (comment != null)
        {
            comment.Content = newContent;
            comment.Rating = newRating;
            await _repo.EditCommentAsync(comment);
        }
    }

    public Task DeleteCommentAsync(int commentId)
        => _repo.DeleteCommentAsync(commentId);

    public Task<PinfoComment?> GetCommentByIdAsync(int commentId)
        => _repo.GetCommentByIdAsync(commentId);
}