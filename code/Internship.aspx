<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Internship.aspx.cs" Inherits="Project.Internship" Culture="auto" UICulture="auto" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Add Internship - Internship Management System</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styles.css" />
    <link rel="stylesheet" href="site-theme.css" />
    <script src="notifications.js"></script>
    <style>
        .form-container { max-width: 600px; margin: 0 auto; }
    </style>
</head>
<body class="page-internship">
    <nav class="app-navbar">
        <a href="menu.aspx" class="nav-brand">Internship Management System</a>
        <ul class="nav-links">
            <li><a href="Dashboard.aspx">Dashboard</a></li>
            <li><a href="Student.aspx">Students</a></li>
            <li><a href="Internship.aspx" class="active">Internships</a></li>
            <li><a href="AddStdInt.aspx">Assignments</a></li>
            <li><a href="Attendance.aspx">Attendance</a></li>
            <li><a href="menu.aspx">Menu</a></li>
        </ul>
    </nav>
    <header>
        <h1>&#128203; Add New Internship</h1>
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
                        <div class="card-header">Internship Information</div>
                                <div class="form-group">
                                    <label for="TbxCode">Internship Code *</label>
                                    <asp:TextBox ID="TbxCode" runat="server" CssClass="form-control" placeholder="Enter code"></asp:TextBox>
                                </div>

                                <div class="form-group">
                                    <label for="TbxName">Internship Name *</label>
                                    <asp:TextBox ID="TbxName" runat="server" CssClass="form-control" placeholder="Enter name"></asp:TextBox>
                                </div>

                                <div class="form-row">
                                    <div class="form-group">
                                        <label for="TbxDuration">Duration (weeks) *</label>
                                        <asp:TextBox ID="TbxDuration" runat="server" CssClass="form-control" placeholder="Enter duration"></asp:TextBox>
                                    </div>

                                    <div class="form-group">
                                        <label for="TbxCompany">Company Name *</label>
                                        <asp:TextBox ID="TbxCompany" runat="server" CssClass="form-control" placeholder="Enter company"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <label for="TbxNbOfStd">Number of Students *</label>
                                    <asp:TextBox ID="TbxNbOfStd" runat="server" CssClass="form-control" placeholder="Enter number"></asp:TextBox>
                                </div>


                                <div class="form-group">
                                    <label for="tbxDescription">Description</label>
                                    <asp:TextBox ID="tbxDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Enter description"></asp:TextBox>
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
                                        CssClass="validation-error">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-row">
                                    <div class="form-group">
                                        <label for="tbxStartDate">Start Date</label>
                                        <asp:TextBox ID="tbxStartDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>

                                    <div class="form-group">
                                        <label for="tbxEndDate">End Date</label>
                                        <asp:TextBox ID="tbxEndDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="btn-group">
                                    <asp:Button ID="BtnSubmitInt" runat="server" Text="Add Internship" OnClick="BtnSubmitInt_Click" CssClass="btn btn-success" />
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
