<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Capture_Payment.aspx.cs" Inherits="MarineCore.Pages.Admin.Capture_Payment" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Capture Payment
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Capture Payment
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">

            <div class="search_bar_menu_links mb-3">

         <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
             <input type="text" class="form-control border-0" placeholder="Search" id="txtSearch" runat="server"/>
                <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click" >
                  <i class="bi bi-search animated-icon"></i>
                </button>
        </div>

    <asp:Menu ID="PaymentSubMenu" runat="server" Orientation="Horizontal" CssClass="capture_menu_links" StaticDisplayLevels="1">
        <Items>

            <asp:MenuItem Text="Outstanding Invoices" NavigateUrl="~/Pages/Admin/OutstandingInvoices.aspx" Selectable ="false"/>
            <asp:MenuItem Text="Export Invoice" NavigateUrl="~/Pages/Admin/ExportInvoice.aspx" />
            <asp:MenuItem Text="Capture Payment" NavigateUrl="~/Pages/Admin/Capture_Payment.aspx"/>

        </Items>
    </asp:Menu>

</div>

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <asp:Panel ID="pnlInvoiceList" runat="server" Visible="true">

            <div class="page-message">
                <p>Select an invoice to capture payment.</p>
            </div>

            <div class="white-background">

                <div class="dashboard-card-heading mb-3">
                  <div>
                      <span>Outstanding Invoices</span>
                      <h3>Invoices awaiting payment</h3>
                  </div>
                  <i class="bi bi-receipt fs-4 text-secondary"></i>
               </div>

                <asp:GridView ID="gvOutstanding" runat="server" CssClass="marine-table w-100" AutoGenerateColumns="false" OnRowDataBound="gvOutstanding_RowDataBound"  OnSelectedIndexChanged="gvOutstanding_SelectedIndexChanged"  EmptyDataText="No outstanding invoices found."  DataKeyNames="InvoiceID"
                    GridLines="None">

                    <Columns>
                        <asp:BoundField DataField="InvoiceID" HeaderText="Invoice ID" />
                        <asp:BoundField DataField="Customer" HeaderText="Customer" />
                        <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" DataFormatString="{0:C2}" />
                    </Columns>

                </asp:GridView>
            </div>
       

    </asp:Panel>

    <asp:Panel ID="pnlPaymentForm" runat="server" Visible="false">

        <div class="paymentContainer">
            <div class="payment-box">

                <div class="mb-4">
                    <label class="paymentLabel">Payment Method</label>
                    <div class="paymentRadios">
                        <asp:RadioButton ID="rbCard" runat="server" GroupName="PaymentMethod" Text="Credit/Debit Card" Checked="true" />
                        <asp:RadioButton ID="rbEFT" runat="server" GroupName="PaymentMethod" Text="Bank EFT" />
                        <asp:RadioButton ID="rbCash" runat="server" GroupName="PaymentMethod" Text="Cash" />
                    </div>
                </div>

                <div class="mb-4">
                    <label class="paymentLabel">
                        Invoice ID:<span class="text-danger">*</span>
                    </label>
                    <br />
                    <asp:TextBox ID="txtInvoiceId" runat="server" CssClass="paymentTextbox" ReadOnly="true" />
                    <asp:RequiredFieldValidator ID="rfvInvoiceId" runat="server" ControlToValidate="txtInvoiceId" ErrorMessage="Invoice ID is required." CssClass="text-danger" Display="Dynamic" />
                </div>

                <div class="mb-4">
                    <label class="paymentLabel">
                        Amount (ZAR):<span class="text-danger">*</span>
                    </label>
                    <br />
                    <asp:TextBox ID="txtAmount" runat="server" CssClass="paymentTextbox" ReadOnly="true" />
                    <asp:RequiredFieldValidator ID="rfvAmount" runat="server" ControlToValidate="txtAmount" ErrorMessage="Amount is required." CssClass="text-danger" Display="Dynamic" />
                </div>

                <div class="mb-4">
                    <label class="paymentLabel">
                        Date:<span class="text-danger">*</span>
                    </label>
                    <br />
                    <asp:TextBox ID="txtDate" runat="server" CssClass="paymentTextbox" TextMode="Date" />
                </div>

                <asp:Label ID="lblFeedback" runat="server" Visible="true" Text="" />

            </div>
        </div>

        <div class="buttonRow">
            <asp:Button ID="btnSave" runat="server" Text="Save Payment" CssClass="saveButton" OnClick="btnSave_Click" />
            <asp:Button ID="btnBackToList" runat="server" Text="Back to List" CssClass="cancelButton" OnClick="btnBackToList_Click" />
        </div>

    </asp:Panel>

</asp:Content>