using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Update_Service_Request : System.Web.UI.Page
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

            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");            // Disable all previous dates by setting the minimum allowed date attribute


            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                //lblMessage.Text = "The value from session is: " + receivedValue;
                txtServiceID.Text = receivedValue;
            }
            if (Session["Invoice_Generating"] != null && (bool)Session["Invoice_Generating"] == true)
            {
                btnViewInvoice.Visible = true;  //When an invoice has been generated that means that the notification has also been sent
                LbtnNotification.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "FocusScript", "document.getElementById('" + btnViewInvoice.ClientID + "').focus();", true);
            }
            SetSelectedMenuItem();
            if (!IsPostBack)
            {
                string serviceID = Request.QueryString["serviceID"];

                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    txtServiceID.Text = serviceID.Trim();
                }

                LoadServiceStatus();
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

        protected void btnUpdate_Service_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            Controller controller = new Controller();

            string serviceID = txtServiceID.Text.Trim();

            // ============================================================
            // EXTRA SERVER-SIDE PROTECTION
            // ============================================================

            string requestedStatus = DropDownList_Status.SelectedValue;

            
            if (controller.GetServiceStatusByServiceID(serviceID).Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                if (!requestedStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Action blocked: This service has already been Completed. Only the details on this Update Service Request page can be accessed.";

                    string blockedScript = "document.getElementById('popupOverlay').classList.add('show-popup');";

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "CollectedServicePopup",
                        blockedScript,
                        true
                    );

                    return;
                }
            }
            if (controller.GetServiceStatusByServiceID(serviceID).Trim().Equals("Collected", StringComparison.OrdinalIgnoreCase))
            {
                if (!requestedStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Action blocked: This service has already been Collected. Only the details on this Update Service Request page can be accessed.";

                    string blockedScript = "document.getElementById('popupOverlay').classList.add('show-popup');";

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "CollectedServicePopup",
                        blockedScript,
                        true
                    );

                    return;
                }
            }

            string dateUpdated = txtDate.Text;
            string serviceStatus = DropDownList_Status.SelectedValue;
            string invoiceDate = DateTime.Today.ToString("yyyy-MM-dd");
            string timeUpdate = DateTime.Now.ToString("HH:mm:ss");
            string[] message = new string[1];

            Session["Invoice_Generating"] = false;
            btnViewInvoice.Visible = false;
            LbtnNotification.Visible = false;

            int code = controller.ProcessServiceStatusUpdate(serviceID, dateUpdated,timeUpdate,serviceStatus,invoiceDate,message);

            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            if (code == 1)
            {
                btnViewInvoice.Visible = true;
                LbtnNotification.Visible = true;
                Session["Invoice_Generating"] = true;

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "FocusScript",
                    "document.getElementById('" + btnViewInvoice.ClientID + "').focus();",
                    true);

                if (serviceStatus == "Collected")
                    lblMessage.Text = "Service successfully updated to Collected. Invoice and notification successfully generated.";
                else
                    lblMessage.Text = "Service successfully updated to Completed. Invoice and notification successfully generated.";
            }
            else if (code == 3)
            {
                btnViewInvoice.Visible = false;
                LbtnNotification.Visible = false;
                Session["Invoice_Generating"] = false;

                lblMessage.Text = "Status successfully updated to Collected. The existing invoice remains unchanged.";
            }
            else if (code == 2)
            {
                // Non-Completed/Collected status update
                lblMessage.Text = message.Length > 0 && !string.IsNullOrWhiteSpace(message[0]) ? message[0] : "Service status updated successfully.";
            }
            else if (code == 0)
            {
                // Prerequisite error: no database changes were made.
                lblMessage.Text = message[0];
            }
            else
            {
                // Transaction failed or was rolled back.
                lblMessage.Text = message[0];
            }

            LoadServiceStatus();
        }

        protected void btnViewInvoice_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Preview_Invoice.aspx");
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            string serviceID = Request.QueryString["serviceID"];

            if (!string.IsNullOrWhiteSpace(serviceID))
            {
                txtServiceID.Text = serviceID.Trim();
            }

            LoadServiceStatus();
            if (lblMessage.Text == "Status successfully updated to Collected. Invoice remains unchanged and the work on this service is finished." || lblMessage.Text == "Status successfully updated to Collected. The existing invoice remains unchanged.")
            {
                Response.Redirect("~/Pages/Admin/Services.aspx");
            }
            lblMessage.Text = "";
        }
        private void LoadServiceStatus()
        {
            string serviceID = txtServiceID.Text.Trim();
            Controller serviceController = new Controller();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                lblServiceStatus.Text = "Service Status: Unknown";
                lblServiceStatus.CssClass = "badge rounded-pill px-3 py-2 bg-secondary";
                return;
            }

            string status = serviceController.GetServiceStatusByServiceID(serviceID);

            if (string.IsNullOrWhiteSpace(status))
            {
                lblServiceStatus.Text = "Service Status: Unknown";
                lblServiceStatus.CssClass = "badge rounded-pill px-3 py-2 bg-secondary";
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