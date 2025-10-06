<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employees.aspx.cs" Inherits="ASE_Challenge.Employees" UnobtrusiveValidationMode="None" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Management</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1 class="mt-4">Employee Management System</h1>

            <div class="card mt-4">
                <div class="card-header">
                    Add New Employee
                </div>
                <div class="card-body">
                    <asp:ValidationSummary ID="valSummary" runat="server" CssClass="text-danger" ValidationGroup="EmployeeForm" HeaderText="Please fix the following:" />
                    <div class="form-group">
                        <asp:Label ID="lblName" runat="server" AssociatedControlID="txtName" Text="Name"></asp:Label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required." CssClass="text-danger small" Display="Dynamic" ValidationGroup="EmployeeForm" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" Text="Email"></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required." CssClass="text-danger small" Display="Dynamic" ValidationGroup="EmployeeForm" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter a valid email address." CssClass="text-danger small" Display="Dynamic" ValidationGroup="EmployeeForm" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="lblPosition" runat="server" AssociatedControlID="txtPosition" Text="Position"></asp:Label>
                        <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPosition" runat="server" ControlToValidate="txtPosition" ErrorMessage="Position is required." CssClass="text-danger small" Display="Dynamic" ValidationGroup="EmployeeForm" />
                    </div>
                    <asp:Button ID="btnAdd" runat="server" Text="Add Employee" CssClass="btn btn-primary" ValidationGroup="EmployeeForm" OnClick="btnAdd_Click" />

                    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success mt-3 d-block" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="card mt-4">
                <div class="card-header">Search Employee</div>
                <div class="card-body">
                    <div class="form-inline">
                        <asp:Label ID="lblSearchId" runat="server" AssociatedControlID="txtSearchId" Text="Employee ID" CssClass="mr-2"></asp:Label>
                        <asp:TextBox ID="txtSearchId" runat="server" CssClass="form-control mr-2" TextMode="Number"></asp:TextBox>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-info mr-2" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClearSearch_Click" />
                    </div>
                </div>
            </div>

            <h2 class="mt-4">Employee List</h2>
            <asp:Repeater ID="Repeater1" runat="server">
                <ItemTemplate>
                    <div class="card-body">
                        <h5 class="card-title"><%# Eval("ID") %></h5>
                        <p class="card-text"><strong>Name:</strong> <%# Eval("Name") %></p>
                        <p class="card-text"><strong>Email:</strong> <%# Eval("Email") %></p>
                        <p class="card-text"><strong>Position:</strong> <%# Eval("Position") %></p>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-secondary mr-2" CommandName="Edit" CommandArgument='<%# Eval("ID") %>' OnClick="btnEdit_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' OnClick="btnDelete_Click" />
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>