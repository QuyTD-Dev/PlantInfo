using PlantInfo.Models;

public interface IFavoriteRepository
{
    Task<List<PinfoPlant>> GetFavoritesByUserAsync(int enduserId);
    Task<bool> AddFavoriteAsync(int userId, int plantId);
    Task<int> CountFavoritesAsync(int plantId);
    Task<bool> IsFavoriteAsync(int userId, int plantId);
}