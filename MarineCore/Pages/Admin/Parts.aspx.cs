using System;
using System.Data;
using System.Web.UI.WebControls;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Admin
{
    public partial class Parts : System.Web.UI.Page
    {
        private string _selectedPartId
        {
            get
            {
                return (string)(ViewState["SelectedPartId"] ?? "");
            }

            set
            {
                ViewState["SelectedPartId"] = value;
            }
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
            string[] exceptionOccur = new string[1];
            DataTable dt = PartDataAccess.GetAllPartsWithImages(exceptionOccur);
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

            string[] exceptionOccur = new string[1];
            DataTable dt = PartDataAccess.SearchParts(searchTerm, exceptionOccur);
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
            string[] exceptionOccur = new string[1];
            DataTable dt = PartDataAccess.GetPartDetails(partID, exceptionOccur);
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMessage("Part not found.", "danger");
                return;
            }

            DataRow row = dt.Rows[0];
            txtPartID.Value = row["PartID"].ToString();
            txtPartName.Value = row["PartName"].ToString();
            txtUnitCost.Value = row["UnitCost"].ToString();
            txtQuantity.Value = row["QuantityInHand"].ToString();
            decimal unitCostValue = Convert.ToDecimal(row["UnitCost"]);
            decimal storedMarkupAmount = Convert.ToDecimal(row["MarkupPercentage"]);
            decimal computedPercent = unitCostValue > 0 ? Math.Round((storedMarkupAmount / unitCostValue) * 100m, 0, MidpointRounding.AwayFromZero) : 0m;
            string percentText = computedPercent.ToString("0");
            if (ddlMarkup.Items.FindByValue(percentText) != null)
            {
                ddlMarkup.SelectedValue = percentText;
            }
            else
            {
                ddlMarkup.SelectedIndex = 0;
            }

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
            string[] exceptionOccur = new string[1];
            string partName = txtPartName.Value.Trim();
            string unitCost = txtUnitCost.Value.Trim();
            string markupPercentText = ddlMarkup.SelectedValue;
            string quantity = txtQuantity.Value.Trim();
            if (string.IsNullOrEmpty(partName) && string.IsNullOrEmpty(unitCost) && string.IsNullOrEmpty(quantity) && !divPartID.Visible)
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

            if (string.IsNullOrEmpty(markupPercentText))
            {
                ShowMessage("Please select a markup percentage.", "danger");
                ddlMarkup.Focus();
                return;
            }

            decimal markupPercent = decimal.Parse(markupPercentText);
            decimal markupValue = unitCostValue * (markupPercent / 100m);
            string markup = markupValue.ToString("F2");
            if (string.IsNullOrEmpty(quantity) || !int.TryParse(quantity, out int quantityValue) || quantityValue < 0)
            {
                ShowMessage("Quantity must be a valid positive number.", "danger");
                txtQuantity.Focus();
                return;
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
                // Capture the OLD filename before the update, so we can
                // delete the orphaned file after the DB write succeeds.
                string oldPictureFileName = GetCurrentPartPictureFileName(partID);
                int result = PartDataAccess.UpdatePart(partID, partName, unitCost, markup, quantity, pictureFileName, exceptionOccur);
                if (result == 1)
                {
                    TryDeletePartImageIfReplaced(oldPictureFileName, pictureFileName);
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
                int result = PartDataAccess.AddPart(partName, unitCost, markup, quantity, pictureFileName, exceptionOccur);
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
        /// Saves the uploaded file to ~/Assets/Images/Engine_Parts/ using a
        /// hash-based content-addressed filename. Re-uploading the same file
        /// produces the same name and does not create a duplicate on disk.
        /// On failure, errorMessage is set and the return value is null.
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
            string[] allowed =
            {
                ".png",
                ".jpg",
                ".jpeg",
                ".gif",
                ".webp",
                ".bmp"
            };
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

            // 3. Read bytes and compute a SHA-256 hash of the content
            byte[] bytes = upload.FileBytes;
            string hash;
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha.ComputeHash(bytes);
                hash = BitConverter.ToString(hashBytes).Replace("-", "").Substring(0, 16).ToLowerInvariant();
            }

            // 4. Build the filename from the original name + content hash
            string originalName = System.IO.Path.GetFileNameWithoutExtension(upload.FileName);
            string safeName = System.Text.RegularExpressions.Regex.Replace(originalName, @"[^A-Za-z0-9_\-]", "_");
            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = "part";
            }

            string finalFileName = safeName + "_" + hash + extension;
            // 5. Save only if this exact content hasn't been saved before
            string folder = Server.MapPath("~/Assets/Images/Engine_Parts/");
            try
            {
                if (!System.IO.Directory.Exists(folder))
                {
                    System.IO.Directory.CreateDirectory(folder);
                }

                string fullPath = System.IO.Path.Combine(folder, finalFileName);
                if (!System.IO.File.Exists(fullPath))
                {
                    System.IO.File.WriteAllBytes(fullPath, bytes);
                }

                return finalFileName;
            }
            catch (Exception ex)
            {
                errorMessage = "Could not save the image: " + ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Reads the current picture filename for a part from the database.
        /// Used to know which file to delete after an update replaces it.
        /// </summary>
        private string GetCurrentPartPictureFileName(string partID)
        {
            //Controller controller = new Controller();
            string[] exceptionOccur = new string[1];
            DataTable dt = PartDataAccess.GetPartDetails(partID, exceptionOccur);
            if (dt == null || dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            // Guard: only read the column if it exists in the result.
            if (!dt.Columns.Contains("partPictureFileName"))
            {
                return null;
            }

            return row["partPictureFileName"] == DBNull.Value ? null : row["partPictureFileName"].ToString();
        }

        /// <summary>
        /// Deletes the previous part image from disk when a new one was uploaded
        /// and the filename actually changed. Does nothing if:
        ///   - there was no previous file
        ///   - no new file was uploaded
        ///   - the new file has the same name (same content, hash-based dedup)
        /// Never throws; a failed delete leaves a harmless orphan.
        /// </summary>
        private void TryDeletePartImageIfReplaced(string oldFileName, string newFileName)
        {
            if (string.IsNullOrWhiteSpace(oldFileName))
                return;
            if (string.IsNullOrWhiteSpace(newFileName))
                return;
            if (string.Equals(oldFileName, newFileName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                string folder = Server.MapPath("~/Assets/Images/Engine_Parts/");
                string fullPath = System.IO.Path.Combine(folder, oldFileName);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch
            {
            // Non-fatal.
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
            ddlMarkup.SelectedIndex = 0;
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
