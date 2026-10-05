using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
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
            if (Session["Invoice_Generating"] != null && (bool)Session["Invoice_Generating"] == true)
            {
                Session["Invoice_Generating"] = false;
            }
            
        }
        protected void ListViewService_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            // Check if the user clicked our custom Deselect button
            if (e.CommandName == "Deselect")
            {
                ListViewService.SelectedIndex = -1;
                Session["IsMenuActive"] = false;
               
                Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links";
            }
            if (e.CommandName == "Select")
            {
                string valueToPass = e.CommandArgument.ToString();
                Session["Service_SpecificID"] = valueToPass;
            }
            
        }
      
        protected void ListViewService_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["IsMenuActive"] = true;
            Inside_Service_Menu.Attributes["class"] = "second_action_purple_menu_links active";
        }
        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["SelectedServiceStatus"] = ddlFilterStatus.SelectedValue;
            ListViewService.DataBind();
        }
        protected void service_div_engine_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            string filterStatus = ViewState["SelectedServiceStatus"] == null ? "" : ViewState["SelectedServiceStatus"].ToString();

            e.Command.Parameters["@FilterStatus"].Value = filterStatus;
        }

        protected string GetStatusCssClass(string status)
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