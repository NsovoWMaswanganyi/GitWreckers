<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MarineCore.Pages.Authentication.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Sign in</title>
        <link rel="icon" type="image/png" href="/Assets/Images/Logo.png"/>

        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
        <link href="/Assets/CSS/Stylesheet.css" rel="Stylesheet"type="text/css" />
    </head>
    <body>
        <form id="form1" runat="server">
            <div class="auth-page auth-page--login">
                <div class="auth-topline">
                    <a class="auth-back-link" href="<%= ResolveUrl("~/Home.aspx") %>" aria-label="Back to home"><i class="bi bi-arrow-left"></i></a>
                    <div class="logo_login auth-brand">
                        <asp:Image ID="Logo" runat="server"  CssClass="imageLogo" ImageUrl="~/Assets/Images/Logo.png" />
                        <h1>MarineCore</h1>
                    </div>
                </div>
                <div class="login_buttons auth-switch">
                    <asp:Menu ID="loginSignUpNavBar" runat="server" CssClass="generic_button" Orientation="Horizontal" StaticDisplayLevels="2" StaticSelectedStyle-CssClass="generic_button-selected" DynamicMenuItemStyle-CssClass="generic_button-dropdown">
                        <Items>
                            <asp:MenuItem Text="Log In" ToolTip="Sign In" Value="Log In" NavigateUrl="~/Pages/Authentication/Login.aspx"></asp:MenuItem>
                            <asp:MenuItem Text="Sign Up" ToolTip="Register" Value="Sign Up" NavigateUrl="~/Pages/Authentication/Signup.aspx"></asp:MenuItem>
                        </Items>
                    </asp:Menu>

                </div>
                <div class="login_container auth-layout">
                    <section class="login_flex_details auth-card">
                        <div class="auth-card-heading"><span>Welcome back</span><h2>Sign in</h2><p>Use your email and password to continue.</p></div>
                        <p class="auth-required-note"><span class="required-asterisk">*</span> Required field</p>
                        <asp:Label ID="lblUsername" runat="server" Text="Username"></asp:Label> <span class="required-asterisk">*</span><br />
                        <asp:TextBox ID="txtUsername_text" runat="server" ToolTip="example2@gmail.com" CssClass="all_textboxes" placeholder="e.g. customer@email.com"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter a username" ControlToValidate="txtUsername_text" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator><br />
                        <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label> <span class="required-asterisk">*</span><br />
                        <asp:TextBox ID="txtPassword_text" runat="server" TextMode="Password" CssClass="all_textboxes" placeholder="Enter your password"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter a password" ControlToValidate="txtPassword_text" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator><br />
                        <asp:Button ID="btnSubmit" runat="server" Text="Sign in" CssClass="logout-btn auth-submit" OnClick="btnSubmit_Click" /><br />

                        <asp:Label ID="lblMessage" runat="server" Text="" CssClass="auth-message"></asp:Label><br />
                    </section>
                    <section>
                        <div class="side_image_text_vroom auth-visual">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/logn_img.png" /> 
                            <h3>Simple access for the portal.</h3>
                        </div>
                    </section>

                </div>

                <div class="corner_footer">
                    <button type="button"
            class="corner_footer__btn"
            aria-label="Show tips"
            aria-haspopup="dialog"
            aria-expanded="false"
            data-context="login"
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
