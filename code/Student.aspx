<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="Project.Student" UnobtrusiveValidationMode="None" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Add Student - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
    <style>
        .form-container { max-width: 600px; margin: 0 auto; }
    </style>
</head>
<body class="page-student">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx" class="active">Students</a></li>
            <li><a href="Internship.aspx">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>👤 Add New Student</h1>
    </header>

    <main>
        <form id="formMain" runat="server">
            <div class="form-container">
                <!-- Success/Error Message Area - AT THE TOP -->
                <asp:Panel ID="MessagePanel" runat="server" CssClass="message-container" Visible="false">
                    <asp:Label ID="MessageLabel" runat="server" CssClass="message-text"></asp:Label>
                </asp:Panel>

                <div class="card">
                    <div class="card-header">Student Information</div>

                    <div class="form-group">
                        <label for="TbxID">Student ID *</label>
                        <asp:TextBox ID="TbxID" runat="server" CssClass="form-control" placeholder="Enter student ID"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValTbxID" runat="server"
                            ControlToValidate="TbxID"
                            ErrorMessage="Student ID is required."
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RequiredFieldValidator>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label for="TbxFirstName">First Name *</label>
                            <asp:TextBox ID="TbxFirstName" runat="server" CssClass="form-control" placeholder="Enter first name"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                ControlToValidate="TbxFirstName"
                                ErrorMessage="First name is required."
                                Display="Dynamic"
                                ValidationGroup="SubmitGroup"
                                CssClass="validation-error">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group">
                            <label for="TbxLastName">Last Name *</label>
                            <asp:TextBox ID="TbxLastName" runat="server" CssClass="form-control" placeholder="Enter last name"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                ControlToValidate="TbxLastName"
                                ErrorMessage="Last name is required."
                                Display="Dynamic"
                                ValidationGroup="SubmitGroup"
                                CssClass="validation-error">
                            </asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <label for="TbxEmail">Email Address *</label>
                        <asp:TextBox ID="TbxEmail" runat="server" CssClass="form-control" placeholder="student@example.com" TextMode="Email"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValEmail" runat="server"
                            ControlToValidate="TbxEmail"
                            ErrorMessage="Email address is required."
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegExEmail" runat="server"
                            ControlToValidate="TbxEmail"
                            ErrorMessage="Please enter a valid email address."
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RegularExpressionValidator>
                    </div>

                    <div class="form-group">
                        <label for="TbxPhone">Phone Number *</label>
                        <asp:TextBox ID="TbxPhone" runat="server" CssClass="form-control" placeholder="+961 71 234 567"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValPhone" runat="server"
                            ControlToValidate="TbxPhone"
                            ErrorMessage="Phone number is required."
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegExPhone" runat="server"
                            ControlToValidate="TbxPhone"
                            ErrorMessage="Please enter a valid Lebanese phone number (e.g., +961 71 234 567)"
                            ValidationExpression="^\+961[0-9]{8}$"
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RegularExpressionValidator>
                    </div>

                    <div class="form-group">
                        <label for="ddlLocation">Location *</label>
                        <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select Location --" Value="" />
                            <asp:ListItem Text="Beirut" Value="Beirut" />
                            <asp:ListItem Text="Tripoli" Value="Tripoli" />
                            <asp:ListItem Text="Akkar" Value="Akkar" />
                            <asp:ListItem Text="Zgharta" Value="Zgharta" />
                            <asp:ListItem Text="Bcharre" Value="Bcharre" />
                            <asp:ListItem Text="Koura" Value="Koura" />
                            <asp:ListItem Text="Batroun" Value="Batroun" />
                            <asp:ListItem Text="Jbeil (Byblos)" Value="Jbeil" />
                            <asp:ListItem Text="Keserwan" Value="Keserwan" />
                            <asp:ListItem Text="Metn" Value="Metn" />
                            <asp:ListItem Text="Baabda" Value="Baabda" />
                            <asp:ListItem Text="Aley" Value="Aley" />
                            <asp:ListItem Text="Chouf" Value="Chouf" />
                            <asp:ListItem Text="Sidon (Saida)" Value="Sidon" />
                            <asp:ListItem Text="Tyre (Sour)" Value="Tyre" />
                            <asp:ListItem Text="Nabatieh" Value="Nabatieh" />
                            <asp:ListItem Text="Bint Jbeil" Value="Bint Jbeil" />
                            <asp:ListItem Text="Marjeyoun" Value="Marjeyoun" />
                            <asp:ListItem Text="Hasbaya" Value="Hasbaya" />
                            <asp:ListItem Text="Zahle" Value="Zahle" />
                            <asp:ListItem Text="Baalbek" Value="Baalbek" />
                            <asp:ListItem Text="Hermel" Value="Hermel" />
                            <asp:ListItem Text="West Bekaa" Value="West Bekaa" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="ReqValLocation" runat="server"
                            ControlToValidate="ddlLocation"
                            ErrorMessage="Please select a location."
                            Display="Dynamic"
                            ValidationGroup="SubmitGroup"
                            CssClass="validation-error">
                        </asp:RequiredFieldValidator>
                    </div>

                    <div class="btn-group">
                        <asp:Button ID="BTSubmit" runat="server" Text="Add Student" OnClick="BTSubmitStd_Click"
                            ValidationGroup="SubmitGroup" CssClass="btn btn-success" />
                        <asp:Button ID="BTBack" runat="server" Text="Back to Menu" OnClick="BTBack_Click"
                            CausesValidation="false" CssClass="btn btn-secondary" />
                    </div>

                </div>
            </div>
        </form>
    </main>

    <div class="container"></div>
</body>
</html>