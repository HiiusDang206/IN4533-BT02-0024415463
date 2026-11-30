# IN4533-BT02-0024415463

EduHub mini — cơ sở dữ liệu PostgreSQL và REST API

- Họ tên: Đặng Hiếu
- MSSV: 0024415463

## 1. Cài đặt và connect tới PostgreSQL 17

Sử dụng Docker Desktop để chạy PostgreSQL 17.

1. Mở Docker Desktop, chạy container:

```powershell
docker run -d --name eduhub_mini-pg -e POSTGRES_USER=<your_user> -e POSTGRES_PASSWORD=<your_password> -e POSTGRES_DB=eduhub_mini -p 5432:5432 -v eduhub-pgdata:/var/lib/postgresql/data postgres:17
```
NOTE: Nếu máy có cài sẵn PostgreSQL thì dùng cổng 5433

2. Connect psql và kiểm tra list CSDL bằng lệnh `\l`:

```powershell
docker exec -it eduhub_mini-pg psql -U <your_user> -d eduhub_mini
```

![Connect PostgreSQL success](docs/images/01-psql-connection.png)

## 2. Cách chạy các tệp SQL

Chạy lần lượt 3 tệp SQL theo đúng thứ tự:

```powershell
Get-Content -Encoding UTF8 sql/01-schema.sql  | docker exec -i eduhub_mini-pg psql -U <your_user> -d eduhub_mini
Get-Content -Encoding UTF8 sql/02-seed.sql    | docker exec -i eduhub_mini-pg psql -U <your_user> -d eduhub_mini
Get-Content -Encoding UTF8 sql/03-queries.sql | docker exec -i eduhub_mini-pg psql -U <your_user> -d eduhub_mini
```

## 3. Cách chạy và kiểm thử Minimal API

1. Vào thư mục `src/`, đặt biến môi trường chuỗi kết nối và chạy API:

```powershell
cd src
$env:EDUHUB_CONN="Host=127.0.0.1;Port=5432;Database=eduhub_mini;Username=<your_user>;Password=<your_password>"
dotnet run --urls http://localhost:5000
```

2. Gọi thử các endpoint theo hướng dẫn trong `docs/requests.md`.

### Kết quả kiểm thử
![GET 200 OK](docs/images/200-OK.png)
![POST 201 Created](docs/images/201-Created.png)
![POST 409 Conflict](docs/images/409-Conflict.png)