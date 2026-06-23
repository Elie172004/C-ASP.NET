<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Display.aspx.cs" Inherits="Project.Display" Culture="auto" UICulture="auto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>View Students - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
</head>
<body class="page-display">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="Display.aspx" class="active">View Students</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#128100; View All Students</h1>
    </header>

    <main>
        <div class="container">
        <form id="form1" runat="server">
            <div class="filter-section">
                <h3 class="card-header" style="margin-bottom: 15px; padding-bottom: 0; border: none;">Filter Students</h3>
                <div class="filter-row">
                    <div class="filter-group">
                        <label for="ddlInternshipFilter">By Internship:</label>
                        <asp:DropDownList ID="ddlInternshipFilter" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlInternshipFilter_SelectedIndexChanged">
                            <asp:ListItem Text="All Internships" Value=""></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="filter-group">
                        <label for="ddlStatusFilter">By Status:</label>
                        <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                            <asp:ListItem Text="All Status" Value=""></asp:ListItem>
                            <asp:ListItem Text="Open" Value="Open"></asp:ListItem>
                            <asp:ListItem Text="Full" Value="Full"></asp:ListItem>
                            <asp:ListItem Text="Closed" Value="Closed"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

            <div class="grid-container">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                    CssClass="grid-view" RowStyle-CssClass="grid-view-row" AlternatingRowStyle-CssClass="grid-view-alt-row">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="Student ID" ReadOnly="True" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="FName" HeaderText="First Name" />
                        <asp:BoundField DataField="LName" HeaderText="Last Name" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Name" HeaderText="Internship" />
                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class="status-badge <%# GetStatusClass(Eval("Status").ToString()) %>">
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="no-data">
                            <p>No students found matching the selected criteria.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>

            <div style="text-align: center; margin-top: 30px;">
                <asp:Button ID="BTBack" runat="server" Text="← Back to Menu" OnClick="BTBack_Click"
                    CausesValidation="false" CssClass="btn btn-secondary" />
            </div>
        </form>
        </div>
    </main>

    <div class="container"></div>
</body>
</html>