using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Preview_Invoice : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                lblMessage.Text = "The value from session is: " + receivedValue;
            }
            if (!IsPostBack)
            {
                LoadInvoice();
            }

        }
        private void LoadInvoice()
        {
            //=========================
            // Company
            //=========================

            lblInvoiceNumber.Text = "INV-2026-001";
            lblStatus.Text = "Pending";

            //=========================
            // Customer
            //=========================

            lblCustomerName.Text = "John Smith";
            lblVesselName.Text = "Sea Explorer";
            lblVesselModel.Text = "Yamaha F250";

            //=========================
            // Dates
            //=========================

            lblInvoiceDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            lblDueDate.Text = DateTime.Now.AddDays(14).ToString("dd MMM yyyy");

            //=========================
            // Totals
            //=========================

            decimal subtotal = 6270.00m;
            decimal vat = subtotal * 0.15m;
            decimal total = subtotal + vat;

            lblSubtotal.Text = subtotal.ToString("C");
            lblVAT.Text = vat.ToString("C");
            lblTotal.Text = total.ToString("C");
        }

        protected void btnPrint_Click(object sender, EventArgs e)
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
        }

    }
}