<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="FlagInactiveCustomers.aspx.cs" Inherits="MarineCore.Pages.Admin.FlagInactiveCustomers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Flag Inactive Customers
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Flag Inactive Customers
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/Assets/CSS/AdminDashboard.css") %>" />
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="admin-dashboard">
        <section class="dashboard-hero">
            <div class="dashboard-hero__copy">
                <span class="dashboard-kicker">Inactive review</span>
                <h2>Flag inactive customers.</h2>
                <p>Find customers with no recorded service activity for two years.</p>
            </div>
            <div class="dashboard-hero__metrics">
                <div class="dashboard-hero__metric">
                    <span>Ready to flag</span>
                    <strong><asp:Label ID="lblCandidateCount" runat="server" Text="0" /></strong>
                    <small>Customer records</small>
                </div>
                <asp:Button ID="btnFlagInactive" runat="server" Text="Run check" CssClass="dashboard-primary-action dashboard-button-reset" OnClick="btnFlagInactive_Click" />
            </div>
        </section>

        <asp:Label ID="lblMessage" runat="server" CssClass="maintenance-message" Visible="false" />

        <article class="dashboard-card">
            <div class="dashboard-card-heading">
                <div>
                    <span>Inactive review</span>
                    <h3>Customers matching the rule</h3>
                </div>
            </div>

            <asp:Panel ID="pnlEmptyState" runat="server" CssClass="dashboard-empty">
                <i class="bi bi-check2-circle"></i>
                <div>
                    <strong>No customers to flag</strong>
                    <span>Everyone is active, or the matching customers were already flagged.</span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptInactiveCustomers" runat="server">
                <ItemTemplate>
                    <div class="dashboard-row">
                        <div class="dashboard-row__copy">
                            <span class="dashboard-chip">Customer #<%# Eval("CustomerID") %></span>
                            <strong><%# Server.HtmlEncode(Eval("CustomerName").ToString()) %></strong>
                            <small><%# Server.HtmlEncode(Eval("EmailAddress").ToString()) %></small>
                            <small class="dashboard-row__note">Last service: <%# FormatLastService(Eval("LastServiceDate")) %></small>
                        </div>
                        <span class="dashboard-status dashboard-status--warning">Needs flag</span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </article>
    </div>
</asp:Content>
