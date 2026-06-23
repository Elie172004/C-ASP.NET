<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ModifyStd.aspx.cs" Inherits="Project.ModifyStd" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Modify Student - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
    <style>
        .form-container { max-width: 800px; margin: 0 auto; }
    </style>
</head>
<body class="page-modify">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#9999; Modify Student</h1>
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
                        <div class="card-header">Select Internship</div>

                        <div class="form-group">
                            <label for="ddlInternships">Choose an Internship *</label>
                            <asp:DropDownList ID="ddlInternships" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>

                        <div class="btn-group">
                            <asp:Button ID="BtnNext" runat="server" Text="Load Students" OnClick="BtnNext_Click" CssClass="btn btn-success" />
                            <asp:Button ID="BTBack" runat="server" Text="Back to Menu" OnClick="BTBack_Click" CausesValidation="false" CssClass="btn btn-secondary" />
                        </div>
                    </div>

                    <div class="card" style="margin-top: 30px;">
                        <div class="card-header">Students in Selected Internship</div>

                        <div style="overflow-x: auto;">
                            <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="false" CssClass="grid-view">
                                <HeaderStyle BackColor="#3498db" ForeColor="White" Font-Bold="true" />
                                <RowStyle BorderColor="#ecf0f1" BorderWidth="1px" />
                                <AlternatingRowStyle BackColor="#f8f9fa" />
                                <Columns>
                                    <asp:BoundField DataField="Id" HeaderText="Student ID" />
                                    <asp:BoundField DataField="FName" HeaderText="First Name" />
                                    <asp:BoundField DataField="LName" HeaderText="Last Name" />
                                    <asp:BoundField DataField="Email" HeaderText="Email" />
                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                    <asp:BoundField DataField="Name" HeaderText="Internship" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                    <asp:BoundField DataField="Action" HeaderText="Action" HtmlEncode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </form>
        </div>
    </main>

    <div class="container"></div>
</body>
</html>
