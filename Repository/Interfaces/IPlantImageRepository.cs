// Repositories/IPlantImageRepository.cs
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPlantImageRepository
    {
        Task<List<PinfoPlantImage>> GetImagesByPlantIdAsync(int plantId);
        Task<PinfoPlantImage?> GetByIdAsync(int imageId);
        Task AddAsync(PinfoPlantImage image);
        Task DeleteAsync(int imageId);
    }
}
