# Student Information System

A web app for managing students, courses and enrollments. Capstone project for the course "Programming with Generative AI" at the University of St. Gallen, spring 2025. All student and course data is made up.

## What it does

**Admins** can
- add, edit and delete students, each with their own login
- add, edit and delete courses
- enroll students in courses
- see a dashboard: enrollments over time with a moving average, age groups, students per course, top instructors and course formats

**Students** can
- search and filter courses, enroll and drop out
- get a confirmation email when they enroll
- see their profile and courses

## Built with

- ASP.NET Web Forms in VB.NET (.NET Framework 4.7.2)
- PostgreSQL on Supabase, through Npgsql with parameterized queries
- Bootstrap 4 and Chart.js
- ChatGPT as a coding assistant, as the course intended

## Run it

You need Windows, Visual Studio 2019 or newer with the ASP.NET workload, and a PostgreSQL database.

1. Run `sql/schema.sql` in your database. For demo data, also run `sql/seed.sql`.
2. In `StudentInformationSystem/StudentInformationSystem/`, copy these two files and fill in your own details:
   - `ConnectionStrings.example.config` to `ConnectionStrings.config`
   - `Smtp.example.config` to `Smtp.config`
3. Open `StudentInformationSystem/StudentInformationSystem.sln`, restore the NuGet packages and press Run.

With the demo data you can log in as `admin@example.com` or `student@example.com`, password `password123`.

Git ignores the two files with your passwords, so they stay on your computer.

## Known limits

This is a course project, not something to run with real student data.

- Passwords are hashed with plain SHA-256. A real system should use a slow, salted hash such as bcrypt or Argon2.
- Temporary passwords come from a standard random generator, not a cryptographic one.
- Error messages show technical details to the user.

## Folders

- `StudentInformationSystem/`: the web app
- `sql/`: database tables and demo data
- `sql/exercises/`: the SQL exercises from the start of the course

## License

MIT, see [LICENSE](LICENSE). Bootstrap, jQuery, Modernizr and the Microsoft Ajax scripts keep their own licenses.
