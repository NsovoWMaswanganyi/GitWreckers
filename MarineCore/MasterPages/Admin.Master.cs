using MarineCore.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace MarineCore.MasterPages
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lnkProfile.HRef = ResolveUrl("~/Pages/Admin/AdminProfile.aspx");
            if (!IsPostBack)
            {
                LoadAdminNotificationBadge();
                int customerId;
                if (!int.TryParse(Convert.ToString(Session["CustomerID"]), out customerId))
                {
                    //notificationDot.Visible = false;
                    return;
                }

                string currentPath = Request.Url.AbsolutePath.ToLowerInvariant();
                bool isAccessRevokedPage = currentPath.EndsWith("/pages/customer/portalaccessrevoked.aspx");

                CustomerDataAccess customerDataAccess = new CustomerDataAccess();
                MarineCore.Models.Customer customer = customerDataAccess.GetCustomerById(customerId);
                if (customer != null)
                {
                    Label1.Text = Server.HtmlEncode(customer.CustomerFname);

                    if (!customer.PortalAccess && !isAccessRevokedPage)
                    {
                        string emailAddress = customer.EmailAddress;
                        Session.Clear();
                        Session["RevokedCustomerEmail"] = emailAddress;
                        Response.Redirect("~/Pages/Customer/PortalAccessRevoked.aspx");
                        return;
                    }
                }
            }
        }

        private void LoadAdminNotificationBadge()
        {
            int adminId = NotificationDataAccess.GetAdminCustomerId();

            if (adminId == 0)
            {
                lblAdminNotifBadge.Visible = false;
                return;
            }

            int unread = NotificationDataAccess.GetUnreadNotificationCount(adminId);

            if (unread > 0)
            {
                lblAdminNotifBadge.Text = unread > 99 ? "99+" : unread.ToString();
                lblAdminNotifBadge.Visible = true;
            }
            else
            {
                lblAdminNotifBadge.Visible = false;
            }
        }
    }
}
