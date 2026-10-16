using System;
using System.Web;

namespace MarineCore.Pages.Customer
{
    public partial class RegistrationConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack)
                litMessage.Text = "Your account has been created successfully. Continue to login.";
        }
    }
}
