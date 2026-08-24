using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Notification_Sample : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Service_SpecificID"] != null)
            {
                string receivedValue = Session["Service_SpecificID"].ToString();
                //lblMessage.Text = "The value from session is: " + receivedValue;
                //txtServiceID.Text = receivedValue;
                Controller controller = new Controller();
                string[] output = controller.NotificationDetails(receivedValue);
                txtJobNumber.Text = output[0];
                txtAmountDue.Text = "R "+ output[1];
                txtWorkSummary.Text = output[2];
                lblMessage.Text = "Service Completed, Notification sent.";
            }

        }

        protected void btnDone_Notification_View_Click(object sender, EventArgs e)
        {
            // 2. Inject JavaScript to show the popup after the postback completes
            string script = "document.getElementById('popupOverlay').classList.add('show-popup');";
            ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", script, true);

            lblMessage.Text = "Preview Done.";            
        }
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            Response.Redirect("~/Pages/Admin/Update_Service_Request.aspx");
        }
    }
}