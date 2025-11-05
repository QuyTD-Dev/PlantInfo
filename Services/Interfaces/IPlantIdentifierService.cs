using System.Threading.Tasks;

namespace PlantInfo.Services
{
    public interface IPlantIdentifierService
    {
        Task<string> IdentifyPlantAsync(byte[] imageData, string mimeType);

        Task<string> SuggestPlantsFromDescriptionAsync(string description);
    }
}