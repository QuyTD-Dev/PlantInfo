// Audit log


namespace PlantInfo.DTOs
{
    public class AuditLogSummaryDto
    {
        public string? Action { get; set; }
        public string? UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}