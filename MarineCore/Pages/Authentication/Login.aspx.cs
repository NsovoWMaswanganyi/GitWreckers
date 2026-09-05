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
            if (Page.IsValid)
            {
                string username = txtUsername_text.Text;
                string password = txtPassword_text.Text;
                MarineCore.Models.Customer customer = new MarineCore.DataAccess.CustomerDataAccess().AuthenticateCustomer(username, password);
                if (customer != null)
                {
                    if (!customer.PortalAccess)
                    {
                        
                        Session["RevokedCustomerEmail"] = customer.EmailAddress;
                        Response.Redirect("~/Pages/Customer/PortalAccessRevoked.aspx");
                        return;
                    }

                    Session["CustomerID"] = customer.CustomerID;
                    Session["CustomerName"] = customer.CustomerFname;
                    // Normalize and check role
                    string role = (customer.UserRole ?? "").Trim();

                    if (role == "Admin")
                    {
                        Response.Redirect("~/Pages/Admin/AdminDashboard.aspx");
                    }
                    else if (role == "Customer")
                    {
                        Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");
                    }
                    else
                    {
                        if(customer.CustomerFname=="Admin")
                            Response.Redirect("~/Pages/Admin/AdminDashboard.aspx");
                        else Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");
                    }
                }
                else lblMessage.Text = "Invalid login credentials";
            }
        }
    }
}
