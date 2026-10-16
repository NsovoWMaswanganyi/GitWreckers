<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Customer_Information.aspx.cs" Inherits="MarineCore.Pages.Admin.Customer_Information" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Customer Information
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <asp:Menu ID="Inside_Service_Menu" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links active" StaticDisplayLevels="1" OnMenuItemClick="btnAccessAbling_Click">
            <Items>
                <asp:MenuItem Text="Register Engine" Value="Register Engine" NavigateUrl="~/Pages/Admin/Register_Engine.aspx"></asp:MenuItem>
                <asp:MenuItem Text="Portal Access" Value="Portal Access" Selectable="false" >
                    <asp:MenuItem Text="Enable" Value="Enable" ></asp:MenuItem>
                    <asp:MenuItem Text="Disable" Value="Disable" ></asp:MenuItem>
                </asp:MenuItem>
            </Items>
        </asp:Menu>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <!-- table to display customer details -->
    <div class="white-background">
        <div class="customer-form-card card">
            <div class="card-header">Customer details</div>
            <div class="card-body">
                <div class="page-message">
                    <p>Review customer information and update safe contact details.</p>
                </div>
                <asp:Label ID="lblMessage" runat="server" CssClass="admin-message" />
                <table class="marine-table no-th-border no-td-border w-100">
                    <tr>
                        <td>Customer ID</td>
                        <td><asp:Label ID="lblCustomerID" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>First Name</td>
                        <td><asp:Label ID="lblName" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Last Name</td>
                        <td><asp:Label ID="lblSurname" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Physical Address</td>
                        <td><asp:Label ID="lblPhysical" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Contact No</td>
                        <td><asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="e.g. +27 82 123 4567" /></td>
                    </tr>
                    <tr>
                        <td>Email Address</td>
                        <td><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="e.g. customer@email.com" /></td>
                    </tr>
                </table>
    <!-- Update button at the bottom -->
                <div class="similar_background_div_buttons">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update customer" OnClick="btnUpdate_Click" CssClass="functioning_button_purple"/>
                </div>
                <br />
    
            </div>
        </div>
    </div>
</asp:Content>
