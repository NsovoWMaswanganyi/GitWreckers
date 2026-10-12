using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class RegisterEngine : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int customerId = GetCurrentCustomerId();

            int year;
            int horsepower;
            if (!int.TryParse(txtYear.Text.Trim(), out year) || !int.TryParse(txtHorsepower.Text.Trim(), out horsepower))
            {
                ShowMessage("Please enter valid numbers for year and horsepower.", false);
                return;
            }

            if (year < 1980 || year > 9999)
            {
                ShowMessage("Please enter a 4-digit year from 1980 onwards.", false);
                return;
            }

            if (horsepower < 0)
            {
                ShowMessage("Horsepower cannot be negative.", false);
                return;
            }

            string serialNo = txtSerialNo.Text.Trim();
            if (EngineDataAccess.GetEngineBySerial(serialNo) != null)
            {
                ShowMessage("That serial number is already registered.", false);
                return;
            }

            // ---- Save the uploaded image to disk (if any) ----
            string pictureFileName = null;
            string uploadError = null;

            if (enginePicture.HasFile)
            {
                pictureFileName = TrySaveEngineImage(enginePicture, out uploadError);

                if (uploadError != null)
                {
                    ShowMessage(uploadError, false);
                    return;
                }
            }

            Engine engine = new Engine
            {
                EngineSerialNo = serialNo,
                ModelNo = txtModel.Text.Trim(),
                YearOfManufacture = year,
                Horsepower = horsepower,
                FuelType = ddlFuelType.SelectedValue,
                Notes = txtNotes.Text.Trim(),
                CustomerID = customerId,
                enginePictureFileName = pictureFileName
            };

            if (EngineDataAccess.AddEngine(engine))
            {
                ShowMessage("Engine registered successfully. You can now use it for service requests.", true);
                ClearForm();
                return;
            }

            ShowMessage("Unable to register engine right now. Please try again.", false);
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null && int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = success
                ? "maintenance-message maintenance-message--success"
                : "maintenance-message maintenance-message--danger";
            lblMessage.Visible = true;
        }

        private void ClearForm()
        {
            txtSerialNo.Text = "";
            txtModel.Text = "";
            txtYear.Text = "";
            txtHorsepower.Text = "";
            ddlFuelType.SelectedIndex = 0;
            txtNotes.Text = "";
        }
        private string TrySaveEngineImage(FileUpload upload, out string errorMessage)
        {
            errorMessage = null;

            if (upload == null || !upload.HasFile)
            {
                return null;
            }

            string extension = System.IO.Path
                .GetExtension(upload.FileName)
                .ToLowerInvariant();

            string[] allowed = { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp" };

            if (Array.IndexOf(allowed, extension) < 0)
            {
                errorMessage = "Unsupported image format. Allowed: PNG, JPG, JPEG, GIF, WEBP, BMP.";
                return null;
            }

            const int MaxBytes = 5 * 1024 * 1024;

            if (upload.PostedFile.ContentLength > MaxBytes)
            {
                errorMessage = "Image is too large. Maximum size is 5 MB.";
                return null;
            }

            byte[] bytes = upload.FileBytes;

            string hash;

            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha.ComputeHash(bytes);
                hash = BitConverter.ToString(hashBytes)
                    .Replace("-", "")
                    .Substring(0, 16)
                    .ToLowerInvariant();
            }

            string originalName = System.IO.Path
                .GetFileNameWithoutExtension(upload.FileName);

            string safeName = System.Text.RegularExpressions.Regex.Replace(
                originalName,
                @"[^A-Za-z0-9_\-]",
                "_");

            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = "engine";
            }

            string finalFileName = safeName + "_" + hash + extension;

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
    }
}
