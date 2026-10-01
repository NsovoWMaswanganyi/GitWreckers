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
            Models.Customer customer = customerDA.GetCustomerById(customerId);
            if (customer != null)
            {
                litCustomerName.Text = customer.CustomerFname + " " + customer.CustomerLname;
                litContactNo.Text = customer.CellphoneNo;
                litEmail.Text = customer.EmailAddress;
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
            if (engine == null || engine.CustomerID != customerId)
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

            int newServiceId;
            try
            {
                newServiceId = ServiceRequestDataAccess.InsertServiceRequest(request);
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                bookingError.IsValid = false;
                bookingError.ErrorMessage = "We could not submit your request. Please try again.";
                return;
            }
            if (newServiceId == -1)
            {
                bookingError.IsValid = false;
                bookingError.ErrorMessage = "You already have an active service request. You can book again once the service is completed. Check Service Status for updates.";
                return;
            }
            new CustomerDataAccess().ClearInactiveFlag(customerId);

            // The booking is already saved; email failure must not invite a duplicate retry.
            bool emailSent = true;
            try
            {
                EmailNotificationService.SendServiceRequestAcknowledgement(
                    Server.MapPath("~/App_Data"), customerId, newServiceId, engine.ModelNo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                emailSent = false;
            }

            litConfirmationMessage.Text =
                "Your service request has been submitted (Reference: #" + newServiceId + "). " +
                "The workshop will review your request soon." +
                (emailSent ? "" : " The confirmation email could not be sent, but your booking is saved.");

            pnlForm.Visible = false;
            pnlConfirmation.Visible = true;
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
