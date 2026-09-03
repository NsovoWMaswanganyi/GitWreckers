<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="SendPaymentReminders.aspx.cs" Inherits="MarineCore.Pages.Admin.SendPaymentReminders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Payment Reminders
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Payment Reminders
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/Assets/CSS/AdminDashboard.css") %>" />
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="admin-dashboard">
        <section class="dashboard-hero">
            <div class="dashboard-hero__copy">
                <span class="dashboard-kicker">Billing reminders</span>
                <h2>Send payment reminders.</h2>
                <p>Find unpaid invoices older than 30 days and log reminder messages.</p>
            </div>
            <div class="dashboard-hero__metrics">
                <div class="dashboard-hero__metric">
                    <span>Ready to remind</span>
                    <strong><asp:Label ID="lblReminderCount" runat="server" Text="0" /></strong>
                    <small>Unpaid invoices</small>
                </div>
                <asp:Button ID="btnSendReminders" runat="server" Text="Send reminders" CssClass="dashboard-primary-action dashboard-button-reset" OnClick="btnSendReminders_Click" />
            </div>
        </section>

        <asp:Label ID="lblMessage" runat="server" CssClass="maintenance-message" Visible="false" />

        <article class="dashboard-card">
            <div class="dashboard-card-heading">
                <div>
                    <span>Reminder queue</span>
                    <h3>Invoices past 30 days</h3>
                </div>
            </div>

            <asp:Panel ID="pnlEmptyState" runat="server" CssClass="dashboard-empty">
                <i class="bi bi-check2-circle"></i>
                <div>
                    <strong>No reminders needed</strong>
                    <span>There are no unpaid invoices past the reminder window.</span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptReminders" runat="server">
                <ItemTemplate>
                    <div class="dashboard-row">
                        <div class="dashboard-row__copy">
                            <span class="dashboard-chip dashboard-chip--money"><%# Server.HtmlEncode(Eval("JobNumberReference").ToString()) %></span>
                            <strong><%# Server.HtmlEncode(Eval("CustomerName").ToString()) %></strong>
                            <small><%# Server.HtmlEncode(Eval("EmailAddress").ToString()) %></small>
                            <small class="dashboard-row__note"><%# Eval("DaysOutstanding") %> days outstanding</small>
                        </div>
                        <div class="dashboard-row__meta">
                            <span class="dashboard-status dashboard-status--warning">Unpaid</span>
                            <strong class="dashboard-amount">R<%# Eval("TotalAmount", "{0:N2}") %></strong>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </article>
    </div>
</asp:Content>
