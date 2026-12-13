Public Class _Default
    Inherits Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request.QueryString("loggedout") = "1" Then
                lblMessage.Text = "✅ You have been logged out successfully."
                lblMessage.ForeColor = Drawing.Color.Green
            End If
        End If
    End Sub
End Class

