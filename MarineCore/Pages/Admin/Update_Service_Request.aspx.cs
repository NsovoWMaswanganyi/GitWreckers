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

            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                //lblMessage.Text = "The value from session is: " + receivedValue;
                txtServiceID.Text = receivedValue;
            }
            if (Session["Invoice_Generating"] !=null && (bool)Session["Invoice_Generating"] == true)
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
            if (Page.IsValid)
            {
                string serviceID = txtServiceID.Text;
                string dateUpdated = txtDate.Text;
                string service_status = DropDownList_Status.SelectedValue;
                string invoiceDate = DateTime.Today.ToString("yyyy-MM-dd");

                string time_update = DateTime.Now.ToString("HH:mm:ss");
                string[] exception_case = new string[1];

                Session["Invoice_Generating"] = false;
                btnViewInvoice.Visible = false;
                LbtnNotification.Visible = false;

                Controller controller = new Controller();
                int flag = controller.Check_Completion_Status(serviceID, exception_case);

                // 2. Inject JavaScript to show the popup after the postback completes
                string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
                ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

                // =========================================================================
                // CURRENT DB STATE: COMPLETED & INVOICE EXISTS (Flag 1)
                // =========================================================================
                if (flag == 1)
                {
                    if (service_status == "Completed")
                    {
                        lblMessage.Text = "The status of the service is already completed and invoice already exists.";
                    }
                    else if (service_status == "Collected")
                    {
                        UpdateServiceStatus(serviceID, dateUpdated, time_update, service_status+"d", invoiceDate, exception_case);//sabotage the service status intentional so that this can only update the status and not generate an invoice
                        lblMessage.Text = "Status successfully updated to Collected. Invoice remains unchanged and the work on this service is finished.";
                       

                    }
                    else
                    {
                        lblMessage.Text = "Action Blocked: Once a service is Completed, it can only be updated to Collected because an invoice already exists.";
                    }
                }

                // =========================================================================
                // CURRENT DB STATE: COLLECTED & INVOICE EXISTS (Flag 2)
                // =========================================================================
                else if (flag == 2)
                {
                    if (service_status == "Collected")
                    {
                        lblMessage.Text = "The service is already collected and the invoice already exists.";
                    }
                    else
                    {
                        lblMessage.Text = "Action Blocked: This service has already been Collected. It can no longer be changed to any other status.";
                    }
                }

                // =========================================================================
                // CURRENT DB STATE: COLLECTED BUT NO INVOICE EXISTS (Flag 4)
                // =========================================================================
                else if (flag == 4)
                {
                    if (service_status == "Collected")
                    {
                        UpdateServiceStatus(serviceID, dateUpdated, time_update, service_status, invoiceDate, exception_case);

                        int notification = controller.GenerateNotification(serviceID, exception_case);
                        if (notification == 1)
                        {
                            lblMessage.Text = "Service was already Collected in DB. Invoice has now been generated.";
                            // lblMessage.Text = $"Service updated to {service_status} and Invoice and Notification successfully generated.";
                        }
                        else if (notification == -1)
                            lblMessage.Text = $"Service not updated to {service_status} and Invoice and Notification not generated.";
                        else
                            lblMessage.Text = "Something went wrong: " + exception_case[0];
                        
                    }
                    else
                    {
                        lblMessage.Text = "Action Blocked: Service is already Collected in the system.";
                    }
                }

                // =========================================================================
                // CURRENT DB STATE: FRESH / PENDING SERVICE (Flags 3 or 5)
                // =========================================================================
                else if (flag == 3 || flag == 5)
                {
                    if (service_status == "Completed" || service_status == "Collected")
                    {
                        UpdateServiceStatus(serviceID, dateUpdated, time_update, service_status, invoiceDate, exception_case);

                        int notification = controller.GenerateNotification(serviceID, exception_case);
                        if (notification == 1)
                        {
                            lblMessage.Text = $"Service updated to {service_status} and Invoice and Notification successfully generated.";
                            if(service_status == "Collected") lblMessage.Text = "Status successfully updated to Collected. Invoice remains unchanged and the work on this service is finished.";

                        }
                        else if(notification==-1)
                            lblMessage.Text = $"Service not updated to {service_status} and Invoice and Notification not generated.";
                        else
                            lblMessage.Text = "Something went wrong: " + exception_case[0];

                    }
                    else
                    {
                        UpdateServiceStatus(serviceID, dateUpdated, time_update, service_status, invoiceDate, exception_case);

                        lblMessage.Text = "Service status updated successfully.";
                    }
                }

                // =========================================================================
                // ERRORS AND MISSING RECORDS
                // =========================================================================
                else if (flag == -1)
                {
                    lblMessage.Text = "The service currently has no status assigned to it.";
                }
                else
                {
                    lblMessage.Text = "Something went wrong: " + exception_case[0];
                }


            }
        }

        protected void btnViewInvoice_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Preview_Invoice.aspx");
        }
        private void UpdateServiceStatus(string serviceID, string dateUpdated, string time_update, string service_status, string invoiceDate,string[] exception_case )
        {
            Controller controller = new Controller();
            int code = controller.Update_service_request(serviceID, dateUpdated, time_update, service_status, exception_case);

            // 2. Inject JavaScript to show the popup after the postback completes
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            if (code == 1)//service request updated to complete
            {

                controller.Invoice_Generation(serviceID, serviceID, invoiceDate, exception_case);
                btnViewInvoice.Visible = true;
                LbtnNotification.Visible = true;
                Session["Invoice_Generating"] = true;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "FocusScript", "document.getElementById('" + btnViewInvoice.ClientID + "').focus();", true);

                lblMessage.Text = "Service completed. Notification sent and invoice generated";

            }
            else if (code == 2)//service request updated to anything other than complete
            {

                lblMessage.Text = "Service request updated succesfully";

            }
            else if (code == -1)//errors in updating
            {

                lblMessage.Text = "Something went wrong, service request not updated";
            }
            else //crashing errors
            {

                lblMessage.Text = "Something went wrong: " + exception_case[0];
            }
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            string serviceID = Request.QueryString["serviceID"];

            if (!string.IsNullOrWhiteSpace(serviceID))
            {
                txtServiceID.Text = serviceID.Trim();
            }

            LoadServiceStatus();
            if (lblMessage.Text == "Status successfully updated to Collected. Invoice remains unchanged and the work on this service is finished.")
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

            lblServiceStatus.Text = "Service Status: "+ Server.HtmlEncode(status);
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
                    return "badge rounded-pill px-3 py-2 bg-dark";

                default:
                    return "badge rounded-pill px-3 py-2 bg-secondary";
            }
        }
    }
}