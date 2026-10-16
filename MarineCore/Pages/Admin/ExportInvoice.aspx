<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ExportInvoice.aspx.cs" Inherits="MarineCore.Pages.Admin.ExportInvoice" EnableEventValidation="false"%>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Export Invoice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
        Export Invoice
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
  <div class="search_bar_menu_links mb-3">

         <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
             <input type="search" class="form-control border-0" placeholder="Search" id="txtSearch" runat="server" onkeypress="if(event.key==='Enter'){event.preventDefault();document.getElementById('btnSearch').click();}" />
               <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click" ClientIDMode="Static">
                 <i class="bi bi-search animated-icon"></i>
               </button>
        </div>

    <asp:Menu ID="PaymentSubMenu" runat="server" Orientation="Horizontal" CssClass="capture_menu_links" StaticDisplayLevels="1">
        <StaticSelectedStyle CssClass="submenu-item--active" />
        <Items>

            <asp:MenuItem Text="Outstanding Invoices" NavigateUrl="~/Pages/Admin/OutstandingInvoices.aspx" />
            <asp:MenuItem Text="Export Invoice" NavigateUrl="~/Pages/Admin/ExportInvoice.aspx" />
            <asp:MenuItem Text="Capture Payment" NavigateUrl="~/Pages/Admin/Capture_Payment.aspx" />

        </Items>
    </asp:Menu>

</div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">


        <div class="page-message">
            <p>Click on a specific invoice to export.</p>
        </div>

     <div class="white-background">

         <div class="dashboard-card-heading mb-3">
             <div>
               <span>Export Invoices</span>
               <h3>Select an invoice to export</h3>
             </div>
             <i class="bi bi-download fs-4 text-secondary"></i>
          </div>

            <asp:GridView ID="gvExport" runat="server" CssClass="marine-table w-100" AutoGenerateColumns="false" OnRowDataBound="gvExport_RowDataBound" OnSelectedIndexChanged="gvExport_SelectedIndexChanged" EmptyDataText="No invoices found."  DataKeyNames="InvoiceID">

                <Columns>
                    <asp:BoundField DataField="InvoiceID" HeaderText="Invoice ID" />
                    <asp:BoundField DataField="Customer" HeaderText="Customer" />
                    <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" DataFormatString="{0:C2}" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                </Columns>

            </asp:GridView>
         </div>

</asp:Content>
