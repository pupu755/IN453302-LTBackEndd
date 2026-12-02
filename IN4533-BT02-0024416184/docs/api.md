# Thiết kế REST API — registrations

Tài nguyên sử dụng danh từ số nhiều (`courses`, `registrations`), không chứa động từ trong URI; hành động được biểu diễn qua HTTP Method.

| Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khoá học | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `404 Not Found`, `500 Internal Server Error` |
| Tạo đăng ký | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` | `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error` |
| Xác nhận đăng ký | `PATCH` | `/api/v1/registrations/{id}` | `200 OK` | `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error` |
| Huỷ đăng ký | `DELETE` | `/api/v1/registrations/{id}` | `204 No Content` | `404 Not Found`, `500 Internal Server Error` |

## JSON mẫu cho chức năng tạo đăng ký

### Request (`POST /api/v1/courses/2/registrations`)

```json
{
  "memberId": 5
}
```

### Response thành công (`201 Created`)

Header `Location: /api/v1/registrations/8`

```json
{
  "id": 8,
  "memberId": 5,
  "courseId": 2,
  "status": "pending"
}
```

### Response lỗi trùng đăng ký (`409 Conflict`, Problem Details RFC 9457)

Header `Content-Type: application/problem+json`

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Đăng ký bị trùng",
  "status": 409,
  "detail": "Thành viên 5 đã đăng ký khoá học 2 trước đó.",
  "instance": "/api/v1/courses/2/registrations"
}
```
