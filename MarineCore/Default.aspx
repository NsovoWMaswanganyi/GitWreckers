<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MarineCore.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Home</title>

     <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.min.css"/>
     <link rel="Stylesheet" type="text/css" href="/Assets/CSS/Stylesheet.css"/>
</head>

<body>
    <form id="form1" runat="server">
        <div class="page">
            
            <header>
                <div class="logo">
                   <asp:Image ID="Logo" runat="server" ImageUrl="~/Assets/Images/Logo.png" CssClass="imageLogo"/>
                   <h2>MarineCore</h2>
                </div>

                <div class="profile">
                  <button>
                    <i class="bi bi-person-circle"></i>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                  </button>                    
                </div>

                <nav>
                   <asp:Menu ID="CustomerNavBar" runat="server"  Orientation="Horizontal"  >
                     <Items>
                       <asp:MenuItem Text="Home" ToolTip="Home page" Value="Home" NavigateUrl="~/Default.aspx"></asp:MenuItem>
                       <asp:MenuItem Text="Login" ToolTip="Login" Value="Login" NavigateUrl="~/Pages/Authentication/Login.aspx"></asp:MenuItem>
                       <asp:MenuItem Text="Sign up" ToolTip="Sign up" Value="Sign up" NavigateUrl="~/Pages/Authentication/Signup.aspx" ></asp:MenuItem>
                     </Items>
                   </asp:Menu>                  
                </nav>

           </header>

            <div class ="mainContainer">
                <h1>Welcome</h1>

                <section class="mainContent">
                    content will be here
                </section>

                <!--<section class="secondContent">
                    <div class="second_content_image_settings">
                      <asp:Image ID="Image1" runat="server" ImageUrl="~/Assets/Images/Engine-placeholder.png"/>
                      <button><i class="bi bi-question-circle"></i></button>
                  </div>
                </section> -->
            </div>
        </div>
    </form>
</body>
</html>
