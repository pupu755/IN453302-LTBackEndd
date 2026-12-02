-- sql/03-email-log.sql
-- Lưu vết registration_id đã gửi email để đảm bảo consumer xử lý idempotent (không gửi trùng)
CREATE TABLE IF NOT EXISTS email_log (
  registration_id INT PRIMARY KEY,
  sent_at         TIMESTAMPTZ NOT NULL DEFAULT now()
);
