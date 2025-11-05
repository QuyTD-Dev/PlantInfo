using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlantInfo.Pages.Enduser.AI
{
    [IgnoreAntiforgeryToken]
    public class PlantNetIdentifyModel : PageModel
    {
        private readonly ILogger<PlantNetIdentifyModel> _logger;

        public PlantNetIdentifyModel(ILogger<PlantNetIdentifyModel> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var files = Request.Form.Files;
                var organ = Request.Form["organ"];
                string html = "";

                _logger.LogInformation("Số lượng file upload nhận được: {Count}", files.Count);

                if (files.Count == 0)
                {
                    html = "Bạn chưa chọn ảnh!";
                    _logger.LogWarning("Không có file được gửi lên!");
                    return new JsonResult(new { html });
                }

                var file = files[0];
                var apiKey = "2b10vgnen2OAjr5PXhmjLswpe";
                var endpoint = $"https://my.plantnet.org/v2/identify/all?api-key={apiKey}";

                if (file == null)
                {
                    html = "File upload bị lỗi hoặc không tồn tại!";
                    _logger.LogWarning("File null hoặc lỗi.");
                    return new JsonResult(new { html });
                }
                _logger.LogInformation("File nhận được: {FileName}, Size: {Size} bytes, ContentType: {ContentType}", file.FileName, file.Length, file.ContentType);

                if (file.Length == 0)
                {
                    html = "File ảnh trống!";
                    _logger.LogWarning("File size = 0");
                    return new JsonResult(new { html });
                }

                byte[] fileBytes;
                try
                {
                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        fileBytes = ms.ToArray();
                    }
                    _logger.LogInformation("Đã đọc file vào bộ nhớ: {Length} bytes", fileBytes.Length);
                }
                catch (Exception ex)
                {
                    html = "Lỗi khi đọc file upload: " + ex.Message;
                    _logger.LogError(ex, "Lỗi khi đọc file upload");
                    return new JsonResult(new { html });
                }

                using var http = new HttpClient();
                using var form = new MultipartFormDataContent();

                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? "application/octet-stream");
                form.Add(fileContent, "images", file.FileName);

                _logger.LogInformation("Đã thêm file vào MultipartFormDataContent. Organ: {Organ}", organ);

                if (!string.IsNullOrWhiteSpace(organ) && organ != "")
                {
                    form.Add(new StringContent(organ), "organs");
                    _logger.LogInformation("Đã thêm organ vào form data: {Organ}", organ);
                }

                HttpResponseMessage response;
                try
                {
                    _logger.LogInformation("Đang gửi request tới PlantNet API: {Endpoint}", endpoint);
                    response = await http.PostAsync(endpoint, form);
                    _logger.LogInformation("Đã nhận phản hồi, StatusCode: {StatusCode}", response.StatusCode);
                }
                catch (Exception ex)
                {
                    html = "Lỗi khi gửi request tới PlantNet: " + ex.Message;
                    _logger.LogError(ex, "Lỗi gửi request tới PlantNet");
                    return new JsonResult(new { html });
                }

                var json = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Raw response JSON: {Json}", json);

                if (!response.IsSuccessStatusCode)
                {
                    html = $"PlantNet API trả về lỗi: {(int)response.StatusCode} - {response.ReasonPhrase}<br>Chi tiết: {json}";
                    _logger.LogWarning("API trả về lỗi: {StatusCode} - {ReasonPhrase}", (int)response.StatusCode, response.ReasonPhrase);
                    return new JsonResult(new { html });
                }

                try
                {
                    using var doc = JsonDocument.Parse(json);

                    if (!doc.RootElement.TryGetProperty("results", out var results))
                    {
                        html = "Kết quả trả về từ PlantNet không có trường 'results'!<br>Raw: " + json;
                        _logger.LogWarning("Không có trường 'results' trong JSON trả về.");
                        return new JsonResult(new { html });
                    }

                    if (results.GetArrayLength() > 0)
                    {
                        var best = results[0];
                        var species = best.GetProperty("species");
                        var scientificName = species.GetProperty("scientificNameWithoutAuthor").GetString();
                        var commonNames = species.GetProperty("commonNames").EnumerateArray().Select(x => x.GetString()).ToList();
                        var score = best.GetProperty("score").GetDouble();
                        var imageUrl = best.GetProperty("images")[0].GetProperty("url").GetString();

                        html = $"<b>Kết quả nhận diện:</b><br>";
                        html += $"Tên khoa học: <b>{scientificName}</b><br>";
                        html += $"Tên thông dụng: {string.Join(", ", commonNames)}<br>";
                        html += $"Độ tin cậy: {(score * 100):F1}%<br>";
                        html += $"<img src='{imageUrl}' style='max-width:200px;border:1px solid #ccc'><br>";

                        _logger.LogInformation("Nhận diện thành công: {ScientificName}, Score: {Score}", scientificName, score);
                    }
                    else
                    {
                        html = "Không tìm thấy loài cây phù hợp!";
                        _logger.LogInformation("Không có loài phù hợp trong kết quả trả về.");
                    }
                }
                catch (Exception ex)
                {
                    html = "Lỗi khi phân tích dữ liệu trả về từ PlantNet!<br>" +
                           "Exception: " + ex.Message + "<br>Raw JSON: " + json;
                    _logger.LogError(ex, "Lỗi khi phân tích JSON");
                }

                return new JsonResult(new { html });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi không xác định ở server");
                return new JsonResult(new { html = "Lỗi xử lý server: " + ex.Message });
            }
        }
    }
}