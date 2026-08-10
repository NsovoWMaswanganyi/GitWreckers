<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="MarineCore.Pages.Authentication.Signup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign Up</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
<link href="/Assets/CSS/Stylesheet.css" rel="Stylesheet"type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-page auth-page--signup">
         <div class="logo_login auth-brand">
            <asp:Image ID="Logo" runat="server"  CssClass="imageLogo" ImageUrl="~/Assets/Images/Logo.png" />
            <h1>MarineCore</h1>
        </div>
    <div class="login_buttons auth-switch">
    <asp:Menu ID="loginSignUpNavBar" runat="server" CssClass="generic_button" Orientation="Horizontal" StaticDisplayLevels="2" StaticSelectedStyle-CssClass="menu-selected" DynamicMenuItemStyle-CssClass="menu-dropdown">
        <Items>
            <asp:MenuItem Text="Log In" ToolTip="Sign In" Value="Log In" NavigateUrl="~/Pages/Authentication/Login.aspx"></asp:MenuItem>
            <asp:MenuItem Text="Sign Up" ToolTip="Register" Value="Sign Up" NavigateUrl="~/Pages/Authentication/Signup.aspx"></asp:MenuItem>
        </Items>
    </asp:Menu>
    <!--<asp:Button ID="login" class="generic_button" runat="server" Text="Log In" />
    <asp:Button ID="signUp" class="generic_button" runat="server" Text="Sign Up" />-->
</div>
    <div class="login_container auth-layout">
        <section class="login_flex_details auth-card auth-card--wide">
            <div class="auth-card-heading"><span>Join MarineCore</span><h2>Create your customer account</h2><p>Set up your account to keep track of your engine care and service history.</p></div>
            <table class="auth-form-grid">
                <tr>
                    <td>
                        <asp:Label ID="lblFname" runat="server" Text="First Name: "></asp:Label>
                        <asp:TextBox ID="txtFname" runat="server" CssClass="all_textboxes"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter your First Name" ControlToValidate="txtFname" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                    
                    </td>
                    <td>
                        <asp:Label ID="lblLname" runat="server" Text="Last Name: "></asp:Label>
                        <asp:TextBox ID="txtLname" runat="server" CssClass="all_textboxes"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter your Last Name" ControlToValidate="txtLname" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                    
                    </td>
                </tr>
                <tr>
                    <td>
                         <asp:Label ID="lblEmail" runat="server" Text="Email: "></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="all_textboxes"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter a valid email address" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                       
                    </td>
                    <td>
                        <asp:Label ID="lblCellPhone" runat="server" Text="Cellphone Number: "></asp:Label>
                        <asp:TextBox ID="txtCell_Phone" runat="server" TextMode="Phone" CssClass="all_textboxes"></asp:TextBox>
                    
                    </td>
                    
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblPhysical_Address" runat="server" Text="Physical Address"></asp:Label>
                        <asp:TextBox ID="txtPhysical_Address" runat="server" CssClass="all_textboxes"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter an address" ControlToValidate="txtPhysical_Address" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                         
                    </td>
                    <td>
                        <asp:Label ID="lblPassword" runat="server" Text="Password:"></asp:Label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="all_textboxes"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidato8" runat="server" ErrorMessage="Enter a password" ControlToValidate="txtPassword" Display="Dynamic" ForeColor="#FF5050"></asp:RequiredFieldValidator>
                         
                    </td>
                </tr>
            </table>
            <asp:Button ID="btnSubmit" runat="server" Text="Create account" CssClass="logout-btn auth-submit" OnClick="btnSubmit_Click" /><br />
          
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label><br />
        </section>
        <section>
            <div class="side_image_text_vroom auth-visual">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/logn_img.png" /> 
                <h3>Built for confident ownership on every voyage.</h3>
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
