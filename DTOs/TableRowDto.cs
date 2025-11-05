// DTOs/TableRowDto.cs
namespace PlantInfo.DTOs
{
    public class TableRowDto
    {
        public string? Name { get; set; }

        // Đổi sang object để binder nhận được cả số, chuỗi, null
        public object? Value { get; set; }
    }
}

