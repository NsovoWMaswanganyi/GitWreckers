using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Record_Part_Used : System.Web.UI.Page
    {
        private readonly Controller serviceController = new Controller();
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

            SetSelectedMenuItem();
            if (!IsPostBack)
            {
                SetInitialRow();
                Controller controller = new Controller();
                controller.LinkDataList(DataList_engine_parts, new string[1]);
                LoadDocketsWithParts();


                string serviceID = "";
                if (Session["Service_SpecificID"] != null)
                {
                    serviceID = Session["Service_SpecificID"].ToString().Trim();
                }

                if (!string.IsNullOrWhiteSpace(serviceID))
                {
                    if (controller.GetServiceStatusByServiceID(serviceID).Trim().Equals("Collected", StringComparison.OrdinalIgnoreCase) || controller.GetServiceStatusByServiceID(serviceID).Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        BlockCollectedAndCompletedService();

                    }
                }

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
        private void SetInitialRow()
        {
            string receivedValue = "";
            if (Session["Service_SpecificID"] != null)
                receivedValue = Session["Service_SpecificID"].ToString();

            DataTable data_table = new DataTable();
            data_table.Columns.Add("serviceID", typeof(string));
            data_table.Columns.Add("partID", typeof(string));
            data_table.Columns.Add("docketID", typeof(string));
            data_table.Columns.Add("partName", typeof(string));
            data_table.Columns.Add("quantity", typeof(string));


            // Create the first blank row
            DataRow data_rows = data_table.NewRow();
            data_rows["serviceID"] = receivedValue;
            data_rows["partID"] = string.Empty;
            data_rows["docketID"] = string.Empty;
            data_rows["partName"] = string.Empty;
            data_rows["quantity"] = string.Empty;
            data_table.Rows.Add(data_rows);

            // Store in ViewState and bind
            ViewState["CurrentTable"] = data_table;
            rptFields_Parts.DataSource = data_table;
            rptFields_Parts.DataBind();
        }

        protected void LbtnAdd_Parts_Click(object sender, EventArgs e)
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;

                if (dtCurrentTable.Rows.Count > 0)
                {
                    string receivedValue = "";
                    if (Session["Service_SpecificID"] != null)
                        receivedValue = Session["Service_SpecificID"].ToString();


                    //Extracting typed text from the screen before adding a row
                    for (int i = 0; i < rptFields_Parts.Items.Count; i++)
                    {
                        TextBox serviceID = (TextBox)rptFields_Parts.Items[i].FindControl("txtServiceID");
                        TextBox partID = (TextBox)rptFields_Parts.Items[i].FindControl("txtPartID");
                        DropDownList docketID = (DropDownList)rptFields_Parts.Items[i].FindControl("DropDownList_docketID");
                        TextBox partName = (TextBox)rptFields_Parts.Items[i].FindControl("txtPartName");
                        TextBox partQuantity = (TextBox)rptFields_Parts.Items[i].FindControl("txtPartQuantity");

                        serviceID.Text = receivedValue;


                        dtCurrentTable.Rows[i]["serviceID"] = serviceID.Text;
                        dtCurrentTable.Rows[i]["partID"] = partID.Text;
                        dtCurrentTable.Rows[i]["docketID"] = docketID.SelectedValue;
                        dtCurrentTable.Rows[i]["partName"] = partName.Text;
                        dtCurrentTable.Rows[i]["quantity"] = partQuantity.Text;
                    }

                    // Create the brand new blank row
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["serviceID"] = receivedValue;
                    drCurrentRow["partID"] = string.Empty;
                    drCurrentRow["docketID"] = string.Empty;
                    drCurrentRow["partName"] = string.Empty;
                    drCurrentRow["quantity"] = string.Empty;
                    dtCurrentTable.Rows.Add(drCurrentRow);

                    // Save back to ViewState and refresh UI
                    ViewState["CurrentTable"] = dtCurrentTable;
                    rptFields_Parts.DataSource = dtCurrentTable;
                    rptFields_Parts.DataBind();
                }
            }
            else
            {
                // 2. Inject JavaScript to show the popup after the postback completes
                string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
                ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

                DataTable dtCurrentTable = new DataTable();
                DataRow drCurrentRow = null;

                string receivedValue = "";
                if (Session["Service_SpecificID"] != null)
                    receivedValue = Session["Service_SpecificID"].ToString();

                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["serviceID"] = receivedValue;
                drCurrentRow["partID"] = string.Empty;
                drCurrentRow["docketID"] = string.Empty;
                drCurrentRow["partName"] = string.Empty;
                drCurrentRow["quantity"] = string.Empty;
                dtCurrentTable.Rows.Add(drCurrentRow);

                // Save back to ViewState and refresh UI
                ViewState["CurrentTable"] = dtCurrentTable;
                rptFields_Parts.DataSource = dtCurrentTable;
                rptFields_Parts.DataBind();
                lblMessage.Text = "Added a new record";
            }
        }

        protected void DataList_engine_parts_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "CellClick")
            {
                string[] argument = e.CommandArgument.ToString().Split(',');

                if (rptFields_Parts.Items.Count > 0)// Verify that your Repeater actually has items rendered on the screen
                {
                    int lastRowIndex = rptFields_Parts.Items.Count - 1;

                    //Target the specific RepeaterItem container representing that last row
                    RepeaterItem lastRow = rptFields_Parts.Items[lastRowIndex];
                    TextBox partID = (TextBox)lastRow.FindControl("txtPartID");
                    TextBox partName = (TextBox)lastRow.FindControl("txtPartName");

                    if (partID != null)
                    {
                        partID.Text = argument[0];
                    }

                    if (partName != null)
                    {
                        partName.Text = argument[1];
                    }
                    if (ViewState["CurrentTable"] != null) //Sync your ViewState DataTable structure so your data isn't lost on the next click
                    {
                        DataTable data_table = (DataTable)ViewState["CurrentTable"];
                        if (data_table.Rows.Count > lastRowIndex)
                        {
                            data_table.Rows[lastRowIndex]["partID"] = partID;
                            data_table.Rows[lastRowIndex]["partName"] = partName;
                            ViewState["CurrentTable"] = data_table; // Save updated data state back to ViewState memory
                        }
                    }
                }
                else
                {
                    // 2. Inject JavaScript to show the popup after the postback completes
                    string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
                    ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

                    lblMessage.Text = "No active entry rows found inside the layout container to populate.";
                }

            }
        }

        protected void LbtnDelete_Parts_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            RepeaterItem item = (RepeaterItem)btn.NamingContainer;
            int itemIndex = item.ItemIndex;

            DataTable data_table = (DataTable)ViewState["CurrentTable"];

            if (data_table != null && data_table.Rows.Count > itemIndex)
            {
                if (data_table.Rows.Count > 1)
                {
                    data_table.Rows[itemIndex].Delete();
                    data_table.AcceptChanges();
                    ViewState["CurrentTable"] = data_table;

                    rptFields_Parts.DataSource = data_table;
                    rptFields_Parts.DataBind();
                }
                else
                {
                    // 2. Inject JavaScript to show the popup after the postback completes
                    string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
                    ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

                    lblMessage.Text = "This is the last record and you need it to record parts used.";
                }

            }

        }
        protected void btnRecord_Service_Click(object sender, EventArgs e)
        {
            // 2. Inject JavaScript to show the popup after the postback completes
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            // Loop through the fields to grab final values for your database
            foreach (RepeaterItem item in rptFields_Parts.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    TextBox partID = (TextBox)item.FindControl("txtPartID");
                    TextBox partName = (TextBox)item.FindControl("txtPartName");
                    DropDownList docketID = (DropDownList)item.FindControl("DropDownList_docketID");
                    TextBox partQuantity = (TextBox)item.FindControl("txtPartQuantity");

                    Controller controller = new Controller();
                    string[] exceptionOccur = new string[1];
                    int code = controller.Record_Used_Parts(partID.Text, docketID.SelectedValue, partQuantity.Text, exceptionOccur);

                    if (code == 1)
                        lblMessage.Text = "Used Parts recorded succesfully";
                    else if (code == 2)
                    {
                        lblMessage.Text = "Insufficient quantity for " + partName.Text;
                        break;
                    }

                    else if (code == -1)
                    {
                        lblMessage.Text = "Something went wrong, used parts not recorded";
                        break;
                    }
                    else if (code == -11)
                    {
                        lblMessage.Text = "Something went wrong and rolled back changes, used parts not recorded | " + exceptionOccur[0];
                        break;
                    }

                    else
                    {
                        lblMessage.Text = "Something went wrong: " + exceptionOccur[0];
                        break;
                    }

                }
            }


        }
        private void LoadDocketsWithParts()
        {
            string serviceID = "";
            if (Session["Service_SpecificID"] != null)
                serviceID = Session["Service_SpecificID"].ToString();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                rptDocketsWithParts.Visible = false;
                pnlNoPartsUsed.Visible = true;
                return;
            }
            Controller serviceDocketController = new Controller();
            DataTable docketsTable = serviceDocketController.GetDocketsWithPartsByServiceID(serviceID);

            bool hasDockets = docketsTable != null && docketsTable.Rows.Count > 0;

            rptDocketsWithParts.Visible = hasDockets;
            pnlNoPartsUsed.Visible = !hasDockets;

            if (hasDockets)
            {
                rptDocketsWithParts.DataSource = docketsTable;
                rptDocketsWithParts.DataBind();
            }
        }
        protected void rptDocketsWithParts_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            HiddenField hfDocketID = (HiddenField)e.Item.FindControl("hfDocketID");
            Repeater rptDocketParts = (Repeater)e.Item.FindControl("rptDocketParts");
            Panel pnlNoPartsForDocket = (Panel)e.Item.FindControl("pnlNoPartsForDocket");

            if (hfDocketID == null || rptDocketParts == null || pnlNoPartsForDocket == null || string.IsNullOrWhiteSpace(hfDocketID.Value))
            {
                return;
            }
            Controller serviceDocketController = new Controller();

            DataTable partsTable = serviceDocketController.GetPartsByDocketID(hfDocketID.Value.Trim());

            bool hasParts = partsTable != null && partsTable.Rows.Count > 0;

            rptDocketParts.Visible = hasParts;
            pnlNoPartsForDocket.Visible = !hasParts;

            if (hasParts)
            {
                rptDocketParts.DataSource = partsTable;
                rptDocketParts.DataBind();
            }
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadDocketsWithParts();
            // Hide the popup
            string hideScript = "document.getElementById('popupOverlay').classList.remove('show-popup');";
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript",
                hideScript,
                true
            );
        }
        private void BlockCollectedAndCompletedService()
        {
            LbtnAdd_Parts.Enabled = false;
            btnRecord_Service.Enabled = false;

            // Disable all rows in the repeater
            // Disable controls inside each repeater row
            foreach (RepeaterItem item in rptFields_Parts.Items)
            {
                if (item.ItemType == ListItemType.Item ||
                    item.ItemType == ListItemType.AlternatingItem)
                {
                    var txtPartID = item.FindControl("txtPartID") as TextBox;
                    var txtPartName = item.FindControl("txtPartName") as TextBox;
                    var ddlDocketID = item.FindControl("DropDownList_docketID") as DropDownList;
                    var txtPartQuantity = item.FindControl("txtPartQuantity") as TextBox;

                    if (txtPartID != null) txtPartID.Enabled = false;
                    if (txtPartName != null) txtPartName.Enabled = false;
                    if (ddlDocketID != null) ddlDocketID.Enabled = false;
                    if (txtPartQuantity != null) txtPartQuantity.Enabled = false;
                }
            }
            lblMessage.Text = "Action blocked: This service has already been Collected or Completed. Parts Used can no longer be recorded.";

            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "CollectedServicePopup",
                script,
                true
            );
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();



            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchPartsRecord(searchTerm, exceptionOccur);

            if (dt == null)
            {
                ShowMessage("Error searching: " + exceptionOccur[0], "danger");
                return;
            }

            DataList_engine_parts.DataSource = dt;
            DataList_engine_parts.DataBind();

            if (dt.Rows.Count == 0)
            {
                ShowMessage($"No parts found for '{searchTerm}'.", "info");
            }
            else
            {
                lblMessage.Style["display"] = "none";
            }
        }
        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            if (!string.IsNullOrEmpty(message))
            {
                lblMessage.Style["color"] = type == "success" ? "green" :
                                            type == "danger" ? "red" :
                                            type == "info" ? "blue" : "";
                lblMessage.Style["display"] = "block";
            }
            else
            {
                lblMessage.Style["display"] = "none";
            }
        }
        protected void btnPartsStillToArrive_Click(object sender, EventArgs e)
        {
            string serviceID = "";
            if (Session["Service_SpecificID"] != null)
            {
                serviceID = Session["Service_SpecificID"].ToString().Trim();
            }

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                ShowPartsStatusMessage("The service ID is missing.");
                return;
            }

            string currentStatus = serviceController.GetServiceStatusByServiceID(serviceID);

            if (string.IsNullOrWhiteSpace(currentStatus))
            {
                ShowPartsStatusMessage("The current status for this service could not be found.");
                return;
            }

            currentStatus = currentStatus.Trim();

            if (currentStatus.Equals("Awaiting parts", StringComparison.OrdinalIgnoreCase))
            {
                ShowPartsStatusMessage("The status of this service is already Awaiting parts.");
                return;
            }

            if (currentStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) || currentStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
            {
                ShowPartsStatusMessage("This service cannot be changed to Awaiting parts because its current status is " + currentStatus + ".");
                return;
            }

            bool statusUpdated = serviceController.UpdateServiceStatus(serviceID, "Awaiting parts");

            if (!statusUpdated)
            {
                ShowPartsStatusMessage("The service status could not be updated.");
                return;
            }

            string redirectUrl = ResolveUrl("~/Pages/Admin/Update_Service_Request.aspx?serviceID=" + Server.UrlEncode(serviceID));
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            string script1 = "showPartsStatusSuccess('" + HttpUtility.JavaScriptStringEncode(redirectUrl) + "');";
            ScriptManager.RegisterStartupScript(this, GetType(), "showPartsStatusSuccess", script1, true);
        }
        private void ShowPartsStatusMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);
        }
    }
}