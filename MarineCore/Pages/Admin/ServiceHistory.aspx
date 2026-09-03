<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ServiceHistory.aspx.cs" Inherits="MarineCore.Pages.Admin.ServiceHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CustomCSS" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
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
                        <div class="customer-summary-item">
                            <small>Service type</small>
                            <strong><asp:Literal ID="litServiceType" runat="server" /></strong>
                        </div>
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

                
            </div>
        </asp:Panel>
    </div>
</asp:Content>
