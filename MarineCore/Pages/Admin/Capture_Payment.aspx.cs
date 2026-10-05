using MarineCore.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Capture_Payment : System.Web.UI.Page
    {
        private readonly ServiceController controller = new ServiceController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                string invoiceId = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(invoiceId))
                {
                    // Invoice ID passed from list — show form
                    pnlInvoiceList.Visible = false;
                    pnlPaymentForm.Visible = true;
                    txtInvoiceId.Text = invoiceId;
                    LoadInvoiceDetails(invoiceId);
                }
                else
                {
                    // No invoice ID — show outstanding invoices list
                    pnlInvoiceList.Visible = true;
                    pnlPaymentForm.Visible = false;
                    LoadOutstandingInvoices();
                }
            }
        }

        // ===== LOAD OUTSTANDING INVOICES =====
        private void LoadOutstandingInvoices()
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetOutstandingInvoices(exceptionOccur);

            if (dt == null)
            {
                ShowFeedback("Error loading invoices: " + exceptionOccur[0], "error");
                return;
            }

            gvOutstanding.DataSource = dt;
            gvOutstanding.DataBind();
        }

        protected void gvOutstanding_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] =
                    Page.ClientScript.GetPostBackClientHyperlink(gvOutstanding, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";

                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f0f0f0';";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='';";
            }
        }

        protected void gvOutstanding_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvOutstanding.SelectedRow != null)
            {
                string invoiceId = gvOutstanding.SelectedRow.Cells[0].Text;
                Response.Redirect($"~/Pages/Admin/Capture_Payment.aspx?id={invoiceId}");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Value.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadOutstandingInvoices();
                return;
            }

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchOutstandingInvoices(searchTerm, exceptionOccur);

            if (dt == null)
            {
                ShowFeedback("Error searching: " + exceptionOccur[0], "error");
                return;
            }

            gvOutstanding.DataSource = dt;
            gvOutstanding.DataBind();
        }

        // ===== LOAD INVOICE DETAILS (Pre-populate) =====
        private void LoadInvoiceDetails(string invoiceId)
        {
            ServiceController controller = new ServiceController();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetInvoiceForPayment(invoiceId, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowFeedback("Invoice not found.", "error");
                return;
            }

            DataRow row = dt.Rows[0];
            decimal totalAmount = Convert.ToDecimal(row["TotalAmount"]);
            string statusCheck = row["Status"].ToString();

            if (statusCheck == "Paid")
            {
                ShowFeedback("Invoice already paid.", "warning");
                txtAmount.Text = totalAmount.ToString("F2");
                btnSave.Enabled = false;
                return;
            }

            txtAmount.Text = totalAmount.ToString("F2");
            btnSave.Enabled = true;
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

            ServiceController controller = new ServiceController();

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

            int code = controller.UpdateInvoicePaymentStatus(invoiceId, "1", amount, method, exceptionOccur);

            if (code == 1)
            {
                ClearForm();
                ShowFeedback($"Payment of R{amount:F2} saved!", "success");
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

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Capture_Payment.aspx");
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
            else if (type == "warning")
            {
                lblFeedback.CssClass = "feedback-warning";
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
            lblFeedback.Visible = false;
            btnSave.Enabled = true;
        }
    }
}