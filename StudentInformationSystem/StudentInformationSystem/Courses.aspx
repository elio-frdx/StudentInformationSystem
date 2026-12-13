<%@ Page Title="Courses" Language="vb" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Courses.aspx.vb" Inherits="StudentInformationSystem.Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Available Courses</h2>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

    <asp:GridView ID="gvCourses" runat="server" CssClass="table table-bordered table-striped" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="course_name" HeaderText="Course Name" />
            <asp:BoundField DataField="ects" HeaderText="ECTS" />
            <asp:BoundField DataField="format" HeaderText="Format" />
            <asp:BoundField DataField="instructor" HeaderText="Instructor" />
            <asp:BoundField DataField="description" HeaderText="Description" />
        </Columns>
    </asp:GridView>
</asp:Content>
