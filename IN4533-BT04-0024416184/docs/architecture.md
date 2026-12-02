# Phần 4 — Kiến trúc

## Sơ đồ lớp

```mermaid
flowchart TB
    Client["Client / Nginx (:8080)"]
    subgraph Presentation["Tầng Presentation (HTTP Endpoints & Middleware)"]
        MW["UseForwardedHeaders, ExceptionHandler, X-Instance"]
        EP["Minimal API Endpoints (/health, /api/v1/...)"]
    end
    subgraph Application["Tầng Application / Nghiệp vụ"]
        Rules["Kiểm tra đầu vào, sĩ số khoá học, chuyển trạng thái phiếu"]
        Pub["IRegistrationEventPublisher (phát sự kiện bất đồng bộ)"]
    end
    subgraph Infrastructure["Tầng Infrastructure (CSDL & Messaging)"]
        PG["NpgsqlDataSource + Truy vấn SQL tham số (PostgreSQL)"]
        Kafka["KafkaRegistrationEventPublisher -> topic registration-created"]
        Worker["EmailWorker (BackgroundService) + bảng email_log"]
    end

    Client --> MW --> EP --> Rules
    Rules --> PG
    Rules --> Pub --> Kafka --> Worker
    Worker --> PG
```

Ánh xạ các đoạn code trong `src/Program.cs`:
- **Tầng Presentation**: cấu hình `ForwardedHeadersOptions`, middleware `UseForwardedHeaders()`, `UseExceptionHandler()`, `UseStatusCodePages()`, middleware gắn `X-Instance`, và phần định tuyến `app.MapGet` / `app.MapPost` / `app.MapPatch` đọc request và trả `Results.Ok` / `Results.Created` / Problem Details.
- **Tầng Application**: kiểm tra hợp lệ `MemberId <= 0`, `Status` hợp lệ, luật còn chỗ (`COUNT(r.id) >= c.capacity`), quy tắc chuyển trạng thái (`current == "cancelled"`), và phát sự kiện `RegistrationCreated` qua `IRegistrationEventPublisher`.
- **Tầng Infrastructure**: `NpgsqlDataSource`, các câu lệnh `NpgsqlCommand` tham số hoá tới PostgreSQL, và lớp `KafkaRegistrationEventPublisher` trong `src/Messaging/RegistrationEventPublisher.cs`.

## Command và Query

| Endpoint | Command hay Query | Tên |
|---|---|---|
| `GET /api/v1/courses/{courseId}/registrations` | Query | `GetCourseRegistrationsQuery` |
| `POST /api/v1/courses/{courseId}/registrations` | Command | `CreateRegistrationCommand` |
| `PATCH /api/v1/registrations/{id}` | Command | `UpdateRegistrationStatusCommand` |

## Aggregate

- **Aggregate Root**: `Course` (Khoá học).
- **Entity con thuộc Aggregate**: `Registration` (Phiếu đăng ký thuộc khoá học).
- **Aggregate khác chỉ tham chiếu bằng Id**: `Member` (Phiếu đăng ký chỉ giữ `member_id` để liên kết, không nhúng thực thể `Member` vào vòng đời thay đổi của `Course`).

Hai luật bất biến (invariants) mà Aggregate này bảo vệ:
1. **Không vượt quá sĩ số khoá học**: tổng số phiếu đăng ký đang hoạt động (`status <> 'cancelled'`) của một `Course` không bao giờ được vượt quá `Course.capacity`.
2. **Không đăng ký trùng và chuyển trạng thái hợp lệ**: mỗi `member_id` chỉ có tối đa một `Registration` trong cùng một `Course`, và một phiếu đã ở trạng thái `cancelled` thì không thể chuyển sang trạng thái khác.
