<%@ Page Title="Login" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.vb" Inherits="StudentInformationSystem.Login" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5" style="max-width: 450px;">
        <h3 class="text-center mb-4">Login</h3>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block text-center"></asp:Label>

        <div class="form-group mb-3">
            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
        </div>

        <div class="form-group mb-3">
            <label for="txtPassword">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
        </div>

        <div class="form-check mb-3">
            <asp:CheckBox ID="chkRemember" runat="server" CssClass="form-check-input" />
            <label class="form-check-label" for="chkRemember">Remember me</label>
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Log In" CssClass="btn btn-primary w-100" OnClick="btnLogin_Click" />
    </div>
</asp:Content>
