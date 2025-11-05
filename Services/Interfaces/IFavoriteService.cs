using PlantInfo.Models;
public interface IFavoriteService
{
    Task<List<PinfoPlant>> GetUserFavoritesAsync(int enduserId);
    Task<bool> AddFavoriteAsync(int userId, int plantId);
    Task<int> CountFavoritesAsync(int plantId);
    Task<bool> IsFavoriteAsync(int userId, int plantId);
}