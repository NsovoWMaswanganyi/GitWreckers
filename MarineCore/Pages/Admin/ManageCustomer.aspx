<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ManageCustomer.aspx.cs" Inherits="MarineCore.Pages.Customer.ManageCustomer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Customer
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Customers
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="admin-toolbar">
        <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
            <asp:TextBox ID="txtSearchCustomer" runat="server" CssClass="form-control border-0" placeholder="Search by customer name or ID" TextMode="Search" AutoPostBack="true" OnTextChanged="txtSearchCustomer_TextChanged"></asp:TextBox>
            <button class="btn btn-light py-0 search-btn" type="button" onclick="document.getElementById('<%= txtSearchCustomer.ClientID %>').focus();">
                <i class="bi bi-search animated-icon"></i>
            </button>
        </div>
        <asp:HyperLink ID="hlAddCustomer" runat="server" NavigateUrl="~/Pages/Authentication/Signup.aspx" CssClass="add-customer-action" ToolTip="Add customer" Text="Add customer">
        </asp:HyperLink>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="page-message">
        <p>Select a customer to view or update their details.</p>
    </div>
    <div class="white-background" >
        <div class="dashboard-card-heading mb-3">
            <div>
                <span>Customer records</span>
                <h3>Registered customers</h3>
            </div>
            <i class="bi bi-people fs-4 text-secondary"></i>
        </div>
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
