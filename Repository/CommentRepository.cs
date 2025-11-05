using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

public class CommentRepository : ICommentRepository
{
    private readonly MyDbContext _context;
    public CommentRepository(MyDbContext context) => _context = context;

    public async Task<List<PinfoComment>> GetRecentCommentsAsync(int take = 10)
    {
        return await _context.PinfoComments
            .Include(c => c.Enduser)
            .Include(c => c.Plant)
            .OrderByDescending(c => c.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task AddCommentAsync(PinfoComment comment)
    {
        _context.PinfoComments.Add(comment);
        await _context.SaveChangesAsync();
    }

    public Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId)
        => _context.PinfoComments
            .Include(c => c.Enduser)
            .Where(c => c.PlantId == plantId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

     public async Task<PinfoComment?> GetCommentByIdAsync(int commentId)
        => await _context.PinfoComments.FindAsync(commentId);

    public async Task EditCommentAsync(PinfoComment comment)
    {
        _context.PinfoComments.Update(comment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCommentAsync(int commentId)
    {
        var comment = await _context.PinfoComments.FindAsync(commentId);
        if (comment != null)
        {
            _context.PinfoComments.Remove(comment);
            await _context.SaveChangesAsync();
        }
    }
}