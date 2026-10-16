<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="CustomerDashboard.aspx.cs" Inherits="MarineCore.Pages.Customer.CustomerDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="customer-dashboard">
        <section class="dashboard-welcome">
            <div><span class="dashboard-kicker">Customer overview</span><h2>Welcome back, <asp:Literal ID="litCustomerName" runat="server" />.</h2><p>Here is the latest on your engines, service work, and account.</p></div>
            <div class="dashboard-welcome__actions">
                <a class="dashboard-primary-action" href="SubmitServiceRequest.aspx"><i class="bi bi-plus-lg"></i> Book a service</a>
                <asp:HyperLink ID="lnkRegisterEngine" runat="server" CssClass="dashboard-primary-action dashboard-secondary-action"><i class="bi bi-gear-wide-connected"></i> Register an engine</asp:HyperLink>
                <a class="dashboard-primary-action dashboard-secondary-action" href="DownloadFinalizedInvoices.aspx"><i class="bi bi-cloud-download"></i> Download invoices</a>
            </div>
        </section>

        <asp:Panel ID="pnlInactiveNotice" runat="server" CssClass="customer-reactivation-panel" Visible="false">
            <i class="bi bi-exclamation-triangle"></i>
            <div>
                <strong>Your account is flagged inactive.</strong>
                <span>Book a service to remove the inactive flag.</span>
            </div>
            <a class="dashboard-primary-action" href="SubmitServiceRequest.aspx"><i class="bi bi-calendar-check"></i> Book a service</a>
        </asp:Panel>

        <section class="dashboard-stats" aria-label="Account summary">
            <a class="dashboard-stat" href="ViewEngines.aspx"><i class="bi bi-gear-wide-connected"></i><span><small>My engines</small><strong><asp:Label ID="lblTotalEngines" runat="server" Text="0" /></strong><em>Registered with us</em></span></a>
            <a class="dashboard-stat" href="ViewServiceStatus.aspx"><i class="bi bi-wrench-adjustable"></i><span><small>Active services</small><strong><asp:Label ID="lblActiveJobs" runat="server" Text="0" /></strong><em>Currently being serviced</em></span></a>
            <a class="dashboard-stat" href="MakePayment.aspx"><i class="bi bi-receipt"></i><span><small>Outstanding invoices</small><strong><asp:Label ID="lblNumOutstandingInvoices" runat="server" Text="0" /></strong><em><asp:Label ID="lblTotalOutstanding" runat="server" Text="R0.00" /> due</em></span></a>
        </section>

        <section class="dashboard-grid">
            <div class="dashboard-card dashboard-card--services">
                <div class="dashboard-card-heading"><div><span>In the workshop</span><h3>Current service activity</h3></div><a href="ViewServiceStatus.aspx">View all <i class="bi bi-arrow-right"></i></a></div>
                <asp:Panel ID="pnlNoActiveServices" runat="server" CssClass="dashboard-empty"><i class="bi bi-check2-circle"></i><div><strong>No active services</strong><span>Your engines are not currently in the workshop.</span></div></asp:Panel>
                <asp:Repeater ID="rptActiveServices" runat="server"><ItemTemplate>
                        <a class="dashboard-service-row" href='<%# "ViewServiceStatus.aspx?serialNo=" + Server.UrlEncode(Eval("EngineSerialNo").ToString()) %>'>
                            <span class="dashboard-service-icon"><i class="bi bi-gear"></i></span><span class="dashboard-service-copy"><strong><%# Eval("ModelNo") %></strong><small>Serial: <%# Eval("EngineSerialNo") %> · Received <%# Eval("DateReceived", "{0:dd MMM yyyy}") %></small></span><span class='<%# GetDashboardStatusClass(Eval("ServiceStatus").ToString()) %>'><%# Eval("ServiceStatus") %></span><i class="bi bi-chevron-right"></i>
                        </a>
                    </ItemTemplate></asp:Repeater>
            </div>

            <div class="dashboard-card dashboard-card--last-service">
                <div class="dashboard-card-heading"><div><span>Service history</span><h3>Last serviced engine</h3></div></div>
                <asp:Panel ID="pnlLastService" runat="server" CssClass="dashboard-last-service">
                    <asp:Panel ID="pnlLastServiceImage" runat="server" CssClass="dashboard-engine-image"><asp:Image ID="imgLastServiced" runat="server" OnError="this.onerror=null; this.src='/Assets/Images/Engines/engine_picture.png';" AlternateText="Last serviced engine" /></asp:Panel>
                    <asp:Panel ID="pnlLastServiceFallback" runat="server" CssClass="dashboard-engine-fallback"><i class="bi bi-gear-wide-connected"></i></asp:Panel>
                    <div><span class="dashboard-complete"><i class="bi bi-check-circle-fill"></i> <asp:Label ID="lblServiceStatus" runat="server" /></span><h4><asp:Label ID="lblEngineName" runat="server" /></h4><p>Serial: <asp:Label ID="lblEngineSerial" runat="server" /></p><p>Last updated <asp:Label ID="lblDateServiced" runat="server" /></p></div>
                </asp:Panel>
                <asp:Panel ID="pnlNoLastService" runat="server" CssClass="dashboard-empty"><i class="bi bi-clock-history"></i><div><strong>No completed service yet</strong><span>Your completed engine service will appear here.</span></div></asp:Panel>
            </div>
        </section>
    </div>
</asp:Content>
