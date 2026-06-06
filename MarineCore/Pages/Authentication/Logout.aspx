<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="MarineCore.Pages.Authentication.Logout" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign out</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
<link href="/Assets/CSS/Stylesheet.css" rel="Stylesheet"type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <i class="bi bi-arrow-bar-left"></i>
            <div class="logo_login">
                <asp:Image ID="Logo" runat="server" ImageUrl="~/Assets/Images/Logo.png" CssClass="imageLogo"/>
                <h2>MarineCore</h2>
            </div>  
            </div>
            <div class="white_door_slate">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/out_door.png" CssClass="logout_image_door" />
                <h3>Oh no! You’re about to leave...<br />Are you sure?</h3>
                <br />
                <asp:Button ID="cancel_logout" runat="server" Text="Cancel" CssClass="logout-buttons"/><br />
                <asp:Button ID="logging_out" runat="server" Text="Yes, Log me out" CssClass="logout-buttons"/>
            </div>
            <div>
                <i class="bi bi-question-circle"></i>
            </div>
             
        </div>
    </form>
</body>
</html>
