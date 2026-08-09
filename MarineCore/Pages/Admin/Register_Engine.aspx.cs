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

            // Upload picture
            if (enginePicture.HasFile)
            {
                engine.PictureOfEngine = enginePicture.FileBytes;
            }
            else
            {
                engine.PictureOfEngine = null;
            }

            //EngineDataAccess da = new EngineDataAccess();

            if (EngineDataAccess.AddEngine(engine))
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Engine registered successfully.";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Unable to register engine.";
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

            Engine engine = new Engine
            {
                EngineSerialNo = txtSerialNo.Text.Trim(),
                CustomerID = customerId,
                ModelNo = txtModel.Text.Trim(),
                YearOfManufacture = Convert.ToInt32(txtYear.Text),
                Horsepower = int.Parse(txtHorsepower.Text),
                FuelType = ddlFuelType.SelectedValue,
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