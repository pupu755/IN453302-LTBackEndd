# EduHub mini — Bài tập 02 (IN4533)

Bài làm Bài tập 02 môn **IN4533 — Lập trình Back End**: Cơ sở dữ liệu PostgreSQL và REST API với ASP.NET Core Minimal API (.NET 10, Npgsql).

- **Sinh viên**: Bùi Trung Tín
- **MSSV**: `0024416184`

## Cấu trúc thư mục

```text
sql/
  01-schema.sql       # Tạo bảng members, courses, registrations và các ràng buộc
  02-seed.sql         # Dữ liệu mẫu (5 thành viên, 4 khoá học, 7 phiếu đăng ký)
  03-queries.sql      # 3 câu truy vấn SQL (JOIN, LEFT JOIN, GROUP BY)
docs/
  api.md              # Thiết kế REST API và JSON mẫu chuẩn Problem Details RFC 9457
  requests.md         # Các lệnh curl kiểm thử kèm mã HTTP dự kiến
src/
  EduHub.MiniApi.csproj
  Program.cs          # Minimal API với Npgsql truy vấn tham số
  appsettings.json    # Chuỗi kết nối mẫu (không chứa mật khẩu thật)
docker-compose.yml    # PostgreSQL 18 phục vụ chạy cục bộ
```

## Cách cài đặt và chạy

1. **Khởi động PostgreSQL** (chọn cách dùng Docker với `docker-compose.yml`):
   ```bash
   docker compose up -d
   ```
   Hoặc cài PostgreSQL trực tiếp và tạo cơ sở dữ liệu `eduhub_bt02`.
2. **Nạp lược đồ, dữ liệu mẫu và chạy truy vấn kiểm tra**:
   ```bash
   docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/01-schema.sql
   docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/02-seed.sql
   docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/03-queries.sql
   ```
3. **Cấu hình mật khẩu kết nối (không lưu mật khẩu thật trong Git)** và chạy API:
   ```bash
   export ConnectionStrings__Default="Host=localhost;Port=5432;Database=eduhub_bt02;Username=postgres;Password=<mat_khau_cua_ban>"
   cd src && dotnet run
   ```
   API lắng nghe tại `http://localhost:5000`. Kiểm thử theo các lệnh trong `docs/requests.md`.
