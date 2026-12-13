<%@ Page Title="Home" Language="vb" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Default.aspx.vb" Inherits="StudentInformationSystem._Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="text-center mt-5">
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success h5 d-block mb-3" />
        <h1 class="display-4">Welcome to the Student Information System</h1>
        <p class="lead">Manage your students efficiently and easily.</p>
        <img src="https://images.pexels.com/photos/3184418/pexels-photo-3184418.jpeg?auto=compress&cs=tinysrgb&w=800" 
             alt="Business students working" 
             class="img-fluid rounded shadow mt-4"
             style="max-height: 350px; width: 100%; object-fit: cover; object-position: center;" />
    </div>
</asp:Content>
