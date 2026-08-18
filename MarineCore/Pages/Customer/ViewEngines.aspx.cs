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
