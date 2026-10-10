using MarineCore.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Services : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Invoice_Generating"] != null
                && (bool)Session["Invoice_Generating"] == true)
            {
                Session["Invoice_Generating"] = false;
            }

            if (!IsPostBack)
            {
                string sessionStatus =
                    Convert.ToString(Session["SelectedServiceStatus"]);

                if (!string.IsNullOrEmpty(sessionStatus))
                {
                    ListItem match = ddlFilterStatus.Items.FindByValue(sessionStatus);

                    if (match != null)
                    {
                        ddlFilterStatus.ClearSelection();
                        match.Selected = true;
                    }
                }
            }
        }


        protected void ListViewService_ItemCommand(
    object sender,
    ListViewCommandEventArgs e)
{
    if (e.CommandName == "Deselect")
    {
        // Clear the source of truth
        Session["Service_SpecificID"] = null;
        Session["IsMenuActive"] = false;

        // Rebind so DataBound can drop the visual selection
        ListViewService.SelectedIndex = -1;
        ListViewService.DataBind();

        Inside_Service_Menu.Attributes["class"] =
            "second_action_purple_menu_links";
    }
    else if (e.CommandName == "Select")
    {
        string valueToPass = Convert.ToString(e.CommandArgument);
        Session["Service_SpecificID"] = valueToPass;
        Session["IsMenuActive"] = true;

        Inside_Service_Menu.Attributes["class"] =
            "second_action_purple_menu_links active";
    }
}


        protected void ListViewService_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (ListViewService.SelectedIndex >= 0)
            {
                Session["IsMenuActive"] = true;
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links active";
            }
            else
            {
                Session["IsMenuActive"] = false;
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links";
            }
        }

        protected void ListViewService_DataBound(object sender, EventArgs e)
        {
            // Always reset first — the ListView remembers a stale index
            // from previous postbacks otherwise.
            ListViewService.SelectedIndex = -1;

            string selectedServiceID =
                Convert.ToString(Session["Service_SpecificID"]);

            if (string.IsNullOrWhiteSpace(selectedServiceID))
            {
                return;
            }

            for (int i = 0; i < ListViewService.Items.Count; i++)
            {
                DataKey key = ListViewService.DataKeys[i];

                if (key == null) continue;

                string itemServiceID = Convert.ToString(key.Value);

                if (string.Equals(
                        itemServiceID,
                        selectedServiceID,
                        StringComparison.OrdinalIgnoreCase))
                {
                    ListViewService.SelectedIndex = i;
                    return;
                }
            }
        }


        protected void ddlFilterStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            Session["SelectedServiceStatus"] = ddlFilterStatus.SelectedValue;

            // Clear the ListView's remembered selection BEFORE rebinding
            ListViewService.SelectedIndex = -1;

            ListViewService.DataBind();
        }


        protected void service_div_engine_Selecting(
            object sender,
            SqlDataSourceSelectingEventArgs e)
        {
            string filterStatus =
                Convert.ToString(Session["SelectedServiceStatus"]);

            if (string.IsNullOrEmpty(filterStatus))
            {
                filterStatus = "";
            }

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