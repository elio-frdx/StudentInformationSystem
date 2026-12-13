<%@ Page Title="Manage Courses" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ManageCourses.aspx.vb" Inherits="StudentInformationSystem.ManageCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .form-control { margin-bottom: 10px; }
        .btn + .btn { margin-left: 10px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Manage Courses</h2>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

    <!-- Form for adding new course -->
    <div class="row">
        <div class="col-md-4">
            <asp:Label AssociatedControlID="txtCourseName" runat="server" Text="Course Name" />
            <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-2">
            <asp:Label AssociatedControlID="txtECTS" runat="server" Text="ECTS" />
            <asp:TextBox ID="txtECTS" runat="server" CssClass="form-control" TextMode="Number" />
        </div>
        <div class="col-md-3">
            <asp:Label AssociatedControlID="ddlFormat" runat="server" Text="Format" />
            <asp:DropDownList ID="ddlFormat" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Select Format --" Value="" />
                <asp:ListItem Text="blended" />
                <asp:ListItem Text="online" />
                <asp:ListItem Text="campus" />
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <asp:Label AssociatedControlID="txtInstructor" runat="server" Text="Instructor" />
            <asp:TextBox ID="txtInstructor" runat="server" CssClass="form-control" />
        </div>
    </div>

    <div class="row">
        <div class="col-md-12">
            <asp:Label AssociatedControlID="txtDescription" runat="server" Text="Description" />
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
        </div>
    </div>

    <asp:Button ID="btnAdd" runat="server" Text="Add Course" CssClass="btn btn-primary mt-2" OnClick="btnAdd_Click" />

    <!-- Editable GridView -->
    <asp:GridView ID="gvCourses" runat="server"
        CssClass="table table-bordered mt-4"
        AutoGenerateColumns="False"
        DataKeyNames="id"
        OnRowEditing="gvCourses_RowEditing"
        OnRowUpdating="gvCourses_RowUpdating"
        OnRowCancelingEdit="gvCourses_RowCancelingEdit"
        OnRowDeleting="gvCourses_RowDeleting">
        <Columns>

            <%-- Course Name --%>
            <asp:TemplateField HeaderText="Course Name">
                <ItemTemplate>
                    <%# Eval("course_name") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" Text='<%# Bind("course_name") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <%-- ECTS --%>
            <asp:TemplateField HeaderText="ECTS">
                <ItemTemplate>
                    <%# Eval("ects") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtECTS" runat="server" CssClass="form-control" Text='<%# Bind("ects") %>' TextMode="Number" />
                </EditItemTemplate>
            </asp:TemplateField>

            <%-- Format --%>
            <asp:TemplateField HeaderText="Format">
                <ItemTemplate>
                    <%# Eval("format") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditFormat" runat="server" CssClass="form-control">
                        <asp:ListItem Text="blended" />
                        <asp:ListItem Text="online" />
                        <asp:ListItem Text="campus" />
                    </asp:DropDownList>
                </EditItemTemplate>
            </asp:TemplateField>

            <%-- Instructor --%>
            <asp:TemplateField HeaderText="Instructor">
                <ItemTemplate>
                    <%# Eval("instructor") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtInstructor" runat="server" CssClass="form-control" Text='<%# Bind("instructor") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <%-- Description --%>
            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <div style="max-width:200px; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;" title='<%# Eval("description") %>'>
                        <%# Eval("description") %>
                    </div>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditDescription" runat="server"
                                 Text='<%# Bind("description") %>'
                                 CssClass="form-control"
                                 TextMode="MultiLine"
                                 Rows="3"
                                 Wrap="False"
                                 Style="max-width:200px; overflow-x:auto; white-space:nowrap;" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button" />
        </Columns>
    </asp:GridView>
</asp:Content>
