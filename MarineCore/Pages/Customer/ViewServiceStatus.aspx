<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="ViewServiceStatus.aspx.cs" Inherits="MarineCore.Pages.Customer.ViewServiceStatus" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Status
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Service Status</h2>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Workshop tracking</span>
                <h2>Track service progress.</h2>
                <p>See which engine is in the workshop and what stage it is at.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-hourglass-split"></i>
                <div>
                    <strong>At a glance</strong>
                    <span>The badge shows the stage before the details.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <%-- ==================== LIST VIEW ====================
             Shown only when the customer arrives at this page directly (no engine
             pre-selected via the "View Service Status" button on A300). --%>
        <asp:Panel ID="pnlList" runat="server" CssClass="customer-section-card customer-list-group">
            <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="customer-empty-panel" role="status">
                <i class="bi bi-clock-history"></i>
                <div>
                    <strong>You do not have any engines currently being serviced</strong>
                    <span>Once an engine is checked in, it will appear here with its status and service details.</span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptServices" runat="server" OnItemCommand="rptServices_ItemCommand">
                <HeaderTemplate>
                    <div class="customer-card-grid">
                </HeaderTemplate>
                <ItemTemplate>
                    <article class="customer-hero-card h-100">
                        <h5 class="card-title text-center"><%# Eval("ModelNo") %></h5>
                        <p class="text-muted mb-2 text-center">
                            Serial No: <strong><%# Eval("EngineSerialNo") %></strong>
                        </p>
                        <div class="text-center mb-3">
                            <span class="badge <%# GetStatusBadgeClass(Eval("ServiceStatus").ToString()) %> fs-6 px-3 py-2">
                                <%# Eval("ServiceStatus") %>
                            </span>
                        </div>
                        <div class="d-flex justify-content-center">
                            <asp:LinkButton ID="btnViewStatus" runat="server" CssClass="btn btn-outline-primary mt-2"
                                CommandName="ViewStatus" CommandArgument='<%# Eval("EngineSerialNo") %>'>
                                View Status
                            </asp:LinkButton>
                        </div>
                    </article>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>
        </asp:Panel>

        <%-- ==================== DETAILS VIEW (read-only) ==================== --%>
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="customer-form-card card">
                <div class="card-header">Service status</div>
                <div class="card-body">
                    <div class="text-center mb-4">
                        <asp:Label ID="lblStatusBadge" runat="server" CssClass="badge fs-6 px-3 py-2" />
                    </div>

                    <div class="customer-summary-strip">
                        <div class="customer-summary-item">
                            <small>Engine model</small>
                            <strong><asp:Literal ID="litModel" runat="server" /></strong>
                        </div>
                        <div class="customer-summary-item">
                            <small>Serial number</small>
                            <strong><asp:Literal ID="litSerialNo" runat="server" /></strong>
                        </div>
                        <%--<div class="customer-summary-item">
                            <small>Service type</small>
                            <strong><asp:Literal ID="litServiceType" runat="server" /></strong>
                        </div>--%>
                    </div>

                    <dl class="row mb-0 customer-detail-list">
                        <dt class="col-sm-4">Reason for Service</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litReason" runat="server" /></dd>

                        <dt class="col-sm-4">Date Received</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litDateReceived" runat="server" /></dd>

                        <dt class="col-sm-4">Estimated Completion</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litEstCompletion" runat="server" /></dd>

                        <dt class="col-sm-4">Last Updated</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litLastUpdated" runat="server" /></dd>
                    </dl>
                </div>
                <div class="card-footer customer-detail-actions">
                    <asp:Button ID="btnBackToList" runat="server" CssClass="btn btn-secondary"
                        Text="Back" OnClick="btnBackToList_Click" />
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
