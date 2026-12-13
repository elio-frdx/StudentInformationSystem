Imports Npgsql
Imports System.Configuration
Imports System.Data

Public Class ManageEnrollments
    Inherits System.Web.UI.Page

    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("role")?.ToString().ToLower() <> "admin" Then
            Response.Redirect("Default.aspx")
        End If

        If Not IsPostBack Then
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                LoadStudents(con)
                LoadCourses(con)
                LoadEnrollments(con)
            End Using
        End If
    End Sub

    Private Sub LoadStudents(con As NpgsqlConnection)
        Dim dt As New DataTable()
        Using da As New NpgsqlDataAdapter("SELECT id, first_name || ' ' || last_name AS full_name FROM students ORDER BY first_name", con)
            da.Fill(dt)
        End Using
        ddlStudent.DataSource = dt
        ddlStudent.DataTextField = "full_name"
        ddlStudent.DataValueField = "id"
        ddlStudent.DataBind()
        ddlStudent.Items.Insert(0, New ListItem("-- Select Student --", ""))
    End Sub

    Private Sub LoadCourses(con As NpgsqlConnection)
        Dim dt As New DataTable()
        Using da As New NpgsqlDataAdapter("SELECT id, course_name FROM courses ORDER BY course_name", con)
            da.Fill(dt)
        End Using
        ddlCourse.DataSource = dt
        ddlCourse.DataTextField = "course_name"
        ddlCourse.DataValueField = "id"
        ddlCourse.DataBind()
        ddlCourse.Items.Insert(0, New ListItem("-- Select Course --", ""))
    End Sub

    Protected Sub btnEnroll_Click(sender As Object, e As EventArgs)
        If ddlStudent.SelectedValue = "" Or ddlCourse.SelectedValue = "" Then
            lblMessage.Text = "Please select both a student and a course."
            lblMessage.ForeColor = Drawing.Color.Red
            Return
        End If

        Try
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("INSERT INTO enrollments (student_id, course_id, enrollment_date) VALUES (@student, @course, @date)", con)
                cmd.Parameters.AddWithValue("@student", Guid.Parse(ddlStudent.SelectedValue))
                cmd.Parameters.AddWithValue("@course", Guid.Parse(ddlCourse.SelectedValue))
                cmd.Parameters.AddWithValue("@date", DateTime.Now.Date)
                cmd.ExecuteNonQuery()

                LoadEnrollments(con)
            End Using

            lblMessage.Text = "Enrollment successful!"
            lblMessage.ForeColor = Drawing.Color.Green
        Catch ex As Exception
            lblMessage.Text = "Error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Private Sub LoadEnrollments(con As NpgsqlConnection)
        Dim dt As New DataTable()
        Dim query As String = "SELECT e.id, s.first_name || ' ' || s.last_name AS student_name, c.course_name, e.enrollment_date " &
                              "FROM enrollments e " &
                              "JOIN students s ON e.student_id = s.id " &
                              "JOIN courses c ON e.course_id = c.id " &
                              "ORDER BY s.first_name, c.course_name"
        Using da As New NpgsqlDataAdapter(query, con)
            da.Fill(dt)
        End Using
        gvEnrollments.DataSource = dt
        gvEnrollments.DataBind()
    End Sub

    Protected Sub gvEnrollments_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim enrollmentId As String = gvEnrollments.DataKeys(e.RowIndex).Value.ToString()
        Try
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("DELETE FROM enrollments WHERE id = @id", con)
                cmd.Parameters.AddWithValue("@id", Guid.Parse(enrollmentId))
                cmd.ExecuteNonQuery()
                LoadEnrollments(con)
            End Using
            lblMessage.Text = "Enrollment deleted successfully."
            lblMessage.ForeColor = Drawing.Color.Green

        Catch ex As Exception
            lblMessage.Text = "Error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs)
        ddlStudent.SelectedIndex = 0
        ddlCourse.SelectedIndex = 0
        lblMessage.Text = ""
    End Sub
End Class
