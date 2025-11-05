// File: Services/GeminiPlantInfoService.cs

using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System;

namespace PlantInfo.Services
{
    // Lớp này để hứng kết quả JSON từ Gemini
    public class PlantInfoAIResult
    {
        [JsonPropertyName("scientificName")]
        public string ScientificName { get; set; }

        [JsonPropertyName("commonName")]
        public string CommonName { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("origin")]
        public string Origin { get; set; }

        [JsonPropertyName("tooltipText")]
        public string TooltipText { get; set; }

        [JsonPropertyName("kingdom")]
        public string Kingdom { get; set; }

        [JsonPropertyName("phylum")]
        public string Phylum { get; set; }

        [JsonPropertyName("class")]
        public string Class { get; set; }

        [JsonPropertyName("order")]
        public string Order { get; set; }

        [JsonPropertyName("family")]
        public string Family { get; set; }

        [JsonPropertyName("genus")]
        public string Genus { get; set; }

        [JsonPropertyName("species")]
        public string Species { get; set; }

        [JsonPropertyName("careInstructions")]
        public List<string> CareInstructions { get; set; }
    }

    public class GeminiPlantInfoService
    {
        // THAY THẾ BẰNG API KEY CỦA BẠN
        // private readonly string _apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";

        // private readonly string _modelName = "gemini-2.5-pro"; 
        private readonly string _modelName = "gemini-2.5-flash";
        private readonly IConfiguration _configuration;
        private readonly ILogger<GeminiPlantInfoService> _logger;

        public GeminiPlantInfoService(ILogger<GeminiPlantInfoService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<PlantInfoAIResult> GeneratePlantInfoAsync(string plantName)
        {
            _logger.LogInformation("--- [SERVICE START] Bắt đầu sinh dữ liệu cho: {PlantName}", plantName);
            if (string.IsNullOrWhiteSpace(plantName))
            {
                _logger.LogWarning("[SERVICE] Tên cây trống, trả về null.");
                return null;
            }
            var apiKey = _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
             
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={apiKey}";

            var prompt = $@"
Bạn là một chuyên gia về thực vật học. Dựa vào tên cây trồng sau: ""{plantName}"".
Hãy tạo ra một đối tượng JSON chứa các thông tin chi tiết.
Yêu cầu:
1. Trả về DUY NHẤT một khối JSON hợp lệ.
2. KHÔNG sử dụng markdown (ví dụ: ```json).
3. Điền tất cả các trường, nếu không có thông tin thì để trống ("").
4. `careInstructions` phải là một mảng các chuỗi.

Đây là cấu trúc JSON mẫu:
{{
  ""scientificName"": ""Tên khoa học"",
  ""commonName"": ""Tên thường gọi"",
  ""description"": ""Mô tả chi tiết về cây"",
  ""origin"": ""Nguồn gốc xuất xứ"",
  ""tooltipText"": ""Một dòng mô tả ngắn gọn"",
  ""kingdom"": ""Plantae"",
  ""phylum"": ""Phân loại"",
  ""class"": ""Phân loại"",
  ""order"": ""Phân loại"",
  ""family"": ""Phân loại"",
  ""genus"": ""Phân loại"",
  ""species"": ""Phân loại"",
  ""careInstructions"": [""Tưới nước thường xuyên."", ""Để cây ở nơi có ánh sáng gián tiếp."", ""Bón phân mỗi tháng một lần.""]
}}";

            var payload = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };

            using var client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");

            try
            {
                _logger.LogInformation("Đang gửi yêu cầu đến Gemini cho cây: {plantName}", plantName);
                var response = await client.PostAsync(endpoint, content);
                _logger.LogInformation("[SERVICE] Gemini API trả về mã trạng thái: {StatusCode}", response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("[SERVICE] Lỗi từ Gemini API: {ErrorBody}", errorBody);
                    return null;
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                var answer = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                _logger.LogInformation("[SERVICE] Dữ liệu thô từ Gemini: {Answer}", answer);

                // Xử lý nếu Gemini vẫn trả về markdown
                if (answer.Trim().StartsWith("```"))
                {
                    answer = answer.Substring(answer.IndexOf('{'));
                    answer = answer.Substring(0, answer.LastIndexOf('}') + 1);
                    _logger.LogInformation("[SERVICE] Đã làm sạch markdown, JSON còn lại: {CleanedJson}", answer);
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _logger.LogInformation("--- [SERVICE END] Parse JSON thành công ---");
                return JsonSerializer.Deserialize<PlantInfoAIResult>(answer, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SERVICE CRASH] Lỗi nghiêm trọng khi xử lý yêu cầu Gemini.");
                return null;
            }
        }
    }
}