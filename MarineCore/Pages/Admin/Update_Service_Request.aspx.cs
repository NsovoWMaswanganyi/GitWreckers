using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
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
                int code = controller.Update_service_request(serviceID, dateUpdated, time_update, service_status, exception_case);
                if (code == 1)
                {

                    controller.Invoice_Generation(serviceID, serviceID, invoiceDate, exception_case);
                    btnViewInvoice.Visible = true;
                    LbtnNotification.Visible = true;
                    Session["Invoice_Generating"] = true;
                    // 3. Inject JavaScript to focus the element once it renders in the browser
                    // string script = "setTimeout(function() { var btn= document.getElementById('"+btnViewInvoice.ClientID+"');" +
                    //    "if(btn) {btn.classList.add('invoice_focus'); btn.focus();} }, 0);";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "focusBtn", script, true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "FocusScript", "document.getElementById('" + btnViewInvoice.ClientID + "').focus();", true);

                    lblMessage.Text = "Service completed. Notification sent and invoice generated";
                } else if (code == 2) {
                    
                    lblMessage.Text = "Service request updated succesfully";
                
                }else if (code == -1)
                {
                    
                    lblMessage.Text = "Something went wrong, service request not updated";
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
    }
}