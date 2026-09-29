using MarineCore.DataAccess;
using MarineCore.Models;
using MarineCore.Services;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Authentication
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SetSelectedMenuItem();
        }

        private void SetSelectedMenuItem()
        {
            string currentPage = Request.Url.AbsolutePath.ToLower();

            foreach (MenuItem item in loginSignUpNavBar.Items)
            {
                SetSelectedRecursively(item, currentPage);
            }
        }

        private void SetSelectedRecursively(MenuItem item, string currentPage)
        {
            if (item.NavigateUrl != null && item.NavigateUrl.ToLower().Contains(currentPage))
            {
                item.Selected = true;
            }

            foreach (MenuItem child in item.ChildItems)
            {
                SetSelectedRecursively(child, currentPage);

                if (child.Selected)
                {
                    item.Selected = true;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string firstName = txtFname.Text.Trim();
            string lastName = txtLname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string cellPhone = txtCell_Phone.Text.Trim();
            string physicalAddress = txtPhysical_Address.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            try
            {
                var customerDataAccess = new CustomerDataAccess();
                if (customerDataAccess.EmailAddressExists(email))
                {
                    lblMessage.Text = "This email address is already registered. Please log in or use a different email address.";
                    return;
                }

                int customerId = customerDataAccess.CreateCustomer(
                    firstName, lastName, email, cellPhone, physicalAddress, password);

                try
                {
                    EmailNotificationService.SendWelcomeEmail(
                        Server.MapPath("~/App_Data"), customerId, email, password, email);

                    NotificationDataAccess.AddNotification(
                        "WELCOME-" + customerId,
                        "Registration confirmation sent to " + email,
                        0m,
                        customerId,
                        "Registration");
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Your account was created, but the confirmation email could not be sent. " +
                        "Please ask the team to check the email setup. Details: " + Server.HtmlEncode(ex.Message);
                    return;
                }

                Session["RegistrationConfirmationEmail"] = email;
                Response.Redirect("~/Pages/Customer/RegistrationConfirmation.aspx");
            }
            catch (InvalidOperationException ex)
            {
                lblMessage.Text = Server.HtmlEncode(ex.Message);
            }
            catch (System.Data.SqlClient.SqlException)
            {
                lblMessage.Text = "We could not create your account. Please use a different email address or try again.";
            }
        }
    }
}
