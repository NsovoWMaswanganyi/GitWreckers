using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using MarineCore.Models;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class InvoiceDetails : System.Web.UI.Page
    {
        private readonly ServiceController serviceController = new ServiceController();
        private readonly Controller controller = new Controller();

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

            string serviceID = dt.Rows[0]["ServiceID"].ToString();

            if (string.IsNullOrEmpty(serviceID))
            {
                lblMessage.Text = "Invoice not found.";
                lblMessage.Visible = true;
                return;
            }

            LoadInvoice(serviceID);

            LoadServices(serviceID);
            LoadPartsUsedInServiceDocket();
        }

        private void LoadInvoice(string serviceID)
        {
            string[] invoiceDetails = new string[15];
            controller.Invoice_Info_Query(invoiceDetails, serviceID);

            lblInvoiceNumber.Text = "INV-2026-" + invoiceDetails[4];

            if (invoiceDetails[9] == "True")
            {
                lblStatus.Text = "Paid";
                lblStatus.CssClass = "badge mt-1 bg-success";
            }
            else
            {
                lblStatus.Text = "Pending";
                lblStatus.CssClass = "badge mt-1 bg-warning";
            }

            lblCustomerName.Text = invoiceDetails[0];
            lblVesselName.Text = invoiceDetails[3];
            lblVesselModel.Text = invoiceDetails[2];

            lblInvoiceDate.Text = invoiceDetails[6];
            lblDueDate.Text = DateTime.Now.AddDays(14).ToString("dd MMM yyyy");

            double subtotal = 0;
            if (invoiceDetails[7] != null && invoiceDetails[7] != "")
                subtotal = double.Parse(invoiceDetails[7]);

            double vat = subtotal * 0.15;
            if (invoiceDetails[10] != null && invoiceDetails[10] != "")
                vat = double.Parse(invoiceDetails[10]);

            double total = subtotal + vat;
            if (invoiceDetails[8] != null && invoiceDetails[8] != "")
                total = double.Parse(invoiceDetails[8]);

            lblSubtotal.Text = subtotal.ToString("C");
            lblVAT.Text = vat.ToString("C");
            lblTotal.Text = total.ToString("C");
        }

        private void LoadServices(string serviceID)
        {
            serviceController.LoadServices(serviceID, rptCategories);
        }

        private void LoadPartsUsedInServiceDocket()
        {
            foreach (RepeaterItem item in rptCategories.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    Label docketID = (Label)item.FindControl("lblDocketID");
                    Repeater rptPartsUsed = (Repeater)item.FindControl("rptPartsUsed");

                    serviceController.LoadPartsUsed(docketID.Text, rptPartsUsed);
                }
            }
        }

        protected string GetBadge(string category)
        {
            switch (category)
            {
                case "Routine Maintenance":
                    return "bg-primary";

                case "Inspection":
                    return "bg-success";

                case "Repair":
                    return "bg-danger";

                case "Parts":
                    return "badge-parts";

                case "Labour":
                    return "bg-info";

                default:
                    return "bg-secondary";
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
    }
}