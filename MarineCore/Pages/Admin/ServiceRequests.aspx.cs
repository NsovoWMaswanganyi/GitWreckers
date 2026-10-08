using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class ServiceRequests : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlStatusFilter.SelectedValue = "Pending";
                LoadServiceRequests();
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServiceRequests();
        }

        private void LoadServiceRequests()
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            string status = ddlStatusFilter.SelectedValue;
            DataTable dt = controller.GetAllServiceRequests(status, exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error loading requests: {exceptionOccur[0]}');</script>");
                return;
            }

            gvRequests.DataSource = dt;
            gvRequests.DataBind();
        }

        protected void gvRequests_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] =
                    Page.ClientScript.GetPostBackClientHyperlink(gvRequests, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";

                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f0f0f0';";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='';";
            }
        }

        protected void gvRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvRequests.SelectedRow != null)
            {
                string requestId = gvRequests.SelectedRow.Cells[0].Text;
                Response.Redirect($"~/Pages/Admin/ReviewServiceRequest.aspx?id={requestId}");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Value;

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadServiceRequests();
                return;
            }

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchAllServiceRequests(searchTerm, exceptionOccur);

            if (dt == null)
            {
                Response.Write($"<script>alert('Error searching: {exceptionOccur[0]}');</script>");
                return;
            }

            gvRequests.DataSource = dt;
            gvRequests.DataBind();
        }
    }
}