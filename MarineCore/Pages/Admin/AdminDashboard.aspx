<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="MarineCore.Pages.Admin.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/Assets/CSS/AdminDashboard.css") %>" />
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="admin-dashboard">
        <section class="dashboard-hero">
            <div class="dashboard-hero__copy">
                <span class="dashboard-kicker">Operations overview</span>
                <h2>Keep the workshop moving.</h2>
                <p>
                    Live visibility into customer demand, active workshop jobs, invoices, and stock health
                    so the admin team can stay one step ahead.
                </p>
            </div>
            <div class="dashboard-hero__metrics">
                <div class="dashboard-hero__metric">
                    <span>Outstanding balance</span>
                    <strong><asp:Label ID="lblOutstandingAmount" runat="server" Text="R0.00" /></strong>
                    <small>Across unpaid invoices</small>
                </div>
                <a class="dashboard-primary-action" href="ServiceRequests.aspx">
                    <i class="bi bi-clipboard-check"></i>
                    Review requests
                </a>
            </div>
        </section>

        <section class="dashboard-stats" aria-label="Admin summary">
            <div class="dashboard-stat">
                <i class="bi bi-people"></i>
                <span>
                    <small>Total customers</small>
                    <strong><asp:Label ID="lblTotalCustomers" runat="server" Text="0" /></strong>
                    <em>Registered in MarineCore</em>
                </span>
            </div>
            <div class="dashboard-stat">
                <i class="bi bi-inbox"></i>
                <span>
                    <small>Pending requests</small>
                    <strong><asp:Label ID="lblPendingRequests" runat="server" Text="0" /></strong>
                    <em>Waiting for review</em>
                </span>
            </div>
            <div class="dashboard-stat">
                <i class="bi bi-wrench-adjustable"></i>
                <span>
                    <small>Active services</small>
                    <strong><asp:Label ID="lblActiveServices" runat="server" Text="0" /></strong>
                    <em>Currently in workshop</em>
                </span>
            </div>
            <div class="dashboard-stat">
                <i class="bi bi-receipt"></i>
                <span>
                    <small>Unpaid invoices</small>
                    <strong><asp:Label ID="lblOutstandingInvoices" runat="server" Text="0" /></strong>
                    <em>Open for payment</em>
                </span>
            </div>
            <div class="dashboard-stat">
                <i class="bi bi-box-seam"></i>
                <span>
                    <small>Low stock parts</small>
                    <strong><asp:Label ID="lblLowStockParts" runat="server" Text="0" /></strong>
                    <em>Needs replenishment</em>
                </span>
            </div>
        </section>

        <section class="dashboard-grid">
            <article class="dashboard-card">
                <div class="dashboard-card-heading">
                    <div>
                        <span>Service desk</span>
                        <h3>Latest service requests</h3>
                    </div>
                    <a href="ServiceRequests.aspx">View queue <i class="bi bi-arrow-right"></i></a>
                </div>

                <asp:Panel ID="pnlNoServiceRequests" runat="server" CssClass="dashboard-empty">
                    <i class="bi bi-check2-circle"></i>
                    <div>
                        <strong>No open requests</strong>
                        <span>New service requests will appear here once customers submit them.</span>
                    </div>
                </asp:Panel>

                <asp:Repeater ID="rptServiceRequests" runat="server">
                    <ItemTemplate>
                        <div class="dashboard-row">
                            <div class="dashboard-row__copy">
                                <span class="dashboard-chip">#REQ <%# Eval("ServiceID") %></span>
                                <strong><%# Server.HtmlEncode(Eval("CustomerName").ToString()) %></strong>
                                <small><%# Server.HtmlEncode(Eval("EngineModel").ToString()) %> | <%# Server.HtmlEncode(Eval("ServiceDescription").ToString()) %></small>
                                <small class="dashboard-row__note"><%# Server.HtmlEncode(Eval("Comment").ToString()) %></small>
                            </div>
                            <span class='<%# GetRequestStatusClass(Eval("ServiceRequestStatus").ToString()) %>'>
                                <%# Server.HtmlEncode(Eval("ServiceRequestStatus").ToString()) %>
                            </span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </article>

            <article class="dashboard-card">
                <div class="dashboard-card-heading">
                    <div>
                        <span>Workshop flow</span>
                        <h3>Active services</h3>
                    </div>
                    <a href="Services.aspx">Open services <i class="bi bi-arrow-right"></i></a>
                </div>

                <asp:Panel ID="pnlNoActiveServices" runat="server" CssClass="dashboard-empty">
                    <i class="bi bi-hourglass-split"></i>
                    <div>
                        <strong>No active jobs</strong>
                        <span>The workshop is clear right now.</span>
                    </div>
                </asp:Panel>

                <asp:Repeater ID="rptActiveServices" runat="server">
                    <ItemTemplate>
                        <div class="dashboard-row">
                            <div class="dashboard-row__copy">
                                <span class="dashboard-chip dashboard-chip--muted">#<%# Eval("ServiceID") %></span>
                                <strong><%# Server.HtmlEncode(Eval("CustomerName").ToString()) %></strong>
                                <small><%# Server.HtmlEncode(Eval("EngineModel").ToString()) %> | Serial <%# Server.HtmlEncode(Eval("EngineSerialNo").ToString()) %></small>
                                <small class="dashboard-row__note">Received <%# Eval("DateReceived", "{0:dd MMM yyyy}") %></small>
                            </div>
                            <div class="dashboard-row__meta">
                                <span class='<%# GetServiceStatusClass(Eval("ServiceStatus").ToString()) %>'>
                                    <%# Server.HtmlEncode(Eval("ServiceStatus").ToString()) %>
                                </span>
                                <small>Updated <%# Eval("DateLastUpdated", "{0:dd MMM yyyy}") %></small>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </article>
        </section>

        <section class="dashboard-grid dashboard-grid--secondary">
            <article class="dashboard-card">
                <div class="dashboard-card-heading">
                    <div>
                        <span>Finance</span>
                        <h3>Outstanding invoices</h3>
                    </div>
                    <a href="Invoices.aspx">Open invoices <i class="bi bi-arrow-right"></i></a>
                </div>

                <asp:Panel ID="pnlNoOutstandingInvoices" runat="server" CssClass="dashboard-empty">
                    <i class="bi bi-credit-card"></i>
                    <div>
                        <strong>No unpaid invoices</strong>
                        <span>Everything currently on record has been settled.</span>
                    </div>
                </asp:Panel>

                <asp:Repeater ID="rptOutstandingInvoices" runat="server">
                    <ItemTemplate>
                        <div class="dashboard-row">
                            <div class="dashboard-row__copy">
                                <span class="dashboard-chip dashboard-chip--money">Invoice #<%# Eval("InvoiceID") %></span>
                                <strong><%# Server.HtmlEncode(Eval("CustomerName").ToString()) %></strong>
                                <small><%# Server.HtmlEncode(Eval("EngineModel").ToString()) %> | <%# Server.HtmlEncode(Eval("JobNumberReference").ToString()) %></small>
                                <small class="dashboard-row__note">Due from <%# Eval("InvoiceDate", "{0:dd MMM yyyy}") %></small>
                            </div>
                            <div class="dashboard-row__meta">
                                <span class="dashboard-status dashboard-status--warning">Unpaid</span>
                                <strong class="dashboard-amount">R<%# Eval("TotalAmount", "{0:N2}") %></strong>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </article>

            <article class="dashboard-card">
                <div class="dashboard-card-heading">
                    <div>
                        <span>Inventory</span>
                        <h3>Low stock parts</h3>
                    </div>
                    <a href="Parts.aspx">Manage parts <i class="bi bi-arrow-right"></i></a>
                </div>

                <asp:Panel ID="pnlNoLowStockParts" runat="server" CssClass="dashboard-empty">
                    <i class="bi bi-box"></i>
                    <div>
                        <strong>No low stock alerts</strong>
                        <span>Parts inventory is healthy at the moment.</span>
                    </div>
                </asp:Panel>

                <asp:Repeater ID="rptLowStockParts" runat="server">
                    <ItemTemplate>
                        <div class="dashboard-row">
                            <div class="dashboard-row__copy">
                                <span class="dashboard-chip dashboard-chip--muted">Part #<%# Eval("PartID") %></span>
                                <strong><%# Server.HtmlEncode(Eval("PartName").ToString()) %></strong>
                                <small>Unit cost R<%# Eval("UnitCost", "{0:N2}") %></small>
                            </div>
                            <span class='<%# GetStockStatusClass(Convert.ToInt32(Eval("QuantityInHand"))) %>'>
                                <%# Eval("QuantityInHand") %> left
                            </span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </article>
        </section>

        <section class="dashboard-maintenance-grid" aria-label="Scheduled maintenance tasks">
            <a class="dashboard-maintenance-card" href="FlagInactiveCustomers.aspx">
                <i class="bi bi-person-dash"></i>
                <span>
                    <small>Maintenance</small>
                    <strong>Flag inactive customers</strong>
                    <em>Review accounts with no recent service activity.</em>
                </span>
            </a>
            <a class="dashboard-maintenance-card" href="SendPaymentReminders.aspx">
                <i class="bi bi-envelope-exclamation"></i>
                <span>
                    <small>Billing</small>
                    <strong>Send payment reminders</strong>
                    <em>Log reminders for unpaid invoices over 30 days.</em>
                </span>
            </a>
        </section>
    </div>
</asp:Content>
