<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="MakePayment.aspx.cs" Inherits="MarineCore.Pages.Customer.MakePayment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Invoices
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Make a Payment</h2>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Customer billing</span>
                <h2>Pay what is due.</h2>
                <p>Pick an invoice, confirm the amount, and complete the payment.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-info-circle"></i>
                <div>
                    <strong>Quick review</strong>
                    <span>See the invoice details, choose the method, and submit.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <%-- ==================== LIST OF OUTSTANDING INVOICES ==================== --%>
        <asp:Panel ID="pnlList" runat="server" CssClass="customer-section-card customer-list-group">
            <asp:Panel ID="pnlNoInvoices" runat="server" Visible="false" CssClass="customer-empty-panel" role="status">
                <i class="bi bi-check2-circle"></i>
                <div>
                    <strong>You have no outstanding invoices</strong>
                    <span>Everything is up to date right now.</span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptInvoices" runat="server" OnItemCommand="rptInvoices_ItemCommand">
                <HeaderTemplate>
                    <div class="list-group">
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="list-group-item">
                        <div class="d-flex justify-content-between align-items-center flex-wrap gap-3">
                            <div>
                                <div class="fw-bold">Invoice Ref: <%# Eval("JobNumberReference") %></div>
                                <div class="text-muted small">Date: <%# Eval("InvoiceDate", "{0:dd MMM yyyy}") %></div>
                                <div>Amount Due: <strong>R<%# Eval("TotalAmount", "{0:0.00}") %></strong></div>
                            </div>
                            <asp:LinkButton ID="btnPayNow" runat="server" CssClass="btn btn-primary mt-2 mt-md-0"
                                CommandName="PayNow" CommandArgument='<%# Eval("InvoiceID") %>'>
                                Pay Now
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>
        </asp:Panel>

        <%-- ==================== PAYMENT FORM ==================== --%>
        <asp:Panel ID="pnlPaymentForm" runat="server" Visible="false">
            <div class="customer-form-card card">
                <div class="card-header">Payment details</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="valPaymentSummary" runat="server" CssClass="customer-validation-summary" HeaderText="Please review the missing details before paying." DisplayMode="BulletList" />

                    <div class="customer-summary-strip">
                        <div class="customer-summary-item">
                            <small>Invoice ref</small>
                            <strong><asp:Literal ID="litInvoiceRef" runat="server" /></strong>
                        </div>
                        <div class="customer-summary-item">
                            <small>Invoice date</small>
                            <strong><asp:Literal ID="litInvoiceDate" runat="server" /></strong>
                        </div>
                        <div class="customer-summary-item">
                            <small>Amount due</small>
                            <strong>R<asp:Literal ID="litTotalAmount" runat="server" /></strong>
                        </div>
                    </div>

                    <asp:HiddenField ID="hfInvoiceId" runat="server" />

                    <div class="customer-form-grid">
                        <div class="customer-form-field customer-form-field--full">
                            <label class="customer-form-label">Subtotal</label>
                            <div>R<asp:Literal ID="litSubTotal" runat="server" /></div>
                        </div>

                        <div class="customer-form-field customer-form-field--full">
                            <label class="customer-form-label">VAT</label>
                            <div>R<asp:Literal ID="litVat" runat="server" /></div>
                        </div>

                        <div class="customer-form-field customer-form-field--full">
                            <label class="customer-form-label">Payment Method <span class="text-danger">*</span></label>
                            <asp:RadioButtonList ID="rblMethod" runat="server" RepeatDirection="Horizontal" CssClass="mb-1">
                                <asp:ListItem Text="EFT" Value="EFT" />
                                <asp:ListItem Text="Cash" Value="Cash" />
                            </asp:RadioButtonList>
                            <asp:RequiredFieldValidator ID="rfvMethod" runat="server" ControlToValidate="rblMethod"
                                CssClass="text-danger d-block" ErrorMessage="Please choose a payment method." Display="Dynamic" />
                            <div class="customer-form-help">Choose the payment method that matches how the invoice was settled.</div>
                        </div>
                    </div>

                    <asp:Label ID="lblFormError" runat="server" CssClass="text-danger d-block mt-3" Visible="false" />

                    <div class="customer-form-actions d-flex flex-wrap gap-2 mt-4">
                        <asp:Button ID="btnPay" runat="server" CssClass="btn btn-primary" Text="Pay Full Amount" OnClick="btnPay_Click" />
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-secondary" Text="Cancel"
                            CausesValidation="false" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ==================== CONFIRMATION ==================== --%>
        <asp:Panel ID="pnlConfirmation" runat="server" Visible="false" CssClass="customer-success-panel" role="status">
            <i class="bi bi-check-circle-fill text-success"></i>
            <div>
                <strong>Payment recorded</strong>
                <span>
                    <asp:Literal ID="litConfirmationMessage" runat="server" />
                </span>
                <div class="customer-form-actions d-flex flex-wrap gap-2 mt-3">
                    <asp:LinkButton ID="btnBackToList" runat="server" CssClass="btn btn-outline-primary"
                        OnClick="btnBackToList_Click">
                        Back to Outstanding Invoices
                    </asp:LinkButton>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
