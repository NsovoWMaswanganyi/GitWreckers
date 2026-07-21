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
            
            SetSelectedMenuItem();
            if (!IsPostBack)
            {

                SetInitialRow();
                Controller controller=new Controller();
                
                controller.LinkDataList(DataList_engine_parts, new string[1]);
                //lblMessage.Text = "I arrived"; /// come back to check why  the datalist keep on disappearing
            }
            /*if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                ServiceID_link(receivedValue);
            }   */ 
                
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
        }
        /*private void ServiceID_link(string receivedValue)
        {
            if (rptFields_Parts.Items.Count > 0)
            {
                int lastRowIndex = rptFields_Parts.Items.Count - 1;
                RepeaterItem lastRow = rptFields_Parts.Items[lastRowIndex];
                TextBox serviceID = (TextBox)lastRow.FindControl("txtServiceID");
                if (serviceID != null)
                     serviceID.Text = receivedValue;               
                if (ViewState["CurrentTable"] != null) 
                {
                    DataTable data_table = (DataTable)ViewState["CurrentTable"];
                    if (data_table.Rows.Count > lastRowIndex)
                    {
                        data_table.Rows[lastRowIndex]["serviceID"] = serviceID;
                        ViewState["CurrentTable"] = data_table; 
                    }
                }
            }
            else
            {
                lblMessage.Text = "No active entry rows found inside the layout container to populate..";
            }
        }*/
        protected void DataList_engine_parts_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "CellClick") //linking the part clicking with the textboxes
            {
                string[] argument = e.CommandArgument.ToString().Split(',');
                
                if (rptFields_Parts.Items.Count > 0)// Verify that your Repeater actually has items rendered on the screen
                {
                    //Identify the absolute last item index (Total items minus 1)
                    int lastRowIndex = rptFields_Parts.Items.Count - 1;

                    //Target the specific RepeaterItem container representing that last row
                    RepeaterItem lastRow = rptFields_Parts.Items[lastRowIndex];

                    //target the individual TextBox controls inside that row container
                    TextBox partID = (TextBox)lastRow.FindControl("txtPartID");
                    TextBox partName = (TextBox)lastRow.FindControl("txtPartName");
                    //TextBox serviceID = (TextBox)lastRow.FindControl("txtServiceID");

                    //drop your values directly into the Text attributes
                    /*if (serviceID != null) //adding the serviceID as you click the  image
                    {
                        if (Session["Service_SpecificID"] != null)
                        {
                            string receivedValue = Session["Service_SpecificID"].ToString();
                            serviceID.Text = receivedValue;
                        }
                        
                    }*/

                    //drop your values directly into the Text attributes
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
                            //data_table.Rows[lastRowIndex]["serviceID"] = serviceID;
                            ViewState["CurrentTable"] = data_table; // Save updated data state back to ViewState memory
                        }
                    }
                }
                else
                {
                    lblMessage.Text = "No active entry rows found inside the layout container to populate.";
                }

            }
        }

        protected void btnRecord_Service_Click(object sender, EventArgs e)
        {
            //DataTable data_table = (DataTable)ViewState["CurrentTable"];

            // Loop through the fields to grab final values for your database
            foreach (RepeaterItem item in rptFields_Parts.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                     TextBox partID = (TextBox)item.FindControl("txtPartID");
                     DropDownList docketID = (DropDownList)item.FindControl("DropDownList_docketID");
                     TextBox partQuantity = (TextBox)item.FindControl("txtPartQuantity");

                    // Execute database INSERT here using txtName.Text and txtQty.Text
                    Controller controller = new Controller();
                    string[] exceptionOccur = new string[1];
                    int code = controller.Record_Used_Parts(partID.Text, docketID.SelectedValue,partQuantity.Text, exceptionOccur);
                    if (code == 1)
                        lblMessage.Text = "Used Parts recorded succesfully";
                    else if (code == -1)
                        lblMessage.Text = "Something went wrong, used parts not recorded";
                    else
                        lblMessage.Text = "Something went wrong: " + exceptionOccur[0];
                }
            }

            
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        protected void CustomValidator_DB_Quantity_ServerValidate(object source, ServerValidateEventArgs args)
        {
            CustomValidator CustomValidator_DB_Quantity = (CustomValidator)source;// 1. Cast the source to get the specific validator firing right now

            // 1. Safely parse the user input to a number
            if (!decimal.TryParse(args.Value, out decimal userValue))
            {
                CustomValidator_DB_Quantity.ErrorMessage = "Please enter a valid numeric value.";
                args.IsValid = false;
                return;
            }
            
            RepeaterItem currentRow = (RepeaterItem)CustomValidator_DB_Quantity.NamingContainer;//Get the exact Repeater Row hosting this validator
            TextBox partID = (TextBox)currentRow.FindControl("txtPartID");// Find the sibling textbox directly within this row (No loops!)
            int databaseValue = 0;
            bool recordExists = false;

            // 2. Fetch the comparison threshold from the database
            Controller controller = new Controller();
            string outcome=controller.Compare_Quantity_Values(databaseValue, recordExists, CustomValidator_DB_Quantity, args, partID.Text);//part id
            if (outcome != "false")
            {
                databaseValue = Convert.ToInt32(outcome);
                recordExists = true;
            }
            else
            {
                args.IsValid = false;
            }

            // 3. Fallback check if no reference record exists
            if (!recordExists)
            {
                CustomValidator_DB_Quantity.ErrorMessage = "Validation criteria record not found...";
                args.IsValid = false;
                return;
            }

            // 4. Perform your exact dynamic mathematical checks (<, >, or =)
            if (userValue < databaseValue)
                args.IsValid = true;
            
            else if (userValue == databaseValue)
                // Alternately: Handle exact equality match rules
                args.IsValid = true;
            
            else
            {
                // Fail rule if value drops below the baseline (< DB Value)
                CustomValidator_DB_Quantity.ErrorMessage = $"Value must be less than or equal to the stock in hand ({databaseValue}).";
                args.IsValid = false;
            }
        }
        protected void txtPartQuantity_TextChanged(object sender, EventArgs e)
        {
            // 1. Identify which specific TextBox triggered the loss of focus
            TextBox quantity = (TextBox)sender;

            // 2. Grab the specific Repeater row holding that TextBox
            RepeaterItem currentRow = (RepeaterItem)quantity.NamingContainer;

            // 3. Find the CustomValidator sitting inside that same row
            CustomValidator rowValidator = (CustomValidator)currentRow.FindControl("CustomValidator_DB_Quantity");

            if (rowValidator != null)
            {
                // 4. Force the validator to run its OnServerValidate method immediately
                rowValidator.Validate();
            }
        }
        /*protected void rptFields_Parts_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // 1. Ensure we are dealing with standard Data rows, ignoring Header/Footer layouts
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView data_row_view = (DataRowView)e.Item.DataItem;
                string filterCriteria = data_row_view["serviceID"].ToString().Trim();
                // 2. Find the controls inside the current repeating row container
                //TextBox txtServiceID = (TextBox)e.Item.FindControl("txtServiceID");

                DropDownList ddlDocketID = (DropDownList)e.Item.FindControl("DropDownList_docketID");

                if (ddlDocketID != null)
                {
                    // 3. Extract the filter value currently sitting inside the textbox
                    //string filterCriteria = txtServiceID.Text.Trim();

                    // 4. Fallback: If the textbox is currently blank, skip the query or load all items
                    if (string.IsNullOrEmpty(filterCriteria))
                    {
                        ddlDocketID.Items.Clear();
                        ddlDocketID.Items.Insert(0, new ListItem("-- Enter text to unlock items --", ""));
                        return;
                    }

                    // 5. Build your filtered query using a WHERE clause parameter
                    Controller controller = new Controller();
                    controller.DocketID_Link(ddlDocketID, filterCriteria);
                }
            }
        }*/
    }
}