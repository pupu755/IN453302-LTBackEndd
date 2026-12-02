using EduHub.Api.Data;
using EduHub.Api.Dtos;
using EduHub.Api.Mapping;

namespace EduHub.Api.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courses;
    public CourseService(ICourseRepository courses) => _courses = courses;

    public async Task<IReadOnlyList<CourseDetailDto>> GetAllAsync(string? search, int page, int size)
    {
        var rows = await _courses.SearchAsync(search, page, size);
        return rows.Select(r => r.ToDto()).ToList();
    }

    public async Task<CourseDetailDto?> GetAsync(int id) =>
        (await _courses.GetSummaryAsync(id))?.ToDto();

    public async Task<ServiceResult<CourseDto>> CreateAsync(CreateCourseRequest request)
    {
        var title = request.Title.Trim();
        if (await _courses.TitleExistsAsync(title))
            return ServiceResult<CourseDto>.Conflict($"Khoá học '{title}' đã tồn tại.");

        var entity = request.ToEntity();
        _courses.Add(entity);
        await _courses.SaveChangesAsync();
        return ServiceResult<CourseDto>.Ok(entity.ToDto());
    }

    public async Task<ServiceResult<CourseDto>> UpdateAsync(int id, UpdateCourseRequest request)
    {
        var entity = await _courses.GetByIdAsync(id);
        if (entity is null)
            return ServiceResult<CourseDto>.NotFound($"Không tìm thấy khoá học có mã {id}.");

        var title = request.Title.Trim();
        if (await _courses.TitleExistsAsync(title, exceptId: id))
            return ServiceResult<CourseDto>.Conflict($"Khoá học '{title}' đã tồn tại.");

        request.ApplyTo(entity);
        await _courses.SaveChangesAsync();
        return ServiceResult<CourseDto>.Ok(entity.ToDto());
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var entity = await _courses.GetByIdAsync(id);
        if (entity is null)
            return ServiceResult<bool>.NotFound($"Không tìm thấy khoá học có mã {id}.");
        if (await _courses.HasRegistrationsAsync(id))
            return ServiceResult<bool>.Conflict($"Khoá học {id} đang có phiếu đăng ký nên không thể xoá.");

        _courses.Remove(entity);
        await _courses.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }
}
