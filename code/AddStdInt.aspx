<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddStdInt.aspx.cs" Inherits="Project.AddStdInt" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Assign Students to Internship - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
    <style>
        .form-container { max-width: 700px; margin: 0 auto; }
        .students-section { margin-top: 8px; }
        .checkbox-item input[type="checkbox"] { margin-right: 10px; cursor: pointer; }
    </style>
</head>
<body class="page-assignment">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx" class="active">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#128279; Assign Students to Internship</h1>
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
                        <div class="card-header">Step 1: Select Internship</div>

                        <div class="form-group">
                            <label for="ddlInternships">Choose an Internship *</label>
                            <asp:DropDownList ID="ddlInternships" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>

                        <div class="btn-group">
                            <asp:Button ID="BtnNext" runat="server" Text="Load Students" OnClick="BtnNext_Click" CssClass="btn btn-success" />
                            <asp:Button ID="BTBack" runat="server" Text="Back to Menu" OnClick="BTBack_Click" CausesValidation="false" CssClass="btn btn-secondary" />
                        </div>
                    </div>

                    <div class="card students-section">
                        <h3>Step 2: Select Students to Assign</h3>
                        <div class="student-checkboxes">
                            <asp:CheckBoxList ID="cblStudents" runat="server" RepeatDirection="Vertical" CssClass="checkbox-item" >
                            </asp:CheckBoxList>
                        </div>

                        <div style="margin-top: 20px;">
                            <asp:Button ID="BtnAssign" runat="server" Text="Assign Selected Students" OnClick="BtnAssign_Click" CssClass="btn btn-success" />
                        </div>
                    </div>

                </div>
            </form>
        </div>
    </main>

    <div class="container"></div>
</body>
</html>
