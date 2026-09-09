using MarineCore.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Open_Service_Docket : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            // Every single time the page loads, check our server memory
            if (Session["IsMenuActive"] != null && (bool)Session["IsMenuActive"] == true)
            {
                // Keep it active!
                Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links active";

            }
            else
            {
                // Keep it normal
                Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links";
            }
            string receivedValue;
            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                receivedValue= Session["Service_SpecificID"].ToString();
                txtServiceID.Text = receivedValue;
            }
            SetSelectedMenuItem();
            if (!IsPostBack)
            {
                Controller controller = new Controller();
                /*string serviceID = Request.QueryString["serviceID"];

                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    CurrentServiceID = receivedValue;//serviceID.Trim();
                    txtServiceID.Text = CurrentServiceID;
                }
                else if (!string.IsNullOrWhiteSpace(txtServiceID.Text))
                {
                    CurrentServiceID = txtServiceID.Text.Trim();
                }*/
                string serviceID = Request.QueryString["serviceID"];
                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    txtServiceID.Text = serviceID.Trim();
                }
                LoadPreviousDockets();


                if (Session["Service_SpecificID"] != null)
                {
                    receivedValue = Session["Service_SpecificID"].ToString();
                    //txtServiceID.Text = receivedValue;
                    
                    if (!string.IsNullOrWhiteSpace(receivedValue))
                    {
                        if (controller.GetServiceStatusByServiceID(receivedValue).Trim().Equals("Collected", StringComparison.OrdinalIgnoreCase) || controller.GetServiceStatusByServiceID(receivedValue).Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase))
                        {
                            BlockCollectedAndCompletedService();

                        }
                    }

                }
                SetDateFinishedConstraints(); 
            }
            else
            {
                // On postback, re-apply constraints in case needed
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
            if (item.NavigateUrl != null && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);

                // Keep parent selected when child is active
                if (child.Selected)
                {
                    item.Selected = true;
                }
            }
        }
        protected void Open_Docket_Service_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // 2. Inject JavaScript to show the popup after the postback completes
                string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
                ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

                string serviceID = txtServiceID.Text;
                string dFinished = txtDateFinished.Text;
                string serviceType = DropDownListService.SelectedValue;
                if (serviceType == "Other")
                    serviceType = txtOtherService.Text;
                string addProblem = txtAddProblems.Text;
                decimal servicePrice;
                // 1. Convert the text to a decimal safely
                if (!decimal.TryParse(txtServicePrice.Text, out servicePrice))
                {
                    // Stops the process if the text isn't a valid number at all (e.g. blank)
                    lblMessage.Text = "Please enter a valid number.";
                    return;
                }

                
                string probSolved = txtProbSolved.Text;
                string start_date = DateTime.Today.ToString("yyyy-MM-dd");
                TimeSpan totalTime = DateTime.ParseExact(dFinished, "yyyy-MM-dd", CultureInfo.InvariantCulture) - DateTime.ParseExact(start_date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                int total_hours = (int)totalTime.TotalHours;

                Controller controller = new Controller();
                int code = controller.Open_service_docket(serviceID, addProblem, start_date, serviceType, servicePrice, probSolved, dFinished, total_hours);
                if (code == 1)
                    lblMessage.Text = "Service docket created succesfully";
                else
                    lblMessage.Text = "Something went wrong, service docket not created";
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
            // Hide the popup
            string hideScript = "document.getElementById('popupOverlay').classList.remove('show-popup');";
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript",
                hideScript,
                true
            );
        }
        private string CurrentServiceID
        {
            get
            {
                if (ViewState["CurrentServiceID"] != null)
                {
                    return ViewState["CurrentServiceID"].ToString();
                }

                return "";
            }
            set
            {
                ViewState["CurrentServiceID"] = value;
            }
        }
        private void LoadPreviousDockets()
        {
            Controller serviceDocketController = new Controller();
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

            DataTable docketTable = serviceDocketController.GetDocketsByServiceID(serviceID);

            bool hasDockets = docketTable != null && docketTable.Rows.Count > 0;

            rptPreviousDockets.Visible = hasDockets;
            pnlNoPreviousDockets.Visible = !hasDockets;

            if (hasDockets)
            {
                rptPreviousDockets.DataSource = docketTable;
                rptPreviousDockets.DataBind();
            }
        }


        protected void rptPreviousDockets_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "ViewDocket")
            {
                return;
            }

            string docketCode = e.CommandArgument == null ? "" : e.CommandArgument.ToString().Trim();
            string serviceID = txtServiceID.Text.Trim();

            if (string.IsNullOrWhiteSpace(docketCode) || string.IsNullOrWhiteSpace(serviceID))
            {
                lblMessage.Text = "Could not open the docket. Docket ID: [" + docketCode + "] | Service ID: [" + serviceID + "]";
                return;
            }

            Response.Redirect("View_Service_Docket.aspx?docketID=" + Server.UrlEncode(docketCode) + "&serviceID=" + Server.UrlEncode(serviceID));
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
        private void BlockCollectedAndCompletedService()
        {
            txtServiceID.Enabled = false;
            txtDateFinished.Enabled = false;
            DropDownListService.Enabled = false;
            txtOtherService.Enabled = false;
            txtServicePrice.Enabled = false;
            txtProbSolved.Enabled = false;
            txtAddProblems.Enabled = false;
            btnOpenDocket.Enabled = false;

            lblMessage.Text = "Action blocked: This service has already been Collected or Completed. A Service Docket can no longer be opened.";

            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "CollectedServicePopup",
                script,
                true
            );
        }
        private void SetDateFinishedConstraints()
        {
            string serviceID = txtServiceID.Text.Trim();
            if (string.IsNullOrWhiteSpace(serviceID))
                return;

            Controller controller = new Controller();
            DateTime? minDate = controller.GetMinDateForServiceUpdate(serviceID);

            if (!minDate.HasValue)
                return; // no constraint if we can't determine a date

            // Format as yyyy-MM-dd for HTML5 date input
            string minDateStr = minDate.Value.ToString("yyyy-MM-dd");

            // Set the min attribute on txtDateFinished
            txtDateFinished.Attributes["min"] = minDateStr;

            // Optionally, also set a max (e.g., today) if you want:
            // txtDateFinished.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");

            // Optionally, if the current text is before the min, adjust it:
            if (!string.IsNullOrEmpty(txtDateFinished.Text))
            {
                if (DateTime.TryParse(txtDateFinished.Text, out DateTime currentValue))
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