<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ServiceDetails.aspx.cs" Inherits="MarineCore.Pages.Admin.ServiceDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    View Services Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Services
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <!--<div class="search-container">
            <asp:TextBox ID="TextBox1" runat="server" placeholder="Service ID" TextMode="Search"></asp:TextBox>
            <button onclick="searchEngine()"><i class="bi bi-search"></i></button>
        </div>-->
        <asp:Menu ID="Menu1" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Open Service Docket" ToolTip="Open Service Docket" Value="Open Service Docket"></asp:MenuItem>
                <asp:MenuItem Text="Update Service Request" ToolTip="Update Service Request" Value="Update Service Request"></asp:MenuItem>
                <asp:MenuItem Text="Update Docket" ToolTip="Docket Update" Value="Update Docket">
                    <asp:MenuItem Text="Capture Service Notes" ToolTip="Service Notes" Value="Capture Service Notes"></asp:MenuItem>
                    <asp:MenuItem Text="Record Parts Used" ToolTip="Used Parts" Value="Record Parts Used"></asp:MenuItem>
                </asp:MenuItem>
            </Items>
        </asp:Menu>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="white-background">
        <div class="dashboard-card-heading mb-3">
            <div>
                <span>Service lookup</span>
                <h3>Service details</h3>
            </div>
            <i class="bi bi-wrench-adjustable fs-4 text-secondary"></i>
        </div>
        <asp:GridView ID="GridView1" runat="server" CssClass="marine-table w-100"></asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server"></asp:SqlDataSource>
    </div>
    
    


</asp:Content>
