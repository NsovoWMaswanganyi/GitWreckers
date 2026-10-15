<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="RegistrationConfirmation.aspx.cs" Inherits="MarineCore.Pages.Customer.RegistrationConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Registration Complete
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Registration Completed</h2>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <style>
        .customer-nav,
        .customer-actions {
            display: none !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Account setup</span>
                <h2>Account created.</h2>
                <p>Continue to login to access your account.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-check-circle"></i>
                <div>
                    <strong>Ready to sign in</strong>
                    <span>Your account is ready.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Authentication/Login.aspx?registered=1") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <div class="customer-section-card" style="max-width: 620px; margin: 0 auto;">
            <div class="customer-success-panel mb-4" role="status">
                <i class="bi bi-check-circle-fill text-success"></i>
                <div>
                    <strong>Registration completed</strong>
                    <span><asp:Literal ID="litMessage" runat="server" /></span>
                </div>
            </div>

            <div class="customer-card-grid" style="grid-template-columns: 1fr;">
                <div class="customer-hero-card">
                    <small>Next step</small>
                    <strong>Sign in when you are ready</strong>
                    <span class="d-block mt-2 text-muted">Use the email address you registered with.</span>
                </div>
            </div>

            <div class="d-flex justify-content-center mt-4">
                <a href="<%= ResolveUrl("~/Pages/Authentication/Login.aspx?registered=1") %>" class="btn btn-primary">Go to Login</a>
            </div>
        </div>
    </div>
</asp:Content>
