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

2. Connect psql và kiểm tra list CSDL bằng lệnh `\l`:

```powershell
docker exec -it eduhub_mini-pg psql -U <your_user> -d eduhub_mini
```

![Connect PostgreSQL success](docs/images/01-psql-connection.png)