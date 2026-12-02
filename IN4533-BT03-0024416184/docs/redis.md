# Phần 1.1 — Redis bằng Docker và redis-cli

Dựng PostgreSQL 18 và Redis 7 bằng `docker-compose.yml` đi kèm:

```bash
cp .env.example .env
docker compose up -d
docker compose exec redis redis-cli
```

## Lệnh đã chạy và kết quả

| Lệnh | Kết quả | Ý nghĩa |
|---|---|---|
| `PING` | `PONG` | Kiểm tra kết nối tới Redis server thành công |
| `SET eduhub:hello "xin chao"` | `OK` | Lưu cặp key/value dạng chuỗi vào Redis |
| `GET eduhub:hello` | `"xin chao"` | Đọc giá trị của key vừa lưu |
| `EXPIRE eduhub:hello 30` | `(integer) 1` | Đặt thời gian sống (TTL) 30 giây cho key |
| `TTL eduhub:hello` (lần 1) | `(integer) 28` | Kiểm tra số giây còn lại trước khi hết hạn |
| `TTL eduhub:hello` (lần 2, sau vài giây) | `(integer) 23` | Thời gian sống giảm dần theo thời gian thực |
| `SET eduhub:temp "tam" EX 5` | `OK` | Tạo key kèm TTL 5 giây trong một lệnh |
| `GET eduhub:temp` (sau 5 giây) | `(nil)` | Key đã tự hết hạn và bị Redis thu hồi |
| `INCR eduhub:counter` (lần 1) | `(integer) 1` | Khởi tạo và tăng bộ đếm nguyên tử lên 1 |
| `INCR eduhub:counter` (lần 2) | `(integer) 2` | Tăng bộ đếm nguyên tử lên 2 |
| `DEL eduhub:hello` | `(integer) 1` | Xoá chủ động key khỏi Redis |
| `GET eduhub:hello` | `(nil)` | Xác nhận key không còn tồn tại |
| `TTL eduhub:hello` | `(integer) -2` | Mã `-2` nghĩa là key không tồn tại trong Redis |

## Key của API trong Redis

1. Sau khi gọi `GET http://localhost:5003/api/v1/courses` (lần 1: `X-Cache: MISS`, lần 2: `X-Cache: HIT`), kiểm tra trong `redis-cli`:
   ```text
   127.0.0.1:6379> SCAN 0 MATCH eduhub:*
   1) "0"
   2) 1) "eduhub:courses:list"
   127.0.0.1:6379> TTL eduhub:courses:list
   (integer) 118
   ```
   Key có tiền tố `eduhub:` (từ `InstanceName`) và TTL tối đa 120 giây (2 phút).

2. Sau khi gọi `POST http://localhost:5003/api/v1/courses/4/registrations` thành công, API gọi `CourseService.InvalidateAsync()` để xoá cache cũ:
   ```text
   127.0.0.1:6379> EXISTS eduhub:courses:list
   (integer) 0
   ```
   Lần `GET /api/v1/courses` kế tiếp sẽ trả `X-Cache: MISS` và nạp lại số liệu sĩ số mới từ PostgreSQL.
