<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Project.Dashboard" Culture="auto" UICulture="auto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Dashboard - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
</head>
<body class="page-dashboard">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx" class="active">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#128200; Dashboard</h1>
    </header>

    <main>
        <div class="container">
        <form id="form1" runat="server">
            <asp:Panel ID="pnlError" runat="server" CssClass="error-message" Visible="false">
                <asp:Label ID="lblError" runat="server" Text=""></asp:Label>
            </asp:Panel>

            <asp:Panel ID="pnlSuccess" runat="server" CssClass="success-message" Visible="false">
                <asp:Label ID="lblSuccess" runat="server" Text=""></asp:Label>
            </asp:Panel>

            <div class="stats-grid">
                <div class="stat-card">
                    <div class="stat-number" id="statTotalStudents" runat="server">0</div>
                    <div class="stat-label">👥 Total Students</div>
                </div>

                <div class="stat-card">
                    <div class="stat-number" id="statTotalInternships" runat="server">0</div>
                    <div class="stat-label">🎓 Total Internships</div>
                </div>

                <div class="stat-card">
                    <div class="stat-number" id="statAssignedStudents" runat="server">0</div>
                    <div class="stat-label">✅ Assigned Students</div>
                </div>

                <div class="stat-card">
                    <div class="stat-number" id="statAvailableSpots" runat="server">0</div>
                    <div class="stat-label">📍 Available Spots</div>
                </div>
            </div>

            <h2 class="section-title">Internship Statistics</h2>

            <div class="grid-container">
                <asp:GridView ID="GridViewInternshipStats" runat="server" AutoGenerateColumns="false"
                    CssClass="grid-view" RowStyle-CssClass="grid-view-row" AlternatingRowStyle-CssClass="grid-view-alt-row">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Internship Name" />
                        <asp:BoundField DataField="Company" HeaderText="Company" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class='<%# GetStatusClass(Eval("Status").ToString()) %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="TotalCapacity" HeaderText="Total Capacity" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="AssignedStudents" HeaderText="Assigned" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="AvailableSpots" HeaderText="Available" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="FillPercentage" HeaderText="Fill %" DataFormatString="{0:N1}%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                    </Columns>
                    <EmptyDataTemplate>
                        <p style="text-align: center; padding: 20px; color: #cbd5e1;">
                            No internships found in the database.
                        </p>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>

            <div style="text-align: center; margin-top: 30px;">
                <asp:Button ID="BTBack" runat="server" Text="← Back to Menu" OnClick="BTBack_Click"
                    CssClass="btn btn-secondary" CausesValidation="false" />
            </div>
        </form>
        </div>
    </main>
</body>
</html>