Imports System.Data
Imports Npgsql
Imports System.Configuration

Public Class StudentProfile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("user_id") Is Nothing Then
                Response.Redirect("Login.aspx")
                Exit Sub
            End If

            LoadStudentInfo()
            LoadEnrolledCourses()
        End If
    End Sub

    Private Sub LoadStudentInfo()
        Dim userId As Guid = Guid.Parse(Session("user_id").ToString())
        Dim connStr As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim cmd As New NpgsqlCommand("SELECT first_name, last_name, email, enrollment_date FROM students WHERE user_id = @uid", con)
            cmd.Parameters.AddWithValue("@uid", userId)
            Dim reader As NpgsqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                lblName.Text = reader("first_name") & " " & reader("last_name")
                lblEmail.Text = "📧 " & reader("email")
                lblEnrollmentDate.Text = "📅 Enrolled on: " & Convert.ToDateTime(reader("enrollment_date")).ToString("yyyy-MM-dd")
            Else
                lblMessage.Text = "❌ Student profile not found."
            End If
        End Using
    End Sub

    Private Sub LoadEnrolledCourses()
        Dim userId As Guid = Guid.Parse(Session("user_id").ToString())
        Dim connStr As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

        Using con As New NpgsqlConnection(connStr)
            con.Open()

            ' First get student.id from users.id
            Dim studentIdCmd As New NpgsqlCommand("SELECT id FROM students WHERE user_id = @uid", con)
            studentIdCmd.Parameters.AddWithValue("@uid", userId)
            Dim studentId As Guid = studentIdCmd.ExecuteScalar()

            ' Now fetch courses the student is enrolled in
            Dim cmd As New NpgsqlCommand("
                SELECT c.course_name, c.description
                FROM enrollments e
                JOIN courses c ON e.course_id = c.id
                WHERE e.student_id = @sid", con)

            cmd.Parameters.AddWithValue("@sid", studentId)

            Dim da As New NpgsqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            gvCourses.DataSource = dt
            gvCourses.DataBind()
        End Using
    End Sub
End Class
