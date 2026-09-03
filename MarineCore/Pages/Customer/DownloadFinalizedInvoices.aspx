<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="DownloadFinalizedInvoices.aspx.cs" Inherits="MarineCore.Pages.Customer.DownloadFinalizedInvoices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Download Invoices
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Download Invoices</h2>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Invoice archive</span>
                <h2>Your finalized invoices.</h2>
                <p>Filter by engine, then download the PDF copy you need.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-cloud-download"></i>
                <div>
                    <strong>PDF ready</strong>
                    <span>Each download is checked against your account.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <asp:Panel ID="pnlInvoices" runat="server" CssClass="customer-section-card customer-list-group">
            <div class="customer-filter-bar">
                <div>
                    <span class="dashboard-kicker">Invoice archive</span>
                    <h3>Finalized invoices</h3>
                    <p><asp:Label ID="lblInvoiceSummary" runat="server" Text="No invoices loaded yet." /></p>
                </div>
                <div class="customer-filter-control">
                    <label class="customer-form-label" for="<%= ddlEngineFilter.ClientID %>">Filter by engine</label>
                    <asp:DropDownList ID="ddlEngineFilter" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlEngineFilter_SelectedIndexChanged" />
                </div>
            </div>

            <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="customer-empty-panel" role="status">
                <i class="bi bi-folder2-open"></i>
                <div>
                    <strong>No finalized invoices found</strong>
                    <span>Your finalized invoices will appear here once the workshop creates them.</span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptInvoices" runat="server">
                <HeaderTemplate>
                    <div class="invoice-download-list">
                </HeaderTemplate>
                <ItemTemplate>
                    <article class="invoice-download-row">
                        <span class="invoice-download-icon"><i class="bi bi-file-earmark-pdf"></i></span>
                        <div class="invoice-download-copy">
                            <strong><%# Server.HtmlEncode(Eval("JobNumberReference").ToString()) %></strong>
                            <small><%# Server.HtmlEncode(Eval("EngineModel").ToString()) %> · Serial <%# Server.HtmlEncode(Eval("EngineSerialNo").ToString()) %></small>
                            <small>Finalized <%# Eval("InvoiceDate", "{0:dd MMM yyyy}") %></small>
                        </div>
                        <div class="invoice-download-meta">
                            <span class='<%# GetPaymentStatusClass(Convert.ToBoolean(Eval("IsPayed"))) %>'><%# Convert.ToBoolean(Eval("IsPayed")) ? "Paid" : "Unpaid" %></span>
                            <strong>R<%# Eval("TotalAmount", "{0:N2}") %></strong>
                        </div>
                        <a class="btn btn-outline-primary" href='<%# GetDownloadUrl(Eval("InvoiceID")) %>'>
                            <i class="bi bi-download"></i> Download
                        </a>
                    </article>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>
        </asp:Panel>
    </div>
</asp:Content>
