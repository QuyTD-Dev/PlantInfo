using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PlantInfo.Pages.Enduser.AI
{
    [IgnoreAntiforgeryToken]
    public class AiChatModel : PageModel
    {
        private readonly IPlantService _plantService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AiChatModel> _logger;
        public AiChatModel(IPlantService plantService, ILogger<AiChatModel> logger, IConfiguration configuration)
        {
            _plantService = plantService;
            _logger = logger;
            _configuration = configuration;
        }

        public class ChatReq
        {
            [JsonPropertyName("question")]
            public string? Question { get; set; }

            [JsonPropertyName("history")]
            public List<ChatMsg>? History { get; set; }
        }
        public class ChatMsg
        {
            public string role { get; set; }
            public string text { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            _logger.LogInformation("Raw request body: {Body}", body);

            if (string.IsNullOrWhiteSpace(body))
            {
                _logger.LogWarning("Request body is empty");
                return BadRequest(new { error = "Empty body" });
            }

            ChatReq? req;
            try
            {
                req = JsonSerializer.Deserialize<ChatReq>(body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "JSON parse error");
                return BadRequest(new { error = "Invalid JSON", detail = ex.Message });
            }

            string answer = "Xin lỗi, tôi không hiểu câu hỏi.";

            if (!string.IsNullOrWhiteSpace(req?.Question))
            {
                try
                {
                    // Lấy thông tin cây trồng
                    var allPlants = await _plantService.GetAllPlantsAsync();
                    var plant = allPlants.FirstOrDefault(p =>
                        !string.IsNullOrEmpty(p.CommonName) &&
                        req.Question!.ToLower().Contains(p.CommonName.ToLower()));

                    string plantInfo = plant != null
                        ? $"{plant.CommonName} ({plant.ScientificName}): {plant.Description}\nHướng dẫn: " +
                          string.Join("; ", plant.PinfoCareInstructions?.Select(c => c.Content) ?? new List<string>())
                        : "";

                    // Ghép history
                    string historyText = "";
                    if (req.History != null && req.History.Count > 0)
                    {
                        historyText = string.Join("\n", req.History.Select(h => $"{(h.role == "user" ? "Người dùng" : "AI")}: {h.text}"));
                    }

                    string prompt = $@"
                        Bạn là chuyên gia cây trồng. 
                        {(string.IsNullOrEmpty(plantInfo) ? "" : "Thông tin cây trồng:" + plantInfo)}
                        {(string.IsNullOrEmpty(historyText) ? "" : "Lịch sử hội thoại:\n" + historyText)}
                        Người dùng hỏi: {req.Question}
                        Hãy trả lời chính xác, ưu tiên dựa trên dữ liệu trên. Nếu không đủ dữ liệu, trả lời bằng kiến thức chung.
                        ";

                    // Gọi Gemini API
                    // var apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";
                    var apiKey = _configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Chưa cấu hình API Key cho Gemini trong appsettings.json");
                    // var modelName = "gemini-2.5-pro";
                    var modelName = "gemini-2.5-flash";
                    var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";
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
                    var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
                    var response = await http.PostAsync(endpoint, content);
                    var json = await response.Content.ReadAsStringAsync();

                    _logger.LogInformation("Gemini raw response: {Json}", json);

                    try
                    {
                        using var doc = JsonDocument.Parse(json);
                        answer = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString() ?? "Không nhận được phản hồi từ Gemini.";
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error parsing Gemini response");
                        answer = "Lỗi khi xử lý phản hồi từ Gemini: " + json;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error in OnPostAsync");
                    answer = "Đã xảy ra lỗi trong quá trình xử lý.";
                }
            }

            return new JsonResult(new { answer });
        }

        //         public async Task<IActionResult> OnPostAsync()
        //         {
        //             using var reader = new StreamReader(Request.Body);
        //             var body = await reader.ReadToEndAsync();
        //             var req = JsonSerializer.Deserialize<ChatReq>(body);
        //             _logger.LogInformation("Question nhận được: {Question}", req?.Question);

        //             string answer = "Xin lỗi, tôi không hiểu câu hỏi.";

        //             if (!string.IsNullOrWhiteSpace(req?.Question))
        //             {
        //                 // Ghép history nếu muốn giữ context hội thoại
        //                 string historyText = "";
        //                 if (req.History != null && req.History.Count > 0)
        //                 {
        //                     historyText = string.Join("\n", req.History.Select(h => $"{(h.role == "user" ? "Người dùng" : "AI")}: {h.text}"));
        //                 }

        //                 // Prompt đa dụng, không giới hạn chủ đề
        //                 string prompt = $@"
        // Bạn là một trợ lý AI thông minh và thân thiện.
        // {(string.IsNullOrEmpty(historyText) ? "" : "Lịch sử hội thoại:\n" + historyText)}
        // Người dùng hỏi: {req.Question}
        // Hãy trả lời thật chính xác, đầy đủ và lịch sự dựa trên kiến thức tổng hợp mọi lĩnh vực. Nếu cần, hãy hỏi lại để làm rõ ý người dùng.
        // ";

        //                 // Gọi Gemini API
        //                 var apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";
        //                 var modelName = "gemini-2.5-pro";
        //                 var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";
        //                 var payload = new
        //                 {
        //                     contents = new[]
        //                     {
        //                 new
        //                 {
        //                     parts = new[]
        //                     {
        //                         new { text = prompt }
        //                     }
        //                 }
        //             }
        //                 };

        //                 using var http = new HttpClient();
        //                 var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
        //                 var response = await http.PostAsync(endpoint, content);
        //                 var json = await response.Content.ReadAsStringAsync();

        //                 try
        //                 {
        //                     using var doc = JsonDocument.Parse(json);
        //                     answer = doc.RootElement
        //                         .GetProperty("candidates")[0]
        //                         .GetProperty("content")
        //                         .GetProperty("parts")[0]
        //                         .GetProperty("text")
        //                         .GetString() ?? "Không nhận được phản hồi từ Gemini.";
        //                 }
        //                 catch
        //                 {
        //                     answer = "Lỗi khi xử lý phản hồi từ Gemini: " + json;
        //                 }
        //             }
        //             else
        //             {
        //                 answer = "Bạn vui lòng nhập câu hỏi. Tôi có thể giúp bạn về bất kỳ chủ đề nào!";
        //             }

        //             return new JsonResult(new { answer });
        //         }
    }
}

// ==================================Sơ khai=====================================================
// using System.Net.Http;
// using System.Text;
// using System.Text.Json;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;

// namespace PlantInfo.Pages.Enduser
// {
//     public class AiChatModel : PageModel
//     {
//         [BindProperty]
//         public string? Question { get; set; }

//         [BindProperty]
//         public string? Answer { get; set; }

//         public void OnGet() { }

//         public async Task<IActionResult> OnPostAsync()
//         {
//             if (string.IsNullOrWhiteSpace(Question))
//             {
//                 Answer = "Vui lòng nhập câu hỏi!";
//                 return Page();
//             }

//             var apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E"; 
//             var modelName = "gemini-2.5-pro";
//             var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

//             var payload = new
//             {
//                 contents = new[]
//                 {
//                     new
//                     {
//                         parts = new[]
//                         {
//                             new { text = Question }
//                         }
//                     }
//                 }
//             };

//             using var http = new HttpClient();
//             var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
//             var response = await http.PostAsync(endpoint, content);
//             var json = await response.Content.ReadAsStringAsync();

//             try
//             {
//                 using var doc = JsonDocument.Parse(json);
//                 // Lấy ra text trả lời từ Gemini
//                 Answer = doc.RootElement
//                             .GetProperty("candidates")[0]
//                             .GetProperty("content")
//                             .GetProperty("parts")[0]
//                             .GetProperty("text")
//                             .GetString() ?? "Không nhận được phản hồi từ Gemini.";
//             }
//             catch
//             {
//                 Answer = "Lỗi khi xử lý phản hồi từ Gemini: " + json;
//             }

//             return Page();
//         }
//     }
// }


// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using PlantInfo.Models;
// using PlantInfo.Services;

// namespace PlantInfo.Pages.Enduser
// {
//     public class AiChatModel : PageModel
//     {
//         private readonly IPlantService _plantService;
//         public AiChatModel(IPlantService plantService)
//         {
//             _plantService = plantService;
//         }

//         [BindProperty]
//         public string? Question { get; set; }
//         [BindProperty]
//         public string? Answer { get; set; }

//         public async Task<IActionResult> OnPostAsync()
//         {
//             if (string.IsNullOrWhiteSpace(Question))
//             {
//                 Answer = "Vui lòng nhập câu hỏi!";
//                 return Page();
//             }

//             // 1. Xác định tên cây trồng trong câu hỏi (giả sử là tên thường gọi)
//             var allPlants = await _plantService.GetAllPlantsAsync();
//             var plant = allPlants.FirstOrDefault(p =>
//                 !string.IsNullOrEmpty(p.CommonName) &&
//                 Question!.ToLower().Contains(p.CommonName.ToLower()));

//             // 2. Nếu tìm thấy, lấy chi tiết; nếu không, trả về không tìm thấy
//             string plantInfo = plant != null
//                 ? BuildPlantInfoSummary(plant)
//                 : "Không tìm thấy thông tin về cây này trong cơ sở dữ liệu.";

//             // 3. Tạo prompt cá nhân hóa gửi Gemini
//             string prompt = $@"
// Bạn là chuyên gia cây trồng. Dưới đây là dữ liệu về cây trồng:
// {plantInfo}
// Người dùng hỏi: {Question}
// Hãy trả lời chính xác, ưu tiên dựa trên dữ liệu trên. Nếu không đủ dữ liệu, hãy trả lời bằng kiến thức chung.
// ";

//             // 4. Gửi prompt cho Gemini API (sử dụng model mới nhất bạn có)
//             var apiKey = "AIzaSyAG8D_x0SUNbtyp4qPMSeXLThhSkC78g3E";
//             var modelName = "gemini-2.5-pro"; // hoặc "gemini-pro-latest"
//             var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";
//             var payload = new
//             {
//                 contents = new[]
//                 {
//                 new
//                 {
//                     parts = new[]
//                     {
//                         new { text = prompt }
//                     }
//                 }
//             }
//             };

//             using var http = new HttpClient();
//             var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
//             var response = await http.PostAsync(endpoint, content);
//             var json = await response.Content.ReadAsStringAsync();

//             try
//             {
//                 using var doc = System.Text.Json.JsonDocument.Parse(json);
//                 Answer = doc.RootElement
//                     .GetProperty("candidates")[0]
//                     .GetProperty("content")
//                     .GetProperty("parts")[0]
//                     .GetProperty("text")
//                     .GetString() ?? "Không nhận được phản hồi từ Gemini.";
//             }
//             catch
//             {
//                 Answer = "Lỗi khi xử lý phản hồi từ Gemini: " + json;
//             }

//             return Page();
//         }

//         // Hàm tóm tắt thông tin cây trồng (có thể mở rộng)
//         private string BuildPlantInfoSummary(PinfoPlant plant)
//         {
//             var sb = new System.Text.StringBuilder();
//             sb.AppendLine($"Tên thường gọi: {plant.CommonName}");
//             sb.AppendLine($"Tên khoa học: {plant.ScientificName}");
//             sb.AppendLine($"Mô tả: {plant.Description}");
//             sb.AppendLine($"Nguồn gốc: {plant.Origin}");
//             sb.AppendLine($"Loại sinh trưởng: {plant.GrowthType?.Name}");
//             sb.AppendLine($"Phân loại khoa học: {plant.Taxonomy?.Family}, {plant.Taxonomy?.Genus}");
//             // Hướng dẫn chăm sóc
//             if (plant.PinfoCareInstructions?.Count > 0)
//             {
//                 sb.AppendLine("Hướng dẫn chăm sóc:");
//                 foreach (var ci in plant.PinfoCareInstructions)
//                     sb.AppendLine($"- {ci.Content}");
//             }
//             // Bệnh liên quan
//             if (plant.Diseases?.Count > 0)
//             {
//                 sb.AppendLine("Bệnh thường gặp:");
//                 foreach (var d in plant.Diseases)
//                     sb.AppendLine($"- {d.Name}: {d.Description}");
//             }
//             // Tags/categories (nếu muốn)
//             if (plant.Tags?.Count > 0)
//                 sb.AppendLine($"Tags: {string.Join(", ", plant.Tags.Select(t => t.Name))}");
//             if (plant.Categories?.Count > 0)
//                 sb.AppendLine($"Danh mục: {string.Join(", ", plant.Categories.Select(c => c.Name))}");
//             return sb.ToString();
//         }
//     }
// }
