Imports System.Data
Imports Npgsql
Imports System.Configuration

Partial Class Courses
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadCourses()
        End If
    End Sub

    Private Sub LoadCourses()
        Dim dt As New DataTable()
        Dim connStr As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

        Try
            Using con As New NpgsqlConnection(connStr)
                con.Open()
                Dim cmd As New NpgsqlCommand("SELECT course_name, ects, format, instructor, description FROM courses ORDER BY course_name", con)
                Dim da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            gvCourses.DataSource = dt
            gvCourses.DataBind()
        Catch ex As Exception
            lblMessage.Text = "❌ Error loading courses: " & ex.Message
        End Try
    End Sub
End Class
