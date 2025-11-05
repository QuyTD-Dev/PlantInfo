using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;
using PlantInfo.Services;

public class PlantService : IPlantService
{
    private readonly IPlantRepository _repo;
    private readonly IWebHostEnvironment _env;
    public PlantService(IPlantRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    public async Task<int> CreateAsync(PinfoPlant plant, IEnumerable<int> categoryIds, IEnumerable<int> tagIds, IEnumerable<int> diseaseIds, IEnumerable<IFormFile> images, IEnumerable<PinfoCareInstruction> careInstructions)
    {
        plant.CreatedAt = DateTime.UtcNow;
        plant.UpdatedAt = DateTime.UtcNow;

        // Attach related entities by key
        plant.Categories = await _repo.GetCategoriesByIdsAsync(categoryIds);
        plant.Tags = await _repo.GetTagsByIdsAsync(tagIds);
        plant.Diseases = await _repo.GetDiseasesByIdsAsync(diseaseIds);

        // Care instructions
        foreach (var ci in careInstructions)
        {
            plant.PinfoCareInstructions.Add(ci);
        }

        await _repo.AddAsync(plant);

        // Images
        foreach (var file in images)
        {
            var img = await SaveImageAsync(file, plant.PlantId);
            plant.PinfoPlantImages.Add(img);
        }
        await _repo.SaveAsync();
        return plant.PlantId;
    }


    public async Task<bool> UpdateAsync(PinfoPlant plant, IEnumerable<int> categoryIds, IEnumerable<int> tagIds, IEnumerable<int> diseaseIds, IEnumerable<IFormFile> newImages, IEnumerable<int> removeImageIds, IEnumerable<PinfoCareInstruction> careInstructions, IEnumerable<int> removeCareInstructionIds)
    {
        var existing = await _repo.GetByIdAsync(plant.PlantId);
        if (existing == null) return false;

        existing.ScientificName = plant.ScientificName;
        existing.CommonName = plant.CommonName;
        existing.Description = plant.Description;
        existing.Origin = plant.Origin;
        existing.TooltipText = plant.TooltipText;
        existing.IsActive = plant.IsActive;
        existing.GrowthTypeId = plant.GrowthTypeId;
        existing.Taxonomy = plant.Taxonomy;
        existing.UpdatedAt = DateTime.UtcNow;

        // Sync many-to-many
        existing.Categories = await _repo.GetCategoriesByIdsAsync(categoryIds);
        existing.Tags = await _repo.GetTagsByIdsAsync(tagIds);
        existing.Diseases = await _repo.GetDiseasesByIdsAsync(diseaseIds);

        // Remove images
        var imgsToRemove = await _repo.GetImageByIdsAsync(removeImageIds);
        foreach (var img in imgsToRemove)
        {
            DeletePhysicalFile(img.FilePath);
            existing.PinfoPlantImages.Remove(img);
        }

        // Add new images
        foreach (var file in newImages)
        {
            var img = await SaveImageAsync(file, existing.PlantId);
            existing.PinfoPlantImages.Add(img);
        }

        // Remove care instructions
        var ciToRemove = await _repo.GetCareInstructionIdsAsync(removeCareInstructionIds);
        await _repo.RemoveRangeAsync(ciToRemove);

        // Upsert care instructions
        foreach (var ci in careInstructions)
        {
            if (ci.InstructionId == 0)
            {
                existing.PinfoCareInstructions.Add(ci);
            }
            else
            {
                var existingCi = await _repo.GetCareInstructionByIdAsync(ci.InstructionId);
                if (existingCi != null)
                {
                    existingCi.Content = ci.Content;
                    existingCi.CreatedAt = ci.CreatedAt;
                }
            }
        }

        await _repo.SaveAsync();
        return true;
    }


    public async Task<bool> DeleteAsync(int plantId)
    {
        var plant = await _repo.GetByIdAsync(plantId);
        if (plant == null) return false;

        foreach (var img in plant.PinfoPlantImages)
        {
            DeletePhysicalFile(img.FilePath);
        }

        _repo.Remove(plant);
        await _repo.SaveAsync();
        return true;
    }

    private async Task<PinfoPlantImage> SaveImageAsync(IFormFile file, int plantId)
    {
        var dir = Path.Combine(_env.WebRootPath, "uploads", "plants", plantId.ToString());
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(dir, fileName);
        await using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);
        return new PinfoPlantImage
        {
            PlantId = plantId,
            FilePath = $"/uploads/plants/{plantId}/{fileName}",
            FileName = file.FileName,
            FileType = file.ContentType,
            FileSize = (int)file.Length,
            UploadedAt = DateTime.UtcNow
        };
    }

    private void DeletePhysicalFile(string? webPath)
    {
        if (string.IsNullOrEmpty(webPath)) return;
        var fullPath = Path.Combine(_env.WebRootPath, webPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath)) File.Delete(fullPath);
    }


    public Task<PinfoPlant?> GetByIdAsync(int plantId) => _repo.GetByIdAsync(plantId);
    public Task<List<PinfoPlant>> GetAllPlantsAsync() => _repo.GetAllPlantsAsync();
    public Task<List<PinfoGrowthType>> GetGrowthTypesAsync() => _repo.GetGrowthTypesAsync();
    public Task<List<PinfoCategory>> GetCategoriesAsync() => _repo.GetCategoriesAsync();
    public Task<List<PinfoTag>> GetTagsAsync() => _repo.GetTagsAsync();
    public Task<List<PinfoDisease>> GetDiseasesAsync() => _repo.GetDiseasesAsync();
    public Task<List<PinfoUser>> GetUsersAsync() => _repo.GetUsersAsync();

    // public Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(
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
    //         int pageSize) =>
    //         _repo.SearchAsync(scientificName, commonName, family, origin, genus, species, growthTypeId, isActive, createdBy, createdFrom, createdTo, categoryId, selectedTagIds, selectedDiseaseIds, page, pageSize);

    public Task<(List<PinfoPlant> Items, int TotalCount)> SearchAsync(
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
            int pageSize) =>
            _repo.SearchAsync(scientificName, commonName, family, origin, genus, species, growthTypeId, isActive, createdBy, createdFrom, createdTo, categoryId, selectedTagIds, selectedDiseaseIds, page, pageSize);
}
