using System.Net;
using System.Net.Http.Json;
using EduHub.MiniApi.Tests.Support;

namespace EduHub.MiniApi.Tests.Integration;

/// <summary>3.2: Integration test qua HTTP bằng ApiFactory (không phụ thuộc PostgreSQL/Redis thật).</summary>
public class ApiTests
{
    [Fact]
    public async Task GetCourses_GoiHaiLan_LanDauMissLanHaiHitVaChiTruyVanMotLan()
    {
        // Arrange
        await using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        // Act
        var first = await client.GetAsync("/api/v1/courses");
        var second = await client.GetAsync("/api/v1/courses");

        // Assert
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("MISS", first.Headers.GetValues("X-Cache").Single());
        Assert.Equal("HIT", second.Headers.GetValues("X-Cache").Single());
        Assert.Equal(1, factory.Repository.CoursesQueryCount);
    }

    [Fact]
    public async Task PostRegistration_ThanhCong_XoaCacheVaLanGetTiepTheoMiss()
    {
        // Arrange
        await using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        var warm = await client.GetAsync("/api/v1/courses");
        Assert.Equal("MISS", warm.Headers.GetValues("X-Cache").Single());

        // Act: thành viên 5 đăng ký khoá 4 (còn chỗ, chưa đăng ký trước đó)
        var created = await client.PostAsJsonAsync("/api/v1/courses/4/registrations", new { memberId = 5 });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var afterWrite = await client.GetAsync("/api/v1/courses");

        // Assert
        Assert.Equal(HttpStatusCode.OK, afterWrite.StatusCode);
        Assert.Equal("MISS", afterWrite.Headers.GetValues("X-Cache").Single());
        Assert.Equal(2, factory.Repository.CoursesQueryCount);
    }

    [Fact]
    public async Task CorsPreflight_OriginHopLeDuocPhep_OriginLaBiTuChoi()
    {
        // Arrange
        await using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        using var allowedReq = new HttpRequestMessage(HttpMethod.Options, "/api/v1/courses");
        allowedReq.Headers.Add("Origin", "http://localhost:5173");
        allowedReq.Headers.Add("Access-Control-Request-Method", "GET");

        using var evilReq = new HttpRequestMessage(HttpMethod.Options, "/api/v1/courses");
        evilReq.Headers.Add("Origin", "https://evil.example");
        evilReq.Headers.Add("Access-Control-Request-Method", "GET");

        // Act
        var allowedRes = await client.SendAsync(allowedReq);
        var evilRes = await client.SendAsync(evilReq);

        // Assert
        Assert.True(allowedRes.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowedOrigins));
        Assert.Contains("http://localhost:5173", allowedOrigins);
        Assert.False(evilRes.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task PostRegistration_VuotQuaGioiHan_Tra429ProblemDetails()
    {
        // Arrange
        await using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        // Act: gửi 5 request hợp lệ trong cửa sổ 60s, request thứ 6 phải bị chặn với 429
        for (var i = 0; i < 5; i++)
        {
            var okOrConflict = await client.PostAsJsonAsync("/api/v1/courses/4/registrations", new { memberId = 5 });
            Assert.NotEqual(HttpStatusCode.TooManyRequests, okOrConflict.StatusCode);
        }

        var limited = await client.PostAsJsonAsync("/api/v1/courses/4/registrations", new { memberId = 5 });

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Equal("application/problem+json", limited.Content.Headers.ContentType?.MediaType);
    }
}
