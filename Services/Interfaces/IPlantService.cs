using PlantInfo.Models; // namespace chứa các model Pinfo*

namespace PlantInfo.Services
{
    public interface IPlantService
    {
        Task<int> CreateAsync(PinfoPlant plant, IEnumerable<int> categoryIds, IEnumerable<int> tagIds, IEnumerable<int> diseaseIds, IEnumerable<IFormFile> images, IEnumerable<PinfoCareInstruction> careInstructions);
        Task<bool> UpdateAsync(PinfoPlant plant, IEnumerable<int> categoryIds, IEnumerable<int> tagIds, IEnumerable<int> diseaseIds, IEnumerable<IFormFile> newImages, IEnumerable<int> removeImageIds, IEnumerable<PinfoCareInstruction> careInstructions, IEnumerable<int> removeCareInstructionIds);
        Task<bool> DeleteAsync(int plantId);
        Task<PinfoPlant?> GetByIdAsync(int plantId);
        Task<List<PinfoGrowthType>> GetGrowthTypesAsync();
        Task<List<PinfoCategory>> GetCategoriesAsync();
        Task<List<PinfoTag>> GetTagsAsync();
        Task<List<PinfoDisease>> GetDiseasesAsync();
        Task<List<PinfoUser>> GetUsersAsync();
        Task<List<PinfoPlant>> GetAllPlantsAsync();
        // Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(
        //         string? scientificName,
        //         string? commonName,
        //         string? family,
        //         string? origin,
        //         string? genus,
        //         string? species,
        //         int? growthTypeId,
        //         bool? isActive,
        //         int? createdBy,
        //         DateTime? createdFrom,
        //         DateTime? createdTo,
        //         int? categoryId,
        //         List<int>? selectedTagIds,
        //         List<int>? selectedDiseaseIds,
        //         int page,
        //         int pageSize);

        Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(
                string? scientificName,
                string? commonName,
                string? family,
                string? origin,
                string? genus,
                string? species,
                int? growthTypeId,
                bool? isActive,
                int? createdBy,
                DateTime? createdFrom,
                DateTime? createdTo,
                List<int>? categoryId,
                List<int>? selectedTagIds,
                List<int>? selectedDiseaseIds,
                int page,
                int pageSize);
    }
}


