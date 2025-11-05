//Người dùng 
namespace PlantInfo.DTOs
{
    public class UserSummaryDTO
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public DateTime CreateAt { get; set; }
    }
}