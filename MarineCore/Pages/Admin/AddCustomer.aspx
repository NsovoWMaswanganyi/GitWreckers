<%@ Page Title="Add customer" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AddCustomer.aspx.cs" Inherits="MarineCore.Pages.Admin.AddCustomer" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="title" runat="server">Add customer</asp:Content>
<asp:Content ID="HeadingContent" ContentPlaceHolderID="PageTitle" runat="server">Add customer</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="white-background">
        <p><span class="text-danger">*</span> Required field</p>
        <asp:ValidationSummary ID="Summary" runat="server" CssClass="text-danger" />
        <asp:Label ID="Message" runat="server" CssClass="d-block mb-3" role="status" />
        <asp:Panel ID="Fields" runat="server" CssClass="row g-3">
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="FirstName" Text="First name" /> <span class="text-danger">*</span>
                <asp:TextBox ID="FirstName" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="e.g. Nsovo" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="FirstName" ErrorMessage="Enter first name." Display="Dynamic" CssClass="text-danger" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="LastName" Text="Last name" /> <span class="text-danger">*</span>
                <asp:TextBox ID="LastName" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="e.g. Mokoena" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="LastName" ErrorMessage="Enter last name." Display="Dynamic" CssClass="text-danger" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="Email" Text="Email" /> <span class="text-danger">*</span>
                <asp:TextBox ID="Email" runat="server" CssClass="form-control" TextMode="Email" placeholder="e.g. customer@email.com" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email" ErrorMessage="Enter email." Display="Dynamic" CssClass="text-danger" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="Phone" Text="Cellphone number" /> 
                <asp:TextBox ID="Phone" runat="server" CssClass="form-control" TextMode="Phone" placeholder="e.g. 082 123 4567" />

            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="Address" Text="Physical address" /> <span class="text-danger">*</span>
                <asp:TextBox ID="Address" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="e.g. 12 Ocean View Drive, Durban" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Address" ErrorMessage="Enter physical address." Display="Dynamic" CssClass="text-danger" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="Password" Text="Password" /> <span class="text-danger">*</span>
                <asp:TextBox ID="Password" runat="server" CssClass="form-control" TextMode="Password" placeholder="Create a password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password" ErrorMessage="Enter password." Display="Dynamic" CssClass="text-danger" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" AssociatedControlID="ConfirmPassword" Text="Confirm password" /> <span class="text-danger">*</span>
                <asp:TextBox ID="ConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Re-enter the password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmPassword" ErrorMessage="Enter confirm password." Display="Dynamic" CssClass="text-danger" />
            </div>
            <asp:CompareValidator runat="server" ControlToValidate="ConfirmPassword" ControlToCompare="Password" ErrorMessage="Passwords do not match." CssClass="text-danger" Display="Dynamic" />
            <div class="col-12"><asp:Button ID="Save" runat="server" Text="Add customer" CssClass="btn btn-primary" OnClick="Save_Click" /></div>
        </asp:Panel>
        <a class="btn btn-outline-secondary mt-3" href="ManageCustomer.aspx">Back to customers</a>
    </div>
    <script>document.addEventListener('DOMContentLoaded', function () { var back = document.querySelector('.admin-back'); if (back) back.onclick = function () { window.location.href = 'ManageCustomer.aspx'; }; });</script>
</asp:Content>
