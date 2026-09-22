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
                imgEngineDetail.ImageUrl = "~/Handlers/ImageHandler.ashx?entity=engine&id=" +
                    Server.UrlEncode(engine.EngineSerialNo);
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

            Engine updatedEngine = new Engine
            {
                EngineSerialNo = existingEngine.EngineSerialNo,
                CustomerID = customerId,
                ModelNo = txtEditModel.Text.Trim(),
                YearOfManufacture = year,
                Horsepower = horsepower,
                FuelType = ddlEditFuelType.SelectedValue,
                Notes = txtEditNotes.Text.Trim(),
                PictureOfEngine = uploadEditEnginePicture.HasFile ? uploadEditEnginePicture.FileBytes : null
            };

            if (EngineDataAccess.UpdateEngineDetails(updatedEngine, uploadEditEnginePicture.HasFile))
            {
                ShowEngineUpdateMessage("Engine details updated successfully.", true);
                ShowEngineDetails(serialNo);
                ShowEngineUpdateMessage("Engine details updated successfully.", true);
                return;
            }

            ShowEngineUpdateMessage("Unable to update this engine right now. Please try again.", false);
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
