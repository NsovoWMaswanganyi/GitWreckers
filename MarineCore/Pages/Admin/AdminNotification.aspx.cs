using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class AdminNotification : System.Web.UI.Page
    {
        // =========================================================
        // CURRENT ADMIN
        // =========================================================

        private int CurrentAdminId
        {
            get { return NotificationDataAccess.GetAdminCustomerId(); }
        }


        // =========================================================
        // PAGE LOAD
        // =========================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNotifications();
            }
        }


        private void BindNotifications()
        {
            int adminId = CurrentAdminId;

            if (adminId == 0)
            {
                lblNotificationCount.Text = "0";
                pnlEmptyState.Visible = true;
                btnMarkRead.Visible = false;
                rptNotifications.Visible = false;
                return;
            }

            // Run compute-on-load checks first so newly-true conditions are stored
            RunComputedChecks(adminId);

            List<CustomerNotificationListItem> items =
                NotificationDataAccess.GetNotificationsByCustomer(adminId);

            lblNotificationCount.Text = items.Count.ToString();

            rptNotifications.DataSource = items;
            rptNotifications.DataBind();

            rptNotifications.Visible = items.Count > 0;
            pnlEmptyState.Visible = items.Count == 0;
            btnMarkRead.Visible = items.Exists(n => !n.IsRead);
        }


        // =========================================================
        // COMPUTE-ON-LOAD CHECKS
        // =========================================================

        private void RunComputedChecks(int adminId)
        {
            EnsureLowStockNotifications();
            EnsureAgingServiceNotifications();
            EnsureUnreviewedRequestNotifications();
        }


        private void EnsureLowStockNotifications()
        {
            const int LowStockThreshold = 5;

            const string query = @"
                SELECT partID, partName, quantityInHand
                FROM Part
                WHERE quantityInHand <= @Threshold";

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Threshold", System.Data.SqlDbType.Int)
                    .Value = LowStockThreshold;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int partId = Convert.ToInt32(reader["partID"]);
                        string partName = Convert.ToString(reader["partName"]);
                        int qty = Convert.ToInt32(reader["quantityInHand"]);

                        NotificationDataAccess.AddAdminNotification(
                            "LOWSTOCK-PART-" + partId,
                            "Stock for '" + partName + "' is down to " + qty +
                            " (threshold: " + LowStockThreshold + ").",
                            "Low Stock");
                    }
                }
            }
        }


        private void EnsureAgingServiceNotifications()
        {
            // Change to DATEDIFF(DAY, ...) > 3 for production; 5 minutes for testing.
            const int AgingThresholdMinutes = 5;

            const string query = @"
                SELECT serviceID, engineSerialNo
                FROM Service
                WHERE LTRIM(RTRIM(serviceStatus)) = 'Received'
                  AND DATEDIFF(MINUTE, dateReceived, GETDATE()) >= @Threshold";

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Threshold", System.Data.SqlDbType.Int)
                    .Value = AgingThresholdMinutes;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int serviceId = Convert.ToInt32(reader["serviceID"]);
                        string engineSerial = Convert.ToString(reader["engineSerialNo"]);

                        NotificationDataAccess.AddAdminNotification(
                            "AGING-SRV-" + serviceId,
                            "Service SRV-" + serviceId + " (" + engineSerial +
                            ") has been in 'Received' for over " +
                            AgingThresholdMinutes + " minutes.",
                            "Service Aging");
                    }
                }
            }
        }


        private void EnsureUnreviewedRequestNotifications()
        {
            const string query = @"
                SELECT sr.serviceID,
                       c.customerFname + ' ' + c.customerLname AS CustomerName
                FROM ServiceRequest sr
                INNER JOIN Customer c ON c.customerID = sr.customerID
                WHERE sr.serviceRequestStatus NOT IN ('Accepted', 'Declined')";

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int serviceId = Convert.ToInt32(reader["serviceID"]);
                        string customerName = Convert.ToString(reader["CustomerName"]);

                        NotificationDataAccess.AddAdminNotification(
                            "NEWREQUEST-" + serviceId,
                            "New service request from " + customerName +
                            " (request #" + serviceId + ").",
                            "New Service Request");
                    }
                }
            }
        }


        // =========================================================
        // MARK ALL AS READ
        // =========================================================

        protected void btnMarkRead_Click(object sender, EventArgs e)
        {
            int adminId = CurrentAdminId;

            if (adminId != 0)
            {
                NotificationDataAccess.MarkAllAsRead(adminId);
            }

            BindNotifications();
        }


        // =========================================================
        // CLICK A NOTIFICATION — NAVIGATE TO SOURCE
        // =========================================================

        protected void rptNotifications_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "OpenNotification") return;

            int notificationId = Convert.ToInt32(e.CommandArgument);
            int adminId = CurrentAdminId;
            if (adminId == 0) return;

            List<CustomerNotificationListItem> all =
                NotificationDataAccess.GetNotificationsByCustomer(adminId);

            CustomerNotificationListItem item =
                all.Find(n => n.NotificationID == notificationId);

            if (item == null) return;

            MarkOneAsRead(notificationId);

            string targetUrl = ResolveNotificationUrl(item.JobNumber);

            if (!string.IsNullOrEmpty(targetUrl))
            {
                Response.Redirect(targetUrl);
            }
            else
            {
                BindNotifications();
            }
        }


        private void MarkOneAsRead(int notificationId)
        {
            const string query = @"
                UPDATE Notification
                SET isRead = 1
                WHERE notificationID = @ID";

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int)
                    .Value = notificationId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        private string ResolveNotificationUrl(string jobNumber)
        {
            if (string.IsNullOrWhiteSpace(jobNumber)) return null;

            if (jobNumber.StartsWith("LOWSTOCK-PART-", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/Pages/Admin/Parts.aspx");

            if (jobNumber.StartsWith("ENGCOLLECTED-SRV-", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/Pages/Admin/Services.aspx");

            if (jobNumber.StartsWith("FORUMACTIVE-", StringComparison.OrdinalIgnoreCase))
            {
                string forumId = jobNumber.Substring("FORUMACTIVE-".Length);
                return ResolveUrl("~/Pages/Admin/AdminForum.aspx?forumID=" + forumId);
            }

            if (jobNumber.StartsWith("NEWREQUEST-", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/Pages/Admin/Service_Requests.aspx");

            if (jobNumber.StartsWith("AGING-SRV-", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/Pages/Admin/Services.aspx");

            if (jobNumber.StartsWith("INVPAID-", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/Pages/Admin/Invoices.aspx");

            return null;
        }


        // =========================================================
        // RENDERING HELPERS
        // =========================================================

        protected string GetNotificationRowClass(bool isRead)
        {
            return isRead
                ? "customer-notification-row"
                : "customer-notification-row customer-notification-row--unread";
        }


        protected string GetNotificationIcon(string notificationType)
        {
            string type = (notificationType ?? "").ToLowerInvariant();

            if (type.Contains("invoice paid")) return "bi bi-cash-coin";
            if (type.Contains("low stock")) return "bi bi-exclamation-triangle";
            if (type.Contains("engine collected")) return "bi bi-truck";
            if (type.Contains("forum")) return "bi bi-people";
            if (type.Contains("new service")) return "bi bi-inbox";
            if (type.Contains("aging")) return "bi bi-hourglass-split";

            return "bi bi-bell";
        }
    }
}