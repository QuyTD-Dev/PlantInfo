namespace PlantInfo.Services
{
    public interface IReportService
    {
        /// <summary>
        /// Xuất báo cáo ra Excel (.xlsx)
        /// </summary>
        Task<byte[]> ExportToExcelAsync(string reportName);
    }
}
