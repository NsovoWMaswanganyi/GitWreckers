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
                <!--<asp:Button ID="login" class="generic_button" runat="server" Text="Log In" />
                <asp:Button ID="signUp" class="generic_button" runat="server" Text="Sign Up" />-->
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
                <i class="bi bi-question-circle"></i>
            </div>

        </div>
    </form>
</body>
</html>
