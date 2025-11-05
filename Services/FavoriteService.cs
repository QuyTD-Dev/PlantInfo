using PlantInfo.Models;

public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _repo;
    public FavoriteService(IFavoriteRepository repo) => _repo = repo;

    public Task<List<PinfoPlant>> GetUserFavoritesAsync(int enduserId)
        => _repo.GetFavoritesByUserAsync(enduserId);

    public Task<bool> AddFavoriteAsync(int userId, int plantId) => _repo.AddFavoriteAsync(userId, plantId);
    public Task<int> CountFavoritesAsync(int plantId) => _repo.CountFavoritesAsync(plantId);
    public Task<bool> IsFavoriteAsync(int userId, int plantId) => _repo.IsFavoriteAsync(userId, plantId);
}