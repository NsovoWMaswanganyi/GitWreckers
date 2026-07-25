<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Preview_Invoice.aspx.cs" Inherits="MarineCore.Pages.Admin.Preview_Invoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Invoice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Invoice
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
        <div class="search_bar_menu_links">
        <div>
    <asp:LinkButton ID="lBtnBack" runat="server" ToolTip="Go to Searching Service" CssClass="back_to_search_service" PostBackUrl="~/Pages/Admin/Services.aspx"><i class="bi bi-caret-left"></i>Back</asp:LinkButton>
</div>
    
</div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="similar_background_div">
        <asp:Label ID="lblMessage" runat="server" Text="Label"></asp:Label>
        <asp:SiteMapPath ID="SiteMapPath1" runat="server"></asp:SiteMapPath>
        <div class="bg-light">
            <div class="container py-4">

<div class="card invoice-card">

<div class="card-body p-4">

<!-- ===========================
        HEADER
============================ -->

<div class="row align-items-start">

    <div class="col-md-8">

        <div class="d-flex align-items-center">

            <img src="../../Assets\Images\cargo-ship.png"
                 class="invoice-icon me-2"
                 alt="Ship"/>

            <div>

                <h2 class="company-name mb-0">

                    Seagull Engine

                </h2>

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


            <img src="../../Assets/Images/file.png"
                 class="invoice-icon-small me-2"
                 alt="Invoice"/>

            <h3 class="invoice-title mb-0">

                INVOICE

            </h3>

        </div>

        <div class="mt-1">

            #

            <asp:Label
                ID="lblInvoiceNumber"
                runat="server" />

        </div>

        <asp:Label
            ID="lblStatus"
            runat="server"
            CssClass="badge badge-warning mt-1" />

    </div>

</div>

<hr class="my-4"/>

<!-- ===========================
    CUSTOMER DETAILS
============================ -->

<div class="row">

<div class="col-md-6">

<h6 class="section-title">

Bill To

</h6>

<div class="invoice-info">

<strong>

<asp:Label
ID="lblCustomerName"
runat="server"/>

</strong>

<br />

<span class="text-muted">

Vessel:

<asp:Label
ID="lblVesselName"
runat="server"/>

•

<asp:Label
ID="lblVesselModel"
runat="server"/>

</span>

</div>

</div>


<div class="col-md-6">

<h6 class="section-title">

Invoice Details

</h6>

<div class="row">

<div class="col-6 text-muted">

Invoice Date:

</div>

<div class="col-6 text-end">

<asp:Label
ID="lblInvoiceDate"
runat="server"/>

</div>

</div>

<div class="row mt-1">

<div class="col-6 text-muted">

Due Date:

</div>

<div class="col-6 text-end">

<asp:Label
ID="lblDueDate"
runat="server"/>

</div>

</div>

</div>

</div>

<hr class="my-4"/>

               

<!-- ===========================
        SERVICES PERFORMED
=========================== -->

<h6 class="section-title mb-3">

    Services Performed

</h6>

<div class="invoice-services">

    <!-- Maintenance -->

    <div class="service-group">

        <span class="badge bg-primary">

            Maintenance

        </span>

        <div class="service-item d-flex justify-content-between">

            <span>Oil Change</span>

            <span>R 450.00</span>

        </div>

        <div class="service-item d-flex justify-content-between">

            <span>Fuel Filter Replacement</span>

            <span>R 280.00</span>

        </div>

    </div>


    <!-- Inspection -->

    <div class="service-group mt-4">

        <span class="badge bg-success">

            Inspection

        </span>

        <div class="service-item d-flex justify-content-between">

            <span>Annual Engine Inspection</span>

            <span>R 600.00</span>

        </div>

        <div class="service-item d-flex justify-content-between">

            <span>Safety Inspection</span>

            <span>R 350.00</span>

        </div>

    </div>


    <!-- Parts -->

    <div class="service-group mt-4">

        <span class="badge badge-parts">

            Parts

        </span>

        <div class="service-item d-flex justify-content-between">

            <span>Spark Plug Kit</span>

            <span>R 950.00</span>

        </div>

        <div class="service-item d-flex justify-content-between">

            <span>Water Impeller</span>

            <span>R 620.00</span>

        </div>

    </div>


    <!-- Labour -->

    <div class="service-group mt-4">

        <span class="badge bg-info">

            Labour

        </span>

        <div class="service-item d-flex justify-content-between">

            <span>Engine Service</span>

            <span>R 900.00</span>

        </div>

        <div class="service-item d-flex justify-content-between">

            <span>Installation</span>

            <span>R 420.00</span>

        </div>

    </div>


    <!-- Repairs -->

    <div class="service-group mt-4">

        <span class="badge bg-danger">

            Repair

        </span>

        <div class="service-item d-flex justify-content-between">

            <span>Cooling System Repair</span>

            <span>R 2 300.00</span>

        </div>

    </div>

</div>

<hr class="my-4"/>

<!-- ===========================
            TOTALS
=========================== -->

<div class="row justify-content-end">

<div class="col-md-5">

<table class="table table-borderless mb-0">

<tr>

<td>

Subtotal

</td>

<td class="text-end">

<asp:Label
ID="lblSubtotal"
runat="server"/>

</td>

</tr>

<tr>

<td>

VAT (15%)

</td>

<td class="text-end">

<asp:Label
ID="lblVAT"
runat="server"/>

</td>

</tr>

<tr class="border-top">

<td>

<strong>Total</strong>

</td>

<td class="text-end">

<strong>

<asp:Label
ID="lblTotal"
runat="server"/>

</strong>

</td>

</tr>

</table>

</div>

</div>

<hr class="my-4"/>

<!-- ===========================
        ACTION BUTTONS
=========================== -->

<div class="d-flex justify-content-end gap-2 flex-wrap">

<asp:Button
ID="btnPrint"
runat="server"
Text="Print"
CssClass="btn btn-outline-secondary"
/>

<asp:Button
ID="btnDownload"
runat="server"
Text="Download"
CssClass="btn btn-outline-dark"
/>

<asp:Button
ID="btnSend"
runat="server"
Text="Send Invoice"
CssClass="btn btn-send"
/>

</div>

<!-- ===========================
        FOOTER
=========================== -->

<div class="text-center mt-5 invoice-footer">

Thank you for choosing Seagull Engine.

We appreciate your business.

</div>

</div>

</div>

</div>


        </div>
    </div>
</asp:Content>
