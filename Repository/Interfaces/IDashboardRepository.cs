// IDashboardRepository.cs
using PlantInfo.Models;

public interface IDashboardRepository
{
    Task<List<(string PlantName, int FavoriteCount)>> GetTopFavoritePlantsAsync(int take = 10);
    Task<List<(string PlantName, int CommentCount)>> GetTopCommentedPlantsAsync(int take = 10);
    Task<List<(string Keyword, int Count)>> GetTopSearchKeywordsAsync(int take = 10);
    Task<List<(DateTime Date, int NewPlants)>> GetPlantsCreatedByDayAsync(DateTime from, DateTime to);
    Task<List<(string PlantName, double AvgRating)>> GetAverageRatingByPlantAsync(int take = 10);

    // Drill-down
    Task<List<PinfoFavorite>> GetFavoritesByPlantAsync(int plantId);
    Task<List<PinfoComment>> GetCommentsByPlantAsync(int plantId);
    Task<List<PinfoSearchHistory>> GetSearchesByKeywordAsync(string keyword);

    // Thông số tổng quan
    Task<int> GetTotalPlantsAsync();
    Task<int> GetTotalActivePlantsAsync();
    Task<int> GetTotalGrowthTypesAsync();
    Task<int> GetTotalCategoriesAsync();
    Task<int> GetTotalTagsAsync();
    Task<int> GetTotalDiseasesAsync();
    Task<int> GetTotalCareInstructionsAsync();
    Task<int> GetTotalUsersAsync();
    Task<int> GetTotalFavoritesAsync();
    Task<int> GetTotalCommentsAsync();
    Task<int> GetTotalPlantImagesAsync();
    Task<int> GetTotalReportConfigsAsync();
    Task<int> GetTotalAuditLogsAsync();
    Task<int> GetTotalSearchHistoryAsync();
}
