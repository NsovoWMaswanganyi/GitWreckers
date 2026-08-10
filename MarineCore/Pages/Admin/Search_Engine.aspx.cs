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
                string serialNumber = Request.QueryString["serialNumber"];

                if (!string.IsNullOrEmpty(serialNumber))
                {
                    SearchEngine(serialNumber);
                }
                else
                {
                    lblMessage.Text = "No engine serial number was provided.";
                }
            }
            
        }

        private void SearchEngine(string serialNumber)
        {
            Engine engine = EngineDataAccess.GetEngineBySerial(serialNumber);

            if (engine != null)
            {
                lblCustomerID.Text = engine.CustomerID.ToString();
                lblSerialNo.Text = engine.EngineSerialNo;
                lblModelNo.Text = engine.ModelNo;
                lblYear.Text = engine.YearOfManufacture.ToString();
                lblHorsePower.Text = engine.Horsepower.ToString();
                lblFuelType.Text = engine.FuelType;

                lblMessage.Text = "";

                if (engine.HasPicture)
                {
                    enginePicture.ImageUrl =
                        "~/Handlers/ImageHandler.ashx?engineSerialNo="
                        + Server.UrlEncode(engine.EngineSerialNo);
                }
                else
                {
                    enginePicture.ImageUrl =
                        "~/Assets/Images/Engine-placeholder.png";
                }
            }
            else
            {
                lblMessage.Text =
                    "No engine found with serial number: " + serialNumber;

                enginePicture.ImageUrl =
                    "~/Assets/Images/Engine-placeholder.png";
            }
        }
        private void LoadEngine(string registration)
        {
            Engine engine = EngineDataAccess.GetEngineByRegistration(registration);

            if (engine != null)
            {
                lblSerialNo.Text = engine.EngineSerialNo;
                lblModelNo.Text = engine.ModelNo;
                lblYear.Text = engine.YearOfManufacture.ToString();
                lblHorsePower.Text = engine.Horsepower.ToString();
                lblFuelType.Text = engine.FuelType;
                lblCustomerID.Text = engine.CustomerID.ToString();

                if (engine.PictureOfEngine != null && engine.PictureOfEngine.Length > 0)
                {
                    string base64String =
                        Convert.ToBase64String(engine.PictureOfEngine);

                    enginePicture.ImageUrl =
                        "data:image/jpeg;base64," + base64String;
                }
            }
            else
            {
                lblMessage.Text = "No engine was found.";
            }
        }
    }
}