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

            <div class="homeLayout">


       <div class="homePage">

          <h1>Welcome to Marine Core</h1>

            <div class="homeLayout">

               <!-- Left Content -->
              <section class="homeText">

                <h2>Your Trusted Outboard Engine Specialists</h2>

                <p> Marine Core is a specialist outboard engine repair and restoration workshop based in St Francis Bay, South Africa.</p>

                <p> We provide reliable servicing, repairs, and maintenance for modern outboard motors while preserving the heritage of vintage British Seagull engines.</p>

                <p>Mr Naas Marais, a passionate outboard mechanic with decades of experience, has built a reputation for excellence within the boating community.</p>

                <p>Whether your engine needs a routine service, a complex repair, or a complete rebuild, every job is completed with precision and we treat every engine with the care it deserves.</p>

                <br />

                <h2>Our Mission</h2>

                <p> Our mission is to keep boat owners safely on the water by providing dependable mechanical expertise, quality workmanship, and exceptional customer service. We believe every engine deserves professional care to maximize its performance and lifespan.</p>

                <br />
                <h2>Why Choose Marine Core?</h2>

                <p>At Marine Core, we understand how important a reliable engine is. Our commitment to quality workmanship, honest communication, and years of practical experience allows us to deliver service you can trust.</p>
                <br />

                <h2>Our Services</h2>

                <h3>Routine Maintenance</h3>
                <p>Regular servicing, oil changes, spark plug replacement, filter changes, cooling system inspections, and complete tune-ups to keep your engine operating at its best.</p>

                <h3>Engine Repairs & Overhauls</h3>
                <p>From diagnosing mechanical faults to replacing worn components and rebuilding complete engines, we restore performance and reliability.</p>

                <h3>Vintage Restoration</h3>
                <p>We specialise in restoring British Seagull outboard engines while preserving their original character and dependable performance.</p>

                <h3>General Mechanical Advice</h3>
                <p>Not sure what's wrong with your engine? We're always happy to inspect your motor, explain the problem, and recommend the most suitable repair solution.</p>

                <h3>Pre-Season Inspections</h3>
                <p>Thorough inspections before the boating season to identify potential issues before they become costly repairs.</p>

                <h3>Parts Replacement</h3>
                <p>Compatible replacement parts sourced for a wide range of outboard engine models.</p>
                <br />

                <h2>Ready to Get Your Engine Serviced?</h2>

                <p>Whether you're preparing for your next fishing trip, restoring a classic outboard, or repairing an engine that won't start, Marine Core is here to help.Contact us and join our community of satisfied boat owners today.</p>

                <br />

                <h2>Contact Us</h2>

                <p><strong>Location:</strong> St Francis Bay, South Africa</p>
                <p><strong>Phone:</strong> +27 (0) 42 123 4567</p>
                <p><strong>Email:</strong> info@marinecore.co.za</p>

              </section>

        <!-- Right Image -->
            <section class="homePicture">

              <div class="homeImageSettings">
                <asp:Image ID="homeImage" runat="server" ImageUrl="~/Assets/Images/homePicture.png" />
              </div>

             </section>

                </div>
              </div>
           </div>
         </div>
    </form>
</body>
</html>
