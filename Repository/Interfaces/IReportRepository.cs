using GrapeCity.ActiveReports.PageReportModel;
using GrapeCity.ActiveReports.Document;
using GrapeCity.ActiveReports;

namespace PlantInfo.Repositories
{
    public interface IReportRepository
    {
        /// <summary>
        /// Lấy định nghĩa báo cáo từ file .rdlx
        /// </summary>
        PageReport GetReportDefinition(string reportName);

        /// <summary>
        /// Chạy báo cáo và trả về PageDocument
        /// </summary>
        PageDocument RunReport(string reportName);
    }
}
