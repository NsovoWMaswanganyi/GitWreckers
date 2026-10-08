using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using MarineCore.Models;

namespace MarineCore.Pages.Admin
{
    public partial class Parts : System.Web.UI.Page
    {
        private string _selectedPartId
        {
            get { return (string)(ViewState["SelectedPartId"] ?? ""); }
            set { ViewState["SelectedPartId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadParts();
                ClearForm();
                divPartID.Visible = true;
                txtPartID.Attributes["readonly"] = "readonly";
                imgPreview.Style["display"] = "none";
            }
        }

        private void LoadParts()
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetAllPartsWithImages(exceptionOccur);

            if (dt == null)
            {
                ShowMessage("Error loading parts: " + exceptionOccur[0], "danger");
                return;
            }

            rptParts.DataSource = dt;
            rptParts.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Value.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadParts();
                return;
            }

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.SearchParts(searchTerm, exceptionOccur);

            if (dt == null)
            {
                ShowMessage("Error searching: " + exceptionOccur[0], "danger");
                return;
            }

            rptParts.DataSource = dt;
            rptParts.DataBind();

            if (dt.Rows.Count == 0)
            {
                ShowMessage($"No parts found for '{searchTerm}'.", "info");
            }
            else
            {
                lblMessage.Style["display"] = "none";
            }
        }

        protected string GetPartImageUrl(object partId)
        {
            if (partId == DBNull.Value || partId == null)
            {
                return "/Assets/Images/Engine_Parts/no-image.png";
            }

            return ResolveUrl("~/Handlers/ImageHandler.ashx?entity=part&id=" + Server.UrlEncode(partId.ToString()));
        }

        protected string GetPartItemCss(object partId)
        {
            string id = partId == null ? "" : partId.ToString();
            return id == _selectedPartId ? "part-item part-item--selected" : "part-item";
        }

        protected void rptParts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectPart")
            {
                string partID = e.CommandArgument.ToString();
                _selectedPartId = partID;
                LoadParts();
                LoadPartDetails(partID);
                divPartID.Visible = true;
                txtPartID.Attributes["readonly"] = "readonly";
                imgPreview.Style["display"] = "none";

                ShowMessage("Editing part " + partID + ". Update the fields on the left and click Save.", "info");
            }
        }

        private void LoadPartDetails(string partID)
        {
            lblMessage.Style["display"] = "none";
            lblMessage.InnerText = "";

            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            DataTable dt = controller.GetPartDetails(partID, exceptionOccur);

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMessage("Part not found.", "danger");
                return;
            }

            DataRow row = dt.Rows[0];

            txtPartID.Value = row["PartID"].ToString();
            txtPartName.Value = row["PartName"].ToString();
            txtUnitCost.Value = row["UnitCost"].ToString();
            txtMarkup.Value = row["MarkupPercentage"].ToString();
            txtQuantity.Value = row["QuantityInHand"].ToString();

            divPartID.Visible = true;
            txtPartID.Attributes["readonly"] = "readonly";
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            _selectedPartId = "";
            ClearForm();
            LoadParts();
            divPartID.Visible = false;
            txtPartName.Focus();
            imgPreview.Style["display"] = "none";
            ShowMessage("Enter new part details and click Save.", "info");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Controller controller = new Controller();
            string[] exceptionOccur = new string[1];

            string partName = txtPartName.Value.Trim();
            string unitCost = txtUnitCost.Value.Trim();
            string markup = txtMarkup.Value.Trim();
            string quantity = txtQuantity.Value.Trim();

            if (string.IsNullOrEmpty(partName) &&
                string.IsNullOrEmpty(unitCost) &&
                string.IsNullOrEmpty(markup) &&
                string.IsNullOrEmpty(quantity) &&
                !divPartID.Visible)
            {
                ShowMessage("Nothing to save. Add a new part or select an existing one.", "danger");
                return;
            }

            if (!divPartID.Visible && string.IsNullOrEmpty(partName))
            {
                ShowMessage("Please enter a Part Name to add a new part.", "danger");
                txtPartName.Focus();
                return;
            }

            if (divPartID.Visible && string.IsNullOrEmpty(txtPartID.Value.Trim()))
            {
                ShowMessage("Please select a part to edit, or click 'Add new part' to create one.", "warning");
                return;
            }

            if (string.IsNullOrEmpty(partName))
            {
                ShowMessage("Part Name is required.", "danger");
                txtPartName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(unitCost) || !decimal.TryParse(unitCost, out decimal unitCostValue) || unitCostValue < 0)
            {
                ShowMessage("Unit Cost must be a valid positive number.", "danger");
                txtUnitCost.Focus();
                return;
            }

            if (string.IsNullOrEmpty(markup) || !decimal.TryParse(markup, out decimal markupValue) || markupValue < 0)
            {
                ShowMessage("Markup must be a valid positive number.", "danger");
                txtMarkup.Focus();
                return;
            }

            if (string.IsNullOrEmpty(quantity) || !int.TryParse(quantity, out int quantityValue) || quantityValue < 0)
            {
                ShowMessage("Quantity must be a valid positive number.", "danger");
                txtQuantity.Focus();
                return;
            }

            byte[] imageBytes = null;

            if (fuPartImage.HasFile)
            {
                if (fuPartImage.PostedFile.ContentType.StartsWith("image/"))
                {
                    imageBytes = new byte[fuPartImage.PostedFile.InputStream.Length];
                    fuPartImage.PostedFile.InputStream.Read(imageBytes, 0, imageBytes.Length);
                }
                else
                {
                    ShowMessage("Please upload a valid image file (JPG, PNG, GIF).", "danger");
                    return;
                }
            }

            if (divPartID.Visible)
            {
                string partID = txtPartID.Value.Trim();
                int result = controller.UpdatePart(partID, partName, unitCost, markup, quantity, imageBytes, exceptionOccur);

                if (result == 1)
                {
                    LoadParts();
                    LoadPartDetails(partID);

                    txtPartID.Attributes["readonly"] = "readonly";

                    ShowMessage("Part updated successfully!", "success");
                }
                else
                {
                    ShowMessage("Failed to update part: " + exceptionOccur[0], "danger");
                }
            }
            else
            {
                int result = controller.AddPart(partName, unitCost, markup, quantity, imageBytes, exceptionOccur);

                if (result == 1)
                {
                    ClearForm();
                    divPartID.Visible = true;
                    txtPartID.Attributes["readonly"] = "readonly";
                    ShowMessage("Part added successfully!", "success");
                    LoadParts();
                }
                else
                {
                    ShowMessage("Failed to add part: " + exceptionOccur[0], "danger");
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            _selectedPartId = "";
            ClearForm();
            LoadParts();
            divPartID.Visible = true;
            txtPartID.Attributes["readonly"] = "readonly";
            imgPreview.Style["display"] = "none";
            ShowMessage("", "");
        }

        private void ClearForm()
        {
            txtPartID.Value = "";
            txtPartName.Value = "";
            txtUnitCost.Value = "";
            txtMarkup.Value = "";
            txtQuantity.Value = "";
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.InnerText = message;

            if (!string.IsNullOrEmpty(message))
            {
                lblMessage.Attributes["class"] = "part-alert part-alert--" + type;
                lblMessage.Style["display"] = "block";
            }
            else
            {
                lblMessage.Style["display"] = "none";
            }
        }
    }
}