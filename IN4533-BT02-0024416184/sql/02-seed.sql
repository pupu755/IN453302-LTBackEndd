-- sql/02-seed.sql
-- Dữ liệu mẫu riêng: 5 thành viên, 4 khoá học, 7 phiếu đăng ký.
-- Thành viên số 5 chưa đăng ký khoá nào; khoá học số 4 chưa có đăng ký nào.

INSERT INTO members (full_name, email) VALUES
  ('Bùi Trung Tín',      'tin.bui@dthu.edu.vn'),
  ('Nguyễn Minh Anh',    'anh.nguyen@dthu.edu.vn'),
  ('Trần Quốc Huy',      'huy.tran@dthu.edu.vn'),
  ('Lê Thị Ngọc Lan',    'lan.le@dthu.edu.vn'),
  ('Phạm Gia Khánh',     'khanh.pham@dthu.edu.vn');

INSERT INTO courses (title, capacity) VALUES
  ('Lập trình Web',                     40),
  ('Cơ sở dữ liệu PostgreSQL',          35),
  ('Lập trình Back End .NET',           30),
  ('Kiến trúc Microservices cơ bản',    15);

INSERT INTO registrations (member_id, course_id, status) VALUES
  (1, 1, 'confirmed'),
  (1, 2, 'pending'),
  (2, 1, 'confirmed'),
  (2, 3, 'cancelled'),
  (3, 2, 'confirmed'),
  (3, 3, 'pending'),
  (4, 1, 'pending');
