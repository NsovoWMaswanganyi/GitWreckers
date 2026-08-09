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
                string registration = Request.QueryString["reg"];

                if (!string.IsNullOrEmpty(registration))
                {
                    LoadEngine(registration);
                }
                else
                {
                    lblMessage.Text = "No engine registration was provided.";
                }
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