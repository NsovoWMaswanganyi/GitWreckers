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
                Controller controller = new Controller();
                int code = controller.MarineCore_Login(username, password);              
                if (code==1)
                {
                    /*Session["Name"] = txtUsername.Text;*/
                    Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");

                    //FormsAuthentication.RedirectFromLoginPage(txtUsername_text.Text, true);
                }
                else lblMessage.Text = "Invalid login credentials";
            }
        }
    }
}