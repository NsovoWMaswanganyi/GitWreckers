using MarineCore.Models;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Capture_Notes : WorkflowPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Every single time the page loads, check our server memory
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

            string receivedValue = "0";

            if (Session["Service_SpecificID"] != null)
            {
                receivedValue = Session["Service_SpecificID"].ToString();
                txtServiceID.Text = receivedValue;
            }

            txtServiceDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtServiceDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");

            SetSelectedMenuItem();

            if (!IsPostBack)
            {
                serviceController.LoadPreviousServiceNotes(
                    receivedValue,
                    rptPreviousNotes,
                    pnlNoPreviousNotes);

                // Workflow guard
                ApplyServiceNoteWorkflow();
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
            if (item.Selectable
                && item.NavigateUrl != null
                && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);
            }
        }


        private void ApplyServiceNoteWorkflow()
        {
            string serviceID = txtServiceID.Text.Trim();

            // 1. Service ID required
            if (string.IsNullOrWhiteSpace(serviceID) || serviceID == "0")
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "A service ID is required before a service note can be captured.");
                return;
            }

            // 2. Not Completed / Collected
            if (GuardAgainstFinalisedService(serviceID, "pnlWorkflowForm"))
            {
                return;
            }

            // 3. Must be In Progress
            if (GuardRequiresInProgress(
                    serviceID,
                    "pnlWorkflowForm",
                    "The service status must be In Progress before a service note can be captured."))
            {
                return;
            }

            // 4. Docket required
            if (!serviceController.HasServiceDocket(serviceID))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "Create a service docket before capturing a service note.");
                return;
            }

            // 5. Parts required
            if (!serviceController.HasPartsRecorded(serviceID))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "Record the parts used for the service docket before capturing a service note.");
                return;
            }

            // All good
            ToggleWorkflowForm("pnlWorkflowForm", true);
        }


        protected void btnCapture_Service_Note_Click(object sender, EventArgs e)
        {
            // Server-side re-check — blocks crafted POSTs
            ApplyServiceNoteWorkflow();

            Panel pnl = FindControlRecursive(this, "pnlWorkflowForm") as Panel;

            if (pnl == null || !pnl.Enabled)
            {
                return;
            }

            string serviceID = txtServiceID.Text.Trim();

            DateTime parsedServiceDate;

            if (!DateTime.TryParse(txtServiceDate.Text, out parsedServiceDate))
            {
                ShowWorkflowPopup("Please enter a valid service date.");
                return;
            }

            ServiceNote note = new ServiceNote
            {
                serviceID = serviceID,
                serviceDate = parsedServiceDate,
                observations = txtObservations.Text,
                guideline = txtGuidelines.Text,
                workPerformed = txtWorkPerformed.Text
            };

            OperationResult result =
                serviceController.CaptureServiceNote(note);

            if (result.IsSuccess)
            {
                serviceController.LoadPreviousServiceNotes(
                    serviceID,
                    rptPreviousNotes,
                    pnlNoPreviousNotes);

                ShowWorkflowPopup(
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Service Note captured successfully"
                        : result.Message);
                return;
            }

            string errorMessage =
                string.IsNullOrWhiteSpace(result.Message)
                    ? "Something went wrong, service note not captured"
                    : result.Message;

            ShowWorkflowPopup(errorMessage);
        }

        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string hideScript =
                "document.getElementById('popupOverlay').style.display='none';";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript_" + Guid.NewGuid().ToString("N"),
                hideScript,
                true);
        }

        protected void rptPreviousNotes_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "ViewNote") return;

            string[] values = e.CommandArgument.ToString().Split('|');

            if (values.Length != 2) return;

            string noteCode = values[0].Trim();
            string serviceID = values[1].Trim();

            Response.Redirect(
                "View_Service_Note.aspx?noteCode=" +
                Server.UrlEncode(noteCode) +
                "&serviceID=" +
                Server.UrlEncode(serviceID));
        }
    }
}