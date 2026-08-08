<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="OutstandingInvoices.aspx.cs" Inherits="MarineCore.Pages.Admin.OutstandingInvoices" EnableEventValidation="false"%>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
     Outstanding Invoices
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
     Outstanding Invoices
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
        <div class="search_bar_menu_links">

         <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar mt-4">
             <input type="text" class="form-control border-0" placeholder="Search" id="txtSearch" runat="server"/>
                <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click" >
                  <i class="bi bi-search animated-icon"></i>
                </button>
        </div>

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

    <div class="content-card">

        <div class="page-message">
            <p>Click on a specific invoice to view details.</p>
        </div>

        <div class="white-background">
            <asp:GridView ID="gvOutstanding" runat="server" CssClass="marine-table w-100" AutoGenerateColumns="false"  OnRowDataBound="gvOutstanding_RowDataBound"  OnSelectedIndexChanged="gvOutstanding_SelectedIndexChanged"  EmptyDataText="No outstanding invoices found."  DataKeyNames="InvoiceID">

                <Columns>
                    <asp:BoundField DataField="InvoiceID" HeaderText="Invoice ID" />
                    <asp:BoundField DataField="Customer" HeaderText="Customer" />
                    <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" DataFormatString="{0:C2}" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                </Columns>

            </asp:GridView>
        </div>

    </div>
</asp:Content>
