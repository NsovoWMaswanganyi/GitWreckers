<%@ Page Title="Invoice Details" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="InvoiceDetails.aspx.cs" Inherits="MarineCore.Pages.Admin.InvoiceDetails" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Invoice Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Invoice
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links mt-4 ">
        <asp:Menu ID="PaymentSubMenu" runat="server" Orientation="Horizontal" CssClass="capture_menu_links" StaticDisplayLevels="1">
          <Items>

           <asp:MenuItem Text="Outstanding Invoices" NavigateUrl="~/Pages/Admin/OutstandingInvoices.aspx" />
           <asp:MenuItem Text="Export Invoice" NavigateUrl="~/Pages/Admin/ExportInvoice.aspx" />
          <asp:MenuItem Text="Capture Payment" NavigateUrl="~/Pages/Admin/Capture_Payment.aspx" Selectable="False"/>

    </Items>
</asp:Menu>
    </div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="similar_background_div">
        <asp:Label ID="lblMessage" runat="server" Text="" Visible="false"></asp:Label>

        <div class="bg-light">
            <div class="container py-4">

                <div class="card invoice-card">
                    <div class="card-body p-4">

                        <!-- ===== HEADER ===== -->
                        <div class="row align-items-start">
                            <div class="col-md-8">
                                <div class="d-flex align-items-center">
                                    <img src="../../Assets/Images/cargo-ship.png" class="invoice-icon me-2" alt="Ship" style="width: 50px; height: 50px;" />
                                    <div>
                                        <h2 class="company-name mb-0">MarineCore</h2>
                                        <small class="company-address">
                                            Marine Engine Services • 1234 Harbor Drive, Marina Bay • (555) 123-4567
                                        </small>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4 text-end">
                                <div class="d-flex justify-content-end align-items-center">
                                    <img src="../../Assets/Images/file.png" class="invoice-icon-small me-2" alt="Invoice" style="width: 30px; height: 30px;" />
                                    <h3 class="invoice-title mb-0">INVOICE</h3>
                                </div>
                                <div class="mt-1">
                                    #<asp:Label ID="lblInvoiceNumber" runat="server" />
                                </div>
                                <asp:Label ID="lblStatus" runat="server" CssClass="badge mt-1" />
                            </div>
                        </div>

                        <hr class="my-4" />

                        <!-- ===== CUSTOMER DETAILS ===== -->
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
                                    <div class="col-6 text-end">
                                        <asp:Label ID="lblInvoiceDate" runat="server" />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-6 text-muted">Due Date:</div>
                                    <div class="col-6 text-end">
                                        <asp:Label ID="lblDueDate" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <hr class="my-4" />

                        <!-- ===== SERVICES PERFORMED ===== -->
                        <h5 class="section-title mb-3">Services Performed</h5>

                        <asp:Repeater ID="rptServices" runat="server">
                            <ItemTemplate>
                                <div class="service-group mb-4">
                                    <span class="badge badge-secondary">
                                        <%# Eval("ServiceType") %>
                                    </span>
                                    <div class="service-item d-flex justify-content-between mt-2">
                                        <span>
                                            <h6><%# Eval("ProblemSolved") %></h6>
                                            <small><%# Eval("ProblemEncountered") %></small>
                                        </span>
                                        <strong>R <%# String.Format("{0:N2}", Eval("ServicePrice")) %></strong>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <!-- ===== TOTALS ===== -->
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

                        <!-- ===== EMAIL EXPORT BOX  ===== -->
                        <asp:Panel ID="pnlEmailExport" runat="server" Visible="false">
                            <div class="row justify-content-center">
                                <div class="col-md-8">
                                    <div class="card bg-light p-4">
                                        <h6 class="section-title mb-3">Export Invoice via Email</h6>
                                        <div class="row g-3">
                                            <div class="col-md-8">
                                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email address (e.g., customer@email.com)" />
                                                     <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email address is required." CssClass="text-danger" Display="Dynamic" />
                                                     <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email address."  ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,}$" CssClass="text-danger" Display="Dynamic" />
                                            </div>
                                            <div class="col-md-4">
                                                <asp:Button ID="btnExportEmail" runat="server" Text="Export & Send" CssClass="btn btn-send w-100" OnClick="btnExportEmail_Click" />
                                            </div>
                                        </div>
                                        <asp:Label ID="lblExportMessage" runat="server" CssClass="mt-2 d-block" Visible="false" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- ===== ACTION BUTTONS ===== -->
                        <div class="text-center mt-5 invoice-footer">
                            Thank you for choosing MarineCore. We appreciate your business.
                        </div>

                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>