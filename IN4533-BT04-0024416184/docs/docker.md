# Phần 1 — Docker

## Lệnh đã dùng

| Việc | Lệnh |
|---|---|
| Build image API | `docker build -t eduhub-miniapi .` |
| Dựng và chạy cả hệ thống | `docker compose up -d --build` |
| Xem log một service | `docker compose logs -f api1` |
| Dừng, giữ dữ liệu | `docker compose down` |
| Dừng, xoá cả volume | `docker compose down -v` |

## Chứng minh dữ liệu còn sau `down` / `up`

Quy trình kiểm chứng với named volume `pgdata`:

```text
# 1. Tạo mới một phiếu đăng ký qua Nginx
curl -i -X POST http://localhost:8080/api/v1/courses/4/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 5}'
# -> HTTP/1.1 201 Created  {"id":8,"memberId":5,"courseId":4,"status":"pending"}

# 2. Dừng toàn bộ container và gỡ mạng, vẫn giữ nguyên volume
docker compose down

# 3. Khởi động lại hệ thống
docker compose up -d

# 4. Đọc lại danh sách đăng ký của khoá 4
curl -s http://localhost:8080/api/v1/courses/4/registrations
# -> [{"id":8,"memberId":5,"memberName":"Huỳnh Quốc Bảo","courseId":4,"status":"pending"}]
```

**Giải thích:** Dữ liệu vẫn còn sau khi chạy `docker compose down` vì PostgreSQL lưu tập tin dữ liệu trong named volume `pgdata` (được Docker quản lý độc lập với vòng đời container tại `/var/lib/postgresql`). Dữ liệu chỉ bị xoá khi chạy `docker compose down -v` hoặc `docker volume rm` để xoá tường minh volume `pgdata`.
