using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace PlantInfo.Pages.Enduser.AI
{
    /// <summary>
    /// Kết quả kiểm duyệt bình luận
    /// </summary>
    public class ModerationResult
    {
        public bool safe { get; set; }
        public List<string> reasons { get; set; }
        public string suggestion { get; set; }
    }

    /// <summary>
    /// Dịch vụ kiểm duyệt bình luận bằng AI Google với logger
    /// </summary>
    public class CommentModerationService
    {
        // private readonly string _apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";
        private readonly string _modelName = "gemini-2.5-pro";
        private readonly ILogger<CommentModerationService> _logger;
        private readonly IConfiguration _configuration;
        public CommentModerationService(ILogger<CommentModerationService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Kiểm duyệt bình luận qua Google Generative Language API
        /// </summary>
        public async Task<ModerationResult> ModerateAsync(string comment)
        {
            var _apiKey = _configuration["Gemini:ApiKey"]
                     ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";

            var prompt = $@"
Bạn là AI kiểm duyệt nội dung. Hãy kiểm tra bình luận sau:
""{comment}""
Chỉ trả về duy nhất một đoạn JSON đúng chuẩn, không có ký tự thừa bên ngoài.
{{
  ""safe"": true/false,
  ""reasons"": [ ... ],
  ""suggestion"": ""...""
}}
Nếu bình luận có vấn đề về spam, quấy rối, ngôn ngữ không phù hợp, hãy ghi rõ lý do. Nếu an toàn, safe=true.
";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using var http = new HttpClient();

            _logger.LogInformation("Gửi bình luận kiểm duyệt: {Comment}", comment);
            _logger.LogDebug("Payload: {Payload}", JsonSerializer.Serialize(payload));

            var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
            HttpResponseMessage response = null;
            try
            {
                response = await http.PostAsync(endpoint, content);
                _logger.LogInformation("Đã gửi request đến Google API. Status: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gửi request đến Google API");
                return new ModerationResult
                {
                    safe = false,
                    reasons = new List<string> { "Lỗi khi gửi request đến Google API." },
                    suggestion = "Vui lòng thử lại sau hoặc liên hệ quản trị viên."
                };
            }

            var json = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("Dữ liệu trả về từ API: {Json}", json);

            string answer = null;
            try
            {
                using var doc = JsonDocument.Parse(json);
                answer = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();
                _logger.LogDebug("Nội dung kiểm duyệt: {Answer}", answer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trích xuất answer từ JSON API");
                return new ModerationResult
                {
                    safe = false,
                    reasons = new List<string> { "Không trích xuất được dữ liệu từ API." },
                    suggestion = "Vui lòng thử lại sau hoặc liên hệ quản trị viên."
                };
            }

            // --- SỬA ĐỂ XỬ LÝ CODE BLOCK ---
            if (!string.IsNullOrWhiteSpace(answer))
            {
                var trimmed = answer.TrimStart();
                if (trimmed.StartsWith("```"))
                {
                    int firstCurly = answer.IndexOf("{");
                    int lastCurly = answer.LastIndexOf("}");
                    if (firstCurly >= 0 && lastCurly > firstCurly)
                    {
                        answer = answer.Substring(firstCurly, lastCurly - firstCurly + 1);
                        _logger.LogDebug("Đã loại bỏ code block, còn lại: {CleanedAnswer}", answer);
                    }
                }
            }
            // --- KẾT THÚC SỬA ĐỂ XỬ LÝ CODE BLOCK ---

            if (string.IsNullOrWhiteSpace(answer) || !answer.TrimStart().StartsWith("{"))
            {
                _logger.LogWarning("Dữ liệu kiểm duyệt không hợp lệ: {Answer}", answer);
                return new ModerationResult
                {
                    safe = false,
                    reasons = new List<string> { "Hệ thống kiểm duyệt AI trả về dữ liệu không hợp lệ hoặc gặp lỗi." },
                    suggestion = "Vui lòng thử lại sau hoặc liên hệ quản trị viên."
                };
            }

            try
            {
                var result = JsonSerializer.Deserialize<ModerationResult>(answer);
                if (result == null)
                {
                    _logger.LogWarning("Kết quả kiểm duyệt bị null sau khi parse.");
                    return new ModerationResult
                    {
                        safe = false,
                        reasons = new List<string> { "Không thể xử lý dữ liệu kiểm duyệt từ AI." },
                        suggestion = "Vui lòng thử lại sau hoặc liên hệ quản trị viên."
                    };
                }
                _logger.LogInformation("Kiểm duyệt xong, safe={Safe}", result.safe);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi parse kết quả kiểm duyệt từ AI");
                return new ModerationResult
                {
                    safe = false,
                    reasons = new List<string> { "Dữ liệu kiểm duyệt AI không thể phân tích." },
                    suggestion = "Vui lòng thử lại sau hoặc liên hệ quản trị viên."
                };
            }
        }
    }
}