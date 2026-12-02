using System.Net.Http.Json;

namespace EduHub.Api.Weather;

/// <summary>Typed HttpClient gọi API thời tiết (được IHttpClientFactory và Polly quản lý).</summary>
public class WeatherClient(HttpClient http)
{
    private const string Fields = "current=temperature_2m,wind_speed_10m";

    public Task<WeatherResponse?> GetCurrentAsync(double lat, double lon, CancellationToken ct = default)
    {
        // Dùng Invariant để dấu thập phân luôn là '.' kể cả khi OS chạy locale tiếng Việt
        var url = FormattableString.Invariant($"v1/forecast?latitude={lat}&longitude={lon}&{Fields}");
        return http.GetFromJsonAsync<WeatherResponse>(url, ct);
    }
}
