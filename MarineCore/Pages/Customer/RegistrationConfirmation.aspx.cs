using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    /// <summary>
    /// A900 (Generate registration confirmation).
    ///
    /// This page is a landing/confirmation screen only - it does NOT display the
    /// customer's actual credentials on screen (matching the initial UI mockup, which
    /// just says "check your email"). The real credential-sending happens via
    /// EmailNotificationService.SendWelcomeEmail(), called by whichever registration
    /// flow (A600) creates the account, BEFORE redirecting here.
    ///
    /// Expected handoff from A600 (once it's built):
    ///     EmailNotificationService.SendWelcomeEmail(
    ///         Server.MapPath("~/App_Data"), newCustomerId, username, tempPassword, customer.EmailAddress);
    ///     Session["RegistrationConfirmationEmail"] = customer.EmailAddress;
    ///     Response.Redirect("RegistrationConfirmation.aspx");
    /// </summary>
    public partial class RegistrationConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Session["RegistrationConfirmationEmail"] as string;

                litMessage.Text = string.IsNullOrEmpty(email)
                    ? "Your registration was successful. Check your email for your login credentials."
                    : "Your registration was successful. We've sent your login credentials to <strong>" +
                      Server.HtmlEncode(email) + "</strong>.";

                // One-time display only - clear it so refreshing this page (or navigating
                // back to it later) doesn't show a stale email address.
                Session.Remove("RegistrationConfirmationEmail");
            }
        }
    }
}