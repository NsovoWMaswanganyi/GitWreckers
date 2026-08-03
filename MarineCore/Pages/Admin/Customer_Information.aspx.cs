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
            MarineCore.DataAccess.Customer customer = customerDA.GetCustomerById(customerId);

            lblCustomerID.Text = customer.customerID.ToString();
            lblName.Text = customer.customerFname;
            lblSurname.Text = customer.customerLname;
            lblPhysical.Text = customer.physicalAddress;
            txtPhone.Text = customer.phoneNumber;
            txtEmail.Text = customer.email;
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
    }
}