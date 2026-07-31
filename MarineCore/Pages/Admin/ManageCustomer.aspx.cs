using MarineCore.DataAccess;
using MarineCore.MasterPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class ManageCustomer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCustomers();
            }
        }
        private void LoadCustomers()
        {
            CustomerDataAccess customerDA = new CustomerDataAccess();

            customersList.DataSource = customerDA.getAllCustomers();
            customersList.DataBind();
        }
        
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CustomerDataAccess customerDA = new CustomerDataAccess();

            string search = txtSearchCustomer.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadCustomers();
            }
            else
            {
                customersList.DataSource = customerDA.searchCustomer(search);
                customersList.DataBind();
            }
        }
        protected void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            CustomerDataAccess customerDA = new CustomerDataAccess();
            string search = txtSearchCustomer.Text.Trim();

            // Get matching customers
            //var customers = customerDA.searchCustomer(search);

            customersList.DataSource = customerDA.searchCustomer(search);
            customersList.DataBind();
        }
        protected void customersList_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectCustomer")
            {
                //string customerID = e.CommandArgument.ToString();

                Response.Redirect("~/Pages/Admin/Customer_Information.aspx?id=" + e.CommandArgument);
            }
        }
    }
}