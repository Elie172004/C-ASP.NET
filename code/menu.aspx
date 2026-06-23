<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menu.aspx.cs" Inherits="Project.menu" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Main Menu - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
</head>
<body class="page-menu">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx" class="active">Menu</a></li>
        </ul>
    </nav>

    <div class="container">
        <header>
            <h1>&#127891; Internship Management System</h1>
        </header>

        <main>
            <div class="welcome-section">
                <h1>Welcome to Internship Management</h1>
                <p>Manage students, internships, and track attendance with ease</p>
            </div>

            <form id="form1" runat="server">
                <div class="menu-grid">
                    <div class="menu-item">
                        <div class="menu-icon">&#128100;</div>
                        <div class="menu-title">Student Management</div>
                        <div class="menu-description">Add new students to the system</div>
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="Student.aspx" CssClass="menu-link">Add Student</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#128203;</div>
                        <div class="menu-title">Internship Creation</div>
                        <div class="menu-description">Create and manage internship opportunities</div>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="Internship.aspx" CssClass="menu-link">Add Internship</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#128279;</div>
                        <div class="menu-title">Assign Students</div>
                        <div class="menu-description">Assign students to internships</div>
                        <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="AddStdInt.aspx" CssClass="menu-link">Assign to Internship</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#128202;</div>
                        <div class="menu-title">View Students</div>
                        <div class="menu-description">Display all students and their details</div>
                        <asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="Display.aspx" CssClass="menu-link">View All Students</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#9999;</div>
                        <div class="menu-title">Modify Student</div>
                        <div class="menu-description">Update student information</div>
                        <asp:HyperLink ID="HyperLink6" runat="server" NavigateUrl="ModifyStd.aspx" CssClass="menu-link">Modify Student</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#9989;</div>
                        <div class="menu-title">Attendance</div>
                        <div class="menu-description">Track student attendance</div>
                        <asp:HyperLink ID="HyperLink7" runat="server" NavigateUrl="Attendance.aspx" CssClass="menu-link">Track Attendance</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#128269;</div>
                        <div class="menu-title">Search</div>
                        <div class="menu-description">Search for students and internships</div>
                        <asp:HyperLink ID="HyperLink8" runat="server" NavigateUrl="Search.aspx" CssClass="menu-link">Search</asp:HyperLink>
                    </div>

                    <div class="menu-item">
                        <div class="menu-icon">&#128200;</div>
                        <div class="menu-title">Dashboard</div>
                        <div class="menu-description">View statistics and analytics</div>
                        <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="Dashboard.aspx" CssClass="menu-link">View Dashboard</asp:HyperLink>
                    </div>
                </div>
            </form>
        </main>
    </div>
</body>
</html>
