using MarineCore.Models;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class InvoiceDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string invoiceID = Request.QueryString["id"];
                string mode = Request.QueryString["mode"];

                if (string.IsNullOrEmpty(invoiceID))
                {
                    Response.Redirect("~/Pages/Admin/Invoices.aspx");
                    return;
                }

                // Show email export section only if mode = export
                pnlExportActions.Visible = (mode == "export");

                LoadInvoiceDetails(invoiceID);
            }
        }

        protected void btnDownloadPDF_Click(object sender, EventArgs e)
        {
            string invoiceID = Request.QueryString["id"];
            if (string.IsNullOrEmpty(invoiceID))
            {
                Response.Redirect("~/Pages/Admin/Invoices.aspx");
                return;
            }

            Response.Redirect(ResolveUrl(
                "~/Handlers/ExportInvoicePdf.ashx?id=" +
                HttpUtility.UrlEncode(invoiceID)));
        }

        private void LoadInvoiceDetails(string invoiceID)
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetInvoiceDetails(invoiceID, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Invoice not found.";
                lblMessage.Visible = true;
                return;
            }

            DataRow row = dt.Rows[0];

            // Header
            lblInvoiceNumber.Text = row["InvoiceID"].ToString();
            lblInvoiceDate.Text = Convert.ToDateTime(row["InvoiceDate"]).ToString("dd MMM yyyy");
            DateTime dueDate = Convert.ToDateTime(row["InvoiceDate"]).AddDays(30);
            lblDueDate.Text = dueDate.ToString("dd MMM yyyy");

            // Customer
            lblCustomerName.Text = row["Customer"].ToString();
            lblVesselName.Text = row["EngineModel"]?.ToString() ?? "N/A";

            // Status
            string status = row["Status"].ToString();
            lblStatus.Text = status;
            lblStatus.CssClass = "status-badge " + (status == "Paid" ? "status-paid" : "status-unpaid");

            // Totals
            lblSubtotal.Text = "R " + String.Format("{0:N2}", row["Subtotal"]);
            lblVAT.Text = "R " + String.Format("{0:N2}", row["VAT"]);
            lblTotal.Text = "R " + String.Format("{0:N2}", row["Total"]);

            // Services
            DataTable dtServices = controller.GetInvoiceServices(invoiceID, exceptionOccur);
            rptServices.DataSource = dtServices;
            rptServices.DataBind();
        }
    }
}