<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="MarineCore.Pages.Authentication.Signup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Sign Up</title>
        <link rel="icon" type="image/png" href="/Assets/Images/Logo.png"/>

        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
        <link href="/Assets/CSS/Stylesheet.css" rel="Stylesheet" type="text/css" />
    </head>
    <body>
        <form id="form1" runat="server">
            <div class="auth-page auth-page--signup">
                <div class="auth-topline">
                    <a class="auth-back-link" href="<%= ResolveUrl("~/Home.aspx") %>" aria-label="Back to home"><i class="bi bi-arrow-left"></i></a>
                    <div class="logo_login auth-brand">
                        <asp:Image ID="Logo" runat="server" CssClass="imageLogo" ImageUrl="~/Assets/Images/Logo.png" />
                        <h1>MarineCore</h1>
                    </div>
                </div>

                <div class="login_buttons auth-switch">
                    <asp:Menu ID="loginSignUpNavBar" runat="server" CssClass="generic_button" Orientation="Horizontal" StaticDisplayLevels="2" StaticSelectedStyle-CssClass="menu-selected" DynamicMenuItemStyle-CssClass="menu-dropdown">
                        <Items>
                            <asp:MenuItem Text="Log In" ToolTip="Sign In" Value="Log In" NavigateUrl="~/Pages/Authentication/Login.aspx"></asp:MenuItem>
                            <asp:MenuItem Text="Sign Up" ToolTip="Register" Value="Sign Up" NavigateUrl="~/Pages/Authentication/Signup.aspx"></asp:MenuItem>
                        </Items>
                    </asp:Menu>
                </div>

                <div class="login_container auth-layout">
                    <section class="login_flex_details auth-card auth-card--wide">
                        <div class="auth-card-heading">
                            <span>Join MarineCore</span>
                            <h2>Create your account</h2>
                            <p>Register once, then use the portal to manage everything.</p>
                        </div>

                        <asp:ValidationSummary ID="valSignupSummary" runat="server" CssClass="auth-validation-summary" HeaderText="Please fix the highlighted issues before continuing." DisplayMode="BulletList" />
                        <p class="auth-required-note"><span class="required-asterisk">*</span> Required field</p>

                        <div class="auth-form-stack">
                            <div class="auth-form-grid auth-form-grid--signup">
                                <div class="auth-field">
                                    <div><asp:Label ID="lblFname" runat="server" Text="First Name"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtFname" runat="server" CssClass="all_textboxes" placeholder="e.g. Nsovo"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter your First Name" ControlToValidate="txtFname" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                </div>

                                <div class="auth-field">
                                    <div><asp:Label ID="lblLname" runat="server" Text="Last Name"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtLname" runat="server" CssClass="all_textboxes" placeholder="e.g. Mokoena"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter your Last Name" ControlToValidate="txtLname" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                </div>

                                <div class="auth-field">
                                    <div><asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="all_textboxes" placeholder="e.g. customer@email.com"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter a valid email address" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                </div>

                                <div class="auth-field">
                                    <asp:Label ID="lblCellPhone" runat="server" Text="Cellphone Number"></asp:Label>
                                    <asp:TextBox ID="txtCell_Phone" runat="server" TextMode="Phone" CssClass="all_textboxes" placeholder="e.g. +27 82 123 4567"></asp:TextBox>
                                    <div class="auth-field-help">We use this for contact and account recovery.</div>
                                </div>

                                <div class="auth-field">
                                    <div><asp:Label ID="lblPhysical_Address" runat="server" Text="Physical Address"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtPhysical_Address" runat="server" CssClass="all_textboxes" placeholder="e.g. 12 Ocean View Drive, Durban"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter an address" ControlToValidate="txtPhysical_Address" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                </div>

                                <div class="auth-field">
                                    <div><asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="all_textboxes" placeholder="Create a password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidato8" runat="server" ErrorMessage="Enter a password" ControlToValidate="txtPassword" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                </div>

                                <div class="auth-field">
                                    <div><asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password"></asp:Label> <span class="required-asterisk">*</span></div>
                                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="all_textboxes" placeholder="Re-enter your password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidatorConfirmPassword" runat="server" ErrorMessage="Confirm your password" ControlToValidate="txtConfirmPassword" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="CompareValidatorPassword" runat="server" ErrorMessage="Passwords do not match" ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword" Operator="Equal" Type="String" Display="Dynamic" ForeColor="#FF5050"></asp:CompareValidator>
                                </div>
                            </div>

                            <div class="auth-note">
                                <strong>Quick note</strong>
                            Use your email as the login username.
                            </div>

                            <asp:Button ID="btnSubmit" runat="server" Text="Create account" CssClass="logout-btn auth-submit" OnClick="btnSubmit_Click" />

                            <asp:Label ID="lblMessage" runat="server" Text="" CssClass="auth-message"></asp:Label>
                        </div>
                    </section>

                    <section>
                        <div class="side_image_text_vroom auth-visual">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/logn_img.png" />
                            <h3>One account for the portal.</h3>
                        </div>
                    </section>
                </div>

                <div class="corner_footer">
                    <button type="button"
        class="corner_footer__btn"
        aria-label="Show tips"
        aria-haspopup="dialog"
        aria-expanded="false"
        data-context="signin"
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
