<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="SubmitServiceRequest.aspx.cs" Inherits="MarineCore.Pages.Customer.SubmitServiceRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Request
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Submit a Service Request</h2>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Customer support</span>
                <h2>Send a service request.</h2>
                <p>Choose the engine and describe the issue.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-ui-checks-grid"></i>
                <div>
                    <strong>Short form</strong>
                    <span>Your engine list is ready, and the notes box is open.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <%-- Shown if the customer has no registered engines to pick from --%>
        <asp:Panel ID="pnlNoEngines" runat="server" Visible="false" CssClass="customer-empty-panel" role="status">
            <i class="bi bi-gear-wide-connected"></i>
            <div>
                <strong>You need to register an engine first</strong>
                <span>
                    <a href="RegisterEngine.aspx" class="alert-link">Register one now</a> before you submit a service request.
                </span>
            </div>
        </asp:Panel>

        <%-- ==================== FORM ==================== --%>
        <asp:Panel ID="pnlForm" runat="server">
            <div class="customer-section-card">
                <asp:ValidationSummary ID="valServiceSummary" runat="server" CssClass="customer-validation-summary" HeaderText="Please review the form before sending the request." DisplayMode="BulletList" />
                <asp:CustomValidator ID="bookingError" runat="server" Display="Dynamic" CssClass="text-danger" />

                <div class="customer-summary-strip">
                    <div class="customer-summary-item">
                        <small>Customer</small>
                        <strong><asp:Literal ID="litCustomerName" runat="server" /></strong>
                    </div>
                    <div class="customer-summary-item">
                        <small>Contact</small>
                        <strong><asp:Literal ID="litContactNo" runat="server" /></strong>
                    </div>
                    <div class="customer-summary-item">
                        <small>Email</small>
                        <strong><asp:Literal ID="litEmail" runat="server" /></strong>
                    </div>
                </div>

                <div class="customer-form-card card mb-0">
                    <div class="card-header">Request details</div>
                    <div class="card-body">
                        <div class="customer-form-grid">
                            <div class="customer-form-field customer-form-field--full">
                                <label for="ddlEngine" class="customer-form-label">Engine <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlEngine" runat="server" CssClass="form-select" />
                                <asp:RequiredFieldValidator ID="rfvEngine" runat="server" ControlToValidate="ddlEngine"
                                    InitialValue="" CssClass="text-danger d-block mt-1"
                                    ErrorMessage="Please select an engine." Display="Dynamic" />
                            </div>

                            <div class="customer-form-field customer-form-field--full">
                                <label for="txtDescription" class="customer-form-label">
                                    Description of Problem <span class="text-danger">*</span>
                                </label>
                                <%-- Larger text area per lecturer feedback on the initial mockup --%>
                                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="7"
                                    CssClass="form-control" placeholder="Describe what's wrong with the engine..." />
                                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                                    CssClass="text-danger d-block mt-1" ErrorMessage="Please describe the issue." Display="Dynamic" />
                                <div class="customer-form-help">Include the symptoms, any noises, and when the problem started so the workshop can prepare properly.</div>
                            </div>
                        </div>

                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary mt-4" Text="Submit Request"
                            OnClick="btnSubmit_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ==================== CONFIRMATION ==================== --%>
        <asp:Panel ID="pnlConfirmation" runat="server" Visible="false" CssClass="customer-success-panel" role="status">
            <i class="bi bi-check-circle-fill text-success"></i>
            <div>
                <strong>Service request submitted</strong>
                <span><asp:Literal ID="litConfirmationMessage" runat="server" /></span>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
