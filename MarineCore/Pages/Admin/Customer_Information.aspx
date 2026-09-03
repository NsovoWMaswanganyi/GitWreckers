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
    <table class="marine-table no-th-border w-100">
        <tr>
            <th>Customer ID</th>
            <td><asp:Label ID="lblCustomerID" runat="server" /></td>
        </tr>
        <tr>
            <th>First Name</th>
            <td><asp:Label ID="lblName" runat="server" /></td>
        </tr>
        <tr>
            <th>Last Name</th>
            <td><asp:Label ID="lblSurname" runat="server" /></td>
        </tr>
        <tr>
            <th>Physical Address</th>
            <td><asp:Label ID="lblPhysical" runat="server" /></td>
        </tr>
        <tr>
            <th>Contact No</th>
            <td><asp:TextBox ID="txtPhone" runat="server" /></td>
        </tr>
        <tr>
            <th>Email Address</th>
            <td><asp:TextBox ID="txtEmail" runat="server" /></td>
        </tr>
    </table>
    <!-- Update button at the bottom -->
    <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" CssClass="functioning_button_purple"/>
    <br />
    <asp:Label ID="lblMessage" runat="server" />
    </div>
</asp:Content>
