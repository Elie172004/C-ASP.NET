<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="Project.Search" Culture="auto" UICulture="auto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Search - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
</head>
<body class="page-search">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="Search.aspx" class="active">Search</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#128269; Search</h1>
    </header>

    <main>
        <div class="container">
        <form id="form1" runat="server">
            <asp:Panel ID="MessagePanel" runat="server" CssClass="message-container" Visible="false">
    <asp:Label ID="MessageLabel" runat="server" CssClass="message-text"></asp:Label>
</asp:Panel>
            <div class="search-container">
                <div class="search-section">
                    <h2 class="section-title" style="margin-bottom: 20px; border: none; padding: 0;">Search Options</h2>
                    <div class="search-form">
                        <div class="search-group">
                            <label>Search Type:</label>
                            <div class="radio-group">
                                <div class="radio-item">
                                    <asp:RadioButton ID="rbStudent" runat="server" GroupName="SearchType" Text="Student Name" Checked="true" />
                                </div>
                                <div class="radio-item">
                                    <asp:RadioButton ID="rbInternship" runat="server" GroupName="SearchType" Text="Internship" />
                                </div>
                                <div class="radio-item">
                                    <asp:RadioButton ID="rbCompany" runat="server" GroupName="SearchType" Text="Company" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="search-form" style="margin-top: 20px;">
                        <div class="search-group search-input">
                            <label for="tbxSearch">Search Term:</label>
                            <asp:TextBox ID="tbxSearch" runat="server" CssClass="form-control" placeholder="Enter search term..."></asp:TextBox>
                        </div>
                        <div class="search-group search-button">
                            <asp:Button ID="BtnSearch" runat="server" Text="Search" OnClick="BtnSearch_Click" CssClass="btn" />
                        </div>
                    </div>
                </div>

                <div class="results-container">
                    <h2>Search Results</h2>

                    <asp:Panel ID="pnlStudentResults" runat="server" Visible="false">
                        <h3>Students Found</h3>
                        <div class="grid-container">
                            <asp:GridView ID="GridViewResults" runat="server" AutoGenerateColumns="false"
                                CssClass="grid-view" RowStyle-CssClass="grid-view-row" AlternatingRowStyle-CssClass="grid-view-alt-row">
                                <Columns>
                                    <asp:BoundField DataField="Id" HeaderText="ID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="FName" HeaderText="First Name" />
                                    <asp:BoundField DataField="LName" HeaderText="Last Name" />
                                    <asp:BoundField DataField="Email" HeaderText="Email" />
                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                    <asp:BoundField DataField="InternshipName" HeaderText="Internship" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="no-results">
                                        <p>No students found matching your search.</p>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlInternshipResults" runat="server" Visible="false">
                        <h3>Internships Found</h3>
                        <div class="grid-container">
                            <asp:GridView ID="GridViewInternships" runat="server" AutoGenerateColumns="false"
                                CssClass="grid-view" RowStyle-CssClass="grid-view-row" AlternatingRowStyle-CssClass="grid-view-alt-row">
                                <Columns>
                                    <asp:BoundField DataField="Code" HeaderText="Code" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="Name" HeaderText="Name" />
                                    <asp:BoundField DataField="Company" HeaderText="Company" />
                                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <span class="status-badge <%# GetStatusClass(Eval("Status").ToString()) %>">
                                                <%# Eval("Status") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Duration" HeaderText="Duration" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="NbOfStudents" HeaderText="Available Spots" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" HtmlEncode="false" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="no-results">
                                        <p>No internships found matching your search.</p>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <div style="text-align: center; margin-top: 30px;">
                        <asp:Button ID="BTBack" runat="server" Text="← Back to Menu" OnClick="BTBack_Click"
                            CausesValidation="false" CssClass="btn btn-secondary" />
                    </div>
                </div>
            </div>
        </form>
        </div>
    </main>

    <div class="container"></div>
</body>
</html>