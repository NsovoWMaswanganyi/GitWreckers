using MarineCore.Models;
using MarineCore.DataAccess;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class OutstandingInvoices : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SetSelectedMenuItem();
            if (!IsPostBack)
            {
                LoadOutstandingInvoices();
            }
        }

        private void LoadOutstandingInvoices()
        {
            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.GetOutstandingInvoices(exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error loading invoices: {exceptionOccur[0]}');</script>");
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

        protected void gvOutstanding_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvOutstanding.SelectedRow != null)
            {
                string invoiceId = gvOutstanding.SelectedRow.Cells[0].Text;
                Response.Redirect($"~/Pages/Admin/InvoiceDetails.aspx?id={invoiceId}");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Value;

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadOutstandingInvoices();
                return;
            }

            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.SearchOutstandingInvoices(searchTerm, exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error searching: {exceptionOccur[0]}');</script>");
                return;
            }

            gvOutstanding.DataSource = dt;
            gvOutstanding.DataBind();

            if (dt.Rows.Count == 0)
            {
                gvOutstanding.EmptyDataText = $"No results found for '{searchTerm}'.";
                gvOutstanding.DataBind();
            }
        }
    }
}