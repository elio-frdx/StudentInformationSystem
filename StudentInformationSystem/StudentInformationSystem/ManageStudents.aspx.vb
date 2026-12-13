Imports Npgsql
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Text

Public Class ManageStudents
    Inherits System.Web.UI.Page

    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("role")?.ToString().ToLower() <> "admin" Then
            Response.Redirect("Default.aspx")
        End If

        If Not IsPostBack Then
            txtEnrollmentDate.Text = DateTime.Now.ToString("yyyy-MM-dd")
            LoadStudents()
        End If
        Try
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                lblMessage.Text = "✅ Connected OK"
                lblMessage.ForeColor = Drawing.Color.Green
            End Using
        Catch ex As Exception
            lblMessage.Text = "❌ Connect failed: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try

    End Sub
    Private Sub LoadStudents()
        Try
            Dim dt As New DataTable()
            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim da As New NpgsqlDataAdapter("SELECT * FROM students ORDER BY id;", con)
                da.Fill(dt)
            End Using

            gvStudents.DataSource = dt
            gvStudents.DataBind()

        Catch ex As Exception
            lblMessage.ForeColor = Drawing.Color.Red
            lblMessage.Text = "LoadStudents() failed: " & ex.Message
        End Try
    End Sub

    Protected Sub gvStudents_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim row As GridViewRow = gvStudents.SelectedRow
            Dim id As String = gvStudents.DataKeys(row.RowIndex).Value.ToString()

            txtID.Text = id
            txtFirstName.Text = row.Cells(1).Text
            txtLastName.Text = row.Cells(2).Text
            txtEmail.Text = row.Cells(3).Text
            txtEnrollmentDate.Text = Convert.ToDateTime(row.Cells(4).Text).ToString("yyyy-MM-dd")
        Catch ex As Exception
            lblMessage.ForeColor = Drawing.Color.Red
            lblMessage.Text = "Error in selection: " & ex.Message
        End Try
    End Sub

    Protected Sub btnCreate_Click(sender As Object, e As EventArgs)
        Try
            ' Generate a secure random password
            Dim plainPassword = GeneratePassword(10)

            ' Hash the password using SHA256
            Dim hashBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(plainPassword))
            Dim passwordHash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower()

            ' Generate a new GUID for the user ID
            Dim userId As Guid = Guid.NewGuid()

            Using con As New NpgsqlConnection(connectionString)
                con.Open()

                ' Check if the user already exists
                Dim existingUserId As Object = Nothing
                Using checkCmd As New NpgsqlCommand("SELECT id FROM users WHERE email = @Email", con)
                    checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                    existingUserId = checkCmd.ExecuteScalar()
                End Using

                If existingUserId IsNot Nothing Then
                    lblMessage.Text = "❌ User with this email already exists."
                    lblMessage.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                ' Step 1: Insert into users table
                Dim sqlUser = "INSERT INTO users (id, email, password_hash, role) VALUES (@uid, @Email, @PasswordHash, 'student')"
                Using cmdUser As New NpgsqlCommand(sqlUser, con)
                    cmdUser.Parameters.AddWithValue("@uid", userId)
                    cmdUser.Parameters.AddWithValue("@Email", txtEmail.Text)
                    cmdUser.Parameters.AddWithValue("@PasswordHash", passwordHash)
                    cmdUser.ExecuteNonQuery()
                End Using

                ' Step 2: Insert into students table
                Dim sqlStudent = "INSERT INTO students (first_name, last_name, email, enrollment_date, user_id) VALUES (@fn, @ln, @em, @ed, @uid)"
                Using cmdStudent As New NpgsqlCommand(sqlStudent, con)
                    cmdStudent.Parameters.AddWithValue("@fn", txtFirstName.Text)
                    cmdStudent.Parameters.AddWithValue("@ln", txtLastName.Text)
                    cmdStudent.Parameters.AddWithValue("@em", txtEmail.Text)
                    cmdStudent.Parameters.AddWithValue("@ed", DateTime.Parse(txtEnrollmentDate.Text))
                    cmdStudent.Parameters.AddWithValue("@uid", userId)
                    cmdStudent.ExecuteNonQuery()
                End Using
            End Using

            ' ✅ Show password to admin/teacher
            lblMessage.ForeColor = Drawing.Color.Green
            lblMessage.Text = $"✅ Student successfully added.<br /><strong>Temporary password: <code>{plainPassword}</code></strong>"

            LoadStudents()
            ClearFields()

        Catch ex As Exception
            lblMessage.ForeColor = Drawing.Color.Red
            lblMessage.Text = "❌ Error: " & ex.Message
        End Try
    End Sub


    Protected Sub gvStudents_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvStudents.EditIndex = e.NewEditIndex
        LoadStudents()
    End Sub

    Protected Sub gvStudents_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvStudents.EditIndex = -1
        LoadStudents()
    End Sub

    Protected Sub gvStudents_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Try
            Dim row As GridViewRow = gvStudents.Rows(e.RowIndex)
            Dim studentId As Guid = Guid.Parse(gvStudents.DataKeys(e.RowIndex).Value.ToString())

            Dim firstName As String = CType(row.Cells(0).Controls(0), TextBox).Text
            Dim lastName As String = CType(row.Cells(1).Controls(0), TextBox).Text
            Dim email As String = CType(row.Cells(2).Controls(0), TextBox).Text
            Dim enrollmentDate As Date = DateTime.Parse(CType(row.Cells(3).Controls(0), TextBox).Text)

            Using con As New NpgsqlConnection(connectionString)
                con.Open()
                Dim cmd As New NpgsqlCommand("UPDATE students SET first_name=@fn, last_name=@ln, email=@em, enrollment_date=@ed WHERE id=@id", con)
                cmd.Parameters.AddWithValue("@id", studentId)
                cmd.Parameters.AddWithValue("@fn", firstName)
                cmd.Parameters.AddWithValue("@ln", lastName)
                cmd.Parameters.AddWithValue("@em", email)
                cmd.Parameters.AddWithValue("@ed", enrollmentDate)
                cmd.ExecuteNonQuery()
            End Using

            lblMessage.Text = "✅ Student updated."
            lblMessage.ForeColor = Drawing.Color.Green
            gvStudents.EditIndex = -1
            LoadStudents()
        Catch ex As Exception
            lblMessage.Text = "❌ Update error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub


    Protected Sub gvStudents_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Try
            Dim studentId As Guid = Guid.Parse(gvStudents.DataKeys(e.RowIndex).Value.ToString())
            Dim userId As Guid

            Using con As New NpgsqlConnection(connectionString)
                con.Open()

                ' Step 1: Get the user_id from students
                Dim getUserCmd = New NpgsqlCommand("SELECT user_id FROM students WHERE id=@sid", con)
                getUserCmd.Parameters.AddWithValue("@sid", studentId)
                userId = Guid.Parse(getUserCmd.ExecuteScalar().ToString())

                ' Step 2: Delete student
                Dim deleteStudentCmd = New NpgsqlCommand("DELETE FROM students WHERE id=@sid", con)
                deleteStudentCmd.Parameters.AddWithValue("@sid", studentId)
                deleteStudentCmd.ExecuteNonQuery()

                ' Step 3: Delete user
                Dim deleteUserCmd = New NpgsqlCommand("DELETE FROM users WHERE id=@uid", con)
                deleteUserCmd.Parameters.AddWithValue("@uid", userId)
                deleteUserCmd.ExecuteNonQuery()
            End Using

            lblMessage.Text = "🗑️ Student and user deleted."
            lblMessage.ForeColor = Drawing.Color.Green
            LoadStudents()
        Catch ex As Exception
            lblMessage.Text = "❌ Delete error: " & ex.Message
            lblMessage.ForeColor = Drawing.Color.Red
        End Try
    End Sub



    Protected Sub btnClear_Click(sender As Object, e As EventArgs)
        ClearFields()
        lblMessage.Text = ""
    End Sub

    Private Sub ClearFields()
        txtID.Text = ""
        txtFirstName.Text = ""
        txtLastName.Text = ""
        txtEmail.Text = ""
        txtEnrollmentDate.Text = DateTime.Now.ToString("yyyy-MM-dd")
    End Sub

    Private Function GeneratePassword(length As Integer) As String
        Const chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789"
        Dim rand = New Random()
        Return New String(Enumerable.Repeat(chars, length).Select(Function(s) s(rand.Next(s.Length))).ToArray())
    End Function
End Class
