using System;
using MarineCore.DataAccess;
using System.Web.UI;

namespace MarineCore.MasterPages
{
    public partial class Customer : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lnkNotifications.HRef = ResolveUrl("~/Pages/Customer/CustomerNotifications.aspx");
            lnkProfile.HRef = ResolveUrl("~/Pages/Customer/CustomerProfile.aspx");

            int customerId;
            if (!int.TryParse(Convert.ToString(Session["CustomerID"]), out customerId))
            {
                notificationDot.Visible = false;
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

            NotificationDataAccess.EnsureFinalizedInvoiceNotificationsForCustomer(customerId);
            notificationDot.Visible = NotificationDataAccess.GetUnreadNotificationCount(customerId) > 0;
            notificationDot.InnerText = ""+NotificationDataAccess.GetUnreadNotificationCount(customerId);
        }
        protected void linkButtonMessages_Click(object sender, EventArgs e)
        {
            // Optional: Add backend logic here (e.g., logging, saving data)
            Response.Redirect("/Pages/Customer/Messages.aspx");
        }

    }
}
