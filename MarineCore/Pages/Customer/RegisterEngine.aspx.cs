using System;
using MarineCore.DataAccess;
using MarineCore.Models;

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

            Engine engine = new Engine
            {
                EngineSerialNo = serialNo,
                ModelNo = txtModel.Text.Trim(),
                YearOfManufacture = year,
                Horsepower = horsepower,
                FuelType = ddlFuelType.SelectedValue,
                Notes = txtNotes.Text.Trim(),
                CustomerID = customerId,
                PictureOfEngine = enginePicture.HasFile ? enginePicture.FileBytes : null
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
    }
}
