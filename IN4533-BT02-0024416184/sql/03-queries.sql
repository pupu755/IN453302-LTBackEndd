-- sql/03-queries.sql
-- Ba truy vấn kiểm tra dữ liệu EduHub mini

-- (a) Họ tên thành viên và tên khoá học của mọi phiếu đã xác nhận ('confirmed'), sắp theo họ tên.
SELECT m.full_name, c.title
FROM registrations r
JOIN members m ON m.id = r.member_id
JOIN courses c ON c.id = r.course_id
WHERE r.status = 'confirmed'
ORDER BY m.full_name ASC, c.title ASC;

-- (b) Số phiếu đăng ký của từng khoá học, kể cả khoá chưa có phiếu nào.
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title
ORDER BY c.id;   -- Dùng LEFT JOIN để giữ cả khoá chưa có đăng ký (COUNT = 0), vì JOIN thường sẽ loại bỏ chúng.

-- (c) Các thành viên chưa đăng ký khoá học nào.
SELECT m.id, m.full_name, m.email
FROM members m
LEFT JOIN registrations r ON r.member_id = m.id
WHERE r.id IS NULL
ORDER BY m.id;
