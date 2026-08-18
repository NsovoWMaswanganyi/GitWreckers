using MarineCore.Models;
using System;
using System.Configuration;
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



            //lblMessage.Text=serviceID+" | "+dFinished+" | "+solveProblem+" | "+addProblem+" | "+start_date+" | "+total_hours;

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
        }
    }
}