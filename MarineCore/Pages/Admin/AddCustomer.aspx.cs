using System;
using System.Data.SqlClient;
using System.Net.Mail;
using MarineCore.DataAccess;
using MarineCore.Services;

namespace MarineCore.Pages.Admin
{
    public partial class AddCustomer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            var customer = int.TryParse(Convert.ToString(Session["CustomerID"]), out id)
                ? new CustomerDataAccess().GetCustomerById(id) : null;
            if (customer == null || !customer.PortalAccess ||
                !(string.Equals(customer.UserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                  (string.IsNullOrWhiteSpace(customer.UserRole) && customer.CustomerFname == "Admin")))
            {
                Response.Redirect("~/Pages/Authentication/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                Fields.Visible = false;
                return;
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!Fields.Visible || !Page.IsValid) return;
            if (Password.Text != ConfirmPassword.Text) { Message.Text = "Passwords do not match."; return; }
            string email = Email.Text.Trim();
            try { var address = new MailAddress(email); if (address.Address != email) throw new FormatException(); }
            catch (FormatException) { Message.Text = "Enter a valid email address."; return; }
            int customerId;
            try
            {
                var data = new CustomerDataAccess();
                if (data.EmailAddressExists(email)) { Message.Text = "This email address is already registered."; return; }
                customerId = data.CreateCustomer(FirstName.Text.Trim(), LastName.Text.Trim(), email,
                    Phone.Text.Trim(), Address.Text.Trim(), Password.Text);
            }
            catch (InvalidOperationException) { Message.Text = "This email address is already registered."; return; }
            catch (SqlException ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); Message.Text = "The customer could not be added. Please try again."; return; }
            Fields.Visible = false;
            Message.Text = "Customer #" + customerId + " added successfully.";
            try
            {
                EmailNotificationService.SendWelcomeEmail(Server.MapPath("~/App_Data"), customerId, email, Password.Text, email);
                NotificationDataAccess.AddNotification("WELCOME-" + customerId, "Registration confirmation sent to " + email, 0m, customerId, "Registration");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                Message.Text += " The confirmation email could not be sent. Please check the email configuration.";
            }
        }
    }
}
