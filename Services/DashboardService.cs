// DashboardService.cs
using PlantInfo.Models;
using PlantInfo.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repo;
    public DashboardService(IDashboardRepository repo) => _repo = repo;

    public async Task<DashboardSummaryDto> GetSummaryAsync(DateTime from, DateTime to, int take = 10)
    {
        var fav = await _repo.GetTopFavoritePlantsAsync(take);
        var cmt = await _repo.GetTopCommentedPlantsAsync(take);
        var kwd = await _repo.GetTopSearchKeywordsAsync(take);
        var crt = await _repo.GetPlantsCreatedByDayAsync(from, to);
        var avg = await _repo.GetAverageRatingByPlantAsync(take);

         // Tổng quan hệ thống
        var totalPlants = await _repo.GetTotalPlantsAsync();
        var totalActivePlants = await _repo.GetTotalActivePlantsAsync();
        var totalGrowthTypes = await _repo.GetTotalGrowthTypesAsync();
        var totalCategories = await _repo.GetTotalCategoriesAsync();
        var totalTags = await _repo.GetTotalTagsAsync();
        var totalDiseases = await _repo.GetTotalDiseasesAsync();
        var totalCareInstructions = await _repo.GetTotalCareInstructionsAsync();
        var totalUsers = await _repo.GetTotalUsersAsync();
        var totalFavorites = await _repo.GetTotalFavoritesAsync();
        var totalComments = await _repo.GetTotalCommentsAsync();
        var totalPlantImages = await _repo.GetTotalPlantImagesAsync();
        var totalReportConfigs = await _repo.GetTotalReportConfigsAsync();
        var totalAuditLogs = await _repo.GetTotalAuditLogsAsync();
        var totalSearchHistory = await _repo.GetTotalSearchHistoryAsync();

        return new DashboardSummaryDto
        {
            TopFavoritePlantLabels = fav.Select(x => x.PlantName).ToList(),
            TopFavoritePlantValues = fav.Select(x => x.FavoriteCount).ToList(),
            TopCommentedPlantLabels = cmt.Select(x => x.PlantName).ToList(),
            TopCommentedPlantValues = cmt.Select(x => x.CommentCount).ToList(),
            TopSearchKeywords = kwd.Select(x => x.Keyword).ToList(),
            TopSearchCounts = kwd.Select(x => x.Count).ToList(),
            CreatedDates = crt.Select(x => x.Date.ToString("dd/MM")).ToList(),
            CreatedCounts = crt.Select(x => x.NewPlants).ToList(),
            AvgRatingPlantLabels = avg.Select(x => x.PlantName).ToList(),
            AvgRatingValues = avg.Select(x => x.AvgRating).ToList(),

             TotalPlants = totalPlants,
            TotalActivePlants = totalActivePlants,
            TotalGrowthTypes = totalGrowthTypes,
            TotalCategories = totalCategories,
            TotalTags = totalTags,
            TotalDiseases = totalDiseases,
            TotalCareInstructions = totalCareInstructions,
            TotalUsers = totalUsers,
            TotalFavorites = totalFavorites,
            TotalComments = totalComments,
            TotalPlantImages = totalPlantImages,
            TotalReportConfigs = totalReportConfigs,
            TotalAuditLogs = totalAuditLogs,
            TotalSearchHistory = totalSearchHistory
        };
    }

    public Task<List<PinfoFavorite>> GetFavoritesByPlantAsync(int plantId)
        => _repo.GetFavoritesByPlantAsync(plantId);

    public Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId)
        => _repo.GetCommentsByPlantAsync(plantId);

    public Task<List<PinfoSearchHistory>> GetSearchesByKeywordAsync(string keyword)
        => _repo.GetSearchesByKeywordAsync(keyword);
}
