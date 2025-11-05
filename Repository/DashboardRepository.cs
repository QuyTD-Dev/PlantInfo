// DashboardRepository.cs
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

public class DashboardRepository : IDashboardRepository
{
    private readonly MyDbContext _ctx;
    public DashboardRepository(MyDbContext ctx) => _ctx = ctx;

    public async Task<List<(string PlantName, int FavoriteCount)>> GetTopFavoritePlantsAsync(int take = 10)
    {
        return await _ctx.PinfoFavorites
            .GroupBy(f => f.PlantId)
            .Select(g => new { PlantId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .Join(_ctx.PinfoPlants, x => x.PlantId, p => p.PlantId,
                (x, p) => new ValueTuple<string, int>(p.CommonName, x.Count))
            .ToListAsync();
    }

    public async Task<List<(string PlantName, int CommentCount)>> GetTopCommentedPlantsAsync(int take = 10)
    {
        return await _ctx.PinfoComments
            .GroupBy(c => c.PlantId)
            .Select(g => new { PlantId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .Join(_ctx.PinfoPlants, x => x.PlantId, p => p.PlantId,
                (x, p) => new ValueTuple<string, int>(p.CommonName, x.Count))
            .ToListAsync();
    }

    public async Task<List<(string Keyword, int Count)>> GetTopSearchKeywordsAsync(int take = 10)
    {
        return await _ctx.PinfoSearchHistories
            .GroupBy(s => s.Keyword)
            .Select(g => new { Keyword = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .Select(x => new ValueTuple<string, int>(x.Keyword, x.Count))
            .ToListAsync();
    }

    public async Task<List<(DateTime Date, int NewPlants)>> GetPlantsCreatedByDayAsync(DateTime from, DateTime to)
    {
        // 1) Kéo dữ liệu tối thiểu về memory (chỉ cần CreatedAt)
        var rows = await _ctx.PinfoPlants
            .Where(p => p.CreatedAt >= from && p.CreatedAt <= to)
            .Select(p => p.CreatedAt) // giảm tải dữ liệu
            .ToListAsync();

        // 2) Group ở client (LINQ to Objects)
        var result = rows
            .GroupBy(dt => dt.Date)
            .Select(g => (g.Key, g.Count()))
            .OrderBy(x => x.Key)
            .ToList(); // dùng ToList() (đồng bộ)

        // 3) Trả về đúng tuple tên
        return result.Select(x => (Date: x.Key, NewPlants: x.Item2)).ToList();
    }


    public async Task<List<(string PlantName, double AvgRating)>> GetAverageRatingByPlantAsync(int take = 10)
    {
        return await _ctx.PinfoComments
            .Where(c => c.Rating != null)
            .GroupBy(c => c.PlantId)
            .Select(g => new { PlantId = g.Key, Avg = g.Average(c => c.Rating!.Value) })
            .OrderByDescending(x => x.Avg)
            .Take(take)
            .Join(_ctx.PinfoPlants, x => x.PlantId, p => p.PlantId,
                (x, p) => new ValueTuple<string, double>(p.CommonName, Math.Round(x.Avg, 2)))
            .ToListAsync();
    }

    public Task<List<PinfoFavorite>> GetFavoritesByPlantAsync(int plantId)
        => _ctx.PinfoFavorites
              .Include(f => f.Enduser)
              .Where(f => f.PlantId == plantId)
              .OrderByDescending(f => f.CreatedAt)
              .ToListAsync();

    public Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId)
        => _ctx.PinfoComments
              .Include(c => c.Enduser)
              .Where(c => c.PlantId == plantId)
              .OrderByDescending(c => c.CreatedAt)
              .ToListAsync();

    public Task<List<PinfoSearchHistory>> GetSearchesByKeywordAsync(string keyword)
        => _ctx.PinfoSearchHistories
              .Include(s => s.Enduser)
              .Where(s => s.Keyword == keyword)
              .OrderByDescending(s => s.SearchedAt)
              .ToListAsync();

    //Dashboard 
     public async Task<int> GetTotalPlantsAsync()
        => await _ctx.PinfoPlants.CountAsync();

    public async Task<int> GetTotalActivePlantsAsync()
        => await _ctx.PinfoPlants.Where(p => p.IsActive).CountAsync();

    public async Task<int> GetTotalGrowthTypesAsync()
        => await _ctx.PinfoGrowthTypes.CountAsync();

    public async Task<int> GetTotalCategoriesAsync()
        => await _ctx.PinfoCategories.CountAsync();

    public async Task<int> GetTotalTagsAsync()
        => await _ctx.PinfoTags.CountAsync();

    public async Task<int> GetTotalDiseasesAsync()
        => await _ctx.PinfoDiseases.CountAsync();

    public async Task<int> GetTotalCareInstructionsAsync()
        => await _ctx.PinfoCareInstructions.CountAsync();

    public async Task<int> GetTotalUsersAsync()
        => await _ctx.PinfoUsers.CountAsync();

    public async Task<int> GetTotalFavoritesAsync()
        => await _ctx.PinfoFavorites.CountAsync();

    public async Task<int> GetTotalCommentsAsync()
        => await _ctx.PinfoComments.CountAsync();

    public async Task<int> GetTotalPlantImagesAsync()
        => await _ctx.PinfoPlantImages.CountAsync();

    public async Task<int> GetTotalReportConfigsAsync()
        => await _ctx.PinfoReportConfigs.CountAsync();

    public async Task<int> GetTotalAuditLogsAsync()
        => await _ctx.AuditLogs.CountAsync();

    public async Task<int> GetTotalSearchHistoryAsync()
        => await _ctx.PinfoSearchHistories.CountAsync();
}
