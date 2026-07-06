using System;
using System.Collections.Generic;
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

            // Check if the server memory has our saved value
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                txtServiceID.Text = receivedValue;
                //lblMessage.Text = "The value from session is: " + receivedValue;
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

        }
    }
}