<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="ViewServiceStatus.aspx.cs" Inherits="MarineCore.Pages.Customer.ViewServiceStatus" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2 class="mb-4 text-center">Service Status</h2>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
     <div class="container mt-4">

        

        <%-- ==================== LIST VIEW ====================
             Shown only when the customer arrives at this page directly (no engine
             pre-selected via the "View Service Status" button on A300). --%>
        <asp:Panel ID="pnlList" runat="server">

            <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="alert alert-info text-center">
                You don't have any engines currently being serviced.
            </asp:Panel>

            <asp:Repeater ID="rptServices" runat="server" OnItemCommand="rptServices_ItemCommand">
                <HeaderTemplate>
                    <div class="row row-cols-1 row-cols-md-3 g-4">
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="col">
                        <div class="card h-100 shadow-sm">
                            <div class="card-body text-center">
                                <h5 class="card-title"><%# Eval("ModelNo") %></h5>
                                <p class="text-muted mb-2">
                                    Serial No: <strong><%# Eval("EngineSerialNo") %></strong>
                                </p>
                                <span class="badge <%# GetStatusBadgeClass(Eval("ServiceStatus").ToString()) %> mb-3">
                                    <%# Eval("ServiceStatus") %>
                                </span>
                                <br />
                                <asp:LinkButton ID="btnViewStatus" runat="server" CssClass="btn btn-outline-primary mt-2"
                                    CommandName="ViewStatus" CommandArgument='<%# Eval("EngineSerialNo") %>'>
                                    View Status
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>

        </asp:Panel>

        <%-- ==================== DETAILS VIEW (read-only) ==================== --%>
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="card shadow-sm">
                <div class="card-header bg-secondary text-white">
                    Service Status
                </div>
                <div class="card-body">

                    <div class="text-center mb-4">
                        <asp:Label ID="lblStatusBadge" runat="server" CssClass="badge fs-6 px-3 py-2" />
                    </div>

                    <dl class="row mb-0">
                        <dt class="col-sm-4">Engine Model</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litModel" runat="server" /></dd>

                        <dt class="col-sm-4">Serial Number</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litSerialNo" runat="server" /></dd>

                        <dt class="col-sm-4">Service Type</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litServiceType" runat="server" /></dd>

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
                <div class="card-footer">
                    <asp:Button ID="btnBackToList" runat="server" CssClass="btn btn-secondary"
                        Text="Back" OnClick="btnBackToList_Click" />
                </div>
            </div>
        </asp:Panel>

    </div>
</asp:Content>
