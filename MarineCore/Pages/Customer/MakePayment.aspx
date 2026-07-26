<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="MakePayment.aspx.cs" Inherits="MarineCore.Pages.Customer.MakePayment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="container mt-4" style="max-width: 700px;">

        <h2 class="mb-4 text-center">Make a Payment</h2>

        <%-- ==================== LIST OF OUTSTANDING INVOICES ==================== --%>
        <asp:Panel ID="pnlList" runat="server">

            <asp:Panel ID="pnlNoInvoices" runat="server" Visible="false" CssClass="alert alert-success text-center">
                You have no outstanding invoices - you're all paid up!
            </asp:Panel>

            <asp:Repeater ID="rptInvoices" runat="server" OnItemCommand="rptInvoices_ItemCommand">
                <HeaderTemplate>
                    <div class="list-group">
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="list-group-item">
                        <div class="d-flex justify-content-between align-items-center flex-wrap">
                            <div>
                                <div class="fw-bold">Invoice Ref: <%# Eval("JobNumberReference") %></div>
                                <div class="text-muted small">
                                    Date: <%# Eval("InvoiceDate", "{0:dd MMM yyyy}") %>
                                </div>
                                <div>
                                    Amount Due: <strong>R<%# Eval("TotalAmount", "{0:0.00}") %></strong>
                                </div>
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
            <asp:HiddenField ID="hfInvoiceId" runat="server" />
            <div class="card shadow-sm">
                <div class="card-header bg-secondary text-white">Payment Details</div>
                <div class="card-body">

                    <dl class="row">
                        <dt class="col-sm-4">Invoice Ref</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litInvoiceRef" runat="server" /></dd>

                        <dt class="col-sm-4">Invoice Date</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litInvoiceDate" runat="server" /></dd>

                        <dt class="col-sm-4">Subtotal</dt>
                        <dd class="col-sm-8">R<asp:Literal ID="litSubTotal" runat="server" /></dd>

                        <dt class="col-sm-4">VAT</dt>
                        <dd class="col-sm-8">R<asp:Literal ID="litVat" runat="server" /></dd>

                        <dt class="col-sm-4">Amount Due</dt>
                        <dd class="col-sm-8">
                            <strong class="fs-5">R<asp:Literal ID="litTotalAmount" runat="server" /></strong>
                        </dd>
                    </dl>

                    <hr />

                    <div class="mb-3">
                        <label class="form-label fw-bold d-block">Payment Method <span class="text-danger">*</span></label>
                        <asp:RadioButtonList ID="rblMethod" runat="server" RepeatDirection="Horizontal" CssClass="mb-2">
                            <asp:ListItem Text="EFT" Value="EFT" />
                            <asp:ListItem Text="Cash" Value="Cash" />
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvMethod" runat="server" ControlToValidate="rblMethod"
                            CssClass="text-danger d-block" ErrorMessage="Please choose a payment method." Display="Dynamic" />
                    </div>

                    <asp:Label ID="lblFormError" runat="server" CssClass="text-danger d-block mb-2" Visible="false" />

                    <asp:Button ID="btnPay" runat="server" CssClass="btn btn-primary" Text="Pay Full Amount" OnClick="btnPay_Click" />
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-secondary" Text="Cancel"
                        CausesValidation="false" OnClick="btnCancel_Click" />
                </div>
            </div>
        </asp:Panel>

        <%-- ==================== CONFIRMATION ==================== --%>
        <asp:Panel ID="pnlConfirmation" runat="server" Visible="false" CssClass="alert alert-success text-center">
            <asp:Literal ID="litConfirmationMessage" runat="server" />
            <br />
            <asp:LinkButton ID="btnBackToList" runat="server" CssClass="btn btn-outline-success mt-2"
                OnClick="btnBackToList_Click">
                Back to Outstanding Invoices
            </asp:LinkButton>
        </asp:Panel>

    </div>

</asp:Content>
