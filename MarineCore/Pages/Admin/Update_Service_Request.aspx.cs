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
            /*Still need updates*/
            if (Page.IsValid)
            {
                string serviceID = txtServiceID.Text;
                string dateUpdated = txtDate.Text;
                string service_status = DropDownList_Status.SelectedValue;
                
                string time_update = DateTime.Now.ToString("HH:mm:ss");
                

                string cs = ConfigurationManager.ConnectionStrings["MarineCoreDBConnectionString"].ConnectionString;
                string sqlCommand = "UPDATE Service SET dateLastUpdated=@updateDate, serviceStatus=@serviceStatus WHERE serviceID=@serviceID";
            //Update the sqlCommand
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@serviceID", serviceID);
                    command.Parameters.AddWithValue("@updateDate", dateUpdated +" "+ time_update);
                    command.Parameters.AddWithValue("@serviceStatus", service_status);
                    if (service_status == "Completed")
                    {
                        try
                        {
                            connection.Open();
                            int code = command.ExecuteNonQuery();
                            connection.Close();
                            if (code == 1)
                            {
                                btnViewInvoice.Visible = true;
                                // 3. Inject JavaScript to focus the element once it renders in the browser
                               // string script = "setTimeout(function() { var btn= document.getElementById('"+btnViewInvoice.ClientID+"');" +
                                //    "if(btn) {btn.classList.add('invoice_focus'); btn.focus();} }, 0);";
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "focusBtn", script, true);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "FocusScript", "document.getElementById('" + btnViewInvoice.ClientID + "').focus();", true);

                                lblMessage.Text = "Service completed. Notification sent and invoice generated";

                            }
                            else
                                lblMessage.Text = "Something went wrong, service request not updated";


                        }
                        catch (SqlException ex)
                        {
                            lblMessage.Text = "Something went wrong: " + ex.Message;

                        }
                    }
                    else
                    {
                        try
                        {
                            connection.Open();
                            int code = command.ExecuteNonQuery();
                            connection.Close();
                            if (code == 1)
                                lblMessage.Text = "Service request updated succesfully";
                            else
                                lblMessage.Text = "Something went wrong, service request not updated";

                        }
                        catch (SqlException ex)
                        {
                            lblMessage.Text = "Something went wrong: " + ex.Message;

                        }
                    }


                }

            }
        }

        protected void btnViewInvoice_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Preview_Invoice.aspx");
        }
    }
}