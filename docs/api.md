<!-- docs/api.md -->
# Thiết kế REST API: registrations

| Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khoá học | GET | `/api/v1/courses/{courseId}/registrations` | 200 OK | 400 (id không hợp lệ), 404 (không có khoá học) |
| Tạo đăng ký | POST | `/api/v1/courses/{courseId}/registrations` | 201 Created | 400 (body sai/thiếu `memberId`), 404 (không có khoá học hoặc thành viên), 409 (đã đăng ký khoá này rồi, hoặc khoá đã đủ chỗ) |
| Xác nhận đăng ký | PATCH | `/api/v1/registrations/{id}` | 200 OK | 400 (status không hợp lệ), 404 (không có phiếu), 409 (phiếu đã `cancelled`, không xác nhận được) |
| Huỷ đăng ký | PATCH | `/api/v1/registrations/{id}` | 200 OK | 400 (status không hợp lệ), 404 (không có phiếu), 409 (phiếu đã `cancelled` rồi) |

Body của xác nhận: `{ "status": "confirmed" }`. Body của huỷ: `{ "status": "cancelled" }`.

## Tạo đăng ký: JSON mẫu

### 1. Request

```http
POST /api/v1/courses/2/registrations HTTP/1.1
HOST: localhost:5000
Content-Type: application/json

{
    "memberId": 3
}
```

### 2. Response thành công

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /api/v1/registrations/7

{
    "id": 7,
    "memberId": 3,
    "courseId": 2,
    "status": "pending"
}
```

### 3. Response lỗi (trùng đăng ký)

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://eduhub.example.com/problems/duplicate-registration",
  "title": "Duplicate registration",
  "status": 409,
  "detail": "Thành viên 3 đã đăng ký khoá học 2.",
  "instance": "/api/v1/courses/2/registrations"
}
```