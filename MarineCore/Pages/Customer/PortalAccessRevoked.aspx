<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="PortalAccessRevoked.aspx.cs" Inherits="MarineCore.Pages.Customer.PortalAccessRevoked" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Portal Access Removed
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Portal Access Removed
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero customer-access-revoked">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker"><i class="bi bi-lock"></i> Account access</span>
                <h2>Your portal access is currently removed.</h2>
                <p>Please contact MarineCore if you believe this should be restored.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-headset"></i>
                <div><strong>Need help?</strong><span>Ask the service team to review your account.</span></div>
            </div>
        </section>

        <section class="customer-section-card">
            <dl class="customer-detail-list">
                <dt>Account</dt>
                <dd><asp:Literal ID="litEmail" runat="server" /></dd>
                <dt>What this means</dt>
                <dd>You cannot use the customer portal until an administrator restores access.</dd>
            </dl>
            <a class="btn btn-primary" href="<%= ResolveUrl("~/Pages/Authentication/Login.aspx") %>">Back to login</a>
        </section>
    </div>
</asp:Content>
