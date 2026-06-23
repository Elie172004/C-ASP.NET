<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Attendance.aspx.cs" Inherits="Project.Attendance" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Track Attendance - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
    <style>
        .form-container { max-width: 900px; margin: 0 auto; }
        .attendance-section { margin-top: 8px; }
    </style>
</head>
<body class="page-attendance">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx" class="active">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#9989; Track Attendance</h1>
    </header>

    <main>
        <div class="container">
            <form id="form1" runat="server">
                <div class="form-container">
                    <!-- Success/Error Message Area - AT THE TOP -->
                    <asp:Panel ID="MessagePanel" runat="server" CssClass="message-container" Visible="false">
                        <asp:Label ID="MessageLabel" runat="server" CssClass="message-text"></asp:Label>
                    </asp:Panel>

                    <div class="card">
                        <div class="card-header">Select Internship & Date</div>

                        <div class="form-row">
                            <div class="form-group">
                                <label for="ddlInternships">Select Internship *</label>
                                <asp:DropDownList ID="ddlInternships" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>

                            <div class="form-group">
                                <label for="tbxAttendanceDate">Attendance Date *</label>
                                <asp:TextBox ID="tbxAttendanceDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>

                        <div class="btn-group">
                            <asp:Button ID="BtnLoadStudents" runat="server" Text="Load Students" OnClick="BtnLoadStudents_Click" CssClass="btn btn-success" />
                        </div>
                    </div>

                    <div class="card attendance-section">
                        <div class="card-header">Mark Attendance</div>

                        <asp:GridView ID="GridViewStudents" runat="server" AutoGenerateColumns="false" CssClass="grid-view">
                            <HeaderStyle BackColor="#3498db" ForeColor="White" Font-Bold="true" />
                            <RowStyle BorderColor="#ecf0f1" BorderWidth="1px" />
                            <AlternatingRowStyle BackColor="#f8f9fa" />
                            <Columns>
                                <asp:BoundField DataField="Id" HeaderText="Student ID" />
                                <asp:BoundField DataField="FName" HeaderText="First Name" />
                                <asp:BoundField DataField="LName" HeaderText="Last Name" />
                                <asp:TemplateField HeaderText="Attendance">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlAttendance" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="-- Select --" Value="0"  />
                                            <asp:ListItem Text="Present" Value="Present" />
                                            <asp:ListItem Text="Absent" Value="Absent" />
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <div class="btn-group">
                            <asp:Button ID="BtnSaveAttendance" runat="server" Text="Save Attendance" OnClick="BtnSaveAttendance_Click" CssClass="btn btn-success" />
                            <asp:Button ID="BtnViewHistory" runat="server" Text="View History" OnClick="BtnViewHistory_Click" CssClass="btn btn-info" />
                        </div>
                    </div>

                    <div class="card attendance-section">
                        <div class="card-header">Attendance History</div>

                        <asp:GridView ID="GridViewHistory" runat="server" AutoGenerateColumns="false" CssClass="grid-view">
                            <HeaderStyle BackColor="#3498db" ForeColor="White" Font-Bold="true" />
                            <RowStyle BorderColor="#ecf0f1" BorderWidth="1px" />
                            <AlternatingRowStyle BackColor="#f8f9fa" />
                            <Columns>
                                <asp:BoundField DataField="StudentName" HeaderText="Student" />
                                <asp:BoundField DataField="AttendanceDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="InternshipName" HeaderText="Internship" />
                            </Columns>
                        </asp:GridView>

                        <div class="btn-group">
                            <asp:Button ID="BTBack" runat="server" Text="Back to Menu" OnClick="BTBack_Click" CausesValidation="false" CssClass="btn btn-secondary" />
                        </div>
                    </div>
                </div>
            </form>
        </div>
    </main>

    <div class="container"></div>
</body>
</html>