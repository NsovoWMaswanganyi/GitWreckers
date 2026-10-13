using MarineCore.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class AdminProfile : System.Web.UI.Page
    {
        private readonly CustomerDataAccess customerDataAccess = new CustomerDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProfile();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int customerId = GetCurrentCustomerId();
            bool saved = customerDataAccess.UpdateCustomerProfile(
                customerId,
                txtCellphone.Text.Trim(),
                txtPhysicalAddress.Text.Trim());

            ShowMessage(saved ? "Profile updated successfully." : "We could not update your profile right now.", saved);
            BindProfile();
        }

        private void BindProfile()
        {
            int customerId = GetCurrentCustomerId();
            MarineCore.Models.Customer customer = customerDataAccess.GetCustomerById(customerId);
            if (customer == null)
            {
                Response.Redirect("~/Pages/Authentication/Login.aspx");
                return;
            }

            litFullName.Text = Server.HtmlEncode(customer.CustomerFname + " " + customer.CustomerLname);
            txtEmail.Text = customer.EmailAddress;
            txtCellphone.Text = customer.CellphoneNo;
            txtPhysicalAddress.Text = customer.PhysicalAddress;

            litInactiveStatus.Text = customer.IsInactive ? "Flagged inactive" : "Active";
            litInactiveDate.Text = customer.DateFlaggedInactive.HasValue
                ? "Since " + customer.DateFlaggedInactive.Value.ToString("dd MMM yyyy")
                : "No inactive flag";
            litPortalStatus.Text = customer.PortalAccess ? "Allowed" : "Removed";
            pnlInactiveAction.Visible = customer.IsInactive;
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null && int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = success
                ? "maintenance-message maintenance-message--success"
                : "maintenance-message maintenance-message--danger";
            lblMessage.Visible = true;
        }
    }
}