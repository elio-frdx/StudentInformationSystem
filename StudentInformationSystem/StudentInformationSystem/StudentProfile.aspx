<%@ Page Title="Student Profile" Language="vb" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="StudentProfile.aspx.vb" Inherits="StudentInformationSystem.StudentProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Student Profile</h2>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

    <div class="card mb-4">
        <div class="card-body">
            <h4 class="card-title">Personal Information</h4>
            <asp:Label ID="lblName" runat="server" CssClass="d-block font-weight-bold" />
            <asp:Label ID="lblEmail" runat="server" CssClass="d-block" />
            <asp:Label ID="lblEnrollmentDate" runat="server" CssClass="d-block" />
        </div>
    </div>

    <h4>My Courses</h4>
    <asp:GridView ID="gvCourses" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="course_name" HeaderText="Course Name" />
            <asp:BoundField DataField="description" HeaderText="Description" />
        </Columns>
    </asp:GridView>
</asp:Content>
