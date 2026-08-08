using MarineCore.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Invoices : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadInvoices();
            }
        }

        private void LoadInvoices()
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetAllInvoices(exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error loading invoices: {exceptionOccur[0]}');</script>");
                return;
            }

            gvInvoices.DataSource = dt;
            gvInvoices.DataBind();
        }

        protected void gvInvoices_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] =
                    Page.ClientScript.GetPostBackClientHyperlink(gvInvoices, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";

                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f0f0f0';";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='';";
            }
        }

        protected void gvInvoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvInvoices.SelectedRow != null)
            {
                string invoiceId = gvInvoices.SelectedRow.Cells[0].Text;
                Response.Redirect($"~/Pages/Admin/InvoiceDetails.aspx?id={invoiceId}");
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

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchInvoices(searchTerm, exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error searching: {exceptionOccur[0]}');</script>");
                return;
            }

            gvInvoices.DataSource = dt;
            gvInvoices.DataBind();

            if (dt.Rows.Count == 0)
            {
                gvInvoices.EmptyDataText = $"No results found for '{searchTerm}'.";
                gvInvoices.DataBind();
            }
        }
    }
}