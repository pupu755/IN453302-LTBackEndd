using System.Text.Json;
using EduHub.MiniApi.Data;
using Microsoft.Extensions.Caching.Distributed;

namespace EduHub.MiniApi.Caching;

/// <summary>Kết quả đọc có cache: dữ liệu khoá học và cờ cho biết đọc từ cache (HIT) hay CSDL (MISS).</summary>
public record CourseListResult(IReadOnlyList<CourseDto> Courses, bool FromCache);

/// <summary>
/// Dịch vụ cache-aside cho danh sách khoá học qua IDistributedCache (Redis).
/// </summary>
public sealed class CourseService(IEduHubRepository repo, IDistributedCache cache, ILogger<CourseService> logger)
{
    // Kết hợp InstanceName "eduhub:" -> key thực tế trên Redis là "eduhub:courses:list"
    public const string ListKey = "courses:list";

    // TTL 2 phút: cân bằng giữa tốc độ đọc và độ mới của số lượng đăng ký còn chỗ
    private static readonly TimeSpan ListTtl = TimeSpan.FromMinutes(2);

    public async Task<CourseListResult> GetCoursesAsync(CancellationToken ct = default)
    {
        // 1. Thử đọc từ Redis trước; nếu Redis lỗi thì ghi cảnh báo rồi đọc trực tiếp từ CSDL
        try
        {
            var cachedJson = await cache.GetStringAsync(ListKey, ct);
            if (!string.IsNullOrEmpty(cachedJson))
            {
                var cached = JsonSerializer.Deserialize<List<CourseDto>>(cachedJson, JsonSerializerOptions.Web);
                if (cached is not null)
                    return new CourseListResult(cached, FromCache: true);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không thể đọc cache Redis với key {Key}; chuyển sang đọc PostgreSQL.", ListKey);
        }

        // 2. Cache MISS hoặc Redis lỗi: truy vấn CSDL
        var courses = await repo.GetCoursesAsync(ct);

        // 3. Lưu lại vào Redis với TTL 2 phút; nếu Redis lỗi vẫn trả dữ liệu cho client
        try
        {
            var json = JsonSerializer.Serialize(courses, JsonSerializerOptions.Web);
            await cache.SetStringAsync(
                ListKey,
                json,
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ListTtl },
                ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không thể ghi cache Redis với key {Key}.", ListKey);
        }

        return new CourseListResult(courses, FromCache: false);
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        // Xoá cache khi dữ liệu đăng ký thay đổi; lỗi Redis không được làm hỏng thao tác ghi
        try
        {
            await cache.RemoveAsync(ListKey, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không thể xoá cache Redis với key {Key} sau khi cập nhật dữ liệu.", ListKey);
        }
    }
}
