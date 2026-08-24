using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class FlagInactiveCustomers : System.Web.UI.Page
    {
        private readonly DateTime inactiveCutoffDate = DateTime.Today.AddYears(-2);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCandidates();
            }
        }

        protected void btnFlagInactive_Click(object sender, EventArgs e)
        {
            try
            {
                List<InactiveCustomerListItem> candidates =
                    MaintenanceDataAccess.GetInactiveCustomerCandidates(inactiveCutoffDate);

                int updated = MaintenanceDataAccess.FlagInactiveCustomers(inactiveCutoffDate);
                foreach (InactiveCustomerListItem customer in candidates)
                {
                    string notificationKey = "INACTIVE-" + customer.CustomerID;
                    if (!NotificationDataAccess.NotificationExists(notificationKey, customer.CustomerID))
                    {
                        NotificationDataAccess.AddNotification(
                            notificationKey,
                            "Your account has been flagged inactive. Please contact MarineCore if this looks wrong.",
                            0m,
                            customer.CustomerID,
                            "Inactive Account");
                    }
                }

                lblMessage.Text = updated + " customer" + (updated == 1 ? " was" : "s were") + " flagged as inactive.";
                lblMessage.CssClass = "maintenance-message maintenance-message--success";
                lblMessage.Visible = true;
                BindCandidates();
            }
            catch (SqlException)
            {
                ShowMigrationMessage();
            }
        }

        private void BindCandidates()
        {
            try
            {
                List<InactiveCustomerListItem> candidates =
                    MaintenanceDataAccess.GetInactiveCustomerCandidates(inactiveCutoffDate);

                lblCandidateCount.Text = candidates.Count.ToString();
                rptInactiveCustomers.DataSource = candidates;
                rptInactiveCustomers.DataBind();
                pnlEmptyState.Visible = candidates.Count == 0;
            }
            catch (SqlException)
            {
                ShowMigrationMessage();
            }
        }

        protected string FormatLastService(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "No service recorded";
            }

            DateTime date;
            return DateTime.TryParse(value.ToString(), out date)
                ? date.ToString("dd MMM yyyy")
                : "No service recorded";
        }

        private void ShowMigrationMessage()
        {
            lblMessage.Text = "Run Database\\02Migrations\\011_add_customer_inactive_tracking.sql before using this page.";
            lblMessage.CssClass = "maintenance-message maintenance-message--danger";
            lblMessage.Visible = true;
            lblCandidateCount.Text = "0";
            pnlEmptyState.Visible = true;
        }
    }
}
