<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Customer_Information.aspx.cs" Inherits="MarineCore.Pages.Admin.Search_Customer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Customer Information
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <asp:Menu ID="Inside_Service_Menu" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links active" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Register Engine" Value="Register Engine" NavigateUrl="~/Pages/Admin/Register_Engine.aspx"></asp:MenuItem>
                <asp:MenuItem Text="View Profile" Value="View Profile" NavigateUrl="~/Pages/Admin/Customer_Profile.aspx"></asp:MenuItem>
                <asp:MenuItem Text="Portal Access" Value="Portal Access" ></asp:MenuItem>
            </Items>
        </asp:Menu>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <!-- table to display customer details -->
    
    <!-- Update button at the bottom -->
    
</asp:Content>
