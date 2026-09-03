using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Search_Engine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!IsPostBack)
                {
                    string search = Request.QueryString["search"];
                    string serialNumber = Request.QueryString["serialNumber"];

                    // User performed a search
                    if (!string.IsNullOrEmpty(search))
                    {
                        LoadSearchResults(search);
                    }

                    // User selected a specific engine
                    else if (!string.IsNullOrEmpty(serialNumber))
                    {
                        LoadEngine(serialNumber);
                    }

                    else
                    {
                        lblMessage.Text = "Please enter an engine serial number.";
                    }
                }
            }
            
        }

        private void LoadSearchResults(string search)
        {
            List<Engine> engines =
                EngineDataAccess.GetEnginesBySearch(search);

            pnlSearchResults.Visible = true;
            pnlEngineDetails.Visible = false;

            if (engines.Count > 0)
            {
                gvEngineResults.DataSource = engines;
                gvEngineResults.DataBind();

                lblSearchMessage.Text =
                    engines.Count + " possible engine(s) found.";
            }
            else
            {
                lblSearchMessage.Text =
                    "No engines were found matching \"" +
                    Server.HtmlEncode(search) + "\".";

                gvEngineResults.DataSource = null;
                gvEngineResults.DataBind();
            }
        }

        /*private void LoadEngine(string registration)
        {
            Engine engine = EngineDataAccess.GetEngineByRegistration(registration);

            pnlSearchResults.Visible = false;
            pnlEngineDetails.Visible = true;

            if (engine != null)
            {
                lblSerialNo.Text = engine.EngineSerialNo;
                lblModelNo.Text = engine.ModelNo;
                lblYear.Text = engine.YearOfManufacture.ToString();
                lblHorsePower.Text = engine.Horsepower.ToString();
                lblFuelType.Text = engine.FuelType;

                if (engine.PictureOfEngine != null && engine.PictureOfEngine.Length > 0)
                {
                    string base64String =
                        Convert.ToBase64String(engine.PictureOfEngine);

                    pictureEngine.ImageUrl =
                        "data:image/jpeg;base64," + base64String;
                    pictureEngine.Visible = true;
                    iconEngine.Visible = false;
                }
                else
                {
                    pictureEngine.Visible = false;
                    iconEngine.Visible = true;
                }
                // A400 (View service status) takes the engine serial number as a query string parameter
                lnkServiceHistory.NavigateUrl = "ServiceHistory.aspx?serialNo=" +
                    Server.UrlEncode(engine.EngineSerialNo);

            }
            else
            {
                lblMessage.Text = "No engine was found.";
            }
        }*/

        private void LoadEngine(string registration)
        {
            Engine engine =
                EngineDataAccess.GetEngineByRegistration(registration);

            pnlSearchResults.Visible = false;
            pnlEngineDetails.Visible = true;

            if (engine != null)
            {
                lblSerialNo.Text = engine.EngineSerialNo;
                lblModelNo.Text = engine.ModelNo;
                lblYear.Text =
                    engine.YearOfManufacture.ToString();
                lblHorsePower.Text =
                    engine.Horsepower.ToString();
                lblFuelType.Text = engine.FuelType;

                if (engine.PictureOfEngine != null &&
                    engine.PictureOfEngine.Length > 0)
                {
                    string base64String =
                        Convert.ToBase64String(
                            engine.PictureOfEngine);

                    pictureEngine.ImageUrl =
                        "data:image/jpeg;base64," +
                        base64String;

                    pictureEngine.Visible = true;
                    iconEngine.Visible = false;
                }
                else
                {
                    pictureEngine.Visible = false;
                    iconEngine.Visible = true;
                }

                lnkServiceHistory.NavigateUrl =
                    "ServiceHistory.aspx?serialNo=" +
                    Server.UrlEncode(engine.EngineSerialNo);
            }
            else
            {
                lblMessage.Text = "No engine was found.";
            }
        }
        protected void gvEngineResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectEngine")
            {
                string serialNumber = e.CommandArgument.ToString();

                Response.Redirect(
                    "Search_Engine.aspx?serialNumber=" +
                    Server.UrlEncode(serialNumber));
            }
        }
    }
}