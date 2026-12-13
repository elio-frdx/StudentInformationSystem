-- Made-up demo data for a local test database. Both accounts use the password "password123":
-- never load this into a database that is reachable from the internet.
INSERT INTO users (email, password_hash, role) VALUES
  ('admin@example.com',   encode(sha256('password123'), 'hex'), 'admin'),
  ('student@example.com', encode(sha256('password123'), 'hex'), 'student');

INSERT INTO students (first_name, last_name, email, enrollment_date, user_id, birth_year)
SELECT 'Sam', 'Student', email, DATE '2024-09-16', id, 2003 FROM users WHERE email = 'student@example.com';

INSERT INTO courses (course_name, ects, format, instructor, description) VALUES
  ('Foundations of SQL',       2, 'blended', 'Dr. Garcia', 'Tables, joins and aggregations.'),
  ('Cloud Deployment',         4, 'online',  'Dr. Weber',  'Putting a web app online.'),
  ('Data Visualization',       4, 'campus',  'Dr. Zhang',  'Choosing and building clear charts.');

INSERT INTO enrollments (student_id, course_id, enrollment_date)
SELECT s.id, c.id, DATE '2024-09-20' FROM students s, courses c WHERE c.course_name = 'Foundations of SQL';
