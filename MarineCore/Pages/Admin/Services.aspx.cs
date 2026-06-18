using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Services : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            /*using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT YourBlobColumn FROM YourTable WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", 1);

                conn.Open();
                byte[] imageBytes = (byte[])cmd.ExecuteScalar();

                // Save to disk or use as a memory stream
                System.IO.File.WriteAllBytes(@"C:\Images\decoded_image.jpg", imageBytes);
            }*/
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

        }
        protected void ListViewService_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            // Check if the user clicked our custom Deselect button
            if (e.CommandName == "Deselect")
            {
                // Setting SelectedIndex to -1 turns off the selection completely
                ListViewService.SelectedIndex = -1;

                // Re-bind your data source so the list refreshes visually
                // MyListView.DataBind(); 
                // 1. Wipe the choice from session memory (or set to false)
                Session["IsMenuActive"] = false;
               
                Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links";
            }
            if (e.CommandName == "Select")
            {
                // 1. Grab the value from the clicked row
                string valueToPass = e.CommandArgument.ToString();

                // 2. Store it in Session memory for the next page to use
                Session["Service_SpecificID"] = valueToPass;

                // ASP.NET will now continue on and automatically activate 
                // your SelectedItemTemplate for this row!
            }
        }
      
        protected void ListViewService_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Save "true" into the session memory
            Session["IsMenuActive"] = true;
            
            Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links active";
        }
    }
}