using MarineCore.Models;
using MarineCore.DataAccess;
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
            SetSelectedMenuItem();

            if (!IsPostBack)
            {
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
            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.GetOutstandingInvoices(exceptionOccur);

            if (dt == null)
            {
                ShowFeedback("Error loading invoices: " + exceptionOccur[0], "error");
                return;
            }

            gvOutstanding.DataSource = dt;
            gvOutstanding.DataBind();
        }

        private void SetSelectedMenuItem()
        {
            string current = Request.Url.AbsolutePath.ToLower();

            foreach (MenuItem item in PaymentSubMenu.Items)
            {
                if (item.NavigateUrl != null &&
                    current.Contains(item.NavigateUrl.Substring(item.NavigateUrl.LastIndexOf('/') + 1)
                        .Replace(".aspx", "").ToLower()))
                {
                    item.Selected = true;
                    break;
                }
            }
        }

        protected void gvOutstanding_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvOutstanding, "Select$" + e.Row.RowIndex);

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

            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.SearchOutstandingInvoices(searchTerm, exceptionOccur);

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

            DataTable dt = PaymentDataAccess.GetInvoiceForPayment(invoiceId, out result);

            if (!result.IsSuccess)
            {
                ShowFeedback(string.IsNullOrWhiteSpace(result.Message) ? "Error loading invoice." : result.Message, "error");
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

            int invoiceId;

            if (!int.TryParse(invoiceIdText, out invoiceId))
            {
                ShowFeedback("The invoice ID is invalid.", "error");
                return;
            }

            OperationResult fetchResult;

            DataTable dtInvoice = PaymentDataAccess.GetInvoiceForPayment(invoiceIdText, out fetchResult);

            if (!fetchResult.IsSuccess)
            {
                ShowFeedback(string.IsNullOrWhiteSpace(fetchResult.Message) ? "Error loading invoice." : fetchResult.Message, "error");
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

            decimal amount;

            if (!decimal.TryParse(amountText, out amount))
            {
                ShowFeedback("Invalid amount.", "error");
                return;
            }

            if (amount != totalAmount)
            {
                ShowFeedback($"Amount must be R{totalAmount:F2}", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(method))
            {
                ShowFeedback("Please select a payment method.", "error");
                return;
            }

            InvoicePayment payment = new InvoicePayment
            {
                InvoiceID = invoiceId,
                IsPayed = true,
                Amount = amount,
                Method = method
            };

            OperationResult saveResult = PaymentDataAccess.UpdateInvoicePaymentStatus(payment);

            if (saveResult.IsSuccess)
            {
                ClearForm();
                ShowFeedback($"Payment of R{amount:F2} saved!", "success");
                return;
            }

            string errorMessage = string.IsNullOrWhiteSpace(saveResult.Message) ? "Payment failed. Try again." : saveResult.Message;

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
            lblFeedback.Visible = false;
            btnSave.Enabled = true;
        }
    }
}