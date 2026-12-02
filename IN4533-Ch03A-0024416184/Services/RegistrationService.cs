using EduHub.Api.Data;
using EduHub.Api.Domain;
using EduHub.Api.Dtos;
using EduHub.Api.Mapping;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EduHub.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public RegistrationService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<ServiceResult<IReadOnlyList<RegistrationDto>>> GetByCourseAsync(
        int courseId, RegistrationStatus? status)
    {
        if (!await _db.Courses.AnyAsync(c => c.Id == courseId))
            return ServiceResult<IReadOnlyList<RegistrationDto>>.NotFound($"Không tìm thấy khoá học có mã {courseId}.");

        // Chiếu thẳng sang RegistrationDto để EF sinh JOIN lấy Member.FullName
        IReadOnlyList<RegistrationDto> list = await _db.Registrations
            .AsNoTracking()
            .Where(r => r.CourseId == courseId && (status == null || r.Status == status))
            .OrderBy(r => r.Id)
            .Select(r => new RegistrationDto(r.Id, r.MemberId, r.Member.FullName, r.CourseId, r.Status, r.RegisteredAt))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<RegistrationDto>>.Ok(list);
    }

    public async Task<ServiceResult<RegistrationDto>> RegisterAsync(int courseId, int memberId)
    {
        var course = await _db.Courses
            .Include(c => c.Registrations)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null)
            return ServiceResult<RegistrationDto>.NotFound($"Không tìm thấy khoá học có mã {courseId}.");

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == memberId);
        if (member is null)
            return ServiceResult<RegistrationDto>.NotFound($"Không tìm thấy thành viên có mã {memberId}.");

        if (course.Registrations.Any(r => r.MemberId == memberId))
            return ServiceResult<RegistrationDto>.Conflict(
                $"Thành viên {memberId} đã đăng ký khoá học {courseId} trước đó.");

        var activeCount = course.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled);
        if (activeCount >= course.Capacity)
            return ServiceResult<RegistrationDto>.Conflict(
                $"Khoá học {courseId} đã đủ sĩ số ({course.Capacity} chỗ).");

        var registration = new Registration
        {
            Member = member,
            CourseId = courseId,
            Status = RegistrationStatus.Pending,
            RegisteredAt = _clock.UtcNow,
        };
        _db.Registrations.Add(registration);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return ServiceResult<RegistrationDto>.Conflict(
                $"Thành viên {memberId} đã đăng ký khoá học {courseId} trước đó.");
        }

        return ServiceResult<RegistrationDto>.Ok(registration.ToDto());
    }

    public async Task<ServiceResult<RegistrationDto>> ChangeStatusAsync(int id, RegistrationStatus newStatus)
    {
        var registration = await _db.Registrations
            .Include(r => r.Member)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (registration is null)
            return ServiceResult<RegistrationDto>.NotFound($"Không tìm thấy phiếu đăng ký có mã {id}.");

        // Quy tắc chuyển trạng thái: pending -> confirmed/cancelled, confirmed -> cancelled
        var allowed = (registration.Status, newStatus) is
            (RegistrationStatus.Pending, RegistrationStatus.Confirmed) or
            (RegistrationStatus.Pending, RegistrationStatus.Cancelled) or
            (RegistrationStatus.Confirmed, RegistrationStatus.Cancelled);
        if (!allowed)
            return ServiceResult<RegistrationDto>.Conflict(
                $"Không thể chuyển phiếu {id} từ trạng thái '{registration.Status}' sang '{newStatus}'.");

        registration.Status = newStatus;
        await _db.SaveChangesAsync();
        return ServiceResult<RegistrationDto>.Ok(registration.ToDto());
    }
}
