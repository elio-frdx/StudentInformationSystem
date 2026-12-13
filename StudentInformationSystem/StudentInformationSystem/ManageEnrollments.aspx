<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ManageEnrollments.aspx.vb" Inherits="StudentInformationSystem.ManageEnrollments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .form-section {
            padding: 20px 0;
        }

        .form-control {
            max-width: 100%;
        }

        .btn + .btn {
            margin-left: 10px;
        }

        .table th, .table td {
            vertical-align: middle !important;
        }

        .btn-sm {
            padding: 5px 10px;
            font-size: 0.9rem;
        }

        .header {
            margin-bottom: 30px;
        }

        .mt-4 {
            margin-top: 1.5rem !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 class="header">Manage Enrollments</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="mb-3 d-block" />

        <div class="row form-section">
            <div class="col-md-6">
                <asp:Label AssociatedControlID="ddlStudent" runat="server" Text="Select Student" CssClass="form-label" />
                <asp:DropDownList ID="ddlStudent" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <asp:Label AssociatedControlID="ddlCourse" runat="server" Text="Select Course" CssClass="form-label" />
                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" />
            </div>
        </div>

        <div class="form-section">
            <asp:Button ID="btnEnroll" runat="server" Text="Enroll Student" CssClass="btn btn-success" OnClick="btnEnroll_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" />
        </div>

        <asp:GridView ID="gvEnrollments" runat="server"
                      CssClass="table table-bordered table-hover table-striped mt-4"
                      AutoGenerateColumns="False"
                      OnRowDeleting="gvEnrollments_RowDeleting"
                      DataKeyNames="id">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="Enrollment ID" />
                <asp:BoundField DataField="student_name" HeaderText="Student" />
                <asp:BoundField DataField="course_name" HeaderText="Course" />
                <asp:BoundField DataField="enrollment_date" HeaderText="Enrolled On" DataFormatString="{0:dd.MM.yyyy}" />
                <asp:CommandField ShowDeleteButton="True" ButtonType="Button" DeleteText="❌ Delete" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
