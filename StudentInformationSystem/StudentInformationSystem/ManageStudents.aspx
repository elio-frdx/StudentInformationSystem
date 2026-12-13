<%@ Page Title="Manage Students" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ManageStudents.aspx.vb" Inherits="StudentInformationSystem.ManageStudents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .form-control { max-width: 300px; margin-bottom: 10px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Manage Students</h2>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtID" Text="ID" />
        <asp:TextBox ID="txtID" runat="server" CssClass="form-control" ReadOnly="true" />
        
        <asp:Label runat="server" AssociatedControlID="txtFirstName" Text="First Name" />
        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
        
        <asp:Label runat="server" AssociatedControlID="txtLastName" Text="Last Name" />
        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
        
        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
        
        <asp:Label runat="server" AssociatedControlID="txtEnrollmentDate" Text="Enrollment Date" />
        <asp:TextBox ID="txtEnrollmentDate" runat="server" TextMode="Date" CssClass="form-control" />
    </div>

    <asp:Button ID="btnCreate" runat="server" Text="Add Student"
        CssClass="btn btn-primary"
        OnClick="btnCreate_Click"
        OnClientClick="return confirm('Are you sure you want to insert this student and create a user?');" />

    <asp:Button ID="btnClear" runat="server" Text="Clear Fields"
        CssClass="btn btn-secondary"
        OnClick="btnClear_Click" />

    <asp:GridView ID="gvStudents" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="id"
    CssClass="table table-bordered"
    AutoGenerateEditButton="False"
    OnRowEditing="gvStudents_RowEditing"
    OnRowCancelingEdit="gvStudents_RowCancelingEdit"
    OnRowUpdating="gvStudents_RowUpdating"
    OnRowDeleting="gvStudents_RowDeleting">

    <Columns>
        <asp:BoundField DataField="first_name" HeaderText="First Name" ReadOnly="False" />
        <asp:BoundField DataField="last_name" HeaderText="Last Name" ReadOnly="False" />
        <asp:BoundField DataField="email" HeaderText="Email" ReadOnly="False" />
        <asp:BoundField DataField="enrollment_date" HeaderText="Enrollment Date" DataFormatString="{0:yyyy-MM-dd}" HtmlEncode="false" />

        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button" />
    </Columns>
</asp:GridView>

</asp:Content>
