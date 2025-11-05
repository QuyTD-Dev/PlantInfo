using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Markdig;

namespace PlantInfo.Services
{
    public class GeminiPlantIdentifierService : IPlantIdentifierService
    {
        private readonly string _apiKey;
        // Model này hỗ trợ cả text và image

        // private readonly string _modelName = "gemini-2.5-pro";
         private readonly string _modelName = "gemini-2.5-flash";
        private readonly ILogger<GeminiPlantIdentifierService> _logger;
        private readonly HttpClient _httpClient;

        public GeminiPlantIdentifierService(IConfiguration configuration, ILogger<GeminiPlantIdentifierService> logger, HttpClient httpClient)
        {
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
            _logger = logger;
            _httpClient = httpClient;
            _logger.LogInformation(">>> GeminiPlantIdentifierService đã được khởi tạo.");
        }

        public async Task<string> IdentifyPlantAsync(byte[] imageData, string mimeType)
        {
            _logger.LogInformation("--- [IDENTIFY SERVICE START] --- Bắt đầu nhận dạng cây từ hình ảnh.");
            Console.WriteLine("[CONSOLE LOG] Bắt đầu nhận dạng cây từ hình ảnh.");

            // 1. Chuyển đổi dữ liệu ảnh sang Base64
            var base64Image = Convert.ToBase64String(imageData);
            _logger.LogInformation("[IDENTIFY SERVICE] Đã chuyển đổi ảnh sang Base64. Kích thước: {Size} bytes.", imageData.Length);
            Console.WriteLine($"[CONSOLE LOG] Chuyển ảnh sang Base64 thành công.");

            // 2. Xây dựng prompt và payload cho API (đây là phần khác biệt)
            var prompt = @"Bạn là một nhà thực vật học chuyên nghiệp. Dựa vào hình ảnh được cung cấp, hãy:
1.  **Nhận dạng chính xác tên cây:** Cung cấp cả tên thông thường và tên khoa học.
2.  **Mô tả ngắn gọn:** Đưa ra vài dòng mô tả về đặc điểm nổi bật của cây (hình dáng, lá, hoa).
3.  **Lưu ý chăm sóc cơ bản:** Đề cập ngắn gọn về nhu cầu ánh sáng, nước và đất của cây.
Hãy trình bày kết quả một cách rõ ràng, có cấu trúc.";

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";

            // Payload cho multimodal input: gồm text và image data
            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt },
                            new { inline_data = new { mime_type = mimeType, data = base64Image } }
                        }
                    }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            _logger.LogInformation("[IDENTIFY SERVICE] Chuẩn bị gửi yêu cầu nhận dạng đến API.");
            Console.WriteLine("[CONSOLE LOG] Chuẩn bị gửi yêu cầu nhận dạng...");

            try
            {
                var response = await _httpClient.PostAsync(endpoint, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("[IDENTIFY SERVICE] API phản hồi với mã trạng thái: {StatusCode}", (int)response.StatusCode);
                Console.WriteLine($"[CONSOLE LOG] API response status: {(int)response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("[IDENTIFY SERVICE] Lỗi từ Gemini API: {ErrorBody}", responseBody);
                    Console.WriteLine($"[CONSOLE LOG] LỖI API: {responseBody}");
                    return "Không thể nhận dạng cây vào lúc này. Phản hồi từ AI có lỗi.";
                }

                using var doc = JsonDocument.Parse(responseBody);
                var markdownResult = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                _logger.LogInformation("[IDENTIFY SERVICE] Nhận dạng thành công.");
                Console.WriteLine("[CONSOLE LOG] Nhận dạng thành công.");
                _logger.LogInformation("--- [IDENTIFY SERVICE END] ---");

                // Chuyển đổi chuỗi Markdown vừa nhận được sang HTML
                var htmlResult = Markdown.ToHtml(markdownResult ?? string.Empty);

                return htmlResult ?? "AI đã phản hồi nhưng không có nội dung.";
                //analysisResult
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[IDENTIFY SERVICE CRASH] Lỗi nghiêm trọng trong GeminiPlantIdentifierService.");
                Console.WriteLine($"[CONSOLE LOG] LỖI HỆ THỐNG: {ex.Message}");
                return "Hệ thống AI đang gặp sự cố. Vui lòng thử lại sau.";
            }
        }

        // Thêm vào file GeminiPlantIdentifierService.cs của bạn

        // ... (giữ nguyên code cũ của class)

        public async Task<string> SuggestPlantsFromDescriptionAsync(string description)
        {
            _logger.LogInformation("--- Bắt đầu tìm cây theo mô tả ---");

            // 1. Prompt Engineering: Đây là phần quan trọng nhất.
            // Chúng ta ra lệnh cho AI đóng vai chuyên gia và trả về kết quả có cấu trúc.
            var prompt = $@"Bạn là một chuyên gia thực vật học. Dựa trên mô tả của người dùng, hãy đề xuất một danh sách tối đa 5 loại cây phù hợp nhất.
Với mỗi loại cây, hãy cung cấp:
1.  **Tên thông thường (in đậm)** và tên khoa học (in nghiêng).
2.  **Lý do phù hợp:** Một câu ngắn giải thích tại sao cây này khớp với mô tả.

Nếu mô tả quá chung chung hoặc không rõ ràng, hãy lịch sự yêu cầu người dùng cung cấp thêm chi tiết.
Hãy trình bày toàn bộ kết quả bằng tiếng Việt theo định dạng Markdown.

**Mô tả của người dùng:** ""{description}""";

            // 2. Chọn Model và Endpoint
      
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";

            // 3. Tạo Payload (chỉ chứa text)
            var payload = new
            {
                contents = new[]
                {
            new { parts = new[] { new { text = prompt } } }
        }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            _logger.LogInformation("Gửi yêu cầu tìm kiếm theo mô tả đến Gemini API.");

            try
            {
                var response = await _httpClient.PostAsync(endpoint, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Lỗi từ Gemini API khi tìm theo mô tả: {ErrorBody}", responseBody);
                    return "<div class='alert alert-danger'>Hệ thống AI gặp lỗi khi xử lý yêu cầu của bạn.</div>";
                }

                using var doc = JsonDocument.Parse(responseBody);
                var markdownResult = doc.RootElement
                    .GetProperty("candidates").EnumerateArray().First()
                    .GetProperty("content")
                    .GetProperty("parts").EnumerateArray().First()
                    .GetProperty("text")
                    .GetString();

                // Dùng Markdig để chuyển sang HTML
                var htmlResult = Markdown.ToHtml(markdownResult ?? string.Empty);

                _logger.LogInformation("--- Tìm kiếm theo mô tả thành công ---");
                return htmlResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tìm cây theo mô tả.");
                return "<div class='alert alert-danger'>Hệ thống đang gặp sự cố. Vui lòng thử lại sau.</div>";
            }
        }
    }
}