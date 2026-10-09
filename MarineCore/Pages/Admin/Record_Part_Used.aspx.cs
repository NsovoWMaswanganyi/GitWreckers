using MarineCore.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Record_Part_Used : WorkflowPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Keep menu state
            if (Session["IsMenuActive"] != null && (bool)Session["IsMenuActive"] == true)
            {
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links active";
            }
            else
            {
                Inside_Service_Menu.Attributes["class"] =
                    "second_action_purple_menu_links";
            }

            SetSelectedMenuItem();

            if (!IsPostBack)
            {
                SetInitialRow();

                OperationResult partsLoadResult = serviceController.LinkDataList(DataList_engine_parts);

                if (partsLoadResult.IsFailure)
                {
                    ShowWorkflowPopup(
                        string.IsNullOrWhiteSpace(partsLoadResult.Message)
                            ? "Could not load the parts list."
                            : partsLoadResult.Message);
                }
                LoadDocketsWithParts();

                // Workflow guard
                ApplyPartsWorkflow();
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
            if (item.Selectable
                && item.NavigateUrl != null
                && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);
            }
        }


        private void ApplyPartsWorkflow()
        {
            string serviceID = "";

            if (Session["Service_SpecificID"] != null)
            {
                serviceID = Session["Service_SpecificID"].ToString().Trim();
            }

            // 1. Service ID required
            if (string.IsNullOrWhiteSpace(serviceID) || serviceID == "0")
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "A service ID is required before parts can be recorded.");
                return;
            }

            // 2. Not Completed / Collected
            if (GuardAgainstFinalisedService(serviceID, "pnlWorkflowForm"))
            {
                return;
            }

            // 3. Must be In Progress OR Awaiting parts
            string status = serviceController.GetServiceWorkflowStatus(serviceID);

            bool statusAllowsParts =
                IsInProgress(status) || IsAwaitingParts(status);

            if (!statusAllowsParts)
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "The service status must be In Progress or Awaiting parts " +
                    "before parts can be recorded.");
                return;
            }

            // 4. Docket required
            if (!serviceController.HasServiceDocket(serviceID))
            {
                ToggleWorkflowForm("pnlWorkflowForm", false);
                ShowWorkflowPopup(
                    "Create a service docket before recording parts used.");
                return;
            }

            // All good
            ToggleWorkflowForm("pnlWorkflowForm", true);
        }


        private void SetInitialRow()
        {
            string receivedValue = "";

            if (Session["Service_SpecificID"] != null)
            {
                receivedValue = Session["Service_SpecificID"].ToString();
            }

            DataTable data_table = new DataTable();
            data_table.Columns.Add("serviceID", typeof(string));
            data_table.Columns.Add("partID", typeof(string));
            data_table.Columns.Add("docketID", typeof(string));
            data_table.Columns.Add("partName", typeof(string));
            data_table.Columns.Add("quantity", typeof(string));

            DataRow data_rows = data_table.NewRow();
            data_rows["serviceID"] = receivedValue;
            data_rows["partID"] = string.Empty;
            data_rows["docketID"] = string.Empty;
            data_rows["partName"] = string.Empty;
            data_rows["quantity"] = string.Empty;
            data_table.Rows.Add(data_rows);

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

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["serviceID"] = receivedValue;
                    drCurrentRow["partID"] = string.Empty;
                    drCurrentRow["docketID"] = string.Empty;
                    drCurrentRow["partName"] = string.Empty;
                    drCurrentRow["quantity"] = string.Empty;
                    dtCurrentTable.Rows.Add(drCurrentRow);

                    ViewState["CurrentTable"] = dtCurrentTable;
                    rptFields_Parts.DataSource = dtCurrentTable;
                    rptFields_Parts.DataBind();
                }
            }
            else
            {
                string receivedValue = "";
                if (Session["Service_SpecificID"] != null)
                    receivedValue = Session["Service_SpecificID"].ToString();

                DataTable dtCurrentTable = new DataTable();
                dtCurrentTable.Columns.Add("serviceID", typeof(string));
                dtCurrentTable.Columns.Add("partID", typeof(string));
                dtCurrentTable.Columns.Add("docketID", typeof(string));
                dtCurrentTable.Columns.Add("partName", typeof(string));
                dtCurrentTable.Columns.Add("quantity", typeof(string));

                DataRow drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["serviceID"] = receivedValue;
                drCurrentRow["partID"] = string.Empty;
                drCurrentRow["docketID"] = string.Empty;
                drCurrentRow["partName"] = string.Empty;
                drCurrentRow["quantity"] = string.Empty;
                dtCurrentTable.Rows.Add(drCurrentRow);

                ViewState["CurrentTable"] = dtCurrentTable;
                rptFields_Parts.DataSource = dtCurrentTable;
                rptFields_Parts.DataBind();

                ShowWorkflowPopup("Added a new record");
            }
        }


        protected void DataList_engine_parts_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName != "CellClick") return;

            string[] argument = e.CommandArgument.ToString().Split(',');

            if (rptFields_Parts.Items.Count > 0)
            {
                int lastRowIndex = rptFields_Parts.Items.Count - 1;
                RepeaterItem lastRow = rptFields_Parts.Items[lastRowIndex];

                TextBox partID = (TextBox)lastRow.FindControl("txtPartID");
                TextBox partName = (TextBox)lastRow.FindControl("txtPartName");

                if (partID != null) partID.Text = argument[0];
                if (partName != null) partName.Text = argument[1];

                if (ViewState["CurrentTable"] != null)
                {
                    DataTable data_table = (DataTable)ViewState["CurrentTable"];

                    if (data_table.Rows.Count > lastRowIndex)
                    {
                        data_table.Rows[lastRowIndex]["partID"] = partID.Text;
                        data_table.Rows[lastRowIndex]["partName"] = partName.Text;

                        ViewState["CurrentTable"] = data_table;
                    }
                }
            }
            else
            {
                ShowWorkflowPopup("No active entry rows found inside the layout container to populate.");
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
                    ShowWorkflowPopup(
                        "This is the last record and you need it to record parts used.");
                }
            }
        }

        protected void btnRecord_Service_Click(object sender, EventArgs e)
        {
            // Server-side re-check — blocks crafted POSTs
            ApplyPartsWorkflow();

            Panel pnl = FindControlRecursive(this, "pnlWorkflowForm") as Panel;

            if (pnl == null || !pnl.Enabled)
            {
                return;
            }

            bool anyRecorded = false;

            foreach (RepeaterItem item in rptFields_Parts.Items)
            {
                if (item.ItemType != ListItemType.Item
                    && item.ItemType != ListItemType.AlternatingItem)
                {
                    continue;
                }

                TextBox partID = (TextBox)item.FindControl("txtPartID");
                TextBox partName = (TextBox)item.FindControl("txtPartName");
                DropDownList docketID = (DropDownList)item.FindControl("DropDownList_docketID");
                TextBox partQuantity = (TextBox)item.FindControl("txtPartQuantity");

                if (partID == null || docketID == null || partQuantity == null) continue;
                if (string.IsNullOrWhiteSpace(partID.Text)) continue;
                if (string.IsNullOrWhiteSpace(partQuantity.Text)) continue;

                int quantity;

                if (!int.TryParse(partQuantity.Text, out quantity))
                {
                    ShowWorkflowPopup(
                        "Quantity must be a whole number for part " + partName.Text + ".");
                    LoadDocketsWithParts();
                    return;
                }

                PartUsed partUsed = new PartUsed
                {
                    DocketID = docketID.SelectedValue,
                    PartID = partID.Text.Trim(),
                    PartName = partName == null ? "" : partName.Text,
                    QuantityUsed = quantity
                };

                OperationResult result =
                    serviceController.RecordUsedPart(partUsed);

                if (result.IsSuccess)
                {
                    anyRecorded = true;
                    continue;
                }

                // Any failure — prerequisite, generic, or exception
                string errorMessage =
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Something went wrong, used parts not recorded"
                        : result.Message;

                if (result.Error != null)
                {
                    errorMessage += " | " + result.Error.Message;
                }

                ShowWorkflowPopup(errorMessage);
                LoadDocketsWithParts();
                return;
            }

            LoadDocketsWithParts();

            if (anyRecorded)
            {
                // Refresh the tile grid so the updated stock is visible immediately
                OperationResult reloadResult =
                    serviceController.LinkDataList(DataList_engine_parts);

                if (!reloadResult.IsSuccess)
                {
                    ShowWorkflowPopup(
                        "Used parts were recorded but the tile list could not be refreshed. " +
                        "Please reload the page. | " + reloadResult.Message);
                    return;
                }

                ShowWorkflowPopup("Used Parts recorded successfully");
            }
        }

        protected void btnPartsStillToArrive_Click(object sender, EventArgs e)
        {
            // Server-side re-check — blocks crafted POSTs
            ApplyPartsWorkflow();

            Panel pnl = FindControlRecursive(this, "pnlWorkflowForm") as Panel;

            if (pnl == null || !pnl.Enabled)
            {
                return;
            }

            string serviceID = "";

            if (Session["Service_SpecificID"] != null)
            {
                serviceID = Session["Service_SpecificID"].ToString().Trim();
            }

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                ShowWorkflowPopup("The service ID is missing.");
                return;
            }

            string currentStatus =
                serviceController.GetServiceStatusByServiceID(serviceID);

            if (string.IsNullOrWhiteSpace(currentStatus))
            {
                ShowWorkflowPopup(
                    "The current status for this service could not be found.");
                return;
            }

            currentStatus = currentStatus.Trim();

            if (IsAwaitingParts(currentStatus))
            {
                ShowWorkflowPopup(
                    "The status of this service is already Awaiting parts.");
                return;
            }

            if (IsCompleted(currentStatus))
            {
                ShowWorkflowPopup(
                    "This service is already Completed and cannot be changed to Awaiting parts.");
                return;
            }

            if (IsCollected(currentStatus))
            {
                ShowWorkflowPopup(
                    "This service is already Collected and cannot be changed to Awaiting parts.");
                return;
            }

            bool updated =
                serviceController.UpdateServiceStatus(serviceID, StatusAwaiting);

            if (!updated)
            {
                ShowWorkflowPopup("The service status could not be updated.");
                return;
            }

            ShowWorkflowPopup(
                "The service status was updated to Awaiting parts.");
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

            DataTable docketsTable =
                serviceController.GetDocketsWithPartsByServiceID(serviceID);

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
            if (e.Item.ItemType != ListItemType.Item
                && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            HiddenField hfDocketID = (HiddenField)e.Item.FindControl("hfDocketID");
            Repeater rptDocketParts = (Repeater)e.Item.FindControl("rptDocketParts");
            Panel pnlNoPartsForDocket = (Panel)e.Item.FindControl("pnlNoPartsForDocket");

            if (hfDocketID == null || rptDocketParts == null
                || pnlNoPartsForDocket == null
                || string.IsNullOrWhiteSpace(hfDocketID.Value))
            {
                return;
            }

            DataTable partsTable =
                serviceController.GetPartsByDocketID(hfDocketID.Value.Trim());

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

            string hideScript =
                "document.getElementById('popupOverlay').style.display='none';";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HidePopupScript_" + Guid.NewGuid().ToString("N"),
                hideScript,
                true);
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            OperationResult result;

            DataTable dt = serviceController.SearchPartsRecord(searchTerm, out result);

            if (!result.IsSuccess)
            {
                ShowWorkflowPopup(
                    string.IsNullOrWhiteSpace(result.Message)
                        ? "Error searching for parts."
                        : result.Message);
                return;
            }

            DataList_engine_parts.DataSource = dt;
            DataList_engine_parts.DataBind();

            if (dt.Rows.Count == 0)
            {
                ShowWorkflowPopup("No parts found for '" + searchTerm + "'.");
            }
        }
        protected void rptFields_Parts_ItemDataBound(
    object sender,
    RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item
                && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            // Get the row's dropdown
            DropDownList ddl = e.Item.FindControl("DropDownList_docketID") as DropDownList;

            if (ddl == null) return;

            // Read the current service ID
            string serviceID = "";

            if (Session["Service_SpecificID"] != null)
            {
                serviceID = Session["Service_SpecificID"].ToString().Trim();
            }

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                ddl.Items.Insert(0, new ListItem("-- No service --", ""));
                return;
            }

            // Load dockets for this service
            DataTable dockets;

            OperationResult result =
                serviceController.GetDocketsForDropdown(serviceID, out dockets);

            if (!result.IsSuccess || dockets == null || dockets.Rows.Count == 0)
            {
                ddl.Items.Insert(0, new ListItem("-- No dockets --", ""));
                return;
            }

            // Bind
            ddl.DataSource = dockets;
            ddl.DataTextField = "docketDisplay";
            ddl.DataValueField = "docketID";
            ddl.DataBind();

            ddl.Items.Insert(0, new ListItem("-- Select a docket --", ""));

            // Preserve the previously selected value, if the row carried one
            if (e.Item.DataItem is DataRowView)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;
                string rowDocketID = Convert.ToString(row["docketID"]);

                if (!string.IsNullOrWhiteSpace(rowDocketID))
                {
                    ListItem match = ddl.Items.FindByValue(rowDocketID);

                    if (match != null)
                    {
                        ddl.ClearSelection();
                        match.Selected = true;
                    }
                }
            }
        }
    }
}