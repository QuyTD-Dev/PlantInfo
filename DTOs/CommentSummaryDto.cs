namespace PlantInfo.DTOs
{
    // Bình luận
    public class CommentSummaryDto
    {
        public string? PlantName { get; set; }
        public string? UserName { get; set; }
        public string? Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}