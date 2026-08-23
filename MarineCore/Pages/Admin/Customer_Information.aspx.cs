using MarineCore.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Customer_Information : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string customerID = Request.QueryString["id"];

                Inside_Service_Menu.Items[0].NavigateUrl =
                    "~/Pages/Admin/Register_Engine.aspx?id=" + customerID;

                Inside_Service_Menu.Items[1].NavigateUrl =
                    "~/Pages/Admin/Customer_Profile.aspx?id=" + customerID;
                if (Request.QueryString["id"] != null)
                {
                    int customerId = Convert.ToInt32(Request.QueryString["id"]);

                    LoadCustomer(customerId);
                }
            }
        }
        private void LoadCustomer(int customerId)
        {
            CustomerDataAccess customerDA = new CustomerDataAccess();
            MarineCore.Models.Customer customer = customerDA.GetCustomerById(customerId);

            lblCustomerID.Text = customer.CustomerID.ToString();
            lblName.Text = customer.CustomerFname;
            lblSurname.Text = customer.CustomerLname;
            lblPhysical.Text = customer.PhysicalAddress;
            txtPhone.Text = customer.CellphoneNo;
            txtEmail.Text = customer.EmailAddress;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int customerID = Convert.ToInt32(lblCustomerID.Text);

            CustomerDataAccess customerDA = new CustomerDataAccess();

            bool updated = customerDA.updateCustomer(
                customerID,
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim());

            if (updated)
            {
                lblMessage.Text = "Your information was successfully updated.";
            }
            else
            {
                lblMessage.Text = "Update failed.";
            }
        }
        protected void btnRegisterEngine_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/RegisterEngine.aspx?id=" + Request.QueryString["id"]);
        }

        protected void btnAccessAbling_Click(object sender, MenuEventArgs e)
        {
            int customerID = Convert.ToInt32(Request.QueryString["id"]);

            CustomerDataAccess customerDA = new CustomerDataAccess();

            if (e.Item.Value == "Enable")
            {
                customerDA.UpdatePortalAccess(customerID, true);
                lblMessage.Text = "Portal access has been enabled.";
            }
            else if (e.Item.Value == "Disable")
            {
                customerDA.UpdatePortalAccess(customerID, false);
                lblMessage.Text = "Portal access has been disabled.";
            }
        }
    }
}
