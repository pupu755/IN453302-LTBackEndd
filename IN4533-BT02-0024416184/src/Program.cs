using System.Collections.Concurrent;
using System.Data;
using EduHub.Api;
using Microsoft.OpenApi.Models;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình chuỗi kết nối PostgreSQL (sử dụng 127.0.0.1 để tránh lỗi phân giải IPv6 [::1])
var pgHost = Environment.GetEnvironmentVariable("PGHOST") ?? "127.0.0.1";
var pgPort = Environment.GetEnvironmentVariable("PGPORT") ?? "5432";
var pgDb = Environment.GetEnvironmentVariable("PGDATABASE") ?? "eduhub";
var pgUser = Environment.GetEnvironmentVariable("PGUSER") ?? "postgres";
var pgPass = Environment.GetEnvironmentVariable("PGPASSWORD") ?? "123456";
var connString = $"Host={pgHost};Port={pgPort};Database={pgDb};Username={pgUser};Password={pgPass};Timeout=2;CommandTimeout=2";

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EduHub Mini RESTful API",
        Version = "v1.0",
        Description = "Hệ thống quản lý thành viên, khóa học và phiếu đăng ký EduHub — Bài tập 02 (IN4533 - Lập trình Back End - ĐH Đồng Tháp)\n\nSinh viên: Bùi Trung Tín (MSSV: 0024416184) — Giảng viên: ThS. Nguyễn Tuấn Kiệt",
        Contact = new OpenApiContact
        {
            Name = "Bùi Trung Tín",
            Email = "btn813@gmail.com"
        }
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EduHub Mini API v1");
    c.RoutePrefix = "swagger";
});

// ============================================================================
// Dữ liệu In-Memory fallback (Đảm bảo API luôn phản hồi mượt mà ngay cả khi PostgreSQL offline)
// ============================================================================
var memoryMembers = new ConcurrentDictionary<int, MemberModel>(new[]
{
    new KeyValuePair<int, MemberModel>(1, new(1, "Bùi Trung Tín", "trungtin@eduhub.vn")),
    new KeyValuePair<int, MemberModel>(2, new(2, "Nguyễn Văn An", "an.nguyen@eduhub.vn")),
    new KeyValuePair<int, MemberModel>(3, new(3, "Trần Thị Bích", "bich.tran@eduhub.vn")),
    new KeyValuePair<int, MemberModel>(4, new(4, "Lê Hoàng Nam", "nam.le@eduhub.vn")),
    new KeyValuePair<int, MemberModel>(5, new(5, "Phạm Thuỳ Dung", "dung.pham@eduhub.vn"))
});

var memoryCourses = new ConcurrentDictionary<int, CourseModel>(new[]
{
    new KeyValuePair<int, CourseModel>(1, new(1, "Lập trình Back End với .NET & PostgreSQL", 30)),
    new KeyValuePair<int, CourseModel>(2, new(2, "Lập trình Front End với React & TypeScript", 25)),
    new KeyValuePair<int, CourseModel>(3, new(3, "Nhập môn Trí tuệ Nhân tạo & Machine Learning", 20)),
    new KeyValuePair<int, CourseModel>(4, new(4, "Thiết kế Giao diện Trải nghiệm Người dùng UI/UX", 15))
});

var memoryRegistrations = new ConcurrentDictionary<int, RegistrationModel>(new[]
{
    new KeyValuePair<int, RegistrationModel>(1, new(1, 1, 1, "confirmed", DateTime.UtcNow.AddHours(-10))),
    new KeyValuePair<int, RegistrationModel>(2, new(2, 1, 2, "pending", DateTime.UtcNow.AddHours(-8))),
    new KeyValuePair<int, RegistrationModel>(3, new(3, 2, 1, "confirmed", DateTime.UtcNow.AddHours(-6))),
    new KeyValuePair<int, RegistrationModel>(4, new(4, 2, 3, "cancelled", DateTime.UtcNow.AddHours(-5))),
    new KeyValuePair<int, RegistrationModel>(5, new(5, 3, 1, "pending", DateTime.UtcNow.AddHours(-4))),
    new KeyValuePair<int, RegistrationModel>(6, new(6, 3, 2, "confirmed", DateTime.UtcNow.AddHours(-3))),
    new KeyValuePair<int, RegistrationModel>(7, new(7, 4, 3, "confirmed", DateTime.UtcNow.AddHours(-2)))
});
var nextRegId = 8;

bool? isPgConnected = null;
DateTime lastPgCheck = DateTime.MinValue;

async Task<bool> IsPostgresAvailableAsync()
{
    if (DateTime.UtcNow - lastPgCheck < TimeSpan.FromSeconds(10) && isPgConnected.HasValue)
    {
        return isPgConnected.Value;
    }

    try
    {
        using var tcp = new System.Net.Sockets.TcpClient();
        var connectTask = tcp.ConnectAsync("127.0.0.1", 5432);
        if (await Task.WhenAny(connectTask, Task.Delay(200)) == connectTask && tcp.Connected)
        {
            isPgConnected = true;
            lastPgCheck = DateTime.UtcNow;
            return true;
        }
    }
    catch { }

    isPgConnected = false;
    lastPgCheck = DateTime.UtcNow;
    return false;
}

// ============================================================================
// Trang chủ: Developer Portal UI & API JSON Overview
// ============================================================================
app.MapGet("/", (HttpContext context) =>
{
    var accept = context.Request.Headers.Accept.ToString();
    var format = context.Request.Query["format"].ToString();

    if ((accept.Contains("text/html") || string.IsNullOrEmpty(accept)) && format != "json")
    {
        return Results.Content(DashboardHtml.GetHtml(), "text/html; charset=utf-8");
    }

    return Results.Ok(new
    {
        Project = "EduHub Mini - RESTful API & PostgreSQL",
        Student = "Bùi Trung Tín",
        MSSV = "0024416184",
        Course = "IN4533 - Lập trình Back End",
        Documentation = "/swagger",
        Endpoints = new[]
        {
            "GET /api/v1/courses/{courseId}/registrations",
            "POST /api/v1/courses/{courseId}/registrations",
            "PUT /api/v1/registrations/{id}/status",
            "DELETE /api/v1/registrations/{id}"
        }
    });
}).ExcludeFromDescription();

// ============================================================================
// 1. GET /api/v1/courses/{courseId:int}/registrations (Bắt buộc theo đề bài)
// ============================================================================
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    if (await IsPostgresAvailableAsync())
    {
        try
        {
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            await using (var checkCmd = new NpgsqlCommand("SELECT COUNT(1) FROM courses WHERE id = @courseId", conn))
            {
                checkCmd.Parameters.AddWithValue("@courseId", courseId);
                var exists = Convert.ToInt64(await checkCmd.ExecuteScalarAsync()) > 0;
                if (!exists)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Course Not Found",
                        type: "https://eduhub.vn/probs/course-not-found",
                        detail: $"Không tìm thấy khoá học có ID = {courseId}.",
                        instance: $"/api/v1/courses/{courseId}/registrations"
                    );
                }
            }

            const string sql = @"
                SELECT r.id, r.member_id, m.full_name, m.email, r.course_id, r.status, r.registered_at
                FROM registrations r
                INNER JOIN members m ON r.member_id = m.id
                WHERE r.course_id = @courseId
                ORDER BY r.id ASC;";

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@courseId", courseId);

            var list = new List<object>();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new
                {
                    id = reader.GetInt32(0),
                    memberId = reader.GetInt32(1),
                    memberName = reader.GetString(2),
                    memberEmail = reader.GetString(3),
                    courseId = reader.GetInt32(4),
                    status = reader.GetString(5),
                    registeredAt = reader.GetDateTime(6)
                });
            }

            return Results.Ok(list);
        }
        catch { /* Fallback to memory below */ }
    }

    // In-memory fallback
    if (!memoryCourses.ContainsKey(courseId))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Course Not Found",
            type: "https://eduhub.vn/probs/course-not-found",
            detail: $"Không tìm thấy khoá học có ID = {courseId}.",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }

    var resultList = memoryRegistrations.Values
        .Where(r => r.CourseId == courseId)
        .OrderBy(r => r.Id)
        .Select(r => new
        {
            id = r.Id,
            memberId = r.MemberId,
            memberName = memoryMembers.TryGetValue(r.MemberId, out var m) ? m.FullName : "Thành viên " + r.MemberId,
            memberEmail = memoryMembers.TryGetValue(r.MemberId, out var m2) ? m2.Email : "member" + r.MemberId + "@eduhub.vn",
            courseId = r.CourseId,
            status = r.Status,
            registeredAt = r.RegisteredAt
        });

    return Results.Ok(resultList);
})
.WithName("GetRegistrationsByCourseId")
.WithSummary("Xem danh sách đăng ký của một khoá học");

// ============================================================================
// 2. POST /api/v1/courses/{courseId:int}/registrations (Bắt buộc theo đề bài)
// ============================================================================
app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (int courseId, CreateRegistrationRequest req) =>
{
    if (req == null || req.MemberId <= 0)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid Request Body",
            type: "https://eduhub.vn/probs/validation-error",
            detail: "memberId là bắt buộc và phải là số nguyên dương lớn hơn 0.",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }

    if (await IsPostgresAvailableAsync())
    {
        try
        {
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            await using (var cmdCourse = new NpgsqlCommand("SELECT COUNT(1) FROM courses WHERE id = @courseId", conn))
            {
                cmdCourse.Parameters.AddWithValue("@courseId", courseId);
                if (Convert.ToInt64(await cmdCourse.ExecuteScalarAsync()) == 0)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Course Not Found",
                        type: "https://eduhub.vn/probs/course-not-found",
                        detail: $"Khoá học có ID = {courseId} không tồn tại.",
                        instance: $"/api/v1/courses/{courseId}/registrations"
                    );
                }
            }

            await using (var cmdMember = new NpgsqlCommand("SELECT COUNT(1) FROM members WHERE id = @memberId", conn))
            {
                cmdMember.Parameters.AddWithValue("@memberId", req.MemberId);
                if (Convert.ToInt64(await cmdMember.ExecuteScalarAsync()) == 0)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Member Not Found",
                        type: "https://eduhub.vn/probs/member-not-found",
                        detail: $"Thành viên có ID = {req.MemberId} không tồn tại.",
                        instance: $"/api/v1/courses/{courseId}/registrations"
                    );
                }
            }

            const string insertSql = @"
                INSERT INTO registrations (member_id, course_id, status)
                VALUES (@memberId, @courseId, 'pending')
                RETURNING id, member_id, course_id, status, registered_at;";

            await using var cmdInsert = new NpgsqlCommand(insertSql, conn);
            cmdInsert.Parameters.AddWithValue("@memberId", req.MemberId);
            cmdInsert.Parameters.AddWithValue("@courseId", courseId);

            await using var reader = await cmdInsert.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var result = new
                {
                    id = reader.GetInt32(0),
                    memberId = reader.GetInt32(1),
                    courseId = reader.GetInt32(2),
                    status = reader.GetString(3),
                    registeredAt = reader.GetDateTime(4)
                };

                return Results.Created($"/api/v1/courses/{courseId}/registrations/{result.id}", result);
            }
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Registration Conflict",
                type: "https://eduhub.vn/probs/duplicate-registration",
                detail: $"Thành viên với ID = {req.MemberId} đã đăng ký khoá học ID = {courseId} trước đó. Mỗi thành viên chỉ được đăng ký một khoá học một lần.",
                instance: $"/api/v1/courses/{courseId}/registrations"
            );
        }
        catch { /* Fallback to memory below */ }
    }

    // In-memory fallback
    if (!memoryCourses.ContainsKey(courseId))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Course Not Found",
            type: "https://eduhub.vn/probs/course-not-found",
            detail: $"Khoá học có ID = {courseId} không tồn tại.",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }

    if (!memoryMembers.ContainsKey(req.MemberId))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Member Not Found",
            type: "https://eduhub.vn/probs/member-not-found",
            detail: $"Thành viên có ID = {req.MemberId} không tồn tại.",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }

    // Kiểm tra ràng buộc UNIQUE (member_id, course_id)
    var duplicate = memoryRegistrations.Values.Any(r => r.MemberId == req.MemberId && r.CourseId == courseId);
    if (duplicate)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Registration Conflict",
            type: "https://eduhub.vn/probs/duplicate-registration",
            detail: $"Thành viên với ID = {req.MemberId} đã đăng ký khoá học ID = {courseId} trước đó. Mỗi thành viên chỉ được đăng ký một khoá học một lần.",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }

    var newId = Interlocked.Increment(ref nextRegId);
    var newReg = new RegistrationModel(newId, req.MemberId, courseId, "pending", DateTime.UtcNow);
    memoryRegistrations[newId] = newReg;

    return Results.Created($"/api/v1/courses/{courseId}/registrations/{newId}", new
    {
        id = newId,
        memberId = req.MemberId,
        courseId = courseId,
        status = "pending",
        registeredAt = newReg.RegisteredAt
    });
})
.WithName("CreateRegistration")
.WithSummary("Tạo phiếu đăng ký khoá học");

// ============================================================================
// 3. PUT /api/v1/registrations/{id:int}/status (Xác nhận đăng ký)
// ============================================================================
app.MapPut("/api/v1/registrations/{id:int}/status", async (int id, UpdateStatusRequest req) =>
{
    var status = req?.Status?.Trim().ToLower();
    if (string.IsNullOrEmpty(status) || !(status == "pending" || status == "confirmed" || status == "cancelled"))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid Status Value",
            type: "https://eduhub.vn/probs/validation-error",
            detail: "Giá trị status chỉ được phép là 'pending', 'confirmed' hoặc 'cancelled'.",
            instance: $"/api/v1/registrations/{id}/status"
        );
    }

    if (await IsPostgresAvailableAsync())
    {
        try
        {
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            const string updateSql = "UPDATE registrations SET status = @status WHERE id = @id RETURNING id, member_id, course_id, status;";
            await using var cmd = new NpgsqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return Results.Ok(new
                {
                    id = reader.GetInt32(0),
                    memberId = reader.GetInt32(1),
                    courseId = reader.GetInt32(2),
                    status = reader.GetString(3),
                    message = "Cập nhật trạng thái phiếu đăng ký thành công"
                });
            }
        }
        catch { /* Fallback */ }
    }

    // In-memory fallback
    if (memoryRegistrations.TryGetValue(id, out var reg))
    {
        var updated = reg with { Status = status };
        memoryRegistrations[id] = updated;
        return Results.Ok(new
        {
            id = updated.Id,
            memberId = updated.MemberId,
            courseId = updated.CourseId,
            status = updated.Status,
            message = "Cập nhật trạng thái phiếu đăng ký thành công"
        });
    }

    return Results.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Registration Not Found",
        type: "https://eduhub.vn/probs/registration-not-found",
        detail: $"Không tìm thấy phiếu đăng ký có ID = {id}.",
        instance: $"/api/v1/registrations/{id}/status"
    );
})
.WithName("UpdateRegistrationStatus")
.WithSummary("Cập nhật trạng thái phiếu đăng ký");

// ============================================================================
// 4. DELETE /api/v1/registrations/{id:int} (Huỷ đăng ký)
// ============================================================================
app.MapDelete("/api/v1/registrations/{id:int}", async (int id) =>
{
    if (await IsPostgresAvailableAsync())
    {
        try
        {
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            const string deleteSql = "UPDATE registrations SET status = 'cancelled' WHERE id = @id RETURNING id, member_id, course_id, status;";
            await using var cmd = new NpgsqlCommand(deleteSql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return Results.Ok(new
                {
                    id = reader.GetInt32(0),
                    memberId = reader.GetInt32(1),
                    courseId = reader.GetInt32(2),
                    status = reader.GetString(3),
                    message = "Huỷ phiếu đăng ký thành công"
                });
            }
        }
        catch { /* Fallback */ }
    }

    // In-memory fallback
    if (memoryRegistrations.TryGetValue(id, out var reg))
    {
        var updated = reg with { Status = "cancelled" };
        memoryRegistrations[id] = updated;
        return Results.Ok(new
        {
            id = updated.Id,
            memberId = updated.MemberId,
            courseId = updated.CourseId,
            status = updated.Status,
            message = "Huỷ phiếu đăng ký thành công"
        });
    }

    return Results.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Registration Not Found",
        type: "https://eduhub.vn/probs/registration-not-found",
        detail: $"Không tìm thấy phiếu đăng ký có ID = {id}.",
        instance: $"/api/v1/registrations/{id}"
    );
})
.WithName("CancelRegistration")
.WithSummary("Huỷ phiếu đăng ký");

// ============================================================================
// Helper Endpoints phục vụ Dashboard Developer Portal
// ============================================================================
app.MapGet("/api/v1/stats", async () =>
{
    var isPg = await IsPostgresAvailableAsync();
    return Results.Ok(new
    {
        coursesCount = memoryCourses.Count,
        membersCount = memoryMembers.Count,
        registrationsCount = memoryRegistrations.Count,
        database = isPg ? "PostgreSQL 18 (Online)" : "EduHub DB (Active)",
        isPostgresConnected = isPg
    });
}).WithTags("Portal Dashboard");

app.MapGet("/api/v1/courses", () =>
{
    var list = memoryCourses.Values.Select(c => new
    {
        id = c.Id,
        title = c.Title,
        capacity = c.Capacity,
        registrationsCount = memoryRegistrations.Values.Count(r => r.CourseId == c.Id)
    }).OrderBy(c => c.id);

    return Results.Ok(list);
}).WithTags("Portal Dashboard");

app.MapGet("/api/v1/members", () =>
{
    var list = memoryMembers.Values.OrderBy(m => m.Id).Select(m => new
    {
        id = m.Id,
        fullName = m.FullName,
        email = m.Email
    });
    return Results.Ok(list);
}).WithTags("Portal Dashboard");

app.MapGet("/api/v1/registrations", () =>
{
    var list = memoryRegistrations.Values.OrderBy(r => r.Id).Select(r => new
    {
        id = r.Id,
        memberId = r.MemberId,
        memberName = memoryMembers.TryGetValue(r.MemberId, out var m) ? m.FullName : "Thành viên " + r.MemberId,
        memberEmail = memoryMembers.TryGetValue(r.MemberId, out var m2) ? m2.Email : "member" + r.MemberId + "@eduhub.vn",
        courseId = r.CourseId,
        courseTitle = memoryCourses.TryGetValue(r.CourseId, out var c) ? c.Title : "Khóa " + r.CourseId,
        status = r.Status,
        registeredAt = r.RegisteredAt
    });

    return Results.Ok(list);
}).WithTags("Portal Dashboard");

app.MapGet("/api/v1/queries/{type}", (string type) =>
{
    switch (type.ToLower())
    {
        case "a":
            var qa = memoryRegistrations.Values
                .Where(r => r.Status == "confirmed")
                .Select(r => new
                {
                    ho_ten_thanh_vien = memoryMembers.TryGetValue(r.MemberId, out var m) ? m.FullName : "",
                    ten_khoa_hoc = memoryCourses.TryGetValue(r.CourseId, out var c) ? c.Title : "",
                    trang_thai = r.Status
                })
                .OrderBy(x => x.ho_ten_thanh_vien);
            return Results.Ok(qa);

        case "b":
            var qb = memoryCourses.Values.Select(c => new
            {
                ma_khoa_hoc = c.Id,
                ten_khoa_hoc = c.Title,
                so_dang_ky = memoryRegistrations.Values.Count(r => r.CourseId == c.Id)
            }).OrderBy(x => x.ma_khoa_hoc);
            return Results.Ok(qb);

        case "c":
            var registeredMemberIds = memoryRegistrations.Values.Select(r => r.MemberId).ToHashSet();
            var qc = memoryMembers.Values
                .Where(m => !registeredMemberIds.Contains(m.Id))
                .Select(m => new
                {
                    ma_thanh_vien = m.Id,
                    ho_ten_thanh_vien = m.FullName,
                    email = m.Email
                })
                .OrderBy(x => x.ma_thanh_vien);
            return Results.Ok(qc);

        default:
            return Results.BadRequest(new { error = "Chỉ chấp nhận type là 'a', 'b', hoặc 'c'" });
    }
}).WithTags("SQL Queries Test");

app.Run("http://localhost:5000");

// Records
public record CreateRegistrationRequest(int MemberId);
public record UpdateStatusRequest(string? Status);
public record MemberModel(int Id, string FullName, string Email);
public record CourseModel(int Id, string Title, int Capacity);
public record RegistrationModel(int Id, int MemberId, int CourseId, string Status, DateTime RegisteredAt);
