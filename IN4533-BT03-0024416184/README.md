# EduHub mini — Bài tập 03 (IN4533)

Bài làm Bài tập 03 môn **IN4533 — Lập trình Back End**: Redis Cache-Aside, Bảo mật (CORS, Rate Limiting, Secrets, HTTPS) và Kiểm thử tự động (xUnit + WebApplicationFactory).

- **Sinh viên**: Bùi Trung Tín
- **MSSV**: `0024416184`

## Cấu trúc thư mục

```text
sql/
  01-schema.sql                        # Lược đồ PostgreSQL (eduhub_bt03)
  02-seed.sql                          # Dữ liệu mẫu
src/EduHub.MiniApi/
  Program.cs                           # Cấu hình Redis, CORS, Rate Limiting, HTTPS, endpoints
  Caching/CourseService.cs             # Cache-aside cho danh sách khoá học + fallback khi Redis lỗi
  Data/                                # IEduHubRepository & NpgsqlEduHubRepository
  Rules/RegistrationRules.cs           # Quy tắc nghiệp vụ thuần
  appsettings.json                     # Cấu hình mẫu (không chứa mật khẩu thật)
tests/EduHub.MiniApi.Tests/
  Unit/RegistrationRulesTests.cs       # Unit test cho RegistrationRules
  Support/ApiFactory.cs                # WebApplicationFactory thay DB/Redis bằng bản in-memory
  Integration/ApiTests.cs              # Integration test: cache HIT/MISS, invalidation, CORS, 429
docs/
  redis.md                             # Tài liệu lệnh Redis & key của API
  security.md                          # Tài liệu CORS, Rate Limiting, Secret/HTTPS & SQL Injection
docker-compose.yml                     # PostgreSQL 18 + Redis 7 (đọc mật khẩu từ .env)
.env.example                           # Mẫu biến môi trường cho Docker Compose
```

## Chạy và kiểm thử

1. **Khởi động PostgreSQL & Redis**:
   ```bash
   cp .env.example .env
   docker compose up -d
   ```
2. **Đặt chuỗi kết nối (không commit mật khẩu thật)** và chạy API:
   ```bash
   export ConnectionStrings__Default="Host=localhost;Port=5432;Database=eduhub_bt03;Username=postgres;Password=<mat_khau_cua_ban>"
   cd src/EduHub.MiniApi && dotnet run
   ```
3. **Chạy toàn bộ Unit Test và Integration Test**:
   ```bash
   dotnet test
   ```
