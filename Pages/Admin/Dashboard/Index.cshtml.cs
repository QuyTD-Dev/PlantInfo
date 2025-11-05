using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlantInfo.DTOs;
using PlantInfo.Models;
using PlantInfo.Pages.Admin.Dashboard;
using PlantInfo.Services;
using System.Collections.Generic;

namespace PlantInfo.Pages.Admin.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly IDashboardService _svc;
        private readonly IPlantRepository _plantRepo;
        private readonly IDashboardSummaryService _svcSummary;
        private readonly ILogger<IndexModel> _logger;
        private readonly GeminiAnalysisService _analysisService;
        public IndexModel(IDashboardService svc, IPlantRepository plantRepo, IDashboardSummaryService svcSummary, ILogger<IndexModel> logger, GeminiAnalysisService analysisService)
        {
            _svc = svc;
            _plantRepo = plantRepo;
            _svcSummary = svcSummary;
            _logger = logger;
            _analysisService = analysisService;
        }

        // Class để nhận dữ liệu từ frontend
        public class AnalysisRequest
        {
            public string ChartTitle { get; set; }
            public List<string> Labels { get; set; }
            public List<double> Values { get; set; }
        }

        public void OnGet() { }

        public async Task<JsonResult> OnGetSummary(DateTime? from, DateTime? to)
        {
            try
            {
                var end = DateTime.SpecifyKind(to ?? DateTime.UtcNow, DateTimeKind.Utc);
                var start = DateTime.SpecifyKind(from ?? end.AddDays(-30), DateTimeKind.Utc);

                var dto = await _svc.GetSummaryAsync(start, end);
                return new JsonResult(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetSummary with from={From}, to={To}", from, to);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        public async Task<JsonResult> OnGetPlantIdByName(string name)
        {
            try
            {
                var plant = await _plantRepo.GetByCommonNameAsync(name);
                return new JsonResult(new { plantId = plant?.PlantId ?? 0 });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetPlantIdByName with name={Name}", name);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        public async Task<JsonResult> OnGetFavoritesByPlant(int plantId)
        {
            try
            {
                var rows = await _svc.GetFavoritesByPlantAsync(plantId);
                var shaped = rows.Select(r => new
                {
                    userName = r.Enduser.UserName,
                    createdAt = r.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                });
                return new JsonResult(shaped);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetFavoritesByPlant with plantId={PlantId}", plantId);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        public async Task<JsonResult> OnGetCommentsByPlant(int plantId)
        {
            try
            {
                var rows = await _svc.GetCommentsByPlantAsync(plantId);
                var shaped = rows.Select(r => new
                {
                    userName = r.Enduser.UserName,
                    rating = r.Rating,
                    content = r.Content,
                    createdAt = r.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                });
                return new JsonResult(shaped);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetCommentsByPlant with plantId={PlantId}", plantId);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        public async Task<JsonResult> OnGetSearchesByKeyword(string keyword)
        {
            try
            {
                var rows = await _svc.GetSearchesByKeywordAsync(keyword);
                var shaped = rows.Select(r => new
                {
                    userName = r.Enduser.UserName,
                    keyword = r.Keyword,
                    searchedAt = r.SearchedAt.ToString("dd/MM/yyyy HH:mm")
                });
                return new JsonResult(shaped);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetSearchesByKeyword with keyword={Keyword}", keyword);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        public async Task<JsonResult> OnGetPlantsByDay(string day)
        {
            try
            {
                // day format "dd/MM" → cần year hiện tại
                var parts = day.Split('/');
                var date = new DateTime(
                    DateTime.UtcNow.Year,
                    int.Parse(parts[1]),
                    int.Parse(parts[0]),
                    0, 0, 0,
                    DateTimeKind.Utc);

                var plants = await _plantRepo.GetByCreatedDateAsync(date);
                var shaped = plants.Select(p => new
                {
                    commonName = p.CommonName,
                    scientificName = p.ScientificName,
                    createdAt = p.CreatedAt.ToString("dd/MM/yyyy")
                });
                return new JsonResult(shaped);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetPlantsByDay with day={Day}", day);
                Response.StatusCode = 500;
                return new JsonResult(new { error = ex.Message });
            }
        }

        // Export PDF tổng quan
        public async Task<FileResult> OnPostExportPdf([FromBody] DashboardExportPayload payload)
        {
            _logger.LogInformation("OnPostExportPdf: Nhận payload, số chart={Count}", payload?.Charts?.Count ?? 0);
            try
            {
                if (payload == null || payload.Charts == null || !payload.Charts.Any())
                {
                    _logger.LogError("OnPostExportPdf: Payload rỗng hoặc không có chart.");
                    return File(Array.Empty<byte>(), "application/pdf", "dashboard.pdf");
                }

                var end = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                var start = end.AddDays(-30);

                var summary = await _svc.GetSummaryAsync(start, end);
                _logger.LogInformation("OnPostExportPdf: Dữ liệu summary null? {IsNull}", summary == null);

                var pdfBytes = ReportBuilder.BuildDashboardPdf(summary, payload, msg => _logger.LogInformation(msg));
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    _logger.LogError("OnPostExportPdf: PDF xuất ra rỗng.");
                    return File(Array.Empty<byte>(), "application/pdf", "dashboard.pdf");
                }
                return File(pdfBytes, "application/pdf", "dashboard.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnPostExportPdf");
                return File(Array.Empty<byte>(), "application/pdf", "dashboard.pdf");
            }
        }

        // Export PDF drilldown
        public FileResult OnPostExportDrillPdf([FromBody] DrillExportPayload payload)
        {
            _logger.LogInformation("OnPostExportDrillPdf: Nhận html, length={Length}", payload?.Html?.Length ?? 0);
            try
            {
                if (payload == null || string.IsNullOrWhiteSpace(payload.Html))
                {
                    _logger.LogError("OnPostExportDrillPdf: Payload hoặc HTML rỗng.");
                    return File(Array.Empty<byte>(), "application/pdf", "drilldown.pdf");
                }
                var bytes = ReportBuilder.BuildDrilldownPdf(payload.Html, msg => _logger.LogInformation(msg));
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogError("OnPostExportDrillPdf: PDF xuất ra rỗng.");
                    return File(Array.Empty<byte>(), "application/pdf", "drilldown.pdf");
                }
                return File(bytes, "application/pdf", "drilldown.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnPostExportDrillPdf");
                return File(Array.Empty<byte>(), "application/pdf", "drilldown.pdf");
            }
        }

        // Export PDF cho từng biểu đồ riêng biệt
        public FileResult OnPostExportChartPdf([FromBody] ExportChartPdfPayload payload)
        {
            _logger.LogDebug("=== Handler KHÔNG có payload đã được gọi ===");
            _logger.LogInformation("OnPostExportChartPdf: ChartId={ChartId}, Cols={ColCount}, Rows={RowCount}",
                payload?.ChartId, payload?.TableCols?.Count ?? 0, payload?.TableData?.Count ?? 0);

            try
            {
                if (payload == null || string.IsNullOrWhiteSpace(payload.ChartId) || string.IsNullOrWhiteSpace(payload.ImageBase64))
                {
                    _logger.LogError("OnPostExportChartPdf: Payload hoặc dữ liệu ảnh rỗng.");
                    return File(Array.Empty<byte>(), "application/pdf", "chart.pdf");
                }
                var pdfBytes = ReportBuilder.BuildSingleChartPdf(payload, msg => _logger.LogInformation(msg));
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    _logger.LogError("OnPostExportChartPdf: PDF xuất ra rỗng.");
                    return File(Array.Empty<byte>(), "application/pdf", "chart.pdf");
                }
                return File(pdfBytes, "application/pdf", $"{payload.ChartId}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnPostExportChartPdf");
                return File(Array.Empty<byte>(), "application/pdf", "chart.pdf");
            }
        }

        //Mở rộng các mục trong dashboard

        public async Task<JsonResult> OnGetPlantsSummary()
        {
            var items = await _svcSummary.GetAllPlantsAsync();
            var shaped = items.Select(p => new
            {
                p.CommonName,
                p.ScientificName,
                createdAt = p.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetActivePlantsSummary()
        {
            var items = await _svcSummary.GetActivePlantsAsync();
            var shaped = items.Select(p => new
            {
                p.CommonName,
                p.ScientificName,
                createdAt = p.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetCategoriesSummary()
        {
            var items = await _svcSummary.GetCategoriesAsync();
            var shaped = items.Select(c => new
            {
                c.Name,
                c.Description
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetUsersSummary()
        {
            var items = await _svcSummary.GetUsersAsync();
            var shaped = items.Select(u => new
            {
                u.UserName,
                u.Email,
                createdAt = u.CreateAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetTagsSummary()
        {
            var items = await _svcSummary.GetTagsAsync();
            var shaped = items.Select(t => new
            {
                t.Name,
                createdAt = t.CreateAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetDiseasesSummary()
        {
            var items = await _svcSummary.GetDiseasesAsync();
            var shaped = items.Select(d => new
            {
                d.Name,
                d.Description
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetGrowthTypesSummary()
        {
            var items = await _svcSummary.GetGrowthTypesAsync();
            var shaped = items.Select(g => new
            {
                g.Name,
                g.Description
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetCareInstructionsSummary()
        {
            var items = await _svcSummary.GetCareInstructionsAsync();
            var shaped = items.Select(ci => new
            {
                ci.Content,
                createdAt = ci.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetFavoritesSummary()
        {
            var items = await _svcSummary.GetAllFavoritesAsync();
            var shaped = items.Select(f => new
            {
                f.PlantName,
                f.UserName,
                createdAt = f.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetCommentsSummary()
        {
            var items = await _svcSummary.GetAllCommentsAsync();
            var shaped = items.Select(c => new
            {
                c.PlantName,
                c.UserName,
                c.Content,
                createdAt = c.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetPlantImagesSummary()
        {
            var items = await _svcSummary.GetAllPlantImagesAsync();
            var shaped = items.Select(img => new
            {
                img.PlantName,
                img.ImageUrl,
                uploadedAt = img.UploadedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetReportConfigsSummary()
        {
            var items = await _svcSummary.GetAllReportConfigsAsync();
            var shaped = items.Select(rc => new
            {
                rc.Name,
                createdAt = rc.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetAuditLogsSummary()
        {
            var items = await _svcSummary.GetAllAuditLogsAsync();
            var shaped = items.Select(a => new
            {
                a.Action,
                a.UserName,
                createdAt = a.CreatedAt.ToString("dd/MM/yyyy")
            });
            return new JsonResult(shaped);
        }

        public async Task<JsonResult> OnGetSearchHistorySummary()
        {
            var items = await _svcSummary.GetAllSearchHistoryAsync();
            var shaped = items.Select(s => new
            {
                s.UserName,
                s.Keyword,
                searchedAt = s.SearchedAt.ToString("dd/MM/yyyy HH:mm")
            });
            return new JsonResult(shaped);
        }

        // HANDLER MỚI CHO VIỆC PHÂN TÍCH
        public async Task<IActionResult> OnPostAnalyzeDataAsync([FromBody] AnalysisRequest request)
        {
            _logger.LogInformation("--- [HANDLER START] Handler 'OnPostAnalyzeDataAsync' đã được gọi. ---");
            if (request == null || !request.Labels.Any() || !request.Values.Any())
            {
                _logger.LogWarning("[HANDLER] Dữ liệu nhận được không hợp lệ hoặc rỗng.");
                return new BadRequestObjectResult("Dữ liệu không hợp lệ.");
            }

            // Log dữ liệu nhận được để kiểm tra
            _logger.LogInformation("[HANDLER] Nhận được yêu cầu phân tích cho biểu đồ: {ChartTitle} với {Count} điểm dữ liệu.", request.ChartTitle, request.Labels.Count);

            var analysisResult = await _analysisService.AnalyzeChartDataAsync(request.ChartTitle, request.Labels, request.Values);

            if (string.IsNullOrEmpty(analysisResult))
            {
                _logger.LogWarning("[HANDLER] Service phân tích trả về kết quả rỗng.");
            }
            else
            {
                _logger.LogInformation("[HANDLER] Service phân tích đã trả về kết quả.");
            }

            _logger.LogInformation("--- [HANDLER END] Trả kết quả phân tích về cho client. ---");
            
            return new JsonResult(new { analysis = analysisResult });
        }
    }
    public class DrillExportPayload
    {
        public string Html { get; set; } = "";
    }
}
