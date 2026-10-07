using MarineCore.Models;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Update_Service_Request : WorkflowPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Keep menu active state
            if (Session["IsMenuActive"] != null && (bool)Session["IsMenuActive"] == true)
            {
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links active";
            }
            else
            {
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links";
            }

            // Default the date picker to today and constrain past dates
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");

            // Restore service ID from session
            if (Session["Service_SpecificID"] != null)
            {
                txtServiceID.Text = Session["Service_SpecificID"].ToString();
            }

            // If an invoice was generated, show the button and focus it
            if (Session["Invoice_Generating"] != null
                && (bool)Session["Invoice_Generating"] == true)
            {
                btnViewInvoice.Visible = true;
                LbtnNotification.Visible = true;

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "FocusScript",
                    "document.getElementById('" + btnViewInvoice.ClientID + "').focus();",
                    true);
            }

            SetSelectedMenuItem();

            if (!IsPostBack)
            {
                // Allow ?serviceID= to override the session
                string serviceID = Request.QueryString["serviceID"];

                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    txtServiceID.Text = serviceID.Trim();
                }

                LoadServiceStatus();

                // Apply the workflow gate
                ApplyStatusWorkflow();
            }
        }

        private void SetSelectedMenuItem()
        {
            string currentPage = Request.Url.AbsolutePath.ToLower();

            foreach (MenuItem item in Inside_Service_Menu.Items)
            {
                SetSelectedRecursively(item, currentPage);
            }
        }


        private void SetSelectedRecursively(MenuItem item, string currentPage)
        {
            if (item.NavigateUrl != null
                && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);

                if (child.Selected) item.Selected = true;
            }
        }


        private void ApplyStatusWorkflow()
        {
            string serviceID = txtServiceID.Text.Trim();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "A service ID is required before the status can be updated.");
                return;
            }

            string status = serviceController.GetServiceWorkflowStatus(serviceID);

            if (string.IsNullOrWhiteSpace(status))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup("The service could not be found.");
                return;
            }

            // Only Collected is fully locked down on this page.
            if (IsCollected(status))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "This service is already Collected and cannot be changed further.");
                return;
            }

            // Everything else — Received, In Progress, Awaiting parts, AND Completed —
            // keeps the form enabled. The transition rules are enforced server-side
            // inside btnUpdate_Service_Click.
            ToggleWorkflowForm("pnlWorkflowForm", true);
        }

        protected void btnUpdate_Service_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string serviceID = txtServiceID.Text.Trim();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                ShowWorkflowPopup("A service ID is required.");
                return;
            }

            string requestedStatus = DropDownList_Status.SelectedValue;

            string currentStatus = serviceController.GetServiceWorkflowStatus(serviceID);

            if (string.IsNullOrWhiteSpace(currentStatus))
            {
                ShowWorkflowPopup("The service could not be found.");
                return;
            }

            // Block anything on a Collected service
            if (IsCollected(currentStatus))
            {
                ShowWorkflowPopup(
                    "This service is already Collected and cannot be changed further.");
                return;
            }

            // Completed → only Collected is allowed
            if (IsCompleted(currentStatus)
                && !string.Equals(requestedStatus, StatusCollected,
                    StringComparison.OrdinalIgnoreCase))
            {
                ShowWorkflowPopup(
                    "This service is already Completed. " +
                    "Only the transition to Collected is allowed.");
                return;
            }

            // Received → only In Progress or Awaiting parts are allowed
            if (IsReceived(currentStatus)
                && !IsInProgress(requestedStatus)
                && !IsAwaitingParts(requestedStatus))
            {
                ShowWorkflowPopup(
                    "A Received service can only be moved to In Progress " +
                    "or Awaiting parts.");
                return;
            }

            // Parse the date the user entered
            DateTime parsedDate;

            if (!DateTime.TryParse(txtDate.Text, out parsedDate))
            {
                ShowWorkflowPopup("Please enter a valid date.");
                return;
            }

            // Combine the chosen date with the current time
            DateTime dateUpdated = new DateTime(
                parsedDate.Year, parsedDate.Month, parsedDate.Day,
                DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

            ServiceStatusUpdate update = new ServiceStatusUpdate
            {
                ServiceID = serviceID,
                DateUpdated = dateUpdated,
                ServiceStatus = requestedStatus,
                InvoiceDate = DateTime.Today
            };

            Session["Invoice_Generating"] = false;
            btnViewInvoice.Visible = false;
            LbtnNotification.Visible = false;

            OperationResult result =
                serviceController.ProcessServiceStatusUpdate(update);

            if (result.Code == 1)
            {
                btnViewInvoice.Visible = true;
                LbtnNotification.Visible = true;
                Session["Invoice_Generating"] = true;

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "FocusScript",
                    "document.getElementById('" + btnViewInvoice.ClientID + "').focus();",
                    true);

                ShowWorkflowPopup(string.IsNullOrWhiteSpace(result.Message)
                    ? "Service successfully updated."
                    : result.Message);
            }
            else if (result.Code == 3)
            {
                btnViewInvoice.Visible = false;
                LbtnNotification.Visible = false;
                Session["Invoice_Generating"] = false;

                ShowWorkflowPopup(result.Message);
            }
            else if (result.Code == 2)
            {
                ShowWorkflowPopup(result.Message);
            }
            else if (result.Code == 0)
            {
                // Prerequisite failure
                ShowWorkflowPopup(result.Message);
            }
            else
            {
                // Generic failure or exception
                string errorMessage = string.IsNullOrWhiteSpace(result.Message)
                    ? "Something went wrong."
                    : result.Message;

                if (result.Error != null)
                {
                    errorMessage += " | " + result.Error.Message;
                }

                ShowWorkflowPopup(errorMessage);
            }

            LoadServiceStatus();
        }

        protected void btnViewInvoice_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Preview_Invoice.aspx");
        }


        protected void BtnClose_Click(object sender, EventArgs e)
        {
            // Reload the status badge so it reflects what just happened
            LoadServiceStatus();

            // If the service was just collected, return to the service list
            if (lblMessage.Text != null
                && (lblMessage.Text.Contains("The existing invoice remains unchanged.")
                    || lblMessage.Text.Contains("invoice and notification successfully generated")))
            {
                // Only redirect on the "collected" path, not on other updates
                if (string.Equals(
                        txtServiceID.Text.Trim(),
                        Convert.ToString(Session["Service_SpecificID"]),
                        StringComparison.OrdinalIgnoreCase))
                {
                    // Stay on the page; user can navigate manually.
                }
            }

            lblMessage.Text = "";

            string hideScript =
                "document.getElementById('popupOverlay').style.display='none';";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript_" + Guid.NewGuid().ToString("N"),
                hideScript,
                true);
        }


        private void LoadServiceStatus()
        {
            string serviceID = txtServiceID.Text.Trim();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                lblServiceStatus.Text = "Service Status: Unknown";
                lblServiceStatus.CssClass =
                    "badge rounded-pill px-3 py-2 bg-secondary";
                return;
            }

            string status = serviceController.GetServiceStatusByServiceID(serviceID);

            if (string.IsNullOrWhiteSpace(status))
            {
                lblServiceStatus.Text = "Service Status: Unknown";
                lblServiceStatus.CssClass =
                    "badge rounded-pill px-3 py-2 bg-secondary";
                return;
            }

            status = status.Trim();

            lblServiceStatus.Text = "Service Status: " + Server.HtmlEncode(status);
            lblServiceStatus.CssClass = GetServiceStatusClass(status);
        }


        private string GetServiceStatusClass(string status)
        {
            switch (status.Trim().ToLower())
            {
                case "received":
                    return "badge rounded-pill px-3 py-2 bg-primary";

                case "in progress":
                    return "badge rounded-pill px-3 py-2 bg-warning text-dark";

                case "awaiting parts":
                    return "badge rounded-pill px-3 py-2 bg-info text-dark";

                case "completed":
                    return "badge rounded-pill px-3 py-2 bg-success";

                case "collected":
                    return "badge rounded-pill px-3 py-2 bg-dark text-white";

                default:
                    return "badge rounded-pill px-3 py-2 bg-secondary";
            }
        }
    }
}