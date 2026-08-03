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
    public partial class Register_Customer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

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

            Engine engine = new Engine
            {
                EngineSerialNo = txtSerialNo.Text.Trim(),
                CustomerID = customerId,
                ModelNo = txtModel.Text.Trim(),
                YearOfManufacture = int.Parse(txtYear.Text),
                Horsepower = int.Parse(txtHorsepower.Text),
                FuelType = txtFuelType.Text.Trim(),
                Notes = txtNotes.Text.Trim()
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
    }
}