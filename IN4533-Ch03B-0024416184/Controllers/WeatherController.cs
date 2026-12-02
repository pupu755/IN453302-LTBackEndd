using System.Text.Json;
using EduHub.Api.Weather;
using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace EduHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController(WeatherClient client) : ControllerBase
{
    /// <summary>Lấy thời tiết hiện tại (mặc định: Cao Lãnh) qua typed HttpClient có resilience.</summary>
    [HttpGet]
    [ProducesResponseType<CurrentWeather>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout)]
    public async Task<IActionResult> Get(double lat = 10.46, double lon = 105.63, CancellationToken ct = default)
    {
        try
        {
            var weather = await client.GetCurrentAsync(lat, lon, ct);
            if (weather is null)
                return Problem(
                    title: "Bad Gateway",
                    detail: "Dịch vụ thời tiết trả về dữ liệu rỗng.",
                    statusCode: StatusCodes.Status502BadGateway);

            return Ok(weather.Current);
        }
        catch (TimeoutRejectedException)
        {
            return Problem(
                title: "Gateway Timeout",
                detail: "Dịch vụ thời tiết phản hồi quá chậm.",
                statusCode: StatusCodes.Status504GatewayTimeout);
        }
        catch (BrokenCircuitException)
        {
            return Problem(
                title: "Service Unavailable",
                detail: "Mạch bảo vệ đang mở do dịch vụ thời tiết gặp lỗi liên tiếp.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Problem(
                title: "Bad Gateway",
                detail: "Không thể kết nối hoặc nhận mã lỗi từ dịch vụ thời tiết.",
                statusCode: StatusCodes.Status502BadGateway);
        }
        catch (JsonException)
        {
            return Problem(
                title: "Bad Gateway",
                detail: "Dữ liệu JSON từ dịch vụ thời tiết không hợp lệ.",
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
