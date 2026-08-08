using MarineCore.Models;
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
            if (!IsPostBack)
            {
                LoadOutstandingInvoices();
            }
        }

        private void LoadOutstandingInvoices()
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetOutstandingInvoices(exceptionOccur);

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

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchOutstandingInvoices(searchTerm, exceptionOccur);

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