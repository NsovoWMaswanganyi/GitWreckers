using MarineCore.DataAccess;
using MarineCore.Models;
using MarineCore.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class SubmitServiceRequest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadForm();
            }
        }

        /// <summary>
        /// Basic Success Scenario step 1-2: display the form, pre-populated with the
        /// customer's own details and a dropdown of their registered engines to pick
        /// from (per the lecturer's feedback - no free-text engine entry).
        /// </summary>
        private void LoadForm()
        {
            int customerId = GetCurrentCustomerId();
            CustomerDataAccess customerDA = new CustomerDataAccess();
            MarineCore.DataAccess.Customer customer = customerDA.GetCustomerById(customerId);
            if (customer != null)
            {
                litCustomerName.Text = customer.customerFname + " " + customer.customerLname;
                litContactNo.Text = customer.phoneNumber;
                litEmail.Text = customer.email;
            }

            var engines = EngineDataAccess.GetEnginesByCustomer(customerId);

            if (engines == null || engines.Count == 0)
            {
                pnlNoEngines.Visible = true;
                pnlForm.Visible = false;
                return;
            }

            ddlEngine.Items.Clear();
            ddlEngine.Items.Add(new ListItem("-- Select an engine --", ""));
            foreach (Engine engine in engines)
            {
                ddlEngine.Items.Add(new ListItem(
                    engine.ModelNo + " (Serial: " + engine.EngineSerialNo + ")",
                    engine.EngineSerialNo));
            }

            pnlNoEngines.Visible = false;
            pnlForm.Visible = true;
            pnlConfirmation.Visible = false;
        }

        /// <summary>
        /// Basic Success Scenario steps 3-5: save the request, send the acknowledgement,
        /// and show the customer a confirmation.
        /// </summary>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int customerId = GetCurrentCustomerId();
            string selectedSerialNo = ddlEngine.SelectedValue;

            // The dropdown only stores the serial number as its value; look the engine
            // back up to get its model name, since that's what ServiceRequest stores.
            Engine engine = EngineDataAccess.GetEngineBySerial(selectedSerialNo);
            if (engine == null)
            {
                // Shouldn't normally happen, but guard against a tampered/stale selection
                LoadForm();
                return;
            }

            var request = new ServiceRequest
            {
                EngineModel = engine.ModelNo,
                ServiceDescription = txtDescription.Text.Trim(),
                CustomerID = customerId
            };

            int newServiceId = ServiceRequestDataAccess.InsertServiceRequest(request);

            // Post-condition: an automated acknowledgement is sent to the customer.
            // Currently simulated - see EmailNotificationService for the TODO on real SMTP.
            EmailNotificationService.SendServiceRequestAcknowledgement(
                Server.MapPath("~/App_Data"), customerId, newServiceId, engine.ModelNo);

            litConfirmationMessage.Text =
                "Your service request has been submitted (Reference: #" + newServiceId + "). " +
                "You'll receive a confirmation shortly, and Mr. Marais will review your request soon.";

            pnlForm.Visible = false;
            pnlConfirmation.Visible = true;
        }

        /// <summary>
        /// TODO: same assumption as A300/A400 - Session["CustomerID"] until login/session
        /// handling is confirmed with the team.
        /// </summary>
        private int GetCurrentCustomerId()
        {
            if (Session["CustomerID"] != null)
            {
                return Convert.ToInt32(Session["CustomerID"]);
            }

            return 1;
        }
    }
}