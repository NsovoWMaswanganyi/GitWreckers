<%@ Page Title="Invoice Details" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="InvoiceDetails.aspx.cs" Inherits="MarineCore.Pages.Admin.InvoiceDetails" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Invoice Details
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="stylesheet" href="/Assets/CSS/StyleSheet_Invoice.css" />
    <link rel="stylesheet" href="/Assets/CSS/PDF_Invoice.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Invoice
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links mb-3">
        <asp:Menu ID="PaymentSubMenu" runat="server" Orientation="Horizontal" CssClass="capture_menu_links" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Outstanding Invoices" NavigateUrl="~/Pages/Admin/OutstandingInvoices.aspx" />
                <asp:MenuItem Text="Export Invoice" NavigateUrl="~/Pages/Admin/ExportInvoice.aspx" />
                <asp:MenuItem Text="Capture Payment" NavigateUrl="~/Pages/Admin/Capture_Payment.aspx" />
            </Items>
        </asp:Menu>
    </div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="similar_background_div">

        <asp:Panel ID="pnlExportActions" runat="server" Visible="false">
            <div class="d-flex justify-content-center mt-4">
                <div class="card bg-light p-4" style="max-width: 810px; width: 100%;">
                    <h6 class="section-title mb-3">Export Invoice</h6>
                    <p class="text-muted mb-3">Download a PDF copy, or print it directly.</p>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnDownloadPDF" runat="server" Text=" Download PDF" CssClass="btn btn-primary flex-fill" OnClick="btnDownloadPDF_Click" />
                        <asp:Button ID="btnPrintInvoice" runat="server" Text=" Print" CssClass="btn btn-outline-primary flex-fill btn-print-invoice" OnClientClick="window.print(); return false;" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <br />

        <asp:Label ID="lblMessage" runat="server" Text="" Visible="false"></asp:Label>

        <div class="d-flex justify-content-center py-4">
            <div class="invoice-wrapper">

                <div class="card invoice-card">
                    <div class="card-body p-4">

                        <!-- HEADER -->
                        <div class="row align-items-start g-2">
                            <div class="col-7">
                                <div class="d-flex align-items-center">
                                    <img src="../../Assets/Images/cargo-ship.png" class="invoice-icon me-2" alt="Ship" />
                                    <div>
                                        <h2 class="company-name mb-0">MarineCore</h2>
                                        <small class="company-address">
                                            Marine Engine Services • 1234 Harbor Drive, Marina Bay • +27 21 555 1234
                                        </small>
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 text-end">
                                <div class="d-flex justify-content-end align-items-center">
                                    <img src="../../Assets/Images/file.png" class="invoice-icon-small me-2" alt="Invoice" />
                                    <h3 class="invoice-title mb-0">INVOICE</h3>
                                </div>
                                <div class="mt-1">
                                    #<asp:Label ID="lblInvoiceNumber" runat="server" />
                                    </div>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="badge mt-1" />
                                </div>
                            </div>

                        <hr class="my-4" />

                        <!-- CUSTOMER DETAILS -->
                        <div class="row">
                            <div class="col-md-6">
                                <h6 class="section-title">Bill To</h6>
                                <div class="invoice-info">
                                    <strong><asp:Label ID="lblCustomerName" runat="server" /></strong><br />
                                    <span class="text-muted">Vessel: <asp:Label ID="lblVesselName" runat="server" />
                                        <asp:Label ID="lblVesselModel" runat="server" /></span>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <h6 class="section-title">Invoice Details</h6>
                                <div class="row">
                                    <div class="col-6 text-muted">Invoice Date:</div>
                                    <div class="col-6 text-end"><asp:Label ID="lblInvoiceDate" runat="server" /></div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-6 text-muted">Due Date:</div>
                                    <div class="col-6 text-end"><asp:Label ID="lblDueDate" runat="server" /></div>
                                </div>
                            </div>
                        </div>

                            <hr class="my-4" />

                        <!-- SERVICES WITH PARTS -->
                        <h5 class="section-title mb-3">Services Performed</h5>

                        <asp:Repeater ID="rptCategories" runat="server">
                            <ItemTemplate>
                                <div class="service-group mb-4">
                                    <span class='badge <%# GetBadge(Eval("serviceTypePerformed").ToString()) %>'>
                                        <%# Eval("serviceTypePerformed") %>
                                        <asp:Label ID="lblDocketID" runat="server" Text='<%# Eval("docketID") %>' Visible="false"></asp:Label>
                                    </span>
                                    <div class="service-item d-flex justify-content-between">
                                        <span>
                                            <h6><%# Eval("problemSolved") %></h6><br />
                                            <%# Eval("problemEncountered") %>
                                        </span>
                                        <strong><%# String.Format("R {0:N2}", Eval("servicePrice")) %></strong>
                                    </div>

                                    <h4 class='badge badge-parts'>Parts</h4><br />
                                    <asp:Repeater ID="rptPartsUsed" runat="server">
                                        <ItemTemplate>
                                            <div class="service-item d-flex justify-content-between">
                                                <span>
                                                    <h6><%# Eval("partName") %></h6>
                                                </span>
                                                <div>
                                                    <i><%# Eval("quantityUsed") %> x R<%# Eval("unitCost") %></i><br />
                                                    <b><%# String.Format("R {0:N2}", Convert.ToDecimal(Eval("quantityUsed")) * Convert.ToDecimal(Eval("unitCost"))) %></b>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <!-- TOTALS -->
                            <div class="row justify-content-end">
                                <div class="col-md-5">
                                    <table class="table table-borderless mb-0">
                                        <tr>
                                            <td>Subtotal</td>
                                            <td class="text-end"><asp:Label ID="lblSubtotal" runat="server" /></td>
                                        </tr>
                                        <tr>
                                            <td>VAT (15%)</td>
                                            <td class="text-end"><asp:Label ID="lblVAT" runat="server" /></td>
                                        </tr>
                                        <tr class="border-top">
                                            <td><strong>Total</strong></td>
                                            <td class="text-end"><strong><asp:Label ID="lblTotal" runat="server" /></strong></td>
                                        </tr>
                                    </table>
                                </div>
                            </div>

                        <hr class="my-4" />

                        <div class="text-center mt-5 invoice-footer">
                            Thank you for choosing MarineCore. We appreciate your business.
                            </div>

                        </div>
                    </div>

            </div>
        </div>

    </div>

</asp:Content>