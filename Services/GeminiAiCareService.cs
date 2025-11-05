using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlantInfo.Services
{
    public class GeminiAiCareService : IAiCareService
    {
        private readonly string _apiKey;
        
        // private readonly string _modelName = "gemini-2.5-pro"; 
        private readonly string _modelName = "gemini-2.5-flash";
        private readonly ILogger<GeminiAiCareService> _logger;
        private readonly HttpClient _httpClient;

        // *** PHIÊN BẢN AN TOÀN - Đọc key từ appsettings.json ***
        // Rất khuyến khích bạn dùng cách này
        public GeminiAiCareService(IConfiguration configuration, ILogger<GeminiAiCareService> logger, HttpClient httpClient)
        {
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
            _logger = logger;
            _httpClient = httpClient;
            _logger.LogInformation(">>> GeminiAiCareService đã được khởi tạo (an toàn).");
        }

        public async Task<string> GetAiCareAdviceAsync(string plantName, string userQuestion)
        {
            _logger.LogInformation("--- [AI SERVICE START] --- Bắt đầu quy trình tư vấn cho cây: '{PlantName}'", plantName);
            Console.WriteLine($"[CONSOLE LOG] Bắt đầu tư vấn cho cây: {plantName}");

            // 1. Xây dựng prompt chi tiết
            var prompt = $@"
Bạn là một chuyên gia về thực vật và cây trồng, với phong cách trả lời thân thiện, gần gũi và dễ hiểu.
Người dùng đang cần tư vấn về cây '{plantName}'.

Câu hỏi cụ thể của người dùng là: '{userQuestion}'

**Nhiệm vụ của bạn:**
1.  **Phân tích câu hỏi:** Hiểu rõ vấn đề người dùng đang gặp phải (ví dụ: bệnh tật, sâu hại, điều kiện chăm sóc).
2.  **Trả lời trực tiếp:** Đưa ra câu trả lời thẳng vào vấn đề, cung cấp giải pháp hoặc lời khuyên cụ thể, từng bước nếu cần.
3.  **Giải thích nguyên nhân:** Giải thích ngắn gọn tại sao vấn đề đó lại xảy ra.
4.  **Phòng ngừa:** Đưa ra lời khuyên về cách phòng tránh vấn đề này trong tương lai.
5.  **Giọng văn:** Sử dụng ngôn ngữ tiếng Việt tự nhiên, tích cực và khuyến khích.

Hãy trình bày câu trả lời của bạn một cách rõ ràng và có cấu trúc.
";
            _logger.LogDebug("[AI SERVICE] Đã tạo prompt chi tiết. Độ dài: {Length} ký tự.", prompt.Length);
            Console.WriteLine("[CONSOLE LOG] Đã tạo prompt.");

            // 2. Chuẩn bị yêu cầu gửi đến API
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";
            var payload = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            _logger.LogInformation("[AI SERVICE] Chuẩn bị gửi yêu cầu đến endpoint: {Endpoint}", endpoint.Split('?')[0]);
            Console.WriteLine("[CONSOLE LOG] Chuẩn bị gửi yêu cầu đến API...");

            try
            {
                // 3. Gửi yêu cầu và nhận phản hồi
                var response = await _httpClient.PostAsync(endpoint, content);

                _logger.LogInformation("[AI SERVICE] API đã phản hồi với mã trạng thái: {StatusCode} ({ReasonPhrase})", (int)response.StatusCode, response.ReasonPhrase);
                Console.WriteLine($"[CONSOLE LOG] API response status: {(int)response.StatusCode}");

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("[AI SERVICE] Lỗi từ Gemini API. Phản hồi: {ErrorBody}", responseBody);
                    Console.WriteLine($"[CONSOLE LOG] LỖI API: {responseBody}");
                    return "Rất tiếc, chuyên gia AI hiện không thể kết nối. Vui lòng thử lại sau.";
                }

                _logger.LogTrace("[AI SERVICE] Toàn bộ JSON phản hồi từ API: {ResponseBody}", responseBody); // LogTrace chỉ hiện ở level debug cao nhất

                // 4. Phân tích JSON để lấy kết quả
                using var doc = JsonDocument.Parse(responseBody);
                JsonElement candidates;
                if (!doc.RootElement.TryGetProperty("candidates", out candidates) || candidates.GetArrayLength() == 0)
                {
                    _logger.LogWarning("[AI SERVICE] Phản hồi từ API không chứa 'candidates'. Phản hồi: {ResponseBody}", responseBody);
                    Console.WriteLine("[CONSOLE LOG] Phản hồi không hợp lệ, không có 'candidates'.");
                    return "AI đã phản hồi nhưng nội dung không hợp lệ. Vui lòng thử lại với câu hỏi khác.";
                }

                var adviceResult = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                _logger.LogInformation("[AI SERVICE] Đã phân tích thành công và trích xuất lời khuyên từ AI.");
                Console.WriteLine("[CONSOLE LOG] Phân tích JSON thành công.");
                _logger.LogInformation("--- [AI SERVICE END] --- Hoàn tất quy trình tư vấn.");
                Console.WriteLine("[CONSOLE LOG] Hoàn tất.");

                return adviceResult ?? "Không nhận được phản hồi hợp lệ từ AI.";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "[AI SERVICE CRASH] Lỗi kết nối mạng khi gọi Gemini API.");
                Console.WriteLine($"[CONSOLE LOG] LỖI MẠNG: {ex.Message}");
                return "Hệ thống AI đang gặp sự cố kết nối mạng. Vui lòng kiểm tra lại đường truyền và thử lại sau.";
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "[AI SERVICE CRASH] Lỗi khi phân tích JSON từ Gemini API.");
                Console.WriteLine($"[CONSOLE LOG] LỖI JSON: {ex.Message}");
                return "AI đã phản hồi nhưng định dạng dữ liệu bị lỗi. Vui lòng thử lại.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AI SERVICE CRASH] Lỗi không xác định trong GeminiAiCareService.");
                Console.WriteLine($"[CONSOLE LOG] LỖI KHÔNG XÁC ĐỊNH: {ex.Message}");
                return "Đã có lỗi hệ thống xảy ra với chuyên gia AI. Chúng tôi đang khắc phục.";
            }
        }
    }
}