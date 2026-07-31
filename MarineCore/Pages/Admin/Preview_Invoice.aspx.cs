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
            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                lblMessage.Text = "The value from session is: " + receivedValue;
            }
            if (!IsPostBack)
            {
                if (Session["Service_SpecificID"] != null)
                {
                    string receivedValue = Session["Service_SpecificID"].ToString();
                    LoadInvoice(receivedValue);
                    LoadServices(receivedValue);
                    LoadServices(receivedValue);
                }
               
            }

        }
        private void LoadInvoice(string serviceID)
        {
            // Company
            string[] invoiceDetails = new string[15];
            Controller controller = new Controller();
            controller.Invoice_Info_Query(invoiceDetails,serviceID);
            lblInvoiceNumber.Text = "INV-2026-"+invoiceDetails[0];
            if (invoiceDetails[5] == "True")
                lblStatus.Text = "Paid";
            else
                lblStatus.Text = "Pending";

            // Customer
            lblCustomerName.Text = invoiceDetails[6];
            lblVesselName.Text = invoiceDetails[9];
            lblVesselModel.Text = invoiceDetails[8];

            // Dates
            lblInvoiceDate.Text = invoiceDetails[2];
            lblDueDate.Text = DateTime.Now.AddDays(14).ToString("dd MMM yyyy");

            // Totals
            double subtotal = 0;

            if (invoiceDetails[3]!=null)
                subtotal = double.Parse(invoiceDetails[3]);
            double vat = subtotal * 0.15;
            if (invoiceDetails[10]!=null)
                vat = double.Parse(invoiceDetails[10]);
            double total = subtotal + vat;
            if (invoiceDetails[4]!=null)
                total = double.Parse(invoiceDetails[4]);
             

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

           
           //CalculateTotals(invoiceId);

        }
        
        /*
        private void CalculateTotals(int invoiceId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string sql = @"

        SELECT

            SUM(Price)

        FROM ServiceItems

        WHERE InvoiceID=@InvoiceID";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                    "@InvoiceID",
                    invoiceId);

                con.Open();

                decimal subtotal =
                    Convert.ToDecimal(cmd.ExecuteScalar());

                decimal vat = subtotal * 0.15m;

                decimal total = subtotal + vat;

                lblSubtotal.Text =
                    "R " + subtotal.ToString("N2");

                lblVAT.Text =
                    "R " + vat.ToString("N2");

                lblTotal.Text =
                    "R " + total.ToString("N2");
            }
        }*/
    }
}