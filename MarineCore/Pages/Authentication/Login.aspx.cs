using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Authentication
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            txtPassword_text.EnableViewState = false;
            if (!IsPostBack)
            {
                object expiry = Session["RegistrationLoginExpires"];
                if (Request.QueryString["registered"] == "1" && expiry is DateTime &&
                    (DateTime)expiry > DateTime.UtcNow)
                {
                    txtUsername_text.Text = Session["RegistrationLoginEmail"] as string ?? "";
                    txtPassword_text.Attributes["value"] = Session["RegistrationLoginPassword"] as string ?? "";
                }
                Session.Remove("RegistrationLoginEmail");
                Session.Remove("RegistrationLoginPassword");
                Session.Remove("RegistrationLoginExpires");
            }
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

                // Keep parent selected when child is active
                if (child.Selected)
                {
                    item.Selected = true;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string username = txtUsername_text.Text;
            string password = txtPassword_text.Text;

            MarineCore.Models.Customer customer =
                new MarineCore.DataAccess.CustomerDataAccess()
                    .AuthenticateCustomer(username, password);

            if (customer == null)
            {
                lblMessage.Text = "Invalid login credentials";
                return;
            }

            if (!customer.PortalAccess)
            {
                Session["RevokedCustomerEmail"] = customer.EmailAddress;
                Response.Redirect("~/Pages/Customer/PortalAccessRevoked.aspx");
                return;
            }

            Session["CustomerID"] = customer.CustomerID;
            Session["CustomerName"] = customer.CustomerFname;
            Session["UserRole"] = customer.UserRole;

            string role = (customer.UserRole ?? "").Trim();

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                role.Equals("Owner", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Pages/Admin/AdminDashboard.aspx");
            }
            else
            {
                Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");
            }
        }
    }
}
