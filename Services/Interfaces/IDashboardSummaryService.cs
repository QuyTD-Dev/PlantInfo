using PlantInfo.DTOs;

namespace PlantInfo.Services
{
    public interface IDashboardSummaryService
{
    Task<List<PlantSummaryDto>> GetAllPlantsAsync();
    Task<List<PlantSummaryDto>> GetActivePlantsAsync();
    Task<List<CategorySummaryDto>> GetCategoriesAsync();
    Task<List<UserSummaryDTO>> GetUsersAsync();
    Task<List<TagSummaryDto>> GetTagsAsync();
    Task<List<DiseaseSummaryDto>> GetDiseasesAsync();
    Task<List<GrowthTypeSummaryDto>> GetGrowthTypesAsync();
    Task<List<CareInstructionSummaryDto>> GetCareInstructionsAsync();
    Task<List<FavoriteSummaryDto>> GetAllFavoritesAsync();
    Task<List<CommentSummaryDto>> GetAllCommentsAsync();
    Task<List<PlantImageSummaryDto>> GetAllPlantImagesAsync();
    Task<List<ReportConfigSummaryDto>> GetAllReportConfigsAsync();
    Task<List<AuditLogSummaryDto>> GetAllAuditLogsAsync();
    Task<List<SearchHistorySummaryDto>> GetAllSearchHistoryAsync();
}
}