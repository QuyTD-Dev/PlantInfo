namespace PlantInfo.Services
{
    public interface IAiCareService
    {
        Task<string> GetAiCareAdviceAsync(string plantName, string userQuestion);
    }
}