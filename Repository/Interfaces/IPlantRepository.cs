using PlantInfo.Models;

public interface IPlantRepository
{
    Task<PinfoPlant?> GetByIdAsync(int plantId);
    Task<List<PinfoGrowthType>> GetGrowthTypesAsync();
    Task<List<PinfoCategory>> GetCategoriesAsync();
    Task<List<PinfoTag>> GetTagsAsync();
    Task<List<PinfoDisease>> GetDiseasesAsync();
    Task<List<PinfoUser>> GetUsersAsync();
    Task<List<PinfoPlant>> GetAllPlantsAsync();
    // Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(string? scientificName,
    //             string? commonName,
    //             string? family,
    //             string? origin,
    //             string? genus,
    //             string? species,
    //             int? growthTypeId,
    //             bool? isActive,
    //             int? createdBy,
    //             DateTime? createdFrom,
    //             DateTime? createdTo,
    //             int? categoryId,
    //             List<int>? selectedTagIds,
    //             List<int>? selectedDiseaseIds,
    //             int page,
    //             int pageSize);

    Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(string? scientificName,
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
    Task AddAsync(PinfoPlant plant);
    Task SaveAsync();
    void Remove(PinfoPlant plant);

    Task RemoveRangeAsync(IEnumerable<PinfoCareInstruction> careInstructions);
    Task<List<PinfoCategory>> GetCategoriesByIdsAsync(IEnumerable<int> categoryIds);
    Task<List<PinfoTag>> GetTagsByIdsAsync(IEnumerable<int> tagIds);
    Task<List<PinfoDisease>> GetDiseasesByIdsAsync(IEnumerable<int> diseaseIds);
    Task<List<PinfoPlantImage>> GetImageByIdsAsync(IEnumerable<int> imageIds);
    Task<List<PinfoCareInstruction>> GetCareInstructionIdsAsync(IEnumerable<int> CareInstructionIds);
    Task<PinfoCareInstruction?> GetCareInstructionByIdAsync(int instructionId);
    Task<PinfoPlant?> GetByCommonNameAsync(string name);
    Task<List<PinfoPlant>> GetByCreatedDateAsync(DateTime date);
}
