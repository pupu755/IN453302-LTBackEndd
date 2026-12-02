# Phần 2 — Bảo mật

## 2.1 CORS

Chính sách CORS `"Frontend"` trong `Program.cs` chỉ cho phép origin `http://localhost:5173`, các phương thức `GET`, `POST`, `PATCH`, header `Content-Type` và expose header `X-Cache`.

### Kiểm thử preflight với origin hợp lệ (`http://localhost:5173`)

```bash
curl -i -X OPTIONS http://localhost:5003/api/v1/courses \
  -H "Origin: http://localhost:5173" \
  -H "Access-Control-Request-Method: GET"
```

Kết quả mong đợi:

```http
HTTP/1.1 204 No Content
Access-Control-Allow-Origin: http://localhost:5173
Access-Control-Allow-Methods: GET, POST, PATCH
Vary: Origin
```

### Kiểm thử preflight với origin lạ (`https://evil.example`)

```bash
curl -i -X OPTIONS http://localhost:5003/api/v1/courses \
  -H "Origin: https://evil.example" \
  -H "Access-Control-Request-Method: GET"
```

Kết quả mong đợi:

```http
HTTP/1.1 204 No Content
Vary: Origin
```

**Giải thích:** Vì origin `https://evil.example` không nằm trong danh sách `.WithOrigins("http://localhost:5173")`, middleware CORS của ASP.NET Core không trả header `Access-Control-Allow-Origin`. Trình duyệt khi đọc phản hồi preflight sẽ chặn mã JavaScript ở trang lạ truy cập dữ liệu từ API.

## 2.2 Rate limiting

Cấu hình `FixedWindowRateLimiter` với tên chính sách `"writes"` áp dụng cho hai endpoint ghi (`POST /api/v1/courses/{courseId}/registrations` và `PATCH /api/v1/registrations/{id}`):

- Giới hạn: **5 request / 60 giây** (`PermitLimit = 5`, `Window = 60s`, `QueueLimit = 0`).
- Khi vượt giới hạn, API trả mã **`429 Too Many Requests`** với nội dung chuẩn Problem Details (`application/problem+json`):

```http
HTTP/1.1 429 Too Many Requests
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.30",
  "title": "Quá giới hạn yêu cầu",
  "status": 429,
  "detail": "Bạn đã gửi quá nhiều yêu cầu ghi trong 60 giây. Vui lòng thử lại sau."
}
```

## 2.3 Secret và HTTPS

- **Lưu trữ chuỗi kết nối:** Không lưu mật khẩu thật trong `appsettings.json` hay `docker-compose.yml`. Ở môi trường `Development`, dùng `dotnet user-secrets` hoặc biến môi trường; ở Production, truyền qua biến môi trường `ConnectionStrings__Default`.
  ```bash
  dotnet user-secrets init --project src/EduHub.MiniApi
  dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=eduhub_bt03;Username=postgres;Password=<mat_khau_cua_ban>" --project src/EduHub.MiniApi
  ```
- **HTTPS Redirection và HSTS:** `app.UseHsts()` và `app.UseHttpsRedirection()` được bật ngoài môi trường `Development` và `Testing` (tức chỉ kích hoạt ở `Production`/`Staging`) để tránh lỗi chứng chỉ khi chạy thử cục bộ hoặc kiểm thử tích hợp qua `TestServer`.

## Vì sao truy vấn tham số chống được SQL injection?

Truy vấn tham số gửi câu lệnh SQL khung cố định (ví dụ `WHERE id = @id`) và giá trị tham số ở hai phần tách biệt tới PostgreSQL. Máy chủ CSDL biên dịch cấu trúc câu lệnh trước khi gắn giá trị vào vị trí tham số, nên dữ liệu người dùng nhập vào luôn được hiểu là giá trị thuần túy chứ không bao giờ được phân tích như cú pháp SQL. Ví dụ nếu kẻ tấn công truyền chuỗi `' OR 1=1 --` vào tham số `@email`, PostgreSQL chỉ tìm đúng dòng có email bằng đúng chuỗi `' OR 1=1 --` thay vì thực thi điều kiện `OR 1=1` để lấy toàn bộ bảng. Nhờ vậy cấu trúc truy vấn không bị thay đổi dù đầu vào chứa ký tự đặc biệt.
