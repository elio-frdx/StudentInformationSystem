Imports System.Data
Imports Npgsql
Imports System.Configuration
Imports System.Net.Mail

Partial Class Enroll
    Inherits System.Web.UI.Page

    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("student_id") Is Nothing OrElse Session("role")?.ToString().ToLower() <> "student" Then
            Response.Redirect("Default.aspx")
        End If

        If Not IsPostBack Then
            LoadCourses()
        End If
    End Sub

    Private Sub LoadCourses()
        Dim dt As New DataTable()
        Using con As New NpgsqlConnection(connectionString)
            con.Open()

            Dim query As String = "
                SELECT c.id, c.course_name, c.ects, c.format, c.instructor,
                CASE WHEN e.course_id IS NOT NULL THEN 'Enrolled' ELSE 'Not Enrolled' END AS status
                FROM courses c
                LEFT JOIN enrollments e ON c.id = e.course_id AND e.student_id = @studentId
                WHERE (c.course_name ILIKE @search OR c.instructor ILIKE @search)
                  AND (@format = '' OR c.format = @format)
                ORDER BY c.course_name;
            "

            Using cmd As New NpgsqlCommand(query, con)
                cmd.Parameters.AddWithValue("@studentId", Guid.Parse(Session("student_id").ToString()))
                cmd.Parameters.AddWithValue("@search", "%" & txtSearch.Text.Trim() & "%")
                cmd.Parameters.AddWithValue("@format", ddlFormat.SelectedValue)
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        gvCourses.DataSource = dt
        gvCourses.DataBind()

        ClientScript.RegisterStartupScript(Me.GetType(), "HideSpinner", "hideSpinner();", True)
    End Sub

    Protected Sub gvCourses_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Dim index As Integer = Convert.ToInt32(e.CommandArgument)
        Dim courseId As String = gvCourses.DataKeys(index).Value.ToString()
        Dim studentId As String = Session("student_id").ToString()

        Using con As New NpgsqlConnection(connectionString)
            con.Open()

            If e.CommandName = "Enroll" Then
                Dim checkCmd As New NpgsqlCommand("SELECT COUNT(*) FROM enrollments WHERE student_id=@sid AND course_id=@cid", con)
                checkCmd.Parameters.AddWithValue("@sid", Guid.Parse(studentId))
                checkCmd.Parameters.AddWithValue("@cid", Guid.Parse(courseId))

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If count = 0 Then
                    ' Insert enrollment
                    Dim insertCmd As New NpgsqlCommand("INSERT INTO enrollments (id, student_id, course_id, enrollment_date) VALUES (@id, @sid, @cid, @date)", con)
                    insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid())
                    insertCmd.Parameters.AddWithValue("@sid", Guid.Parse(studentId))
                    insertCmd.Parameters.AddWithValue("@cid", Guid.Parse(courseId))
                    insertCmd.Parameters.AddWithValue("@date", DateTime.Now.Date)
                    insertCmd.ExecuteNonQuery()

                    ' Fetch course info
                    Dim courseCmd As New NpgsqlCommand("SELECT course_name, format, ects, instructor FROM courses WHERE id=@cid", con)
                    courseCmd.Parameters.AddWithValue("@cid", Guid.Parse(courseId))
                    Dim reader = courseCmd.ExecuteReader()

                    Dim courseName As String = "(unknown)"
                    Dim format As String = "(unknown)"
                    Dim instructor As String = "(TBA)"
                    Dim ects As Integer = 0

                    If reader.Read() Then
                        courseName = reader("course_name").ToString()
                        format = reader("format").ToString()
                        instructor = reader("instructor").ToString()
                        ects = Convert.ToInt32(reader("ects"))
                    End If
                    reader.Close()

                    ' Send confirmation email
                    Dim mail As New MailMessage()
                    mail.To.Add(Session("email").ToString())
                    mail.Subject = "Welcome to " & courseName
                    mail.Body = $"Welcome to the {courseName} course!{vbCrLf}{vbCrLf}" &
                                $"Your lecturer {instructor} will contact you soon with more information.{vbCrLf}{vbCrLf}" &
                                $"Format: {format}{vbCrLf}ECTS: {ects}{vbCrLf}" &
                                $"You can view this info anytime in your student profile.{vbCrLf}" &
                                $"– Student Information System (SIS)"
                    mail.IsBodyHtml = False

                    Dim smtp As New SmtpClient()
                    smtp.Send(mail)

                    lblMessage.Text = "✅ Enrolled successfully. A confirmation email has been sent."
                    lblMessage.ForeColor = Drawing.Color.Green
                Else
                    lblMessage.Text = "⚠️ Already enrolled."
                    lblMessage.ForeColor = Drawing.Color.Orange
                End If

            ElseIf e.CommandName = "Drop" Then
                Dim deleteCmd As New NpgsqlCommand("DELETE FROM enrollments WHERE student_id=@sid AND course_id=@cid", con)
                deleteCmd.Parameters.AddWithValue("@sid", Guid.Parse(studentId))
                deleteCmd.Parameters.AddWithValue("@cid", Guid.Parse(courseId))
                deleteCmd.ExecuteNonQuery()

                lblMessage.Text = "❎ Course dropped."
                lblMessage.ForeColor = Drawing.Color.Gray
            End If
        End Using

        LoadCourses()
    End Sub

    Protected Sub FilterChanged(ByVal sender As Object, ByVal e As EventArgs)
        LoadCourses()
    End Sub
End Class
