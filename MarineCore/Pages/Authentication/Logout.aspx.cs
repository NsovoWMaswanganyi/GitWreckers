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
            if (!IsPostBack)
            {
                cancel_logout.PostBackUrl = DashboardUrl;
            }
        }
        protected string DashboardUrl
        {
            get
            {
                string role = Convert.ToString(Session["UserRole"]);
                role = (role ?? "").Trim();
                if (string.IsNullOrEmpty(role))
                {
                    // Not logged in — send to login
                    return ResolveUrl("~/Pages/Authentication/Login.aspx");
                }

                bool isAdmin =
                    role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                    role.Equals("Owner", StringComparison.OrdinalIgnoreCase);

                return isAdmin
                    ? ResolveUrl("~/Pages/Admin/AdminDashboard.aspx")
                    : ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx");
            }
        }

        

        protected void logging_out_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Authentication/Login.aspx");
        }
    }
}
