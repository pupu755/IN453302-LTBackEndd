-- sql/01-schema.sql
-- Lược đồ CSDL PostgreSQL cho EduHub mini (BT02)

-- Bảng thành viên
CREATE TABLE members (
  id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  full_name VARCHAR(100) NOT NULL,
  email     VARCHAR(150) NOT NULL UNIQUE
);

-- Bảng khoá học (sức chứa phải > 0)
CREATE TABLE courses (
  id       INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  title    VARCHAR(200) NOT NULL,
  capacity INT NOT NULL CHECK (capacity > 0)
);

-- Bảng phiếu đăng ký (mỗi thành viên chỉ đăng ký một khoá học một lần)
CREATE TABLE registrations (
  id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  member_id INT NOT NULL REFERENCES members (id) ON DELETE CASCADE,
  course_id INT NOT NULL REFERENCES courses (id) ON DELETE CASCADE,
  status    VARCHAR(20) NOT NULL DEFAULT 'pending'
            CHECK (status IN ('pending', 'confirmed', 'cancelled')),
  CONSTRAINT uq_registrations_member_course UNIQUE (member_id, course_id)
);
