using MarineCore.Models;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Open_Service_Docket : WorkflowPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Keep the menu active state from session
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

            // Restore the service ID
            string receivedValue = "";

            if (Session["Service_SpecificID"] != null)
            {
                receivedValue = Session["Service_SpecificID"].ToString().Trim();
                txtServiceID.Text = receivedValue;
            }

            SetSelectedMenuItem();

            if (!IsPostBack)
            {
                // Allow ?serviceID= to override the session value
                string serviceID = Request.QueryString["serviceID"];

                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    txtServiceID.Text = serviceID.Trim();
                }

                LoadPreviousDockets();

                SetDateFinishedConstraints();

                // Workflow guard
                ApplyDocketWorkflow();
            }
            else
            {
                // Re-apply date constraints on postback
                SetDateFinishedConstraints();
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

                if (child.Selected)
                {
                    item.Selected = true;
                }
            }
        }

        private void ApplyDocketWorkflow()
        {
            string serviceID = txtServiceID.Text.Trim();

            // 1. Service ID required
            if (string.IsNullOrWhiteSpace(serviceID) || serviceID == "0")
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "A service ID is required before a service docket can be created.");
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
                    "Update the service status to In Progress before creating a service docket."))
            {
                return;
            }

            // All good
            ToggleWorkflowForm("pnlWorkflowForm", true);
        }

        protected void Open_Docket_Service_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Server-side re-check — blocks crafted POSTs
            ApplyDocketWorkflow();

            Panel pnl = FindControlRecursive(this, "pnlWorkflowForm") as Panel;

            if (pnl == null || !pnl.Enabled)
            {
                return;
            }

            string serviceID = txtServiceID.Text.Trim();
            string dFinished = txtDateFinished.Text;
            string serviceType = DropDownListService.SelectedValue;

            if (serviceType == "Other")
                serviceType = txtOtherService.Text;

            string addProblem = txtAddProblems.Text;

            decimal servicePrice;

            if (!decimal.TryParse(txtServicePrice.Text, out servicePrice))
            {
                ShowWorkflowPopup("Please enter a valid number for the service price.");
                return;
            }

            string probSolved = txtProbSolved.Text;

            // Parse the finished date once
            DateTime parsedFinished;

            if (!DateTime.TryParseExact(
                    dFinished,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedFinished))
            {
                ShowWorkflowPopup("Please enter a valid finished date.");
                return;
            }

            // Compute total hours between today and the finished date
            int totalHours =
                (int)(parsedFinished.Date - DateTime.Today).TotalHours;

            // Build the docket object
            ServiceDocket docket = new ServiceDocket
            {
                serviceID = serviceID,
                problemEncountered = addProblem,
                problemSolved = probSolved,
                serviceTypePerformed = serviceType,
                servicePrice = servicePrice,
                dateFinished = parsedFinished
            };

            // Save it
            OperationResult result =
                serviceController.OpenServiceDocket(docket, totalHours);

            if (result.IsSuccess)
            {
                LoadPreviousDockets();
                ShowWorkflowPopup(
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Service docket created successfully"
                        : result.Message);
            }
            else
            {
                string errorMessage =
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Something went wrong, service docket not created"
                        : result.Message;

                ShowWorkflowPopup(errorMessage);
            }
        }

        protected void DropDownListService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownListService.SelectedValue == "Other")
            {
                txtOtherService.Visible = true;
                lblOtherService.Visible = true;
            }
            else
            {
                txtOtherService.Visible = false;
                lblOtherService.Visible = false;
                txtOtherService.Text = "";
            }
        }

        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadPreviousDockets();
            ClearDocketFields();

            string hideScript =
                "document.getElementById('popupOverlay').style.display='none';";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript_" + Guid.NewGuid().ToString("N"),
                hideScript,
                true);
        }


        private string CurrentServiceID
        {
            get
            {
                return ViewState["CurrentServiceID"] == null
                    ? ""
                    : ViewState["CurrentServiceID"].ToString();
            }
            set { ViewState["CurrentServiceID"] = value; }
        }


        private void LoadPreviousDockets()
        {
            string serviceID = CurrentServiceID;

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                serviceID = txtServiceID.Text.Trim();
                CurrentServiceID = serviceID;
            }

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                rptPreviousDockets.Visible = false;
                pnlNoPreviousDockets.Visible = true;
                return;
            }

            var docketTable = serviceController.GetDocketsByServiceID(serviceID);

            bool hasDockets = docketTable != null && docketTable.Rows.Count > 0;

            rptPreviousDockets.Visible = hasDockets;
            pnlNoPreviousDockets.Visible = !hasDockets;

            if (hasDockets)
            {
                rptPreviousDockets.DataSource = docketTable;
                rptPreviousDockets.DataBind();
            }
        }


        protected void rptPreviousDockets_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "ViewDocket") return;

            string docketCode =
                e.CommandArgument == null ? "" : e.CommandArgument.ToString().Trim();

            string serviceID = txtServiceID.Text.Trim();

            if (string.IsNullOrWhiteSpace(docketCode)
                || string.IsNullOrWhiteSpace(serviceID))
            {
                ShowWorkflowPopup(
                    "Could not open the docket. Docket ID: [" + docketCode +
                    "] | Service ID: [" + serviceID + "]");
                return;
            }

            Response.Redirect(
                "View_Service_Docket.aspx?docketID=" +
                Server.UrlEncode(docketCode) +
                "&serviceID=" +
                Server.UrlEncode(serviceID));
        }


        private void ClearDocketFields()
        {
            txtDateFinished.Text = "";
            DropDownListService.SelectedIndex = 0;
            txtOtherService.Text = "";
            txtOtherService.Visible = false;
            lblOtherService.Visible = false;
            txtServicePrice.Text = "";
            txtProbSolved.Text = "";
            txtAddProblems.Text = "";
        }


        private void SetDateFinishedConstraints()
        {
            string serviceID = txtServiceID.Text.Trim();
            if (string.IsNullOrWhiteSpace(serviceID)) return;

            DateTime? minDate =
                serviceController.GetMinDateForServiceUpdate(serviceID);

            if (!minDate.HasValue) return;

            string minDateStr = minDate.Value.ToString("yyyy-MM-dd");

            txtDateFinished.Attributes["min"] = minDateStr;

            if (!string.IsNullOrEmpty(txtDateFinished.Text))
            {
                DateTime currentValue;

                if (DateTime.TryParse(txtDateFinished.Text, out currentValue))
                {
                    if (currentValue < minDate.Value)
                    {
                        txtDateFinished.Text = minDateStr;
                    }
                }
            }
        }
    }
}