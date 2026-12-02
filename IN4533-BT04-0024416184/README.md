# EduHub mini — Bài tập 04 (IN4533)

Bài làm Bài tập 04 môn **IN4533 — Lập trình Back End**: Đóng gói Docker multi-stage, Nginx Reverse Proxy & Load Balancing, Kafka Producer/Consumer bất đồng bộ (Idempotent Worker) và phân tích kiến trúc.

- **Sinh viên**: Bùi Trung Tín
- **MSSV**: `0024416184`

## Cấu trúc thư mục

```text
Dockerfile                         # Multi-stage image cho EduHub.MiniApi
compose.yaml                       # PostgreSQL 18, Kafka KRaft, kafka-init, api1, api2, nginx, worker
.env.example                       # Mẫu biến môi trường (DB_PASSWORD, WEB_PORT)
nginx/eduhub.conf                  # Reverse proxy /api/, load balancing api1/api2, trang tĩnh
public/index.html                  # Trang tĩnh phục vụ qua Nginx
sql/
  01-schema.sql                    # Lược đồ PostgreSQL
  02-seed.sql                      # Dữ liệu mẫu
  03-email-log.sql                 # Bảng email_log giúp worker xử lý idempotent
src/
  Program.cs                       # ForwardedHeaders, X-Instance, /health, endpoints + Kafka publish
  Messaging/RegistrationEventPublisher.cs
worker/
  Dockerfile                       # Multi-stage image cho EduHub.EmailWorker
  EmailWorker.cs                   # Kafka consumer manual commit + idempotency với email_log
docs/
  docker.md                        # Lệnh Docker Compose & chứng minh volume bền vững
  webserver.md                     # Reverse proxy, Load balancing & IIS/ANCM
  architecture.md                  # Sơ đồ kiến trúc, Command/Query, Aggregate
scripts/smoke.sh                   # Kịch bản tự kiểm tra qua Nginx & Kafka
```

## Chạy hệ thống bằng Docker Compose

```bash
cp .env.example .env
# Sửa DB_PASSWORD trong .env (không commit .env lên Git)
docker compose up -d --build
```

Sau khi các container ở trạng thái healthy, truy cập `http://localhost:8080` hoặc chạy kiểm thử:

```bash
bash scripts/smoke.sh
```
