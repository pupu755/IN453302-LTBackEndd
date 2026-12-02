using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Đọc chuỗi kết nối PostgreSQL từ cấu hình (appsettings hoặc biến môi trường ConnectionStrings__Default)
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Default.");
builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

var api = app.MapGroup("/api/v1");

// GET /api/v1/courses/{courseId}/registrations -> 200 OK | 404 Problem Details
api.MapGet("/courses/{courseId:int}/registrations", async (int courseId, NpgsqlDataSource db, CancellationToken ct) =>
{
    await using var conn = await db.OpenConnectionAsync(ct);

    if (!await ExistsAsync(conn, "SELECT EXISTS (SELECT 1 FROM courses WHERE id = @id)", courseId, ct))
        return NotFoundProblem($"Không tìm thấy khoá học có mã {courseId}.");

    // Truy vấn có tham số @courseId để phòng chống SQL injection
    await using var cmd = new NpgsqlCommand("""
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        WHERE r.course_id = @courseId
        ORDER BY r.id
        """, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    var list = new List<RegistrationItemDto>();
    await using var reader = await cmd.ExecuteReaderAsync(ct);
    while (await reader.ReadAsync(ct))
    {
        list.Add(new RegistrationItemDto(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetInt32(3),
            reader.GetString(4)));
    }

    return Results.Ok(list);
});

// POST /api/v1/courses/{courseId}/registrations -> 201 Created | 400 | 404 | 409
api.MapPost("/courses/{courseId:int}/registrations", async (int courseId, CreateRegistrationRequest body,
    NpgsqlDataSource db, CancellationToken ct) =>
{
    if (body.MemberId <= 0)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["memberId"] = ["memberId phải là số nguyên dương lớn hơn 0."],
        });
    }

    await using var conn = await db.OpenConnectionAsync(ct);

    if (!await ExistsAsync(conn, "SELECT EXISTS (SELECT 1 FROM courses WHERE id = @id)", courseId, ct))
        return NotFoundProblem($"Không tìm thấy khoá học có mã {courseId}.");

    if (!await ExistsAsync(conn, "SELECT EXISTS (SELECT 1 FROM members WHERE id = @id)", body.MemberId, ct))
        return NotFoundProblem($"Không tìm thấy thành viên có mã {body.MemberId}.");

    // Kiểm tra sĩ số còn trống (chỉ đếm các phiếu chưa huỷ)
    await using (var seatCmd = new NpgsqlCommand("""
        SELECT COUNT(r.id) >= c.capacity
        FROM courses c
        LEFT JOIN registrations r ON r.course_id = c.id AND r.status <> 'cancelled'
        WHERE c.id = @courseId
        GROUP BY c.id, c.capacity
        """, conn))
    {
        seatCmd.Parameters.AddWithValue("courseId", courseId);
        var isFull = (bool)(await seatCmd.ExecuteScalarAsync(ct))!;
        if (isFull)
            return ConflictProblem("Khoá học đã đủ sĩ số", $"Khoá học {courseId} không còn chỗ trống.");
    }

    try
    {
        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO registrations (member_id, course_id)
            VALUES (@memberId, @courseId)
            RETURNING id, member_id, course_id, status
            """, conn);
        insertCmd.Parameters.AddWithValue("memberId", body.MemberId);
        insertCmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await insertCmd.ExecuteReaderAsync(ct);
        await reader.ReadAsync(ct);
        var created = new RegistrationDto(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetInt32(2),
            reader.GetString(3));

        return Results.Created($"/api/v1/registrations/{created.Id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        // Ràng buộc UNIQUE(member_id, course_id) chặn đăng ký trùng ngay cả khi gọi đồng thời
        return ConflictProblem("Đăng ký bị trùng",
            $"Thành viên {body.MemberId} đã đăng ký khoá học {courseId} trước đó.");
    }
});

// PATCH /api/v1/registrations/{id} -> 200 OK | 400 | 404 | 409 (xác nhận hoặc huỷ phiếu)
api.MapPatch("/registrations/{id:int}", async (int id, UpdateStatusRequest body,
    NpgsqlDataSource db, CancellationToken ct) =>
{
    if (body.Status is not ("confirmed" or "cancelled"))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["status"] = ["status chỉ chấp nhận 'confirmed' hoặc 'cancelled'."],
        });
    }

    await using var conn = await db.OpenConnectionAsync(ct);

    await using var getCmd = new NpgsqlCommand(
        "SELECT member_id, course_id, status FROM registrations WHERE id = @id", conn);
    getCmd.Parameters.AddWithValue("id", id);

    int memberId, courseId;
    string currentStatus;
    await using (var reader = await getCmd.ExecuteReaderAsync(ct))
    {
        if (!await reader.ReadAsync(ct))
            return NotFoundProblem($"Không tìm thấy phiếu đăng ký có mã {id}.");

        memberId = reader.GetInt32(0);
        courseId = reader.GetInt32(1);
        currentStatus = reader.GetString(2);
    }

    // Chỉ cho phép: pending -> confirmed/cancelled, confirmed -> cancelled
    var allowed = (currentStatus, body.Status) is
        ("pending", "confirmed") or
        ("pending", "cancelled") or
        ("confirmed", "cancelled");
    if (!allowed)
        return ConflictProblem("Chuyển trạng thái không hợp lệ",
            $"Không thể chuyển phiếu {id} từ '{currentStatus}' sang '{body.Status}'.");

    await using var updateCmd = new NpgsqlCommand(
        "UPDATE registrations SET status = @status WHERE id = @id", conn);
    updateCmd.Parameters.AddWithValue("status", body.Status);
    updateCmd.Parameters.AddWithValue("id", id);
    await updateCmd.ExecuteNonQueryAsync(ct);

    return Results.Ok(new RegistrationDto(id, memberId, courseId, body.Status));
});

// DELETE /api/v1/registrations/{id} -> 204 No Content | 404 Problem Details
api.MapDelete("/registrations/{id:int}", async (int id, NpgsqlDataSource db, CancellationToken ct) =>
{
    await using var conn = await db.OpenConnectionAsync(ct);
    await using var delCmd = new NpgsqlCommand("DELETE FROM registrations WHERE id = @id", conn);
    delCmd.Parameters.AddWithValue("id", id);

    var affected = await delCmd.ExecuteNonQueryAsync(ct);
    return affected == 0
        ? NotFoundProblem($"Không tìm thấy phiếu đăng ký có mã {id}.")
        : Results.NoContent();
});

app.Run();

static async Task<bool> ExistsAsync(NpgsqlConnection conn, string sql, int id, CancellationToken ct)
{
    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("id", id);
    return (bool)(await cmd.ExecuteScalarAsync(ct))!;
}

static IResult NotFoundProblem(string detail) =>
    Results.Problem(
        title: "Không tìm thấy tài nguyên",
        detail: detail,
        statusCode: StatusCodes.Status404NotFound,
        type: "https://tools.ietf.org/html/rfc9110#section-15.5.5");

static IResult ConflictProblem(string title, string detail) =>
    Results.Problem(
        title: title,
        detail: detail,
        statusCode: StatusCodes.Status409Conflict,
        type: "https://tools.ietf.org/html/rfc9110#section-15.5.10");

public record CreateRegistrationRequest(int MemberId);
public record UpdateStatusRequest(string? Status);
public record RegistrationDto(int Id, int MemberId, int CourseId, string Status);
public record RegistrationItemDto(int Id, int MemberId, string MemberName, int CourseId, string Status);
