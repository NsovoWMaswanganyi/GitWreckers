<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Preview_Invoice.aspx.cs" Inherits="MarineCore.Pages.Admin.Preview_Invoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Invoice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Invoice
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
        <div class="search_bar_menu_links">
        <div>
    <asp:LinkButton ID="lBtnBack" runat="server" ToolTip="Go to Searching Service" CssClass="back_to_search_service" PostBackUrl="~/Pages/Admin/Services.aspx"><i class="bi bi-caret-left"></i>Back</asp:LinkButton>
</div>
    
</div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="similar_background_div">
        <asp:Label ID="lblMessage" runat="server" Text="Label"></asp:Label>
        <asp:SiteMapPath ID="SiteMapPath1" runat="server"></asp:SiteMapPath>
    </div>
</asp:Content>
