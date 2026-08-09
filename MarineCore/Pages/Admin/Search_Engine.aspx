<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Search_Engine.aspx.cs" Inherits="MarineCore.Pages.Admin.Search_Engine" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <table>
        <tr>
            <td>Customer ID</td>
            <td>
                <asp:Label ID="lblCustomerID" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Serial Number</td>
            <td>
                <asp:Label ID="lblSerialNo" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Model Number</td>
            <td>
                <asp:Label ID="lblModelNo" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Year of Manufacture</td>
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
        <tr>
            <td colspan="2">
                <asp:Image ID="enginePicture" runat="server" Width="250px" Height="200px" />
            </td>
        </tr>
    </table>
    <asp:Label ID="lblMessage" runat="server" ></asp:Label>
</asp:Content>
