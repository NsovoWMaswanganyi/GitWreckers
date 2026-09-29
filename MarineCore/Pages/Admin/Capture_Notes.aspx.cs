using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Capture_Notes : System.Web.UI.Page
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
            string receivedValue = "0";
            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                receivedValue = Session["Service_SpecificID"].ToString();
                txtServiceID.Text = receivedValue;
                //lblMessage.Text = "The value from session is: " + receivedValue;
            }
            txtServiceDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            //Disable all previous dates by setting the minimum allowed date attribute
            txtServiceDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
            SetSelectedMenuItem();
            if (!IsPostBack)
            {
                Controller controller = new Controller();
                controller.LoadPreviousServiceNotes(receivedValue, rptPreviousNotes, pnlNoPreviousNotes);
                if (!string.IsNullOrWhiteSpace(receivedValue) && receivedValue != "0")
                {
                    if (controller.GetServiceStatusByServiceID(receivedValue).Trim().Equals("Collected", StringComparison.OrdinalIgnoreCase) || controller.GetServiceStatusByServiceID(receivedValue).Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        BlockCollectedAndCompletedService();
                    }
                }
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
            // Only set Selected on selectable items that match current page
            if (item.Selectable && item.NavigateUrl != null && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            // Check all child items
            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);
            }
        }

        protected void btnCapture_Service_Note_Click(object sender, EventArgs e)
        {
            string serviceID = txtServiceID.Text;
            string serviceNoteDate = txtServiceDate.Text;
            string observations = txtObservations.Text;
            string guidelines = txtGuidelines.Text;
            string workPerformed = txtWorkPerformed.Text;
            string[] exceptionOccur = new string[1];

            Controller controller = new Controller();
            int code=controller.Capture_Service_Note(serviceID,serviceNoteDate,observations,guidelines,workPerformed,exceptionOccur);
            // 2. Inject JavaScript to show the popup after the postback completes
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);
            if (code == 1)
            {
                lblMessage.Text = "Service Note captured succesfully";
               
            }
                
            else if (code == -1)
            {
                lblMessage.Text = "Something went wrong, service note not captured";
                
               
            }

            else
            {
                lblMessage.Text = "Something went wrong: " + exceptionOccur[0];

            }
                
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        protected void rptPreviousNotes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewNote")
            {
                string[] values = e.CommandArgument.ToString().Split('|');

                if (values.Length != 2)
                {
                    return;
                }

                string noteCode = values[0].Trim();
                string serviceID = values[1].Trim();

                Response.Redirect(
                    "View_Service_Note.aspx?noteCode=" +
                    Server.UrlEncode(noteCode) +
                    "&serviceID=" +
                    Server.UrlEncode(serviceID)
                );
            }
        }
        
        private void BlockCollectedAndCompletedService()
        {
            txtServiceID.Enabled = false;
            txtServiceDate.Enabled = false;
            txtObservations.Enabled = false;
            txtGuidelines.Enabled = false;
            txtWorkPerformed.Enabled = false;
            btnCapture_Service_Note.Enabled = false;

            lblMessage.Text = "Action blocked: This service has already been Collected or Completed. Service Notes can no longer be captured.";

            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "CollectedServicePopup",
                script,
                true
            );
        }




    }
}