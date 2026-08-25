using MarineCore.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Preview_Invoice : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Service_SpecificID"] != null)
                {
                    string receivedValue = Session["Service_SpecificID"].ToString();
                    LoadInvoice(receivedValue);
                    LoadServices(receivedValue);
                    LoadPartsUsedInServiceDocket();
                }
               
            }

        }
        private void LoadInvoice(string serviceID)
        {
           
            string[] invoiceDetails = new string[15];
            Controller controller = new Controller();
            controller.Invoice_Info_Query(invoiceDetails,serviceID);
            lblInvoiceNumber.Text = "INV-2026-"+invoiceDetails[4];
            if (invoiceDetails[9] == "True")
                lblStatus.Text = "Paid";
            else
                lblStatus.Text = "Pending";

            // Customer
            lblCustomerName.Text = invoiceDetails[0];
            lblVesselName.Text = invoiceDetails[3];
            lblVesselModel.Text = invoiceDetails[2];

            // Dates
            lblInvoiceDate.Text = invoiceDetails[6];
            lblDueDate.Text = DateTime.Now.AddDays(14).ToString("dd MMM yyyy");

            // Totals
            double subtotal = 0;

            if (invoiceDetails[7]!=null&&invoiceDetails[7]!="")
                subtotal = double.Parse(invoiceDetails[7]);
            double vat = subtotal * 0.15;
            if (invoiceDetails[10]!=null && invoiceDetails[10]!="")
                vat = double.Parse(invoiceDetails[10]);
            double total = subtotal + vat;
            if (invoiceDetails[8]!=null && invoiceDetails[8]!="")
                total = double.Parse(invoiceDetails[8]);
             

            lblSubtotal.Text = subtotal.ToString("C");
            lblVAT.Text = vat.ToString("C");
            lblTotal.Text = total.ToString("C");
        }
        protected void btnDone_PreviewInvoice_Click(object sender, EventArgs e)
        {
            // 2. Inject JavaScript to show the popup after the postback completes
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            lblMessage.Text = "Invoice has been finalised.";

        }
        /*
         * THIS IS FOR AZISWA!!!!!!!!!!!!!!!!!!!!
         * protected void btnPrint_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "Print",
                "window.print();",
                true);
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            // TODO:
            // Generate PDF
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            // TODO:
            // Send invoice by email
        }*/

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
        private void LoadServices(string serviceID)
        {
            Controller controller = new Controller();
            controller.LoadServices(serviceID, rptCategories);
        }
        private void LoadPartsUsedInServiceDocket()
        {
            Controller controller = new Controller();
            foreach (RepeaterItem item in rptCategories.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    Label docketID = (Label)item.FindControl("lblDocketID");
                    Repeater rptPartsUsed = (Repeater)item.FindControl("rptPartsUsed");

                    controller.LoadPartsUsed(docketID.Text, rptPartsUsed);
                }
            }
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            Response.Redirect("~/Pages/Admin/Update_Service_Request.aspx");
        }
    }
}