using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class MakePayment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOutstandingInvoices();
            }
        }

        /// <summary>
        /// Basic Success Scenario step 1: system displays the customer's outstanding
        /// (unpaid) invoices.
        /// </summary>
        private void LoadOutstandingInvoices()
        {
            int customerId = GetCurrentCustomerId();

            var invoices = InvoiceDataAccess.GetOutstandingInvoicesByCustomer(customerId);

            if (invoices == null || invoices.Count == 0)
            {
                pnlNoInvoices.Visible = true;
                rptInvoices.Visible = false;
            }
            else
            {
                pnlNoInvoices.Visible = false;
                rptInvoices.Visible = true;
                rptInvoices.DataSource = invoices;
                rptInvoices.DataBind();
            }

            pnlList.Visible = true;
            pnlPaymentForm.Visible = false;
            pnlConfirmation.Visible = false;
        }

        /// <summary>
        /// Step 2: customer selects a specific invoice from the list.
        /// </summary>
        protected void rptInvoices_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "PayNow")
            {
                int invoiceId = Convert.ToInt32(e.CommandArgument);
                ShowPaymentForm(invoiceId);
            }
        }

        /// <summary>
        /// Step 3: system displays the payment form for the chosen invoice.
        /// </summary>
        private void ShowPaymentForm(int invoiceId)
        {
            int customerId = GetCurrentCustomerId();
            Invoice invoice = InvoiceDataAccess.GetInvoiceById(invoiceId);

            // Guard against a tampered invoiceId (e.g. someone editing the querystring/
            // postback data to point at another customer's invoice, or an invoice
            // that's already been paid since the list was loaded).
            if (invoice == null || invoice.CustomerID != customerId || invoice.IsPayed)
            {
                LoadOutstandingInvoices();
                return;
            }

            hfInvoiceId.Value = invoice.InvoiceID.ToString();
            litInvoiceRef.Text = invoice.JobNumberReference;
            litEftReference.Text = invoice.JobNumberReference;
            litInvoiceDate.Text = invoice.InvoiceDate.ToString("dd MMM yyyy");
            litSubTotal.Text = invoice.SubTotal.ToString("0.00");
            litVat.Text = invoice.VAT.ToString("0.00");
            litTotalAmount.Text = invoice.TotalAmount.ToString("0.00");

            rblMethod.ClearSelection();
            txtCardName.Text = string.Empty;
            txtCardNumber.Text = string.Empty;
            txtCardExpiry.Text = string.Empty;
            txtCardCvv.Text = string.Empty;
            lblFormError.Visible = false;

            pnlList.Visible = false;
            pnlPaymentForm.Visible = true;
            pnlConfirmation.Visible = false;
        }

        /// <summary>
        /// Steps 4-6: customer confirms payment method, system records the full
        /// payment and updates the invoice status.
        /// </summary>
        protected void btnPay_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int invoiceId = Convert.ToInt32(hfInvoiceId.Value);
            int customerId = GetCurrentCustomerId();

            // Re-check ownership and paid status server-side before writing anything -
            // never trust that the page state hasn't been tampered with between
            // showing the form and the postback.
            Invoice invoice = InvoiceDataAccess.GetInvoiceById(invoiceId);
            if (invoice == null || invoice.CustomerID != customerId)
            {
                LoadOutstandingInvoices();
                return;
            }

            if (invoice.IsPayed)
            {
                lblFormError.Text = "This invoice has already been paid.";
                lblFormError.Visible = true;
                return;
            }

            string method = rblMethod.SelectedValue;
            if (method != "Card" && method != "EFT")
            {
                lblFormError.Text = "Please select Card or EFT.";
                lblFormError.Visible = true;
                return;
            }

            if (method == "Card" && MissingCardDetails())
            {
                lblFormError.Text = "Please enter the card details before paying.";
                lblFormError.Visible = true;
                return;
            }

            bool success = InvoiceDataAccess.RecordFullPayment(invoiceId, method);

            if (!success)
            {
                // Only realistically happens if someone else paid it in the moment
                // between the check above and this update - rare, but handled cleanly.
                lblFormError.Text = "This invoice has already been paid.";
                lblFormError.Visible = true;
                return;
            }

            litConfirmationMessage.Text =
                "Payment of R" + invoice.TotalAmount.ToString("0.00") +
                " (" + method + ") for invoice " + invoice.JobNumberReference +
                " was successful. Thank you!";

            pnlPaymentForm.Visible = false;
            pnlConfirmation.Visible = true;
        }

        private bool MissingCardDetails()
        {
            return string.IsNullOrWhiteSpace(txtCardName.Text)
                || string.IsNullOrWhiteSpace(txtCardNumber.Text)
                || string.IsNullOrWhiteSpace(txtCardExpiry.Text)
                || string.IsNullOrWhiteSpace(txtCardCvv.Text);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LoadOutstandingInvoices();
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            LoadOutstandingInvoices();
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null &&
                int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }
    }
}
