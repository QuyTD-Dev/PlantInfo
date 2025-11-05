using PlantInfo.DTOs;

namespace PlantInfo.Services
{
    public class DashboardSummaryService : IDashboardSummaryService
    {
        private readonly IDashboardSummaryRepository _repo;
        public DashboardSummaryService(IDashboardSummaryRepository repo) => _repo = repo;

        public Task<List<PlantSummaryDto>> GetAllPlantsAsync() => _repo.GetAllPlantsAsync();
        public Task<List<PlantSummaryDto>> GetActivePlantsAsync() => _repo.GetActivePlantsAsync();
        public Task<List<CategorySummaryDto>> GetCategoriesAsync() => _repo.GetCategoriesAsync();
        public Task<List<UserSummaryDTO>> GetUsersAsync() => _repo.GetUsersAsync();
        public Task<List<TagSummaryDto>> GetTagsAsync() => _repo.GetTagsAsync();
        public Task<List<DiseaseSummaryDto>> GetDiseasesAsync() => _repo.GetDiseasesAsync();
        public Task<List<GrowthTypeSummaryDto>> GetGrowthTypesAsync() => _repo.GetGrowthTypesAsync();
        public Task<List<CareInstructionSummaryDto>> GetCareInstructionsAsync() => _repo.GetCareInstructionsAsync();
        public Task<List<FavoriteSummaryDto>> GetAllFavoritesAsync() => _repo.GetAllFavoritesAsync();
        public Task<List<CommentSummaryDto>> GetAllCommentsAsync() => _repo.GetAllCommentsAsync();
        public Task<List<PlantImageSummaryDto>> GetAllPlantImagesAsync() => _repo.GetAllPlantImagesAsync();
        public Task<List<ReportConfigSummaryDto>> GetAllReportConfigsAsync() => _repo.GetAllReportConfigsAsync();
        public Task<List<AuditLogSummaryDto>> GetAllAuditLogsAsync() => _repo.GetAllAuditLogsAsync();
        public Task<List<SearchHistorySummaryDto>> GetAllSearchHistoryAsync() => _repo.GetAllSearchHistoryAsync();
    }
}