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
            try
            {
                if (Session["CustomerID"] == null)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "No customer has been selected.";
                    return;
                }

                Engine engine = new Engine
                {
                    EngineSerialNo = txtSerialNo.Text.Trim(),
                    CustomerID = Convert.ToInt32(Session["CustomerID"]),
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
                    lblMessage.Text = "Engine saved successfully.";

                    // Optional: Clear the form
                    txtSerialNo.Text = "";
                    txtModel.Text = "";
                    txtYear.Text = "";
                    txtHorsepower.Text = "";
                    txtFuelType.Text = "";
                    txtNotes.Text = "";
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Engine could not be saved.";
                }
            }
            catch (FormatException)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please enter valid numeric values for Year and Horsepower.";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "An error occurred: " + ex.Message;
            }
        }
    }
}