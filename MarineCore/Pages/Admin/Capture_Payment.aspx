<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master"
AutoEventWireup="true" CodeBehind="Capture_Payment.aspx.cs"
Inherits="MarineCore.Pages.Admin.Capture_Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Capture Payment
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Capture Payment
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">

    <div class="search_bar_menu_links mb-3">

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
                <asp:TextBox ID="txtInvoiceId" runat="server" CssClass="paymentTextbox" placeholder="eg. 6667" />
                <asp:RequiredFieldValidator ID="rfvInvoiceId" runat="server" ControlToValidate="txtInvoiceId" ErrorMessage="Invoice ID is required." CssClass="text-danger" Display="Dynamic" />
            </div>

            <div class="mb-4">
                <label class="paymentLabel">
                    Amount (ZAR):<span class="text-danger">*</span>
                </label>
                <br />
                <asp:TextBox ID="txtAmount" runat="server" CssClass="paymentTextbox" placeholder="eg. 2450" />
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
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="cancelButton" OnClick="btnCancel_Click" />
    </div>

</asp:Content>