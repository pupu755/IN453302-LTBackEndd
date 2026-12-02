# EduHub.Api — Ch03A (IN4533)

Bài làm Chương 3 phần A môn **IN4533 — Lập trình Back End**: ASP.NET Core Web API (Controller-based, .NET 10), Entity Framework Core 10 + PostgreSQL, OpenAPI & Scalar, Problem Details RFC 9457.

- **Sinh viên**: Bùi Trung Tín
- **MSSV**: `0024416184`

## Các nội dung đã hoàn thiện

- **T1 (`Program.cs`)**: Cấu hình `AddControllers` (enum dạng camelCase), `AddProblemDetails`, `AddOpenApi`, `AddRouting(LowercaseUrls = true)`, `AddDbContext<AppDbContext>` dùng Npgsql, đăng ký DI (`IClock` Singleton, repository & service Scoped), tự động migrate + seed ở Development (bỏ qua khi `EF.IsDesignTime`), middleware pipeline đầy đủ.
- **T2 (`Dtos/`, `Mapping/`)**: Data Annotations cho toàn bộ Request DTO (`CreateCourseRequest`, `UpdateCourseRequest`, `CreateMemberRequest`, `CreateRegistrationRequest`, `UpdateRegistrationStatusRequest`) và các lớp extension mapping hai chiều.
- **T3 (`Data/`, `Migrations/`)**: `AppDbContext.OnModelCreating`, 3 lớp `IEntityTypeConfiguration` (`courses`, `members`, `registrations`), ràng buộc `CHECK`, `UNIQUE`, `DeleteBehavior.Restrict`, migration `InitialCreate`.
- **T4–T6 (`Data/CourseRepository.cs`, `Services/`, `Controllers/`)**: CRUD khoá học, thành viên, đăng ký (kiểm tra sĩ số, chuyển trạng thái hợp lệ, bắt `UniqueViolation`), truy vấn LINQ `AsNoTracking` + `EF.Functions.ILike` + phân trang không N+1, gắn đầy đủ `[ProducesResponseType]`.

## Chạy và kiểm thử

1. **Khởi động PostgreSQL**:
   ```bash
   docker compose up -d
   ```
2. **Đặt chuỗi kết nối (không lưu mật khẩu thật trong Git)** và chạy API:
   ```bash
   export ConnectionStrings__Default="Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=<mat_khau_cua_ban>"
   dotnet run
   ```
   Tài liệu Scalar tại `http://localhost:5080/scalar/v1`.
3. **Chạy script kiểm thử** (trên CSDL trống để đúng dữ liệu mẫu):
   ```bash
   bash scripts/smoke.sh
   ```
