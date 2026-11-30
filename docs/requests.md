# Lệnh curl kiểm thử API registrations

Giả định đã chạy `01-schema.sql` và `02-seed.sql` trên DB sạch, API chạy ở `http://localhost:5000`.

## 1. Xem danh sách đăng ký của khoá học 2
```bash
curl -i http://localhost:5000/api/v1/courses/2/registrations
```
Dự kiến: `200 OK`, trả mảng JSON có 2 phiếu (id 2 và 5).

## 2. Tạo đăng ký (thành viên 4 vào khoá 2)
```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 4}'
```
Dự kiến: `201 Created`, có header `Location`, `status` là `pending`.

## 3. Xác nhận đăng ký (phiếu 2)
```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'
```
Dự kiến: `200 OK`, `status` là `confirmed`.

## 4. Huỷ đăng ký (phiếu 6)
```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/6 \
  -H "Content-Type: application/json" \
  -d '{"status": "cancelled"}'
```
Dự kiến: `200 OK`, `status` là `cancelled`.

## 5. Ca lỗi: đăng ký trùng (thành viên 3 đã có phiếu ở khoá 2)
```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 3}'
```
Dự kiến: `409 Conflict`, `Content-Type: application/problem+json`.