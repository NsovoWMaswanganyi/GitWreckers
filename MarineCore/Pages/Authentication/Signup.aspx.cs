using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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

                // Keep parent selected when child is active
                if (child.Selected)
                {
                    item.Selected = true;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string firstName = txtFname.Text;
            string lastName = txtLname.Text;
            string email = txtEmail.Text;
            string cellPhone = txtCell_Phone.Text;
            string physicalAddress = txtPhysical_Address.Text;
            string password = txtPassword.Text;
            Controller controller = new Controller();
            string[] exception = new string[1];
            int code = controller.MariceCore_SignUp(firstName, lastName, email, cellPhone, physicalAddress, password,exception);
            if(code == 1)
                {
                /*Session["Name"] = txtUsername.Text;*/
                Response.Redirect("~/Pages/Authentication/Login.aspx");

                //FormsAuthentication.RedirectFromLoginPage(txtUsername_text.Text, true);
            }
            else lblMessage.Text = "Invalid login credentials: " + exception[0];
        }
    }
}