<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="SubmitServiceRequest.aspx.cs" Inherits="MarineCore.Pages.Customer.SubmitServiceRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="container mt-4" style="max-width: 700px;">

        <h2 class="mb-4 text-center">Submit a Service Request</h2>

        <%-- Shown if the customer has no registered engines to pick from --%>
        <asp:Panel ID="pnlNoEngines" runat="server" Visible="false" CssClass="alert alert-info text-center">
            You need to register an engine before you can submit a service request.
            <a href="RegisterEngine.aspx" class="alert-link">Register one now</a>.
        </asp:Panel>

        <%-- ==================== FORM ==================== --%>
        <asp:Panel ID="pnlForm" runat="server">
            <div class="card shadow-sm">
                <div class="card-body">

                    <%-- Read-only, for the customer's own confirmation - not stored on the request itself --%>
                    <div class="mb-3">
                        <label class="form-label fw-bold">Customer Name</label>
                        <div><asp:Literal ID="litCustomerName" runat="server" /></div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Contact No.</label>
                            <div><asp:Literal ID="litContactNo" runat="server" /></div>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Email Address</label>
                            <div><asp:Literal ID="litEmail" runat="server" /></div>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label for="ddlEngine" class="form-label fw-bold">Engine <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlEngine" runat="server" CssClass="form-select" />
                        <asp:RequiredFieldValidator ID="rfvEngine" runat="server" ControlToValidate="ddlEngine"
                            InitialValue="" CssClass="text-danger d-block mt-1"
                            ErrorMessage="Please select an engine." Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label for="txtDescription" class="form-label fw-bold">
                            Description of Problem <span class="text-danger">*</span>
                        </label>
                        <%-- Larger text area per lecturer feedback on the initial mockup --%>
                        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="6"
                            CssClass="form-control" placeholder="Describe what's wrong with the engine..." />
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                            CssClass="text-danger d-block mt-1" ErrorMessage="Please describe the issue." Display="Dynamic" />
                    </div>

                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Submit Request"
                        OnClick="btnSubmit_Click" />
                </div>
            </div>
        </asp:Panel>

        <%-- ==================== CONFIRMATION ==================== --%>
        <asp:Panel ID="pnlConfirmation" runat="server" Visible="false" CssClass="alert alert-success text-center">
            <asp:Literal ID="litConfirmationMessage" runat="server" />
        </asp:Panel>

    </div>

</asp:Content>
