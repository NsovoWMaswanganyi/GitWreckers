using MarineCore.Models;
using System;
using System.Data;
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

            string invoiceId = txtInvoiceId.Text.Trim();
            string method = GetSelectedPaymentMethod();
            string amountText = txtAmount.Text.Trim();
            string paymentDate = txtDate.Text;
            string[] exceptionOccur = new string[1];

            Controller controller = new Controller();

            // Check if invoice exists and get total
            DataTable dtInvoice = controller.GetInvoiceForPayment(invoiceId, exceptionOccur);

            if (dtInvoice == null || dtInvoice.Rows.Count == 0)
            {
                ShowFeedback("Invoice not found.", "error");
                return;
            }

            DataRow row = dtInvoice.Rows[0];
            decimal totalAmount = Convert.ToDecimal(row["TotalAmount"]);
            string statusCheck = row["Status"].ToString();

            if (statusCheck == "Paid")
            {
                ShowFeedback("Invoice already paid.", "error");
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount))
            {
                ShowFeedback("Invalid amount.", "error");
                return;
            }

            if (amount != totalAmount)
            {
                ShowFeedback($"Amount must be R{totalAmount:F2}", "error");
                return;
            }

            // Save the payment
            int code = controller.CapturePayment(invoiceId, method, amount, paymentDate, exceptionOccur);

            if (code == 1)
            {
                ShowFeedback($"Payment of R{amount:F2} saved!", "success");
                ClearForm();
            }
            else if (code == -2)
            {
                ShowFeedback("Database error: " + exceptionOccur[0], "error");
            }
            else
            {
                ShowFeedback("Payment failed. Try again.", "error");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Invoices.aspx");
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

            if (type == "success")
            {
                lblFeedback.CssClass = "feedback-success";
            }
            else
            {
                lblFeedback.CssClass = "feedback-error";
            }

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
        }
    }
}