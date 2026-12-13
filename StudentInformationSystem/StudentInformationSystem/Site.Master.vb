Public Class SiteMaster
    Inherits MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim role As String = ""
            Dim loggedIn As Boolean = False

            ' Only the session counts as logged in. Login.aspx turns a valid "remember me" cookie into a session.
            If Session("user_id") IsNot Nothing Then
                loggedIn = True
                role = Session("role")?.ToString()?.ToLower()
            End If

            ' Show/hide placeholders
            phLoggedOut.Visible = Not loggedIn
            phLoggedIn.Visible = loggedIn
            phAdmin.Visible = (role = "admin")
            phStudent.Visible = (role = "student")
            phVisitor.Visible = Not loggedIn
        End If
    End Sub
End Class
