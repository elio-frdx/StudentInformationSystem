<%@ Page Title="Enroll" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Enroll.aspx.vb" Inherits="StudentInformationSystem.Enroll" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h3 class="mb-4">Courses and Enrollment</h3>

        <!-- Feedback Label -->
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success h5 d-block mb-3" />

        <!-- Filters Row -->
        <div class="row mb-3">
            <div class="col-md-6">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control"
                             AutoPostBack="true" OnTextChanged="FilterChanged"
                             placeholder="Search by course or instructor" />
            </div>
            <div class="col-md-4">
                <asp:DropDownList ID="ddlFormat" runat="server" CssClass="form-control"
                                  AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                    <asp:ListItem Text="All Formats" Value="" />
                    <asp:ListItem Text="online" Value="online" />
                    <asp:ListItem Text="campus" Value="campus" />
                    <asp:ListItem Text="blended" Value="blended" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Spinner -->
        <div id="loadingSpinner" class="d-none text-center my-3">
            <div class="spinner-border text-primary" role="status"></div>
            <p class="mt-2">Processing, please wait...</p>
        </div>

        <!-- Course Grid -->
        <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="False"
                      CssClass="table table-striped" DataKeyNames="id"
                      OnRowCommand="gvCourses_RowCommand">
            <Columns>
                <asp:BoundField DataField="course_name" HeaderText="Course" />
                <asp:BoundField DataField="ects" HeaderText="ECTS" />
                <asp:BoundField DataField="format" HeaderText="Format" />
                <asp:BoundField DataField="instructor" HeaderText="Instructor" />
                <asp:BoundField DataField="status" HeaderText="Status" />
                <asp:TemplateField>
                    <ItemTemplate>
                       <asp:Button ID="btnAction" runat="server"
                            CommandArgument='<%# Container.DataItemIndex %>'
                            Text='<%# If(Eval("status").ToString() = "Enrolled", "Drop", "Enroll") %>'
                            CommandName='<%# If(Eval("status").ToString() = "Enrolled", "Drop", "Enroll") %>'
                            OnClientClick="return confirm('Are you sure you want to proceed with this action?');"
                            CssClass='<%# If(Eval("status").ToString() = "Enrolled", "btn btn-secondary btn-sm", "btn btn-primary btn-sm") %>' />

                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Spinner Script -->
    <script type="text/javascript">
        function showSpinner() {
            document.getElementById("loadingSpinner").classList.remove("d-none");
        }

        function hideSpinner() {
            document.getElementById("loadingSpinner").classList.add("d-none");
        }

        document.addEventListener("DOMContentLoaded", function () {
            const grid = document.getElementById("<%= gvCourses.ClientID %>");
            if (grid) {
                grid.addEventListener("click", function (e) {
                    if (e.target.tagName === "INPUT" && e.target.type === "submit") {
                        showSpinner();
                    }
                });
            }
        });
    </script>
</asp:Content>
