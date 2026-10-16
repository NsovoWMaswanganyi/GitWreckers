<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="MarineCore.Pages.Authentication.Logout" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Sign out</title>
        <link rel="icon" type="image/png" href="/Assets/Images/Logo.png"/>

        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
        <link href="/Assets/CSS/Stylesheet.css" rel="Stylesheet"type="text/css" />
    </head>
    <body>
        <form id="form1" runat="server">
            <div class="auth-page auth-page--logout">
                <div class="auth-topline auth-logout-header">
                    <a class="auth-back-link" href="<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>" aria-label="Back to dashboard"><i class="bi bi-arrow-left"></i></a>
                    <div class="logo_login auth-brand">
                        <asp:Image ID="Logo" runat="server" ImageUrl="~/Assets/Images/Logo.png" CssClass="imageLogo"/>
                        <h2>MarineCore</h2>
                    </div>  
                </div>
                <div class="white_door_slate auth-logout-card">
                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/out_door.png" CssClass="logout_image_door" />
                    <div class="auth-card-heading">
                        <span>Sign out</span>
                        <h2>Leave MarineCore?</h2>
                        <p>You can come back anytime.</p>
                    </div>

                    <asp:Button ID="cancel_logout" runat="server" Text="Cancel" CssClass="logout-buttons auth-cancel"/><br />
                    <asp:Button ID="logging_out" runat="server" Text="Yes, log me out" CssClass="logout-buttons auth-confirm" OnClick="logging_out_Click"/>
                </div>

                <div class="corner_footer">
                    <button type="button"
            class="corner_footer__btn"
            aria-label="Show tips"
            aria-haspopup="dialog"
            aria-expanded="false"
            data-context="logout"
            onclick="openTipModal(this);">
                        <i class="bi bi-question-circle"></i>
                    </button>
                </div>


                <div class="tip-modal"
     id="tipModal"
     role="dialog"
     aria-modal="true"
     aria-labelledby="tipModalTitle"
     hidden>

                    <div class="tip-modal__backdrop" onclick="closeTipModal();"></div>

                    <div class="tip-modal__panel" role="document">

                        <button type="button"
                class="tip-modal__close"
                aria-label="Close"
                onclick="closeTipModal();">
            &times;
                        </button>

                        <div class="tip-modal__icon">
                            <i class="bi bi-lightbulb"></i>
                        </div>

                        <h3 class="tip-modal__title" id="tipModalTitle">
            Tips
                        </h3>

                        <div class="tip-modal__body" id="tipModalBody">
            <!-- Content injected by JS based on data-context -->
                        </div>

                    </div>
                </div>
             
            </div>
        
        </form>
        <script>
            (function () {

                // ---- Tip text per context ----
                var TIPS = {
                    login: {
                        title: "Logging in",
                        html:
                            "<p>Use your <strong>registered email</strong> and password to sign in.</p>" +
                            "<ul>" +
                            "  <li>Passwords are <strong>case-sensitive</strong>.</li>" +
                            "  <li>Forgot your password? Use the <em>Forgot password</em> link below the form.</li>" +
                            "  <li>Still stuck? Contact MarineCore support with your registered email address.</li>" +
                            "</ul>"
                    },
                    signin: {
                        title: "Creating your account",
                        html:
                            "<p>Welcome to MarineCore. A few things to keep in mind while you sign up:</p>" +
                            "<ul>" +
                            "  <li>Use a <strong>valid email address</strong>, we'll send your confirmation there.</li>" +
                            "  <li>Passwords must be at least <strong>8 characters</strong> and include a number.</li>" +
                            "  <li>All fields marked with <strong>*</strong> are required.</li>" +
                            "</ul>"
                    },
                    logout: {
                        title: "Before you go",
                        html:
                            "<p>You are about to be signed out.</p>" +
                            "<ul>" +
                            "  <li>Any unsaved work on this device is now cleared from the session.</li>" +
                            "  <li>To sign back in, return to the login page.</li>" +
                            "  <li>Shared computer? Close the browser tab to be extra safe.</li>" +
                            "</ul>"
                    }
                };

                var lastFocused = null;

                window.openTipModal = function (btn) {
                    var modal = document.getElementById('tipModal');
                    if (!modal) return;

                    var context = btn && btn.dataset ? btn.dataset.context : 'login';
                    var tip = TIPS[context] || TIPS.login;

                    document.getElementById('tipModalTitle').textContent = tip.title;
                    document.getElementById('tipModalBody').innerHTML = tip.html;

                    lastFocused = btn;
                    modal.hidden = false;

                    // Force a reflow so the transition runs
                    void modal.offsetWidth;
                    modal.classList.add('tip-modal--open');

                    document.body.classList.add('tip-modal-open');

                    if (btn) btn.setAttribute('aria-expanded', 'true');

                    // Focus the close button for keyboard users
                    var closeBtn = modal.querySelector('.tip-modal__close');
                    if (closeBtn) closeBtn.focus();
                };

                window.closeTipModal = function () {
                    var modal = document.getElementById('tipModal');
                    if (!modal) return;

                    modal.classList.remove('tip-modal--open');
                    document.body.classList.remove('tip-modal-open');

                    var trigger = document.querySelector('.corner_footer__btn');
                    if (trigger) trigger.setAttribute('aria-expanded', 'false');

                    // Wait for the transition to finish before hiding
                    window.setTimeout(function () {
                        modal.hidden = true;
                        if (lastFocused && typeof lastFocused.focus === 'function') {
                            lastFocused.focus();
                        }
                    }, 200);
                };

                // ESC closes
                document.addEventListener('keydown', function (e) {
                    if (e.key === 'Escape') {
                        var modal = document.getElementById('tipModal');
                        if (modal && !modal.hidden) closeTipModal();
                    }
                });
            })();
        </script>
    </body>
</html>
