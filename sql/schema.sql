-- Tables the app needs (PostgreSQL 13 or newer, for example Supabase).
CREATE TABLE users (
  id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  email         text NOT NULL UNIQUE,
  password_hash text NOT NULL,
  role          text NOT NULL CHECK (role IN ('admin', 'student'))
);

CREATE TABLE students (
  id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  first_name      text NOT NULL,
  last_name       text NOT NULL,
  email           text NOT NULL UNIQUE,
  enrollment_date date NOT NULL,
  user_id         uuid NOT NULL REFERENCES users (id),
  birth_year      integer
);

CREATE TABLE courses (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  course_name text NOT NULL,
  ects        integer,
  format      text,
  instructor  text,
  description text
);

CREATE TABLE enrollments (
  id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  student_id      uuid REFERENCES students (id) ON DELETE CASCADE,
  course_id       uuid REFERENCES courses (id) ON DELETE CASCADE,
  enrollment_date date NOT NULL
);
