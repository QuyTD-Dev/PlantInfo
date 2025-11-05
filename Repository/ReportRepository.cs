using System.IO;
using GrapeCity.ActiveReports.PageReportModel;
using GrapeCity.ActiveReports.Document;
using GrapeCity.ActiveReports;

namespace PlantInfo.Repositories
{
    // public class ReportRepository : IReportRepository
    // {
    //     private readonly IWebHostEnvironment _env;

    //     public ReportRepository(IWebHostEnvironment env)
    //     {
    //         _env = env;
    //     }

    //     public PageReport GetReportDefinition(string reportName)
    //     {
    //         var reportPath = Path.Combine(_env.ContentRootPath, "Reports", $"{reportName}.rdlx");
    //         if (!File.Exists(reportPath))
    //             throw new FileNotFoundException($"Không tìm thấy file báo cáo: {reportPath}");

    //         return new PageReport(new FileInfo(reportPath));
    //     }

    //     public PageDocument RunReport(string reportName)
    //     {
    //         var report = GetReportDefinition(reportName);
    //         return new PageDocument(report);
    //     }
    // }

    public class ReportRepository : IReportRepository
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ReportRepository> _logger;

        public ReportRepository(IWebHostEnvironment env, ILogger<ReportRepository> logger)
        {
            _env = env;
            _logger = logger;
        }

        public PageReport GetReportDefinition(string reportName)
        {
            var reportPath = Path.Combine(_env.ContentRootPath, "Reports", $"{reportName}.rdlx");
            _logger.LogInformation("Đang load report từ {Path}", reportPath);

            if (!File.Exists(reportPath))
            {
                _logger.LogError("Không tìm thấy file report {Path}", reportPath);
                throw new FileNotFoundException($"Không tìm thấy file báo cáo: {reportPath}");
            }

            return new PageReport(new FileInfo(reportPath));
        }

        public PageDocument RunReport(string reportName)
        {
            _logger.LogInformation("RunReport cho {Report}", reportName);
            var report = GetReportDefinition(reportName);
            var doc = new PageDocument(report);
            _logger.LogInformation("PageDocument created cho {Report}", reportName);
            return doc;
        }
    }

}
