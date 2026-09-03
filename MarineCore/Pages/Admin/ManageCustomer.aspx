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
            <asp:TextBox ID="txtSearchCustomer" runat="server" placeholder="Search..." TextMode="Search" AutoPostBack="true" OnTextChanged="txtSearchCustomer_TextChanged"></asp:TextBox>
            <!-- Calls B300 
            <button onclick="btnSearchClick()">
                <i class="bi bi-search"></i>
            </button>
                -->
        </div>
        <!-- Add that circle thingy for adding more customers-->
        <!-- Calls A600 !Redirects you to the Register Customer page-->
        <asp:HyperLink ID="hlAddCustomer" runat="server" NavigateUrl="~/Pages/Authentication/Signup.aspx" CssClass="add_customer_circle" Text="+">
        </asp:HyperLink>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <p>List of customers</p>
    <div class="white-background" >
        <asp:ListView ID="customersList" runat="server" OnItemCommand="customersList_ItemCommand" >
            <LayoutTemplate>
                <table class="marine-table w-100">
                    <thead>
                        <tr>
                            <th>Customer ID</th>
                            <th>Name</th>
                            <th>Surname</th>
                        </tr>
                    </thead>

                    <tbody>
                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                    </tbody>
                </table>
            </LayoutTemplate>

            <ItemTemplate>
                <tr class="customer-row" onclick="document.getElementById('<%# ((LinkButton)Container.FindControl("linkCustomer")).ClientID %>').click();">
                    <td>
                        <asp:LinkButton ID="linkCustomer" runat="server" 
                            Text='<%# Eval("customerID") %>' CommandName="SelectCustomer" CommandArgument='<%# Eval("customerID") %>'/>
                    </td>
                    <td><%# Eval("customerFname") %></td>
                    <td><%# Eval("customerLname") %></td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>
