# EduHub.Api — Ch03B (IN4533)

Bài làm Chương 3 phần B môn **IN4533 — Lập trình Back End**: Cache nhiều tầng (`IMemoryCache`, Redis, Output Cache), Typed `HttpClient` + Resilience (Polly), ASP.NET Core Identity + JWT Bearer, Authorization Policy và CORS.

- **Sinh viên**: Bùi Trung Tín
- **MSSV**: `0024416184`

## Các nội dung đã hoàn thiện

- **T1 (`Services/CourseCache.cs`)**: `IMemoryCache` cache-aside cho `GET /api/courses/{id}` (`AbsoluteExpiration` 5 phút, `SlidingExpiration` 1 phút, không cache `null`), xoá khi cập nhật/xoá/đăng ký.
- **T2 (`Program.cs`, `Services/CourseCache.cs`)**: Redis (`AddStackExchangeRedisCache`, `InstanceName = "eduhub:"`) cho danh sách khoá học với khoá phiên bản `courses:list:version` và fallback đọc CSDL nếu Redis gián đoạn.
- **T3 (`Program.cs`, `Controllers/CoursesController.cs`)**: Output Caching (`Catalog`, 60 giây, tag `courses`, `SetVaryByHeader("Origin")`), `[ResponseCache]` (`max-age=30`), tự động `EvictByTagAsync("courses")` sau POST/PUT/DELETE.
- **T4 (`Program.cs`, `Weather/WeatherClient.cs`, `Controllers/WeatherController.cs`)**: Typed `HttpClient` + `AddStandardResilienceHandler` (timeout, retry mũ có jitter cho GET, circuit breaker), ánh xạ lỗi sang Problem Details 502/503/504.
- **T5 (`Program.cs`, `Services/TokenService.cs`, `Controllers/AuthController.cs`)**: Identity + JWT (`register`, `login`, `me`), chạy `IdentitySeeder` trong Development.
- **T6 (`Program.cs`, `Controllers/*`)**: Chính sách phân quyền `AdminOnly` và `CanDeleteCourses`, bảo vệ các endpoint ghi/quản trị, cấu hình CORS chỉ cho phép `http://localhost:5173` (đặt `UseCors` trước `UseAuthentication`).

## Chạy và kiểm thử

1. **Khởi động PostgreSQL & Redis**:
   ```bash
   docker compose up -d
   ```
2. **Đặt chuỗi kết nối** (không lưu mật khẩu thật trong `appsettings.json` lên Git) và chạy ở Development:
   ```bash
   export ConnectionStrings__Default="Host=localhost;Port=5432;Database=eduhub_ch03b;Username=postgres;Password=<mat_khau_cua_ban>"
   dotnet run
   ```
   Tài liệu Scalar tại `http://localhost:5081/scalar/v1`.
3. **Chạy kịch bản kiểm thử**:
   ```bash
   bash scripts/smoke.sh
   ```
