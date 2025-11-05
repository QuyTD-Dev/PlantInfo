using System.IO;
using System.Threading.Tasks;
using GrapeCity.ActiveReports.Document;
using GrapeCity.ActiveReports.Export.Excel.Page;   // XlsRenderingExtension
using GrapeCity.ActiveReports.Export.Xml.Page;
using GrapeCity.ActiveReports.Rendering.IO;        // MemoryStreamProvider
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    // public class ReportService : IReportService
    // {
    //     private readonly IReportRepository _repo;

    //     public ReportService(IReportRepository repo)
    //     {
    //         _repo = repo;
    //     }

    //     public async Task<byte[]> ExportToExcelAsync(string reportName)
    //     {
    //         // Lấy PageDocument từ repository (không nullable)
    //         PageDocument doc = _repo.RunReport(reportName);

    //         // Exporter Excel (GrapeCity: .xls). Nếu bạn có .xlsx ở bản khác, vẫn cùng cách gọi.
    //         var exporter = new XmlRenderingExtension();

    //         // Excel cho PageReport yêu cầu StreamProvider, không phải MemoryStream trực tiếp
    //         var provider = new MemoryStreamProvider();

    //         // Gọi render đúng chiều cho PageReport: PageDocument.Render(extension, StreamProvider)
    //         doc.Render(exporter, provider);

    //         // Lấy dữ liệu từ provider ra mảng byte
    //         using var ms = new MemoryStream();
    //         provider.GetPrimaryStream().OpenStream().CopyTo(ms);
    //         return ms.ToArray();
    //     }
    // }
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repo;
        private readonly ILogger<ReportService> _logger;

        public ReportService(IReportRepository repo, ILogger<ReportService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<byte[]> ExportToExcelAsync(string reportName)
        {
            _logger.LogInformation("ExportToExcelAsync START: {Report}", reportName);

            var doc = _repo.RunReport(reportName);
            _logger.LogInformation("PageDocument đã tạo xong");

            var exporter = new XmlRenderingExtension();
            var provider = new MemoryStreamProvider();

            try
            {
                doc.Render(exporter, provider);
                _logger.LogInformation("Render thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Render lỗi cho report {Report}", reportName);
                throw;
            }

            using var ms = new MemoryStream();
            provider.GetPrimaryStream().OpenStream().CopyTo(ms);
            _logger.LogInformation("Xuất ra {Length} bytes", ms.Length);

            return  ms.ToArray();
        }
    }

}
