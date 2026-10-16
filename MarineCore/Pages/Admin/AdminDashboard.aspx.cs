using System;
using System.Collections.Generic;
using System.Web.UI;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            AdminDashboardSummary summary = AdminDashboardDataAccess.GetSummary();
            lblTotalCustomers.Text = summary.TotalCustomers.ToString();
            lblPendingRequests.Text = summary.PendingServiceRequests.ToString();
            lblActiveServices.Text = summary.ActiveServices.ToString();
            lblOutstandingInvoices.Text = summary.OutstandingInvoices.ToString();
            lblLowStockParts.Text = summary.LowStockParts.ToString();
            lblOutstandingAmount.Text = "R" + summary.OutstandingAmount.ToString("N2");
            List<AdminServiceRequestListItem> serviceRequests = AdminDashboardDataAccess.GetRecentServiceRequests(5);
            rptServiceRequests.DataSource = serviceRequests;
            rptServiceRequests.DataBind();
            pnlNoServiceRequests.Visible = serviceRequests.Count == 0;
            List<AdminActiveServiceListItem> activeServices = AdminDashboardDataAccess.GetActiveServices(5);
            rptActiveServices.DataSource = activeServices;
            rptActiveServices.DataBind();
            pnlNoActiveServices.Visible = activeServices.Count == 0;
            List<AdminInvoiceListItem> outstandingInvoices = AdminDashboardDataAccess.GetOutstandingInvoices(5);
            rptOutstandingInvoices.DataSource = outstandingInvoices;
            rptOutstandingInvoices.DataBind();
            pnlNoOutstandingInvoices.Visible = outstandingInvoices.Count == 0;
            List<AdminPartListItem> lowStockParts = AdminDashboardDataAccess.GetLowStockParts(5);
            rptLowStockParts.DataSource = lowStockParts;
            rptLowStockParts.DataBind();
            pnlNoLowStockParts.Visible = lowStockParts.Count == 0;
        }

        protected string GetRequestStatusClass(string status)
        {
            string normalized = (status ?? string.Empty).Trim();
            if (normalized.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--warning";
            if (normalized.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--progress";
            if (normalized.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--danger";
            return "dashboard-status dashboard-status--received";
        }

        protected string GetServiceStatusClass(string status)
        {
            string normalized = (status ?? string.Empty).Trim();
            if (normalized.Equals("Awaiting Parts", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--warning";
            if (normalized.Equals("Received", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--received";
            if (normalized.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                return "dashboard-status dashboard-status--success";
            return "dashboard-status dashboard-status--progress";
        }

        protected string GetStockStatusClass(int quantityInHand)
        {
            if (quantityInHand <= 0)
                return "dashboard-status dashboard-status--danger";
            if (quantityInHand <= 2)
                return "dashboard-status dashboard-status--warning";
            return "dashboard-status dashboard-status--received";
        }
    }
}
