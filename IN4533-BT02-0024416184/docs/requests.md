# Lệnh kiểm thử API (curl)

Chạy API ở cổng mặc định `http://localhost:5000` sau khi đã nạp `sql/01-schema.sql` và `sql/02-seed.sql`.

```bash
# 1. Xem danh sách đăng ký của khoá học 1 -> 200 OK
curl -i http://localhost:5000/api/v1/courses/1/registrations

# 2. Tạo phiếu đăng ký mới cho thành viên 5 vào khoá 4 -> 201 Created (kèm header Location)
curl -i -X POST http://localhost:5000/api/v1/courses/4/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId":5}'

# 3. Gửi lại cùng thành viên 5 vào khoá 4 -> 409 Conflict (Problem Details)
curl -i -X POST http://localhost:5000/api/v1/courses/4/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId":5}'

# 4. Xác nhận phiếu đăng ký số 2 -> 200 OK
curl -i -X PATCH http://localhost:5000/api/v1/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status":"confirmed"}'

# 5. Huỷ (xoá) phiếu đăng ký số 8 -> 204 No Content
curl -i -X DELETE http://localhost:5000/api/v1/registrations/8

# 6. Kiểm tra khoá học không tồn tại -> 404 Not Found (Problem Details)
curl -i http://localhost:5000/api/v1/courses/999/registrations
```
