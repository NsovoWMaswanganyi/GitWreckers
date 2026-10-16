using System;

namespace MarineCore.Pages.Admin
{
    public partial class ServiceDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string serviceID = Request.QueryString["serviceID"];
            // You can now use serviceID here
            }
        }
    }
}
