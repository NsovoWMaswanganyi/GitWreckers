using MarineCore.Models;
using MarineCore.DataAccess;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class ExportInvoice : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SetSelectedMenuItem();

            if (!IsPostBack)
            {
                LoadInvoices();
            }
        }

        private void LoadInvoices()
        {
            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.GetAllInvoices(exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error loading invoices: {exceptionOccur[0]}');</script>");
                return;
            }

            gvExport.DataSource = dt;
            gvExport.DataBind();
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

        protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] =
                    Page.ClientScript.GetPostBackClientHyperlink(gvExport, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";

                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f0f0f0';";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='';";
            }
        }

        protected void gvExport_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvExport.SelectedRow != null)
            {
                string invoiceId = gvExport.SelectedRow.Cells[0].Text;
                Response.Redirect($"~/Pages/Admin/InvoiceDetails.aspx?id={invoiceId}&mode=export");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Value;

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadInvoices();
                return;
            }

            string[] exceptionOccur = new string[1];

            DataTable dt = InvoiceDataAccess.SearchInvoices(searchTerm, exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error searching: {exceptionOccur[0]}');</script>");
                return;
            }

            gvExport.DataSource = dt;
            gvExport.DataBind();

            if (dt.Rows.Count == 0)
            {
                gvExport.EmptyDataText = $"No results found for '{searchTerm}'.";
                gvExport.DataBind();
            }
        }
    }
}