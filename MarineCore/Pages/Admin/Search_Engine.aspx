<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Search_Engine.aspx.cs" Inherits="MarineCore.Pages.Admin.Search_Engine" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Engine Information
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <asp:Menu ID="Inside_Service_Menu" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links active" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Service History" Value="Register Engine" NavigateUrl="~/Pages/Admin/Register_Engine.aspx"></asp:MenuItem>
                <asp:MenuItem Text="Owner Profile" Value="View Profile" NavigateUrl="~/Pages/Admin/Search_Engine.aspx"></asp:MenuItem>
            </Items>
        </asp:Menu>
</div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <%-- ==================== DETAILS VIEW (read-only) ==================== --%>

    <div class="white-background">
    <div class="customer-form-card card">
    <div class="card-header">Engine details</div>
    <div class="card-body">
        <div class="text-center mb-4">
            <asp:Image ID="pictureEngine" runat="server" CssClass="img-fluid rounded" style="max-height: 220px; object-fit: cover;" />
            <i id="iconEngine" runat="server" class="bi bi-gear-wide-connected" style="font-size: 5rem; color: #5881A6;"></i>
       </div>
    <table class="marine-table no-th-border no-td-border w-100">
        <tr>
            <td>Serial Number</td>
            <td>
                <asp:Label ID="lblSerialNo" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Model</td>
            <td>
                <asp:Label ID="lblModelNo" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Year Manufactured</td>
            <td>
                <asp:Label ID="lblYear" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Horse Power</td>
            <td>
                <asp:Label ID="lblHorsePower" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Fuel Type</td>
            <td>
                <asp:Label ID="lblFuelType" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        
    </table>
    </div>
    <asp:Label ID="lblMessage" runat="server" ></asp:Label>
    </div>
    </div>
</asp:Content>

