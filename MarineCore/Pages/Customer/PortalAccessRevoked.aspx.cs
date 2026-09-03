using System;

namespace MarineCore.Pages.Customer
{
    public partial class PortalAccessRevoked : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string email = Convert.ToString(Session["RevokedCustomerEmail"]);
            litEmail.Text = string.IsNullOrWhiteSpace(email)
                ? "This customer account"
                : Server.HtmlEncode(email);
        }
    }
}
