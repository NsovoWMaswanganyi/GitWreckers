using MarineCore.Models;
using MarineCore.DataAccess;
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
            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.GetInvoiceDetails(invoiceID, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Invoice not found.";
                lblMessage.Visible = true;
                return;
            }

            DataRow row = dt.Rows[0];

            lblInvoiceNumber.Text = row["InvoiceID"].ToString();
            lblInvoiceDate.Text = Convert.ToDateTime(row["InvoiceDate"]).ToString("dd MMM yyyy");
            DateTime dueDate = Convert.ToDateTime(row["InvoiceDate"]).AddDays(30);
            lblDueDate.Text = dueDate.ToString("dd MMM yyyy");

            lblCustomerName.Text = row["Customer"].ToString();
            lblVesselName.Text = row["EngineModel"]?.ToString() ?? "N/A";

            string status = row["Status"].ToString();
            lblStatus.Text = status;
            lblStatus.CssClass = "status-badge " + (status == "Paid" ? "status-paid" : "status-unpaid");

            lblSubtotal.Text = "R " + String.Format("{0:N2}", row["Subtotal"]);
            lblVAT.Text = "R " + String.Format("{0:N2}", row["VAT"]);
            lblTotal.Text = "R " + String.Format("{0:N2}", row["Total"]);

            DataTable dtServices = InvoiceDataAccess.GetInvoiceServices(invoiceID, exceptionOccur);
            rptServices.DataSource = dtServices;
            rptServices.DataBind();
        }
    }
}