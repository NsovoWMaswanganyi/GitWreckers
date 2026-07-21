<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ManageCustomer.aspx.cs" Inherits="MarineCore.Pages.Customer.ManageCustomer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Customer
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Customers
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar">
        <!-- Search Box -->
        <div class="search-container">
            <asp:TextBox ID="txtSearchCustomer" runat="server" placeholder="Search..."></asp:TextBox>
            <!-- Calls B300 -->
            <button onclick="searchCustomer()">
                <i class="bi bi-search"></i>
            </button>
        </div>
        <!-- Add that circle thingy for adding more customers-->
        <!-- Calls A600 -->
        <asp:HyperLink ID="hlAddCustomer" runat="server" NavigateUrl="~/Pages/Admin/Register_Customer.aspx" CssClass="add_customer_circle" Text="+">
        </asp:HyperLink>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <p>List of customers</p>
    <div class="similar_background_div" style="height:400px; overflow-y:auto; border:1px solid #ccc;">
     
    </div>
</asp:Content>
