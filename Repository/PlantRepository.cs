using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

public class PlantRepository : IPlantRepository
{
    private readonly MyDbContext _db;
    public PlantRepository(MyDbContext db) => _db = db;

    public Task<PinfoPlant?> GetByIdAsync(int plantId) =>
        _db.PinfoPlants
            .Include(p => p.GrowthType)
            .Include(p => p.Taxonomy)
            .Include(p => p.Categories)
            .Include(p => p.Tags)
            .Include(p => p.Diseases)
            .Include(p => p.PinfoPlantImages)
            .Include(p => p.PinfoCareInstructions)
            .FirstOrDefaultAsync(p => p.PlantId == plantId);

    public Task<List<PinfoGrowthType>> GetGrowthTypesAsync() =>
        _db.PinfoGrowthTypes.OrderBy(gt => gt.Name).ToListAsync();

    public Task<List<PinfoCategory>> GetCategoriesAsync() =>
        _db.PinfoCategories.OrderBy(c => c.Name).ToListAsync();

    public Task<List<PinfoTag>> GetTagsAsync() =>
        _db.PinfoTags.OrderBy(t => t.Name).ToListAsync();

    public Task<List<PinfoDisease>> GetDiseasesAsync() =>
        _db.PinfoDiseases.OrderBy(d => d.Name).ToListAsync();

    public Task<List<PinfoUser>> GetUsersAsync() =>
        _db.PinfoUsers.OrderBy(u => u.NormalizedUserName).ToListAsync();

    public Task<List<PinfoPlant>> GetAllPlantsAsync() =>
        _db.PinfoPlants
        .Include(p => p.PinfoPlantImages)
        .OrderBy(p => p.ScientificName).ToListAsync();

    public async Task AddAsync(PinfoPlant plant)
    {
        _db.PinfoPlants.Add(plant);
        await _db.SaveChangesAsync();
    }

    public async Task SaveAsync() => await _db.SaveChangesAsync();

    public void Remove(PinfoPlant plant) => _db.PinfoPlants.Remove(plant);

    // public async Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(string? scientificName, string? commonName, string? family, string? origin, string? genus, string? species, int? growthTypeId, bool? isActive, int? createdBy, DateTime? createdFrom, DateTime? createdTo, int? categoryId, List<int>? selectedTagIds, List<int>? selectedDiseaseIds, int page, int pageSize)
    // {

    //     page = Math.Max(page, 1);

    //     var q = _db.PinfoPlants
    //         .Include(p => p.Taxonomy)
    //         .Include(p => p.GrowthType)
    //         .Include(p => p.PinfoPlantImages)
    //         .Include(p => p.Categories)
    //         .Include(p => p.Tags)
    //         .Include(p => p.Diseases)
    //         .AsQueryable();

    //     //  Bộ lọc cơ bản
    //     if (!string.IsNullOrWhiteSpace(scientificName))
    //         q = q.Where(p => EF.Functions.ILike(p.ScientificName, $"%{scientificName}%"));

    //     if (!string.IsNullOrWhiteSpace(commonName))
    //         q = q.Where(p => EF.Functions.ILike(p.CommonName!, $"%{commonName}%"));

    //     if (!string.IsNullOrWhiteSpace(family))
    //         q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Family!, $"%{family}%"));

    //     if (!string.IsNullOrWhiteSpace(origin))
    //         q = q.Where(p => EF.Functions.ILike(p.Origin!, $"%{origin}%"));

    //     if (!string.IsNullOrWhiteSpace(genus))
    //         q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Genus!, $"%{genus}%"));

    //     if (!string.IsNullOrWhiteSpace(species))
    //         q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Species!, $"%{species}%"));

    //     if (growthTypeId.HasValue)
    //         q = q.Where(p => p.GrowthTypeId == growthTypeId);

    //     if (isActive.HasValue)
    //         q = q.Where(p => p.IsActive == isActive);

    //     if (createdBy.HasValue)
    //         q = q.Where(p => p.CreatedBy == createdBy.Value);

    //     if (createdFrom.HasValue)
    //         q = q.Where(p => p.CreatedAt >= createdFrom.Value);

    //     if (createdTo.HasValue)
    //         q = q.Where(p => p.CreatedAt <= createdTo.Value);

    //     // Bộ lọc liên kết
    //     if (categoryId.HasValue)
    //         q = q.Where(p => p.Categories.Any(c => c.CategoryId == categoryId));

    //     if (selectedTagIds?.Any() == true)
    //         q = q.Where(p => p.Tags.Any(t => selectedTagIds.Contains(t.TagId)));

    //     if (selectedDiseaseIds?.Any() == true)
    //         q = q.Where(p => p.Diseases.Any(d => selectedDiseaseIds.Contains(d.DiseaseId)));

    //     // Phân trang
    //     var total = await q.CountAsync();
    //     var items = await q.OrderBy(p => p.ScientificName)
    //                        .Skip((page - 1) * pageSize)
    //                        .Take(pageSize)
    //                        .ToListAsync();

    //     return (items, total);
    // }

    public async Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(string? scientificName, string? commonName, string? family, string? origin, string? genus, string? species, int? growthTypeId, bool? isActive, int? createdBy, DateTime? createdFrom, DateTime? createdTo, List<int>? categoryId, List<int>? selectedTagIds, List<int>? selectedDiseaseIds, int page, int pageSize)
    {

        page = Math.Max(page, 1);

        var q = _db.PinfoPlants
            .Include(p => p.Taxonomy)
            .Include(p => p.GrowthType)
            .Include(p => p.PinfoPlantImages)
            .Include(p => p.Categories)
            .Include(p => p.Tags)
            .Include(p => p.Diseases)
            .AsQueryable();

        //  Bộ lọc cơ bản
        if (!string.IsNullOrWhiteSpace(scientificName))
            q = q.Where(p => EF.Functions.ILike(p.ScientificName, $"%{scientificName}%"));

        if (!string.IsNullOrWhiteSpace(commonName))
            q = q.Where(p => EF.Functions.ILike(p.CommonName!, $"%{commonName}%"));

        if (!string.IsNullOrWhiteSpace(family))
            q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Family!, $"%{family}%"));

        if (!string.IsNullOrWhiteSpace(origin))
            q = q.Where(p => EF.Functions.ILike(p.Origin!, $"%{origin}%"));

        if (!string.IsNullOrWhiteSpace(genus))
            q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Genus!, $"%{genus}%"));

        if (!string.IsNullOrWhiteSpace(species))
            q = q.Where(p => p.Taxonomy != null && EF.Functions.ILike(p.Taxonomy.Species!, $"%{species}%"));

        if (growthTypeId.HasValue)
            q = q.Where(p => p.GrowthTypeId == growthTypeId);

        if (isActive.HasValue)
            q = q.Where(p => p.IsActive == isActive);

        if (createdBy.HasValue)
            q = q.Where(p => p.CreatedBy == createdBy.Value);

        if (createdFrom.HasValue)
            q = q.Where(p => p.CreatedAt >= createdFrom.Value);

        if (createdTo.HasValue)
            q = q.Where(p => p.CreatedAt <= createdTo.Value);

        // Bộ lọc liên kết
        if (categoryId?.Any() == true)
            q = q.Where(p => p.Categories.Any(c => categoryId.Contains(c.CategoryId)));

        if (selectedTagIds?.Any() == true)
            q = q.Where(p => p.Tags.Any(t => selectedTagIds.Contains(t.TagId)));

        if (selectedDiseaseIds?.Any() == true)
            q = q.Where(p => p.Diseases.Any(d => selectedDiseaseIds.Contains(d.DiseaseId)));

        // Phân trang
        var total = await q.CountAsync();
        var items = await q.OrderBy(p => p.ScientificName)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync();

        return (items, total);
    }
    public async Task<List<PinfoCategory>> GetCategoriesByIdsAsync(IEnumerable<int> categoryIds)
    {
        return await _db.PinfoCategories
            .Where(c => categoryIds.Contains(c.CategoryId))
            .ToListAsync();
    }

    public async Task<List<PinfoTag>> GetTagsByIdsAsync(IEnumerable<int> tagIds)
    {
        return await _db.PinfoTags
            .Where(t => tagIds.Contains(t.TagId))
            .ToListAsync();
    }

    public async Task<List<PinfoDisease>> GetDiseasesByIdsAsync(IEnumerable<int> diseaseIds)
    {
        return await _db.PinfoDiseases
            .Where(d => diseaseIds.Contains(d.DiseaseId))
            .ToListAsync();
    }

    public async Task<List<PinfoPlantImage>> GetImageByIdsAsync(IEnumerable<int> imageIds)
    {
        return await _db.PinfoPlantImages
            .Where(i => imageIds.Contains(i.ImageId))
            .ToListAsync();
    }

    public async Task<List<PinfoCareInstruction>> GetCareInstructionIdsAsync(IEnumerable<int> CareInstructionIds)
    {
        return await _db.PinfoCareInstructions
            .Where(ci => CareInstructionIds.Contains(ci.InstructionId))
            .ToListAsync();
    }

    public async Task RemoveRangeAsync(IEnumerable<PinfoCareInstruction> careInstructions)
    {
        _db.PinfoCareInstructions.RemoveRange(careInstructions);
        await _db.SaveChangesAsync();
    }

    public async Task<PinfoCareInstruction?> GetCareInstructionByIdAsync(int instructionId)
    {
        return await _db.PinfoCareInstructions
            .FirstOrDefaultAsync(x => x.InstructionId == instructionId);
    }

      public Task<PinfoPlant?> GetByCommonNameAsync(string name)
        => _db.PinfoPlants.FirstOrDefaultAsync(p => p.CommonName == name);

    public Task<List<PinfoPlant>> GetByCreatedDateAsync(DateTime date)
        => _db.PinfoPlants.Where(p => p.CreatedAt.Date == date.Date).ToListAsync();
}
