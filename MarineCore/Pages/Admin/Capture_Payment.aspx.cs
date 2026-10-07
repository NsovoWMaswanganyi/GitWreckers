using MarineCore.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Capture_Payment : System.Web.UI.Page
    {
        private readonly ServiceController serviceController = new ServiceController();


        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                string invoiceId = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(invoiceId))
                {
                    pnlInvoiceList.Visible = false;
                    pnlPaymentForm.Visible = true;
                    txtInvoiceId.Text = invoiceId;
                    LoadInvoiceDetails(invoiceId);
                }
                else
                {
                    pnlInvoiceList.Visible = true;
                    pnlPaymentForm.Visible = false;
                    LoadOutstandingInvoices();
                }
            }
        }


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
                    Page.ClientScript.GetPostBackClientHyperlink(
                        gvOutstanding, "Select$" + e.Row.RowIndex);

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
                Response.Redirect(
                    $"~/Pages/Admin/Capture_Payment.aspx?id={invoiceId}");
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

            DataTable dt = controller.SearchOutstandingInvoices(
                searchTerm, exceptionOccur);

            if (dt == null)
            {
                ShowFeedback("Error searching: " + exceptionOccur[0], "error");
                return;
            }

            gvOutstanding.DataSource = dt;
            gvOutstanding.DataBind();
        }


        
        private void LoadInvoiceDetails(string invoiceId)
        {
            OperationResult result;

            DataTable dt = serviceController.GetInvoiceForPayment(
                invoiceId, out result);

            if (!result.IsSuccess)
            {
                ShowFeedback(
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Error loading invoice."
                        : result.Message,
                    "error");
                return;
            }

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
            if (!Page.IsValid) return;

            string invoiceIdText = txtInvoiceId.Text.Trim();
            string method = GetSelectedPaymentMethod();
            string amountText = txtAmount.Text.Trim();

            // ---- Parse the invoice ID to int ----
            int invoiceId;

            if (!int.TryParse(invoiceIdText, out invoiceId))
            {
                ShowFeedback("The invoice ID is invalid.", "error");
                return;
            }

            // ---- Re-fetch the invoice to validate against current DB state ----
            OperationResult fetchResult;

            DataTable dtInvoice = serviceController.GetInvoiceForPayment(
                invoiceIdText, out fetchResult);

            if (!fetchResult.IsSuccess)
            {
                ShowFeedback(
                    string.IsNullOrWhiteSpace(fetchResult.Message)
                        ? "Error loading invoice."
                        : fetchResult.Message,
                    "error");
                return;
            }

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

            // ---- Validate the amount ----
            decimal amount;

            if (!decimal.TryParse(amountText, out amount))
            {
                ShowFeedback("Invalid amount.", "error");
                return;
            }

            if (amount != totalAmount)
            {
                ShowFeedback(
                    $"Amount must be R{totalAmount:F2}", "error");
                return;
            }

            // ---- Validate the payment method ----
            if (string.IsNullOrWhiteSpace(method))
            {
                ShowFeedback("Please select a payment method.", "error");
                return;
            }

            // ---- Build the payment object ----
            InvoicePayment payment = new InvoicePayment
            {
                InvoiceID = invoiceId,
                IsPayed = true,
                Amount = amount,
                Method = method
            };

            // ---- Save ----
            OperationResult saveResult =
                serviceController.UpdateInvoicePaymentStatus(payment);

            if (saveResult.IsSuccess)
            {
                ClearForm();
                ShowFeedback(
                    $"Payment of R{amount:F2} saved!", "success");
                return;
            }

            string errorMessage = string.IsNullOrWhiteSpace(saveResult.Message)
                ? "Payment failed. Try again."
                : saveResult.Message;

            if (saveResult.Error != null)
            {
                errorMessage += " | " + saveResult.Error.Message;
            }

            ShowFeedback(errorMessage, "error");
        }


        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Capture_Payment.aspx");
        }


        private string GetSelectedPaymentMethod()
        {
            if (rbCard.Checked) return "Card";
            if (rbEFT.Checked) return "EFT";
            if (rbCash.Checked) return "Cash";
            return string.Empty;
        }


        private void ShowFeedback(string message, string type)
        {
            lblFeedback.Text = message;

            switch (type)
            {
                case "success":
                    lblFeedback.CssClass = "feedback-success";
                    break;

                case "warning":
                    lblFeedback.CssClass = "feedback-warning";
                    break;

                default:
                    lblFeedback.CssClass = "feedback-error";
                    break;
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