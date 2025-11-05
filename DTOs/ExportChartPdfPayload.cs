// DTOs/ExportChartPdfPayload.cs
namespace PlantInfo.DTOs
{
    public class ExportChartPdfPayload
    {
        public string? ChartId { get; set; }
        public string? ImageBase64 { get; set; }

        // Danh sách tiêu đề cột
        public List<string>? TableCols { get; set; }

        // Danh sách dữ liệu bảng
        public List<TableRowDto>? TableData { get; set; }
    }
}