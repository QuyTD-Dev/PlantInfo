// File: Services/GeminiAnalysisService.cs
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlantInfo.Services
{
    public class GeminiAnalysisService
    {
        // private readonly string _apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";
        
        // private readonly string _modelName = "gemini-2.5-pro";
        private readonly string _modelName = "gemini-2.5-flash";
        private readonly ILogger<GeminiAnalysisService> _logger;
        private readonly IConfiguration _configuration;

        public GeminiAnalysisService(ILogger<GeminiAnalysisService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<string> AnalyzeChartDataAsync(string chartTitle, List<string> labels, List<double> values)
        {
            _logger.LogInformation("--- [SERVICE START] Bắt đầu phân tích AI cho biểu đồ: {ChartTitle}", chartTitle);

            // Xây dựng chuỗi dữ liệu để gửi cho AI
            var dataString = string.Join("\n", labels.Zip(values, (label, value) => $"- {label}: {value}"));

            // Xây dựng prompt chi tiết
            var prompt = $@"
Bạn là một chuyên gia phân tích dữ liệu. Dựa vào dữ liệu từ trang web thông tin cây trồng, hãy đưa ra những nhận xét ngắn gọn, sâu sắc và hữu ích.
Hãy trả lời bằng tiếng Việt.

**Dữ liệu cho biểu đồ '{chartTitle}':**
{dataString}

**Yêu cầu:**
1.  **Tóm tắt chính:** Đưa ra một câu tóm tắt ý nghĩa chính của biểu đồ.
2.  **Điểm nổi bật:** Chỉ ra 1-2 điểm dữ liệu cao nhất hoặc ấn tượng nhất và ý nghĩa của chúng.
3.  **Gợi ý hành động (nếu có):** Dựa trên dữ liệu, đề xuất một hành động có thể thực hiện. Ví dụ: 'Nên viết thêm bài về cây X vì được yêu thích', hoặc 'Cần xem xét tại sao từ khóa Y được tìm nhiều nhưng không có kết quả'.

Hãy trình bày rõ ràng theo các mục trên.";

            var apiKey = _configuration["Gemini:ApiKey"]
             ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={apiKey}";
            var payload = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };

            using var client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");

            try
            {
                _logger.LogInformation("[SERVICE] Đang gửi yêu cầu đến Gemini API...");
                var response = await client.PostAsync(endpoint, content);
                _logger.LogInformation("[SERVICE] Gemini API trả về mã trạng thái: {StatusCode}", response.StatusCode);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("[SERVICE] Lỗi từ Gemini API: {ErrorBody}", errorBody);
                    return "Đã xảy ra lỗi khi phân tích dữ liệu.";
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                var analysisResult = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();
                _logger.LogInformation("[SERVICE] Nhận được kết quả phân tích từ AI thành công.");
                _logger.LogInformation("--- [SERVICE END] ---");
                return analysisResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SERVICE CRASH] Lỗi nghiêm trọng trong GeminiAnalysisService.");
                return "Hệ thống phân tích AI đang gặp sự cố.";
            }
        }
    }
}