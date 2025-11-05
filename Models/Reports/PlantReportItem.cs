namespace PlantInfo.Models.Reports
{
    public class PlantReportItem
    {
        public int PlantId { get; set; }
        public string? ScientificName { get; set; }
        public string? CommonName { get; set; }
        public string? GrowthTypeName { get; set; }
        public string? CreatedByUserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}