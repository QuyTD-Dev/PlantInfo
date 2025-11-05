// Services/PlantImageService.cs
using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class PlantImageService : IPlantImageService
    {
        private readonly IPlantImageRepository _repo;

        public PlantImageService(IPlantImageRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<PinfoPlantImage>> GetImagesByPlantIdAsync(int plantId)
        {
            return await _repo.GetImagesByPlantIdAsync(plantId);
        }

        public async Task<PinfoPlantImage?> GetImageAsync(int imageId)
        {
            return await _repo.GetByIdAsync(imageId);
        }

        public async Task AddImageAsync(PinfoPlantImage image)
        {
            await _repo.AddAsync(image);
        }

        public async Task DeleteImageAsync(int imageId)
        {
            await _repo.DeleteAsync(imageId);
        }
    }
}
