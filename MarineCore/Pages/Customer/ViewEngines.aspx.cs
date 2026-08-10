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

            //var engines = EngineDataAccess.GetEnginesByCustomer(customerId);
            var engines = EngineDataAccess.GetEnginesByCustomer(3);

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

            if (engine == null)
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

        /// <summary>
        /// TODO: confirm with the team how the logged-in customer's ID is stored after
        /// login (Session, Membership provider, custom auth cookie, etc.) and update this
        /// method accordingly. Assuming Session["CustomerID"] for now.
        /// </summary>
        /// 

        private int GetCurrentCustomerId()
        {
            if (Request.QueryString["id"] != null)
            {
                return Convert.ToInt32(Request.QueryString["id"]);
            }
            if (Session["CustomerID"] != null)
            {
                return Convert.ToInt32(Session["CustomerID"]);
            }
            return 3; // fallback
        }


        //private int GetCurrentCustomerId()
        //{
        //    if (Session["CustomerID"] != null)
        //    {
        //        return Convert.ToInt32(Session["CustomerID"]);
        //    }

        //    // Fallback for local testing before login/session wiring is in place
        //    return 1;
        //}
    }
}