using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PlantInfo.Data;
using PlantInfo.Models;
using System.Text.Json;

namespace PlantInfo.Pages.Admin.AuditLogs
{
    [IgnoreAntiforgeryToken]
    public class AuditLogModel : PageModel
    {
        private readonly MyDbContext _db;
        private readonly ILogger<AuditLogModel> _logger;

        public AuditLogModel(MyDbContext db, ILogger<AuditLogModel> logger)
        {
            _db = db;
            _logger = logger;
        }

        public List<AuditLog> Logs { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }

        public async Task OnGetAsync(int CurrentPage = 1)
        {
            await LoadLogsAsync(CurrentPage, Keyword);
        }

        public async Task<IActionResult> OnGetTablePartialAsync(int CurrentPage = 1, string? keyword = null)
        {
            await LoadLogsAsync(CurrentPage, keyword);
            return Partial("_AuditLogTablePartial", this);
        }

        private async Task LoadLogsAsync(int page, string? keyword)
        {
            const int pageSize = 10;
            CurrentPage = Math.Max(page, 1);

            var query = _db.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(l =>
                    l.TableName.Contains(keyword) ||
                    l.Action.Contains(keyword));
                // l.ChangedBy.Contains(keyword));
            }

            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            Logs = await query
                .OrderByDescending(l => l.ChangedAt)
                .Skip((CurrentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Ghi log kiểm tra dữ liệu JSON
            foreach (var log in Logs)
            {
                if (!string.IsNullOrWhiteSpace(log.ChangedData))
                {
                    try
                    {
                        var parsed = JsonDocument.Parse(log.ChangedData);
                        _logger.LogInformation("LogId {LogId} JSON parsed OK", log.LogId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "LogId {LogId} JSON parse failed. Raw: {Raw}", log.LogId, log.ChangedData);
                    }
                }
            }
        }

        // Handler cho autocomplete suggestions

        public async Task<IActionResult> OnGetSuggestionsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new JsonResult(new List<string>());

            var suggestions = await _db.AuditLogs
                .Where(l => l.TableName.Contains(query) ||
                            l.Action.Contains(query))
                // l.ChangedBy.Contains(query))
                .Select(l => l.TableName)
                .Union(_db.AuditLogs.Where(l => l.Action.Contains(query)).Select(l => l.Action))
                // .Union(_db.AuditLogs.Where(l => l.ChangedBy.Contains(query)).Select(l => l.ChangedBy))
                .Distinct()
                .Take(10)
                .ToListAsync();

            return new JsonResult(suggestions);
        }

        public async Task<IActionResult> OnPostDeleteRangeAsync(DateTime fromDate, DateTime toDate)
        {
            // Xử lý timezone nếu cần (UTC/localtime)
            var logsToDelete = await _db.AuditLogs
                .Where(l => l.ChangedAt >= fromDate && l.ChangedAt <= toDate)
                .ToListAsync();

            _db.AuditLogs.RemoveRange(logsToDelete);
            await _db.SaveChangesAsync();

            return new JsonResult(new { success = true, message = $"Đã xóa {logsToDelete.Count} bản ghi log!" });
        }
    }
}