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
                <asp:Button ID="cancel_logout" runat="server" Text="Cancel" CssClass="logout-buttons auth-cancel" OnClick="cancel_logout_Click"/><br />
                <asp:Button ID="logging_out" runat="server" Text="Yes, log me out" CssClass="logout-buttons auth-confirm" OnClick="logging_out_Click"/>
            </div>
            <div>
                <i class="bi bi-question-circle"></i>
            </div>
             
        </div>
    </form>
</body>
</html>
