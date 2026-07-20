using MarineCore.Models;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Capture_Payment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string invoiceId = txtInvoiceId.Text;
            string method = GetSelectedPaymentMethod();
            string amount = txtAmount.Text.Trim();
            string paymentDate = txtDate.Text;
            string status = "Paid"; 
            string[] exceptionOccur = new string[1];

            Controller controller = new Controller();

            // Check if invoice exists
            int invoiceCheck = controller.CheckInvoiceExists(invoiceId, exceptionOccur);

            if (invoiceCheck == -2)
            {
                ShowFeedback("Database error: " + exceptionOccur[0], "danger");
                return;
            }
            else if (invoiceCheck == -1)
            {
                ShowFeedback($"Invoice {invoiceId} does not exist. Please check the Invoice ID.", "danger");
                return;
            }

            // Save the payment
            int code = controller.Capture_Payment(invoiceId, method, amount, paymentDate, status, exceptionOccur);

            if (code == 1)
            {
                // Update invoice isPaid to true
                controller.UpdateInvoicePaymentStatus(invoiceId, "1", exceptionOccur);
                ShowFeedback($"Payment of R{amount} for invoice {invoiceId} saved successfully!", "success");
                ClearForm();
            }
            else if (code == -2)
            {
                ShowFeedback("Something went wrong: " + exceptionOccur[0], "danger");
            }
            else
            {
                ShowFeedback("Failed to save payment. Please try again.", "danger");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Default.aspx");
        }

        private string GetSelectedPaymentMethod()
        {
            if (rbCard.Checked)
                return "Card";
            else if (rbEFT.Checked)
                return "EFT";
            else if (rbCash.Checked)
                return "Cash";
            else
                return string.Empty;
        }

        private void ShowFeedback(string message, string type)
        {
            lblFeedback.Text = message;
            lblFeedback.CssClass = $"alert alert-{type} mt-3";
            lblFeedback.Visible = true;
        }

        private void ClearForm()
        {
            rbCard.Checked = true;
            rbEFT.Checked = false;
            rbCash.Checked = false;
            txtAmount.Text = string.Empty;
            txtInvoiceId.Text = string.Empty;
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            lblFeedback.Visible = false;
        }
    }
}