using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using MarineCore.DataAccess;
using MarineCore.Models;

namespace MarineCore.Pages.Customer
{
    public partial class DownloadFinalizedInvoices : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEngineFilter();
                BindInvoices();
            }
        }

        protected void ddlEngineFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindInvoices();
        }

        private void BindEngineFilter()
        {
            int customerId = GetCurrentCustomerId();
            List<Engine> engines = EngineDataAccess.GetEnginesByCustomer(customerId);

            ddlEngineFilter.Items.Clear();
            ddlEngineFilter.Items.Add(new ListItem("All engines", ""));

            foreach (Engine engine in engines)
            {
                ddlEngineFilter.Items.Add(new ListItem(
                    engine.ModelNo + " (" + engine.EngineSerialNo + ")",
                    engine.EngineSerialNo));
            }
        }

        private void BindInvoices()
        {
            int customerId = GetCurrentCustomerId();
            string engineSerialNo = ddlEngineFilter.SelectedValue;
            List<CustomerInvoiceListItem> invoices =
                InvoiceDataAccess.GetFinalizedInvoicesByCustomer(customerId, engineSerialNo);

            rptInvoices.DataSource = invoices;
            rptInvoices.DataBind();
            pnlEmptyState.Visible = invoices.Count == 0;

            decimal total = invoices.Sum(invoice => invoice.TotalAmount);
            lblInvoiceSummary.Text = invoices.Count == 0
                ? "No matching invoices."
                : invoices.Count + " invoice" + (invoices.Count == 1 ? "" : "s") + " · R" + total.ToString("N2");
        }

        protected string GetDownloadUrl(object invoiceId)
        {
            return ResolveUrl("~/Handlers/InvoiceDownloadHandler.ashx?invoiceId=" +
                HttpUtility.UrlEncode(invoiceId.ToString()));
        }

        protected string GetPaymentStatusClass(bool isPayed)
        {
            return isPayed
                ? "dashboard-status dashboard-status--success"
                : "dashboard-status dashboard-status--warning";
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null &&
                int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }
    }
}
