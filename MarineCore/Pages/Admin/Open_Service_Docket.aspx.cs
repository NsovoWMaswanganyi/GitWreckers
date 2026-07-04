using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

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
            string serviceID = txtServiceID.Text;
            string dFinished = txtDateFinished.Text;
            string solveProblem = DropDownListSolvable.SelectedValue;
            string addProblem = txtAddProblems.Text;
            string start_date = DateTime.Today.ToString("yyyy-MM-dd");
            TimeSpan totalTime = DateTime.ParseExact(dFinished, "yyyy-MM-dd",CultureInfo.InvariantCulture) - DateTime.ParseExact(start_date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            int total_hours = (int) totalTime.TotalHours;
            if (Page.IsValid)
            {           
                string cs = ConfigurationManager.ConnectionStrings["MarineCoreDBConnectionString"].ConnectionString;
                string sqlCommand = "INSERT into [ServiceDocket] VALUES (@problemEncountered, @serviceID, @startDate, @probSolvable, @endDate, @totalTime)";

                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@serviceID", serviceID);
                    command.Parameters.AddWithValue("@problemEncountered", addProblem);
                    command.Parameters.AddWithValue("@startDate", start_date);
                    command.Parameters.AddWithValue("@probSolvable", solveProblem);
                    command.Parameters.AddWithValue("@endDate", dFinished);
                    command.Parameters.AddWithValue("@totalTime", total_hours);
                    connection.Open();
                    int code = command.ExecuteNonQuery();
                    connection.Close();
                    if (code == 1)
                        lblMessage.Text = "Service docket created succesfully";
                    else
                        lblMessage.Text = "Something went wrong, service docket not created";

                }

            }
        


        //lblMessage.Text=serviceID+" | "+dFinished+" | "+solveProblem+" | "+addProblem+" | "+start_date+" | "+total_hours;

        }
    }
}