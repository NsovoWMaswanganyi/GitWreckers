<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="GitWreckers_Draft.Logout" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign out</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
<link href="Stylesheet.css" rel="Stylesheet"type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <i class="bi bi-arrow-bar-left"></i>
            <div class="logo_login">
                <asp:Image ID="Logo" runat="server" ImageUrl="~/Images/Logo.png" CssClass="imageLogo"/>
                <h2>MarineCore</h2>
            </div>  
            </div>
            <div class="white_door_slate">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/out_door.png" />
                <h6>Oh no! You’re about to leave...
                    Are you sure</h6>
                <asp:Button ID="cancel_logout" runat="server" Text="Cancel" /><br />
                <asp:Button ID="logging_out" runat="server" Text="Yes, Log me out" />
            </div>
            <div>
                <i class="bi bi-question-circle"></i>
            </div>
             
        </div>
    </form>
</body>
</html>
