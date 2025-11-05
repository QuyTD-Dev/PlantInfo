
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Models;
using PlantInfo.Services;
using System.Text;
using System.Text.Json;

namespace PlantInfo.Pages.Enduser.Game;

public class PlantMatch : PageModel
{
    private readonly IPlantService _plantService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PlantMatch> _logger;

    public PlantMatch(IPlantService plantService, IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<PlantMatch> logger)
    {
        _plantService = plantService;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public class GameRoundViewModel
    {
        public string ImageUrl { get; set; } = string.Empty;
        public List<GameOption> Options { get; set; } = new();
        public int CorrectOptionId { get; set; }
        public string FunFact { get; set; } = string.Empty;
    }

    public class GameOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnGetNewRoundAsync()
    {
        _logger.LogInformation("===== Bắt đầu tạo vòng chơi mới =====");
        try
        {
            var allPlants = await _plantService.GetAllPlantsAsync();
            _logger.LogInformation("Đã lấy được {Count} cây từ service.", allPlants.Count());

            var validPlants = allPlants
                .Where(p => !string.IsNullOrEmpty(p.CommonName) && p.PinfoPlantImages != null && p.PinfoPlantImages.Any())
                .ToList();
            _logger.LogInformation("Tìm thấy {Count} cây hợp lệ để chơi.", validPlants.Count);

            if (validPlants.Count < 4)
            {
                _logger.LogWarning("Không đủ dữ liệu cây trồng (cần 4, có {Count}). Trả về lỗi.", validPlants.Count);
                return BadRequest(new { message = "Không đủ dữ liệu cây trồng để bắt đầu trò chơi. Cần ít nhất 4 cây có tên và hình ảnh." });
            }

            var randomPlants = validPlants.OrderBy(x => Guid.NewGuid()).Take(4).ToList();
            var targetPlant = randomPlants.First();
            var otherPlants = randomPlants.Skip(1).ToList();
            _logger.LogInformation("Cây đáp án được chọn: {PlantName} (ID: {PlantId})", targetPlant.CommonName, targetPlant.PlantId);

            var distractors = await GetSmartDistractorsFromGemini(targetPlant, otherPlants);
            var funFact = await GetFunFactFromGemini(targetPlant);

            var options = new List<GameOption>
            {
                new() { Id = targetPlant.PlantId, Name = targetPlant.CommonName! }
            };
            options.AddRange(distractors.Select(p => new GameOption { Id = p.PlantId, Name = p.CommonName! }));

            var shuffledOptions = options.OrderBy(x => Guid.NewGuid()).ToList();

            var viewModel = new GameRoundViewModel
            {
                ImageUrl = targetPlant.PinfoPlantImages!.First().FilePath!,
                Options = shuffledOptions,
                CorrectOptionId = targetPlant.PlantId,
                FunFact = funFact
            };

            _logger.LogInformation("Tạo vòng chơi thành công cho cây '{PlantName}'. Sẵn sàng gửi về client.", targetPlant.CommonName);
            return new JsonResult(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi nghiêm trọng khi tạo vòng chơi mới.");
            return new ObjectResult(new { message = "Đã xảy ra lỗi máy chủ. Không thể tạo vòng chơi." }) { StatusCode = 500 };
        }
    }

    private async Task<List<PinfoPlant>> GetSmartDistractorsFromGemini(PinfoPlant target, List<PinfoPlant> choices)
    {
        _logger.LogInformation("Bắt đầu lấy lựa chọn gây nhiễu từ Gemini.");
        var apiKey = _configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("Gemini API Key chưa được cấu hình. Sử dụng 3 lựa chọn ngẫu nhiên làm fallback.");
            return choices.Take(3).ToList();
        }

        string choiceNames = string.Join(", ", choices.Select(p => p.CommonName));
        string prompt = $"Bạn là chuyên gia thực vật học. Tôi đang tạo một câu đố trắc nghiệm. Đáp án đúng là '{target.CommonName}'. Từ danh sách sau đây: [{choiceNames}], hãy chọn ra chính xác 3 cây có hình dáng, họ, hoặc đặc điểm dễ gây nhầm lẫn nhất với '{target.CommonName}'. Chỉ trả về tên của 3 cây đó, mỗi tên trên một dòng, không có bất kỳ ký tự nào khác như gạch đầu dòng hay số thứ tự.";

        _logger.LogInformation("Prompt gửi đến Gemini (Distractors): {Prompt}", prompt);

        try
        {
            var geminiNames = await CallGeminiApi(prompt, apiKey);
            if (geminiNames != null && geminiNames.Any())
            {
                _logger.LogInformation("Gemini trả về các tên (Distractors): {Names}", string.Join(", ", geminiNames));
                var smartChoices = choices.Where(p => geminiNames.Contains(p.CommonName)).Take(3).ToList();
                if (smartChoices.Count == 3)
                {
                    _logger.LogInformation("Đã tìm thấy 3 lựa chọn thông minh từ Gemini.");
                    return smartChoices;
                }
                _logger.LogWarning("Gemini trả về tên không khớp hoặc không đủ 3. Sử dụng fallback.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Gọi API Gemini để lấy distractors thất bại. Sử dụng fallback.");
        }

        return choices.Take(3).ToList();
    }

    private async Task<string> GetFunFactFromGemini(PinfoPlant target)
    {
        _logger.LogInformation("Bắt đầu lấy Fun Fact từ Gemini cho cây '{PlantName}'.", target.CommonName);
        var apiKey = _configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("Gemini API Key chưa được cấu hình. Sử dụng fun fact mặc định.");
            return $"Đây là cây {target.CommonName}.";
        }

        string prompt = $"Hãy cho tôi một 'fun fact' (sự thật thú vị) thật ngắn gọn, chỉ trong một câu, về cây '{target.CommonName}'.";
        _logger.LogInformation("Prompt gửi đến Gemini (Fun Fact): {Prompt}", prompt);

        try
        {
            var funFacts = await CallGeminiApi(prompt, apiKey);
            var result = funFacts?.FirstOrDefault() ?? $"Đây là cây {target.CommonName}.";
            _logger.LogInformation("Gemini trả về Fun Fact: {Fact}", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Gọi API Gemini để lấy fun fact thất bại. Sử dụng fallback.");
            return $"Đây là cây {target.CommonName}.";
        }
    }

    private async Task<List<string>?> CallGeminiApi(string prompt, string apiKey)
    {
        // Sửa lại tên model thành phiên bản ổn định và phổ biến
        var modelName = "gemini-2.5-flash";
        var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";
        var client = _httpClientFactory.CreateClient();

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(endpoint, content);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Gọi Gemini API thất bại. Status Code: {StatusCode}, Response: {Response}", response.StatusCode, await response.Content.ReadAsStringAsync());
            return null;
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(jsonResponse);
        var text = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

        return text?.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
    }
}