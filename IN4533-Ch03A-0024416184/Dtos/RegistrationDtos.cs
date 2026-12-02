using System.ComponentModel.DataAnnotations;
using EduHub.Api.Domain;

namespace EduHub.Api.Dtos;

public record RegistrationDto(
    int Id, int MemberId, string MemberName, int CourseId, RegistrationStatus Status, DateTime RegisteredAt);

public class CreateRegistrationRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "MemberId phải là số nguyên dương lớn hơn 0.")]
    public int MemberId { get; set; }
}

public class UpdateRegistrationStatusRequest
{
    // Dùng enum nullable kèm [Required] để thiếu trường status sẽ trả lỗi 400 thay vì mặc định Pending
    [Required(ErrorMessage = "Trạng thái cập nhật là bắt buộc.")]
    public RegistrationStatus? Status { get; set; }
}
