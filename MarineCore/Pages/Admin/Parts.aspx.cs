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

        protected string GetPartImageUrl(object pictureFileName)
        {
            return MarineCore.Models.ImageHelper.GetPartImageUrl(this.Page, pictureFileName);
        }


        protected void rptParts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectPart")
            {
                string partID = e.CommandArgument.ToString();
                LoadPartDetails(partID);
                divPartID.Visible = true;
                txtPartID.Attributes["readonly"] = "readonly";
                imgPreview.Style["display"] = "none";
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
            ClearForm();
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
            string pictureFileName = null;
            if (fuPartImage.HasFile)
            {
                string saveError;

                pictureFileName = TrySavePartImage(fuPartImage, out saveError);

                if (saveError != null)
                {
                    ShowMessage(saveError, "danger");
                    return;
                }
            }
            if (divPartID.Visible)
            {
                string partID = txtPartID.Value.Trim();
                int result = controller.UpdatePart(partID, partName, unitCost, markup, quantity, pictureFileName, exceptionOccur);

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
                int result = controller.AddPart(partName, unitCost, markup, quantity, pictureFileName, exceptionOccur);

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
        /// <summary>
        /// Saves the uploaded file to ~/Assets/Images/Engine_Parts/ and returns
        /// the resulting filename (without path). On failure, errorMessage is set
        /// to a user-readable string and the return value is null.
        /// </summary>
        private string TrySavePartImage(FileUpload upload, out string errorMessage)
        {
            errorMessage = null;

            if (upload == null || !upload.HasFile)
            {
                return null;
            }

            // 1. Validate the extension
            string extension = System.IO.Path.GetExtension(upload.FileName).ToLowerInvariant();

            string[] allowed = { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp" };

            if (Array.IndexOf(allowed, extension) < 0)
            {
                errorMessage = "Unsupported image format. Allowed: PNG, JPG, JPEG, GIF, WEBP, BMP.";
                return null;
            }

            // 2. Validate the size (max 5 MB)
            const int MaxBytes = 5 * 1024 * 1024;

            if (upload.PostedFile.ContentLength > MaxBytes)
            {
                errorMessage = "Image is too large. Maximum size is 5 MB.";
                return null;
            }

            // 3. Build a unique filename so two uploads with the same original name don't clash
            string originalName = System.IO.Path.GetFileNameWithoutExtension(upload.FileName);
            string uniqueName = Guid.NewGuid().ToString("N").Substring(0, 8);

            // Use the original name plus a short unique suffix
            // Sanitize the original name (strip anything that isn't a safe character)
            string safeName = System.Text.RegularExpressions.Regex.Replace(
                originalName,
                @"[^A-Za-z0-9_\-]",
                "_");

            string finalFileName = safeName + "_" + uniqueName + extension;

            // 4. Save to disk
            string folder = Server.MapPath("~/Assets/Images/Engine_Parts/");

            try
            {
                if (!System.IO.Directory.Exists(folder))
                {
                    System.IO.Directory.CreateDirectory(folder);
                }

                string fullPath = System.IO.Path.Combine(folder, finalFileName);

                upload.SaveAs(fullPath);

                return finalFileName;
            }
            catch (Exception ex)
            {
                errorMessage = "Could not save the image: " + ex.Message;
                return null;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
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
    }
}
