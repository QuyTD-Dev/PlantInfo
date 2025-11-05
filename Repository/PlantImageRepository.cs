// Repositories/PlantImageRepository.cs
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public class PlantImageRepository : IPlantImageRepository
    {
        private readonly MyDbContext _context;

        public PlantImageRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<PinfoPlantImage>> GetImagesByPlantIdAsync(int plantId)
        {
            return await _context.PinfoPlantImages
                .Where(img => img.PlantId == plantId)
                .ToListAsync();
        }

        public async Task<PinfoPlantImage?> GetByIdAsync(int imageId)
        {
            return await _context.PinfoPlantImages
                .FirstOrDefaultAsync(i => i.ImageId == imageId);
        }

        public async Task AddAsync(PinfoPlantImage image)
        {
            _context.PinfoPlantImages.Add(image);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int imageId)
        {
            var img = await _context.PinfoPlantImages.FindAsync(imageId);
            if (img != null)
            {
                _context.PinfoPlantImages.Remove(img);
                await _context.SaveChangesAsync();
            }
        }
    }
}
