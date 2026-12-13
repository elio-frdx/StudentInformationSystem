Imports Npgsql
Imports System.Configuration
Imports System.Data

Public Class ManageCourses
    Inherits System.Web.UI.Page

    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("role")?.ToString().ToLower() <> "admin" Then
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
            Dim da As New NpgsqlDataAdapter("SELECT * FROM courses ORDER BY course_name", con)
            da.Fill(dt)
        End Using
        gvCourses.DataSource = dt
        gvCourses.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs)
        Try
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("INSERT INTO courses (course_name, ects, format, instructor, description) VALUES (@name, @ects, @format, @instructor, @desc)", con)
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text)
                cmd.Parameters.AddWithValue("@ects", Integer.Parse(txtECTS.Text))
                cmd.Parameters.AddWithValue("@format", ddlFormat.SelectedValue)
                cmd.Parameters.AddWithValue("@instructor", txtInstructor.Text)
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text)
                cmd.ExecuteNonQuery()
            End Using
            lblMessage.Text = "✅ Course added successfully."
            lblMessage.ForeColor = Drawing.Color.Green
            LoadCourses()
            ClearFields()
        Catch ex As Exception
            lblMessage.Text = "❌ Add error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Protected Sub gvCourses_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvCourses.EditIndex = e.NewEditIndex
        LoadCourses()
    End Sub

    Protected Sub gvCourses_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvCourses.EditIndex = -1
        LoadCourses()
    End Sub

    Protected Sub gvCourses_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Try
            Dim row As GridViewRow = gvCourses.Rows(e.RowIndex)
            Dim courseId As Guid = Guid.Parse(gvCourses.DataKeys(e.RowIndex).Value.ToString())

            ' Correctly retrieve controls using FindControl
            Dim txtCourseName As TextBox = CType(row.FindControl("txtCourseName"), TextBox)
            Dim txtECTS As TextBox = CType(row.FindControl("txtECTS"), TextBox)
            Dim ddlFormat As DropDownList = CType(row.FindControl("ddlEditFormat"), DropDownList)
            Dim txtInstructor As TextBox = CType(row.FindControl("txtInstructor"), TextBox)
            Dim txtDescription As TextBox = CType(row.FindControl("txtEditDescription"), TextBox)

            ' Read values
            Dim courseName As String = txtCourseName.Text
            Dim ects As Integer = Integer.Parse(txtECTS.Text)
            Dim format As String = ddlFormat.SelectedValue
            Dim instructor As String = txtInstructor.Text
            Dim description As String = txtDescription.Text

            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("UPDATE courses SET course_name=@name, ects=@ects, format=@format, instructor=@instructor, description=@desc WHERE id=@id", con)
                cmd.Parameters.AddWithValue("@id", courseId)
                cmd.Parameters.AddWithValue("@name", courseName)
                cmd.Parameters.AddWithValue("@ects", ects)
                cmd.Parameters.AddWithValue("@format", format)
                cmd.Parameters.AddWithValue("@instructor", instructor)
                cmd.Parameters.AddWithValue("@desc", description)
                cmd.ExecuteNonQuery()
            End Using

            lblMessage.Text = "✅ Course updated."
            lblMessage.ForeColor = Drawing.Color.Green
            gvCourses.EditIndex = -1
            LoadCourses()
        Catch ex As Exception
            lblMessage.Text = "❌ Update error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Protected Sub gvCourses_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Try
            Dim courseId As Guid = Guid.Parse(gvCourses.DataKeys(e.RowIndex).Value.ToString())
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("DELETE FROM courses WHERE id=@id", con)
                cmd.Parameters.AddWithValue("@id", courseId)
                cmd.ExecuteNonQuery()
            End Using

            lblMessage.Text = "🗑️ Course deleted."
            lblMessage.ForeColor = Drawing.Color.Green
            LoadCourses()
        Catch ex As Exception
            lblMessage.Text = "❌ Delete error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Private Sub ClearFields()
        txtCourseName.Text = ""
        txtECTS.Text = ""
        ddlFormat.SelectedIndex = 0
        txtInstructor.Text = ""
        txtDescription.Text = ""
    End Sub
End Class


