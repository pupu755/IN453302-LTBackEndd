using System.Text.Json;
using EduHub.Api.Dtos;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace EduHub.Api.Services;

/// <summary>
/// Quản lý cache hai tầng: IMemoryCache cho chi tiết khoá học và Redis cho danh sách khoá học.
/// </summary>
public sealed class CourseCache : ICourseCache
{
    // Khoá phiên bản: khi đổi version trong Redis, toàn bộ khoá danh sách cũ tự động bị bỏ qua
    private const string VersionKey = "courses:list:version";

    private readonly IMemoryCache _memory;
    private readonly IDistributedCache _distributed;
    private readonly ILogger<CourseCache> _logger;

    public CourseCache(IMemoryCache memory, IDistributedCache distributed, ILogger<CourseCache> logger)
    {
        _memory = memory;
        _distributed = distributed;
        _logger = logger;
    }

    private static string DetailKey(int id) => $"course:{id}";

    // ---- ch3b-T1: IMemoryCache (cache-aside cho chi tiết khoá học) -------------------------------

    public async Task<CourseDetailDto?> GetOrLoadDetailAsync(int id, Func<Task<CourseDetailDto?>> load)
    {
        var key = DetailKey(id);
        if (_memory.TryGetValue(key, out CourseDetailDto? cached))
            return cached;

        var loaded = await load();
        if (loaded is not null)
        {
            // Chỉ lưu khi tìm thấy khoá học; tuyệt đối không cache kết quả null
            _memory.Set(key, loaded, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(1)
            });
        }

        return loaded;
    }

    public void RemoveDetail(int id) => _memory.Remove(DetailKey(id));

    // ---- ch3b-T2: Redis IDistributedCache (cache-aside kèm khoá phiên bản) -----------------------

    public async Task<IReadOnlyList<CourseDetailDto>> GetOrLoadListAsync(
        string? search, int page, int size, Func<Task<IReadOnlyList<CourseDetailDto>>> load)
    {
        var term = Uri.EscapeDataString((search ?? "").Trim().ToLowerInvariant());
        if (term.Length > 100)
            return await load();

        string? cacheKey = null;
        try
        {
            var version = await _distributed.GetStringAsync(VersionKey) ?? "0";
            cacheKey = $"courses:list:v{version}:{term}:{page}:{size}";

            var json = await _distributed.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(json))
            {
                var cached = JsonSerializer.Deserialize<List<CourseDetailDto>>(json, JsonSerializerOptions.Web);
                if (cached is not null)
                    return cached;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể đọc Redis cache cho danh sách khoá học; chuyển sang CSDL.");
        }

        var loaded = await load();

        if (cacheKey is not null)
        {
            try
            {
                var json = JsonSerializer.Serialize(loaded, JsonSerializerOptions.Web);
                await _distributed.SetStringAsync(cacheKey, json, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể ghi Redis cache với key {Key}.", cacheKey);
            }
        }

        return loaded;
    }

    public async Task InvalidateListsAsync()
    {
        // Đổi version ngẫu nhiên để vô hiệu hoá toàn bộ cache danh sách mà không cần SCAN key
        try
        {
            var nextVersion = Guid.NewGuid().ToString("N");
            await _distributed.SetStringAsync(VersionKey, nextVersion, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể cập nhật version cache danh sách trong Redis.");
        }
    }
}
