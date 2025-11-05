// Lịch sử tìm kiếm

namespace PlantInfo.DTOs
{
    public class SearchHistorySummaryDto
    {
        public string? UserName { get; set; }
        public string? Keyword { get; set; }
        public DateTime SearchedAt { get; set; }
    }

}