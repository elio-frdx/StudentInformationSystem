Imports System.Data
Imports Npgsql
Imports System.Security.Cryptography
Imports System.Text
Imports System.Configuration

Partial Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim cookie = Request.Cookies("SISAuth")
            If cookie IsNot Nothing Then
                RestoreSession(cookie)
            End If
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()
        Dim hashedPassword As String = HashPasswordSHA256(password)

        Dim connString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

        Try
            Using conn As New NpgsqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT id, role FROM users WHERE email = @Email AND password_hash = @Password"
                Using cmd As New NpgsqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)

                    Dim reader As NpgsqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim userId As String = reader("id").ToString()
                        Dim role As String = reader("role").ToString()

                        Session("user_id") = userId
                        Session("role") = role

                        If chkRemember.Checked Then
                            ' Encrypted and signed by ASP.NET, so the browser can't change it
                            Dim expires = DateTime.Now.AddDays(7)
                            Dim ticket As New FormsAuthenticationTicket(1, userId, DateTime.Now, expires, True, "")
                            Dim cookie As New HttpCookie("SISAuth", FormsAuthentication.Encrypt(ticket))
                            cookie.Expires = expires
                            cookie.HttpOnly = True
                            cookie.Secure = Request.IsSecureConnection
                            Response.Cookies.Add(cookie)
                        End If

                        reader.Close()

                        ' 🆕 Retrieve the corresponding students.id (if the user is a student)
                        If role.ToLower() = "student" Then
                            Dim studentQuery As String = "SELECT id FROM students WHERE user_id = @UserId"
                            Using studentCmd As New NpgsqlCommand(studentQuery, conn)
                                studentCmd.Parameters.AddWithValue("@UserId", Guid.Parse(userId))
                                Dim studentId = studentCmd.ExecuteScalar()
                                If studentId IsNot Nothing Then
                                    Session("student_id") = studentId.ToString()
                                End If
                            End Using
                        End If
                        Session("email") = email

                        RedirectUser(role)
                    Else
                        lblMessage.Text = "❌ Invalid email or password."
                    End If
                End Using
            End Using
        Catch ex As Exception
            lblMessage.Text = "❌ Error: " & ex.Message
        End Try
    End Sub

    ' Logs a remembered user back in. The role always comes from the database, never from the cookie.
    Private Sub RestoreSession(cookie As HttpCookie)
        Dim userId As Guid
        Try
            Dim ticket = FormsAuthentication.Decrypt(cookie.Value)
            If ticket Is Nothing OrElse ticket.Expired OrElse Not Guid.TryParse(ticket.Name, userId) Then Return
        Catch ex As Exception
            Return ' old or altered cookie: show the login form
        End Try

        Dim role As String = Nothing
        Dim connString As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString
        Using conn As New NpgsqlConnection(connString)
            conn.Open()
            Dim query As String = "SELECT u.email, u.role, s.id AS student_id FROM users u LEFT JOIN students s ON s.user_id = u.id WHERE u.id = @UserId"
            Using cmd As New NpgsqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@UserId", userId)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        role = reader("role").ToString()
                        Session("user_id") = userId.ToString()
                        Session("role") = role
                        Session("email") = reader("email").ToString()
                        If Not IsDBNull(reader("student_id")) Then Session("student_id") = reader("student_id").ToString()
                    End If
                End Using
            End Using
        End Using

        If role IsNot Nothing Then RedirectUser(role)
    End Sub

    Private Sub RedirectUser(role As String)
        If role = "admin" Then
            Response.Redirect("Dashboard.aspx")
        Else
            Response.Redirect("StudentProfile.aspx")
        End If
    End Sub

    Private Function HashPasswordSHA256(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function
End Class

