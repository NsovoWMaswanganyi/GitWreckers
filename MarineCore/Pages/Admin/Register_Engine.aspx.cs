using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using static PdfSharp.Capabilities.Features;

namespace MarineCore.Pages.Admin
{
    public partial class Register_Customer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Engine engine = new Engine();

            engine.EngineSerialNo = txtSerialNo.Text;
            engine.ModelNo = txtModel.Text;
            engine.YearOfManufacture = Convert.ToInt32(txtYear.Text);
            engine.Horsepower = int.Parse(txtHorsepower.Text);
            engine.FuelType = ddlFuelType.SelectedValue;
            engine.Notes = txtNotes.Text;

            // Get customerID
            int customerID = Convert.ToInt32(Request.QueryString["id"]);
            engine.CustomerID = customerID;

            // ---- Save the uploaded image to disk (if any) ----
            string pictureFileName = null;
            string uploadError = null;

            if (enginePicture.HasFile)
            {
                pictureFileName = TrySaveEngineImage(enginePicture, out uploadError);

                if (uploadError != null)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = uploadError;
                    return;
                }
            }

            engine.enginePictureFileName = pictureFileName;

            if (EngineDataAccess.AddEngine(engine))
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Engine registered successfully.";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Sorry, we couldn't register your engine. Check your serial number, your engine is already registered to the system.";
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] == null)
            {
                lblMessage.Text = "Customer not found.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int customerId = Convert.ToInt32(Request.QueryString["id"]);

            // ---- Save the uploaded image to disk (if any) ----
            string pictureFileName = null;
            string uploadError = null;

            if (enginePicture != null && enginePicture.HasFile)
            {
                pictureFileName = TrySaveEngineImage(enginePicture, out uploadError);

                if (uploadError != null)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = uploadError;
                    return;
                }
            }

            Engine engine = new Engine
            {
                EngineSerialNo = txtSerialNo.Text.Trim(),
                CustomerID = customerId,
                ModelNo = txtModel.Text.Trim(),
                YearOfManufacture = Convert.ToInt32(txtYear.Text),
                Horsepower = int.Parse(txtHorsepower.Text),
                FuelType = ddlFuelType.SelectedValue,
                Notes = txtNotes.Text.Trim(),
                enginePictureFileName = pictureFileName
            };

            bool saved = EngineDataAccess.AddEngine(engine);

            if (saved)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Engine registered successfully.";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Failed to register engine.";
            }
        }
        /// <summary>
        /// Saves the uploaded file to ~/Assets/Images/Engines/ using a hash-based
        /// content-addressed filename. If the same file was uploaded before, it
        /// reuses the existing file (no duplicates). Returns the filename, or null
        /// on error with errorMessage set.
        /// </summary>
        private string TrySaveEngineImage(FileUpload upload, out string errorMessage)
        {
            errorMessage = null;

            if (upload == null || !upload.HasFile)
            {
                return null;
            }

            // 1. Validate the extension
            string extension = System.IO.Path
                .GetExtension(upload.FileName)
                .ToLowerInvariant();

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

            // 3. Read bytes and compute a SHA-256 hash of the content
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

            // 4. Build the filename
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

            // 5. Save to disk if it doesn't already exist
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