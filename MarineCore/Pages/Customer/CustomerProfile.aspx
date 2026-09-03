<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="CustomerProfile.aspx.cs" Inherits="MarineCore.Pages.Customer.CustomerProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    My Profile
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    My Profile
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker"><i class="bi bi-person-circle"></i> Account</span>
                <h2>Your MarineCore profile.</h2>
                <p>Keep your contact details fresh for service updates.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-shield-check"></i>
                <div><strong>Safe edits</strong><span>Only contact details can be changed here.</span></div>
            </div>
        </section>

        <asp:Label ID="lblMessage" runat="server" CssClass="maintenance-message" Visible="false" />

        <asp:Panel ID="pnlInactiveAction" runat="server" CssClass="customer-reactivation-panel" Visible="false">
            <i class="bi bi-calendar-check"></i>
            <div>
                <strong>Want to reactivate?</strong>
                <span>Book a service and MarineCore will remove the inactive flag automatically.</span>
            </div>
            <a class="dashboard-primary-action" href="SubmitServiceRequest.aspx">Book a service</a>
        </asp:Panel>

        <section class="customer-profile-status-grid">
            <article class="customer-status-card">
                <i class="bi bi-person-badge"></i>
                <small>Customer</small>
                <strong><asp:Literal ID="litFullName" runat="server" /></strong>
            </article>
            <article class="customer-status-card">
                <i class="bi bi-activity"></i>
                <small>Activity status</small>
                <strong><asp:Literal ID="litInactiveStatus" runat="server" /></strong>
                <span><asp:Literal ID="litInactiveDate" runat="server" /></span>
            </article>
            <article class="customer-status-card">
                <i class="bi bi-door-open"></i>
                <small>Portal access</small>
                <strong><asp:Literal ID="litPortalStatus" runat="server" /></strong>
            </article>
        </section>

        <section class="card customer-form-card">
            <div class="card-header">Contact details</div>
            <div class="card-body">
                <p class="customer-required-note"><span class="required-asterisk">*</span> Required fields</p>

                <div class="customer-form-grid">
                    <div class="customer-form-field">
                        <label>Email address</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true" />
                        <span class="customer-form-help">This is your login username, so it is kept read-only.</span>
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= txtCellphone.ClientID %>">Cellphone number <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtCellphone" runat="server" CssClass="form-control" placeholder="e.g. +27 82 123 4567" />
                        <asp:RequiredFieldValidator ID="rfvCellphone" runat="server" ControlToValidate="txtCellphone" ErrorMessage="Cellphone number is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field customer-form-field--full">
                        <label for="<%= txtPhysicalAddress.ClientID %>">Physical address <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtPhysicalAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="e.g. 21 Blue Lagoon Street, Durban North" />
                        <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtPhysicalAddress" ErrorMessage="Physical address is required." Display="Dynamic" CssClass="text-danger" />
                    </div>
                </div>

                <div class="customer-form-actions mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Save changes" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                </div>
            </div>
        </section>
    </div>
</asp:Content>
