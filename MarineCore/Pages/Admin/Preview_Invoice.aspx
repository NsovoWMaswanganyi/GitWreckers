<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Preview_Invoice.aspx.cs" Inherits="MarineCore.Pages.Admin.Preview_Invoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Invoice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Invoice
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/StyleSheet_Invoice.css"/>  
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">

    
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="similar_background_div">        
        <div class="bg-light">
            <div class="container py-4">

                <div class="card invoice-card">
                    <div class="card-body p-4">

<!-- =====HEADER=========== -->

                        <div class="row align-items-start">
                            <div class="col-md-8">
                                <div class="d-flex align-items-center">
                                    <img src="../../Assets\Images\cargo-ship.png" class="invoice-icon me-2" alt="Ship"/>
                                    <div>
                                        <h2 class="company-name mb-0">MarineCore</h2>
                                        <small class="company-address">
                    Marine Engine Services •
                    1234 Harbor Drive,
                    Marina Bay •
                    (555) 123-4567
                                        </small>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4 text-end">
                                <div class="d-flex justify-content-end align-items-center">
                                    <img src="../../Assets/Images/file.png" class="invoice-icon-small me-2" alt="Invoice"/>
                                    <h3 class="invoice-title mb-0"> INVOICE</h3>
                                </div>
                                <div class="mt-1">
            #<asp:Label ID="lblInvoiceNumber" runat="server" />
                                </div>
                                <asp:Label ID="lblStatus" runat="server" CssClass="badge badge-warning mt-1" />
                            </div>
                        </div>

                        <hr class="my-4"/>

<!-- ========CUSTOMER DETAILS========= -->

                        <div class="row">
                            <div class="col-md-6">
                                <h6 class="section-title">Bill To</h6>
                                <div class="invoice-info">
                                    <strong><asp:Label ID="lblCustomerName" runat="server"/></strong><br />
                                    <span class="text-muted">Vessel: <asp:Label ID="lblVesselName" runat="server"/>
                                        <asp:Label ID="lblVesselModel" runat="server"/>
                                    </span>
                                </div>
                            </div>
                            <div class="col-md-6"><h6 class="section-title">Invoice Details</h6>
                                <div class="row">
                                    <div class="col-6 text-muted">Invoice Date:</div>
                                    <div class="col-6 text-end">
                                        <asp:Label ID="lblInvoiceDate" runat="server"/>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-6 text-muted">Due Date:</div>
                                    <div class="col-6 text-end"><asp:Label ID="lblDueDate" runat="server"/></div>
                                </div>
                            </div>
                        </div>

                        <hr class="my-4"/>     
        <!-- SERVICES-->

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
                                            <h6> <%# Eval("problemSolved") %> </h6><br />
        <%# Eval("problemEncountered") %>
                                        </span>
                                        <strong>
        <%# String.Format("R {0:N2}", Eval("servicePrice")) %>
                                        </strong>

                                    </div>
                                    <h4 class='badge <%# GetBadge(Eval("serviceTypePerformed").ToString()) %>'>Parts</h4><br />
                                    <asp:Repeater ID="rptPartsUsed" runat="server">
                                        <ItemTemplate>
                                            <div class="service-item d-flex justify-content-between">
                
                                                <span>
                                                    <h6> <%# Eval("partName") %></h6>                  
                    
                                                </span>
                                                <div>
                                                    <i><%# Eval("quantityUsed") %> x R<%# Eval("unitCost") %></i><br />
                                                    <b><%# String.Format("R {0:N2}", Convert.ToInt32(Eval("quantityUsed")) * Convert.ToInt32(Eval("unitCost"))) %></b>
                                                </div>
                                            </div>   
                                        </ItemTemplate>
                                    </asp:Repeater>
            

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>


<!-- =======TOTALS========= -->

                        <div class="row justify-content-end">
                            <div class="col-md-5">
                                <table class="table table-borderless mb-0">
                                    <tr>
                                        <td>Subtotal</td>
                                        <td class="text-end"><asp:Label ID="lblSubtotal" runat="server"/></td>
                                    </tr>
                                    <tr>
                                        <td>VAT (15%)</td>
                                        <td class="text-end"><asp:Label ID="lblVAT" runat="server"/></td>
                                    </tr>
                                    <tr class="border-top">
                                        <td><strong>Total</strong></td>
                                        <td class="text-end"><strong><asp:Label ID="lblTotal" runat="server"/></strong></td>
                                    </tr>
                                </table>
                            </div>
                        </div>

                        <hr class="my-4"/>


                        <div class="d-flex justify-content-end gap-2 flex-wrap">
    
                            <div class="similar_background_div_buttons">
                                <asp:Button ID="btnDone_PreviewInvoice" runat="server" ToolTip="Finilise Invoice" Text="Finalise" CssClass="functioning_button_purple" OnClick="btnDone_PreviewInvoice_Click" OnClientClick="showSpinner();" />
                            </div>
            <!--The code for the pop-up button-->
                            <div>
           
<!-- The Popup Overlay (Hidden by default) -->
                                <div id="popupOverlay" class="overlay">
                                    <div class="popup-box">
                                        <h2>Notice</h2>
                                        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
      <!-- The Spinner Container (Hidden by default via inline CSS) -->
                                        <div id="loadingContainer" style="display: none; margin-top: 15px;">
                                            <div class="loader-circle"></div>
                                            <span>Loading data...</span>
                                        </div><br />
                                        <asp:Button ID="BtnClose" runat="server" Text="Close" CssClass="functioning_button_purple" OnClick="BtnClose_Click"/>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="text-center mt-5 invoice-footer"> Thank you for choosing MarineCore. We appreciate your business.</div>

                    </div>

                </div>

            </div>


        </div>
    </div>
</asp:Content>
