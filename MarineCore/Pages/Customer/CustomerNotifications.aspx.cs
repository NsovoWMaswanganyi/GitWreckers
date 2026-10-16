using System;
using System.Collections.Generic;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Customer
{
    public partial class CustomerNotifications : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNotifications();
            }
        }

        protected void btnMarkRead_Click(object sender, EventArgs e)
        {
            NotificationDataAccess.MarkAllAsRead(GetCurrentCustomerId());
            BindNotifications();
        }

        private void BindNotifications()
        {
            int customerId = GetCurrentCustomerId();
            NotificationDataAccess.EnsureFinalizedInvoiceNotificationsForCustomer(customerId);
            List<CustomerNotificationListItem> notifications = NotificationDataAccess.GetNotificationsByCustomer(customerId);
            lblNotificationCount.Text = notifications.Count.ToString();
            rptNotifications.DataSource = notifications;
            rptNotifications.DataBind();
            pnlEmptyState.Visible = notifications.Count == 0;
            btnMarkRead.Visible = notifications.Exists(notification => !notification.IsRead);
        }

        protected string GetNotificationRowClass(bool isRead)
        {
            return isRead ? "customer-notification-row" : "customer-notification-row customer-notification-row--unread";
        }

        protected string GetNotificationIcon(string notificationType)
        {
            string type = (notificationType ?? "").ToLowerInvariant();
            if (type.Contains("payment"))
                return "bi bi-cash-coin";
            if (type.Contains("invoice"))
                return "bi bi-receipt";
            if (type.Contains("inactive"))
                return "bi bi-exclamation-triangle";
            if (type.Contains("registration"))
                return "bi bi-person-check";
            if (type.Contains("accepted"))
                return "bi bi-check-circle";
            if (type.Contains("declined"))
                return "bi bi-x-circle";
            return "bi bi-bell";
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null && int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }
    }
}
