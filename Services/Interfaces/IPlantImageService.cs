// Services/IPlantImageService.cs
using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface IPlantImageService
    {
        Task<List<PinfoPlantImage>> GetImagesByPlantIdAsync(int plantId);
        Task<PinfoPlantImage?> GetImageAsync(int imageId);
        Task AddImageAsync(PinfoPlantImage image);
        Task DeleteImageAsync(int imageId);
    }
}
