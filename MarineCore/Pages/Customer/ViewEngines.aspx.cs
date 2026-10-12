using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MarineCore.Models;
using MarineCore.DataAccess;

namespace MarineCore.Pages.Customer
{
    public partial class ViewEngines : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEngineList();
            }
        }

        /// <summary>
        /// Basic Success Scenario steps 1-4: query the DB for all engines belonging
        /// to the logged-in customer and display them.
        /// </summary>
        private void LoadEngineList()
        {
            int customerId = GetCurrentCustomerId();

            var engines = EngineDataAccess.GetEnginesByCustomer(customerId);

            if (engines == null || engines.Count == 0)
            {
                pnlEmptyState.Visible = true;
                rptEngines.Visible = false;
            }
            else
            {
                pnlEmptyState.Visible = false;
                rptEngines.Visible = true;
                rptEngines.DataSource = engines;
                rptEngines.DataBind();
            }

            pnlList.Visible = true;
            pnlDetails.Visible = false;
        }

        /// <summary>
        /// Handles the "View Details" click on a specific engine card.
        /// </summary>
        protected void rptEngines_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                string serialNo = e.CommandArgument.ToString();
                ShowEngineDetails(serialNo);
            }
        }

        /// <summary>
        /// Post-condition: the selected engine's details are displayed read-only.
        /// </summary>
        private void ShowEngineDetails(string engineSerialNo)
        {
            Engine engine = EngineDataAccess.GetEngineBySerial(engineSerialNo);

            if (engine == null || engine.CustomerID != GetCurrentCustomerId())
            {
                // Shouldn't normally happen, but guard against a stale/invalid serial number
                LoadEngineList();
                return;
            }

            litSerialNo.Text = engine.EngineSerialNo;
            litModel.Text = engine.ModelNo;
            litYear.Text = engine.YearOfManufacture.ToString();
            litHorsepower.Text = engine.Horsepower.ToString();
            litFuelType.Text = engine.FuelType;
            litNotes.Text = string.IsNullOrWhiteSpace(engine.Notes) ? "-" : engine.Notes;
            hfSelectedSerialNo.Value = engine.EngineSerialNo;
            txtEditModel.Text = engine.ModelNo;
            txtEditYear.Text = engine.YearOfManufacture.ToString();
            txtEditHorsepower.Text = engine.Horsepower.ToString();
            if (ddlEditFuelType.Items.FindByValue(engine.FuelType) != null)
            {
                ddlEditFuelType.SelectedValue = engine.FuelType;
            }
            txtEditNotes.Text = engine.Notes;
            lblEngineUpdateMessage.Visible = false;

            if (engine.HasPicture)
            {
                imgEngineDetail.ImageUrl = MarineCore.Models.ImageHelper.GetEngineImageUrl(this.Page, engine.enginePictureFileName); 
                imgEngineDetail.Visible = true;
                iconEngineDetail.Visible = false;
            }
            else
            {
                imgEngineDetail.Visible = false;
                iconEngineDetail.Visible = true;
            }

            // A400 (View service status) takes the engine serial number as a query string parameter
            lnkViewServiceStatus.NavigateUrl = "ViewServiceStatus.aspx?serialNo=" +
                Server.UrlEncode(engine.EngineSerialNo);

            pnlList.Visible = false;
            pnlDetails.Visible = true;
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            LoadEngineList();
        }

        protected void btnSaveEngineChanges_Click(object sender, EventArgs e)
        {
            string serialNo = hfSelectedSerialNo.Value;
            int customerId = GetCurrentCustomerId();
            Engine existingEngine = EngineDataAccess.GetEngineBySerial(serialNo);

            if (existingEngine == null || existingEngine.CustomerID != customerId)
            {
                ShowEngineUpdateMessage("We could not find that engine under your account.", false);
                return;
            }

            int year;
            int horsepower;
            if (!int.TryParse(txtEditYear.Text.Trim(), out year) ||
                !int.TryParse(txtEditHorsepower.Text.Trim(), out horsepower))
            {
                ShowEngineUpdateMessage("Please enter valid numbers for year and horsepower.", false);
                return;
            }

            if (year < 1980 || year > 9999)
            {
                ShowEngineUpdateMessage("Please enter a 4-digit year from 1980 onwards.", false);
                return;
            }

            if (horsepower < 0)
            {
                ShowEngineUpdateMessage("Horsepower cannot be negative.", false);
                return;
            }
            string oldPictureFileName = existingEngine.enginePictureFileName;
            string newPictureFileName = null;
            string uploadError = null;

            if (uploadEditEnginePicture.HasFile)
            {
                newPictureFileName = TrySaveEngineImage(
                    uploadEditEnginePicture,
                    out uploadError);

                if (uploadError != null)
                {
                    ShowEngineUpdateMessage(uploadError, false);
                    return;
                }
            }
            Engine updatedEngine = new Engine
            {
                EngineSerialNo = existingEngine.EngineSerialNo,
                CustomerID = customerId,
                ModelNo = txtEditModel.Text.Trim(),
                YearOfManufacture = year,
                Horsepower = horsepower,
                FuelType = ddlEditFuelType.SelectedValue,
                Notes = txtEditNotes.Text.Trim(),
                enginePictureFileName = newPictureFileName
            };

            if (!EngineDataAccess.UpdateEngineDetails(updatedEngine, uploadEditEnginePicture.HasFile))
            {
                ShowEngineUpdateMessage("Unable to update this engine right now. Please try again.", false);
                return;
            }

            TryDeleteEngineImageIfReplaced(oldPictureFileName, newPictureFileName);

            ShowEngineDetails(serialNo);
            ShowEngineUpdateMessage("Engine details updated successfully.", true);
        }
        /// <summary>
        /// Saves the uploaded file to ~/Assets/Images/Engines/ and returns
        /// the resulting filename (without path). On failure, errorMessage is set
        /// to a user-readable string and the return value is null.
        /// </summary>
        private string TrySaveEngineImage(FileUpload upload, out string errorMessage)
        {
            errorMessage = null;

            if (upload == null || !upload.HasFile)
            {
                return null;
            }

            // 1. Validate extension
            string extension = System.IO.Path
                .GetExtension(upload.FileName)
                .ToLowerInvariant();

            string[] allowed = { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp" };

            if (Array.IndexOf(allowed, extension) < 0)
            {
                errorMessage = "Unsupported image format. Allowed: PNG, JPG, JPEG, GIF, WEBP, BMP.";
                return null;
            }

            // 2. Validate size
            const int MaxBytes = 5 * 1024 * 1024;

            if (upload.PostedFile.ContentLength > MaxBytes)
            {
                errorMessage = "Image is too large. Maximum size is 5 MB.";
                return null;
            }

            // 3. Read bytes once
            byte[] bytes = upload.FileBytes;

            // 4. Hash the content — SHA-256, first 16 hex chars
            string hash;

            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha.ComputeHash(bytes);
                hash = BitConverter.ToString(hashBytes)
                    .Replace("-", "")
                    .Substring(0, 16)
                    .ToLowerInvariant();
            }

            // 5. Build the filename from original name + hash
            string originalName = System.IO.Path
                .GetFileNameWithoutExtension(upload.FileName);

            string safeName = System.Text.RegularExpressions.Regex.Replace(
                originalName,
                @"[^A-Za-z0-9_\-]",
                "_");

            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = "image";
            }

            string finalFileName = safeName + "_" + hash + extension;

            // 6. If the file already exists with this hash, skip writing.
            //    The name is content-addressed, so same content = same name = no duplicate.
            string folder = Server.MapPath("~/Assets/Images/Engines/");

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
        /// Deletes the previous image file from disk if a new one was uploaded and
        /// the filename actually changed. Does nothing if the filenames match
        /// (same image re-uploaded) or if either name is null/empty.
        /// Never throws — a failed delete is silent (harmless orphan).
        /// </summary>
        private void TryDeleteEngineImageIfReplaced(string oldFileName, string newFileName)
        {
            if (string.IsNullOrWhiteSpace(oldFileName)) return;
            if (string.IsNullOrWhiteSpace(newFileName)) return;

            if (string.Equals(oldFileName, newFileName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Check: is any other engine still using this file?
            // We need a method that counts references — add to EngineDataAccess.
            int refs = EngineDataAccess.CountEnginesWithPicture(oldFileName);

            if (refs > 0)
            {
                return; // still in use, do not delete
            }

            try
            {
                string folder = Server.MapPath("~/Assets/Images/Engines/");
                string fullPath = System.IO.Path.Combine(folder, oldFileName);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch { }
        }

        private void ShowEngineUpdateMessage(string message, bool success)
        {
            lblEngineUpdateMessage.Text = Server.HtmlEncode(message);
            lblEngineUpdateMessage.CssClass = success
                ? "maintenance-message maintenance-message--success"
                : "maintenance-message maintenance-message--danger";
            lblEngineUpdateMessage.Visible = true;
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null &&
                int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }
    }
}
