<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="CustomerNotifications.aspx.cs" Inherits="MarineCore.Pages.Customer.CustomerNotifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Notifications
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Notifications
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker"><i class="bi bi-bell"></i> Updates</span>
                <h2>Your notifications.</h2>
                <p>Payment reminders, invoice updates, and account alerts live here.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-lightning-charge"></i>
                <div><strong>Heads-up</strong><span>Unread items show with a small teal marker.</span></div>
            </div>
        </section>

        <section class="customer-section-card">
            <div class="customer-notification-toolbar">
                <div>
                    <span class="customer-usecase-kicker">Inbox</span>
                    <h3><asp:Label ID="lblNotificationCount" runat="server" Text="0" /> messages</h3>
                </div>
                <asp:Button ID="btnMarkRead" runat="server" Text="Mark all as seen" CssClass="btn btn-outline-primary" OnClick="btnMarkRead_Click" />
            </div>

            <asp:Panel ID="pnlEmptyState" runat="server" CssClass="customer-empty-panel">
                <i class="bi bi-check2-circle"></i>
                <div><strong>No notifications yet</strong><span>You are all caught up.</span></div>
            </asp:Panel>

            <asp:Repeater ID="rptNotifications" runat="server">
                <ItemTemplate>
                    <article class='<%# GetNotificationRowClass(Convert.ToBoolean(Eval("IsRead"))) %>'>
                        <span class="customer-notification-icon"><i class='<%# GetNotificationIcon(Eval("NotificationType").ToString()) %>'></i></span>
                        <div class="customer-notification-copy">
                            <div>
                                <strong><%# Server.HtmlEncode(Eval("NotificationType").ToString()) %></strong>
                                <small><%# Eval("NotificationDate", "{0:dd MMM yyyy HH:mm}") %></small>
                            </div>
                            <p><%# Server.HtmlEncode(Eval("Summary").ToString()) %></p>
                            <span><%# Server.HtmlEncode(Eval("JobNumber").ToString()) %></span>
                        </div>
                        <asp:Panel ID="pnlUnread" runat="server" CssClass="customer-notification-unread" Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>' />
                    </article>
                </ItemTemplate>
            </asp:Repeater>
        </section>
    </div>
</asp:Content>
