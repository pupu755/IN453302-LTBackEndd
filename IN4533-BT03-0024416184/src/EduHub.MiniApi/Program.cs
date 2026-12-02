using System.Threading.RateLimiting;
using EduHub.MiniApi;
using EduHub.MiniApi.Caching;
using EduHub.MiniApi.Data;
using EduHub.MiniApi.Rules;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ---- Cơ sở dữ liệu PostgreSQL (Npgsql) ----------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Default.");
builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddScoped<IEduHubRepository, NpgsqlEduHubRepository>();

// ---- Redis Cache (IDistributedCache) -------------------------------------------------------------
builder.Services.AddStackExchangeRedisCache(o =>
{
    o.Configuration = builder.Configuration.GetConnectionString("Redis");
    o.InstanceName = "eduhub:";
});
builder.Services.AddScoped<CourseService>();

// ---- CORS: chỉ cho phép front-end ở http://localhost:5173 ---------------------------------------
const string FrontendCorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy => policy
        .WithOrigins("http://localhost:5173")
        .WithMethods("GET", "POST", "PATCH")
        .WithHeaders("Content-Type")
        .WithExposedHeaders("X-Cache"));
});

// ---- Rate Limiting: giới hạn cố định 5 request ghi / 60 giây ------------------------------------
const string WritesRatePolicy = "writes";
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter(WritesRatePolicy, limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromSeconds(60);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
    options.OnRejected = async (context, ct) =>
    {
        var problem = Results.Problem(
            title: "Quá giới hạn yêu cầu",
            detail: "Bạn đã gửi quá nhiều yêu cầu ghi trong 60 giây. Vui lòng thử lại sau.",
            statusCode: StatusCodes.Status429TooManyRequests,
            type: "https://tools.ietf.org/html/rfc9110#section-15.5.30");
        await problem.ExecuteAsync(context.HttpContext);
    };
});

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Bật HSTS và chuyển hướng HTTPS ở môi trường Production (tránh ảnh hưởng Development và Testing)
if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing"))
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Thứ tự middleware: CORS trước RateLimiter để cả phản hồi 429 vẫn có header CORS
app.UseCors(FrontendCorsPolicy);
app.UseRateLimiter();

var api = app.MapGroup("/api/v1");

// GET /api/v1/courses -> 200 OK kèm header X-Cache: HIT | MISS
api.MapGet("/courses", async (HttpContext http, CourseService courses, CancellationToken ct) =>
{
    var result = await courses.GetCoursesAsync(ct);
    http.Response.Headers["X-Cache"] = result.FromCache ? "HIT" : "MISS";
    return Results.Ok(result.Courses);
});

// POST /api/v1/courses/{courseId}/registrations -> 201 | 400 | 404 | 409 | 429
api.MapPost("/courses/{courseId:int}/registrations", async (int courseId, CreateRegistrationRequest body,
    IEduHubRepository repo, CourseService courses, CancellationToken ct) =>
{
    if (body.MemberId <= 0)
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["memberId"] = ["memberId phải là số nguyên dương lớn hơn 0."],
        });

    var seats = await repo.GetSeatsAsync(courseId, ct);
    if (seats is null)
        return NotFound($"Không tìm thấy khoá học có mã {courseId}.");
    if (!await repo.MemberExistsAsync(body.MemberId, ct))
        return NotFound($"Không tìm thấy thành viên có mã {body.MemberId}.");
    if (!RegistrationRules.HasSeat(seats.Capacity, seats.Active))
        return Conflict("Khoá học đã đủ sĩ số", $"Khoá học {courseId} không còn chỗ trống.");

    var created = await repo.CreateRegistrationAsync(body.MemberId, courseId, ct);
    if (created is null)
        return Conflict("Đăng ký bị trùng",
            $"Thành viên {body.MemberId} đã đăng ký khoá học {courseId} trước đó.");

    // Dữ liệu thay đổi -> xoá cache danh sách khoá học
    await courses.InvalidateAsync(ct);
    return Results.Created($"/api/v1/registrations/{created.Id}", created);
}).RequireRateLimiting(WritesRatePolicy);

// PATCH /api/v1/registrations/{id} -> 200 | 400 | 404 | 409 | 429
api.MapPatch("/registrations/{id:int}", async (int id, UpdateStatusRequest body,
    IEduHubRepository repo, CourseService courses, CancellationToken ct) =>
{
    if (!RegistrationRules.IsValidTargetStatus(body.Status))
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["status"] = ["status chỉ chấp nhận 'confirmed' hoặc 'cancelled'."],
        });

    var current = await repo.GetRegistrationAsync(id, ct);
    if (current is null)
        return NotFound($"Không tìm thấy phiếu đăng ký có mã {id}.");
    if (!RegistrationRules.CanChangeStatus(current.Status, body.Status!))
        return Conflict("Chuyển trạng thái không hợp lệ",
            $"Phiếu {id} không thể chuyển từ '{current.Status}' sang '{body.Status}'.");

    await repo.UpdateStatusAsync(id, body.Status!, ct);
    // Số lượng đăng ký hoạt động có thể thay đổi -> xoá cache danh sách khoá học
    await courses.InvalidateAsync(ct);
    return Results.Ok(current with { Status = body.Status! });
}).RequireRateLimiting(WritesRatePolicy);

app.Run();

static IResult NotFound(string detail) =>
    Results.Problem(title: "Không tìm thấy tài nguyên", detail: detail, statusCode: StatusCodes.Status404NotFound,
        type: "https://tools.ietf.org/html/rfc9110#section-15.5.5");

static IResult Conflict(string title, string detail) =>
    Results.Problem(title: title, detail: detail, statusCode: StatusCodes.Status409Conflict,
        type: "https://tools.ietf.org/html/rfc9110#section-15.5.10");

// Phục vụ WebApplicationFactory<Program> trong dự án kiểm thử tích hợp
public partial class Program { }
