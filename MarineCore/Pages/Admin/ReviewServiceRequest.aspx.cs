using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using MarineCore.Models;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class ReviewServiceRequest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string requestId = Request.QueryString["id"];

                if (string.IsNullOrEmpty(requestId))
                {
                    Response.Redirect("~/Pages/Admin/ServiceRequests.aspx");
                    return;
                }

                LoadRequestDetails(requestId);
            }
        }

        private void LoadRequestDetails(string requestId)
        {
            string[] exceptionOccur = new string[1];

            DataTable dt = ServiceRequestDataAccess.GetServiceRequestDetails(requestId, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Request not found or an error occurred.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            DataRow row = dt.Rows[0];

            lblRequestID.Text = row["RequestID"].ToString();
            lblCustomer.Text = row["Customer"].ToString();
            lblEmail.Text = row["EmailAddress"].ToString();
            lblPhone.Text = row["Phone"].ToString();
            lblAddress.Text = row["Address"].ToString();
            lblEngineModel.Text = row["EngineModel"].ToString();
            lblSerialNo.Text = row["SerialNo"].ToString();
            lblHorsepower.Text = row["Horsepower"].ToString();
            lblFuelType.Text = row["FuelType"].ToString();
            lblYear.Text = row["Year"].ToString();
            lblDescription.Text = row["Description"].ToString();

            string status = row["Status"].ToString();

            if (status == "Pending")
            {
                btnAccept.Enabled = true;
                btnDecline.Enabled = true;
                txtReason.Enabled = true;
                lblStatusMessage.Text = "This request is pending review.";
                lblStatusMessage.CssClass = "text-warning";
            }
            else
            {
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;
                lblStatusMessage.Text = $"This request has been {status.ToLower()}.";
                lblStatusMessage.CssClass = status == "Accepted" ? "text-success" : "text-danger";
            }
        }

        protected void btnAccept_Click(object sender, EventArgs e)
        {
            string requestId = Request.QueryString["id"];

            if (string.IsNullOrEmpty(requestId))
            {
                Response.Redirect("~/Pages/Admin/ServiceRequests.aspx");
                return;
            }

            if (ViewState["ActionTaken"] != null)
            {
                string prevMsg = ViewState["ActionMessage"].ToString();
                string prevClass = ViewState["ActionClass"].ToString();
                lblMessage.Text = prevMsg;
                lblMessage.CssClass = prevClass;
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;
                return;
            }

            string[] exceptionOccur = new string[1];

            DataTable dt = ServiceRequestDataAccess.GetServiceRequestDetails(requestId, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Request not found.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            string currentStatus = dt.Rows[0]["Status"].ToString();

            if (currentStatus != "Pending")
            {
                lblMessage.Text = $"This request has already been {currentStatus.ToLower()}.";
                lblMessage.CssClass = "alert alert-warning";
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;
                return;
            }

            int result = ServiceRequestDataAccess.AcceptServiceRequest(requestId, txtReason.Text, exceptionOccur);

            if (result == 1)
            {
                string msg = $"Service request {requestId} has been ACCEPTED successfully!";
                string cls = "alert alert-success";

                lblMessage.Text = msg;
                lblMessage.CssClass = cls;
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;

                ViewState["ActionTaken"] = true;
                ViewState["ActionMessage"] = msg;
                ViewState["ActionClass"] = cls;
            }
            else if (result == -2)
            {
                lblMessage.Text = "Database error: " + exceptionOccur[0];
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
            else
            {
                lblMessage.Text = "Failed to accept request. Please try again.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
        }

        protected void btnDecline_Click(object sender, EventArgs e)
        {
            string requestId = Request.QueryString["id"];

            if (string.IsNullOrEmpty(requestId))
            {
                Response.Redirect("~/Pages/Admin/ServiceRequests.aspx");
                return;
            }

            if (ViewState["ActionTaken"] != null)
            {
                string prevMsg = ViewState["ActionMessage"].ToString();
                string prevClass = ViewState["ActionClass"].ToString();
                lblMessage.Text = prevMsg;
                lblMessage.CssClass = prevClass;
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;
                return;
            }

            string[] exceptionOccur = new string[1];

            DataTable dt = ServiceRequestDataAccess.GetServiceRequestDetails(requestId, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Request not found.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            string currentStatus = dt.Rows[0]["Status"].ToString();

            if (currentStatus != "Pending")
            {
                lblMessage.Text = $"This request has already been {currentStatus.ToLower()}.";
                lblMessage.CssClass = "alert alert-warning";
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;
                return;
            }

            int result = ServiceRequestDataAccess.DeclineServiceRequest(requestId, txtReason.Text, exceptionOccur);

            if (result == 1)
            {
                string msg = $"Service request {requestId} has been DECLINED.";
                string cls = "alert alert-warning";

                lblMessage.Text = msg;
                lblMessage.CssClass = cls;
                lblMessage.Visible = true;
                btnAccept.Enabled = false;
                btnDecline.Enabled = false;
                txtReason.Enabled = false;

                ViewState["ActionTaken"] = true;
                ViewState["ActionMessage"] = msg;
                ViewState["ActionClass"] = cls;
            }
            else if (result == -2)
            {
                lblMessage.Text = "Database error: " + exceptionOccur[0];
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
            else
            {
                lblMessage.Text = "Failed to decline request. Please try again.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
        }
    }
}