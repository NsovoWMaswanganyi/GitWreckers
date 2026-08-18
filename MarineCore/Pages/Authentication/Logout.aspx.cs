using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Authentication
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void cancel_logout_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");
        }

        protected void logging_out_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Authentication/Login.aspx");
        }
    }
}
