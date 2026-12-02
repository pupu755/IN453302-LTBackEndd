using System.ComponentModel.DataAnnotations;

namespace EduHub.Api.Dtos;

/// <summary>DTO trả về thông tin cơ bản của khoá học.</summary>
public record CourseDto(int Id, string Title, int Capacity, decimal Fee);

/// <summary>DTO trả về chi tiết khoá học kèm số lượt đăng ký đang hoạt động.</summary>
public record CourseDetailDto(int Id, string Title, int Capacity, decimal Fee, int RegisteredCount);

/// <summary>Request DTO cho POST /api/courses.</summary>
public class CreateCourseRequest
{
    [Required(ErrorMessage = "Tên khoá học là bắt buộc.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên khoá học phải từ 3 đến 200 ký tự.")]
    public string Title { get; set; } = "";

    [Range(1, 500, ErrorMessage = "Sức chứa phải từ 1 đến 500.")]
    public int Capacity { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "Học phí phải từ 0 đến 100.000.000.")]
    public decimal Fee { get; set; }
}

/// <summary>Request DTO cho PUT /api/courses/{id}.</summary>
public class UpdateCourseRequest
{
    [Required(ErrorMessage = "Tên khoá học là bắt buộc.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên khoá học phải từ 3 đến 200 ký tự.")]
    public string Title { get; set; } = "";

    [Range(1, 500, ErrorMessage = "Sức chứa phải từ 1 đến 500.")]
    public int Capacity { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "Học phí phải từ 0 đến 100.000.000.")]
    public decimal Fee { get; set; }
}
