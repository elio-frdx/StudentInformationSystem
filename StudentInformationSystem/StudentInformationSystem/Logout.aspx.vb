Partial Class Logout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Session.Abandon()

        If Request.Cookies("SISAuth") IsNot Nothing Then
            Dim cookie As New HttpCookie("SISAuth")
            cookie.Expires = DateTime.Now.AddDays(-1)
            Response.Cookies.Add(cookie)
        End If

        Response.Redirect("Default.aspx?loggedout=1")
    End Sub

End Class
