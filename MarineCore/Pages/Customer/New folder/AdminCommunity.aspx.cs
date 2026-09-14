using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class AdminCommunity : System.Web.UI.Page
    {
        private readonly CommunityController communityController =
            new CommunityController();

        private readonly CustomerDataAccess customerDataAccess =
            new CustomerDataAccess();


        protected int CurrentCustomerID
        {
            get
            {
                int customerId;

                if (int.TryParse(
                    Convert.ToString(Session["CustomerID"]),
                    out customerId))
                {
                    return customerId;
                }

                return 0;
            }
        }


        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(
                Convert.ToString(value)
            );
        }


        protected string GetStatusBadgeClass(string status)
        {
            switch ((status ?? "").ToLower())
            {
                case "active":
                    return "bg-success";

                case "paused":
                    return "bg-warning text-dark";

                case "closed":
                    return "bg-secondary";

                case "deleted":
                    return "bg-danger";

                default:
                    return "bg-secondary";
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentCustomerID == 0)
            {
                Response.Redirect(
                    "~/Pages/Authentication/Login.aspx"
                );

                return;
            }


            Customer currentCustomer =
                customerDataAccess.GetCustomerById(
                    CurrentCustomerID
                );


            if (currentCustomer == null ||
                !string.Equals(
                    (currentCustomer.UserRole ?? "").Trim(),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect(
                    "~/Pages/Customer/CustomerDashboard.aspx"
                );

                return;
            }


            if (!IsPostBack)
            {
                LoadForums();
            }
        }


        private void LoadForums()
        {
            List<Forum> forums =
                communityController.GetAllForumsForAdmin();

            rptForums.DataSource = forums;
            rptForums.DataBind();
        }


        protected void btnCreateForum_Click(
            object sender,
            EventArgs e)
        {
            string forumName =
                txtForumName.Text.Trim();

            string description =
                txtDescription.Text.Trim();


            if (string.IsNullOrWhiteSpace(forumName))
            {
                ShowMessage(
                    "Please enter a forum name.",
                    "alert-danger"
                );

                return;
            }


            try
            {
                int forumId =
                    communityController.CreateForum(
                        forumName,
                        description,
                        CurrentCustomerID
                    );


                txtForumName.Text = "";
                txtDescription.Text = "";


                LoadForums();


                ShowMessage(
                    "Forum created successfully.",
                    "alert-success"
                );
            }
            catch (Exception)
            {
                ShowMessage(
                    "The forum could not be created.",
                    "alert-danger"
                );
            }
        }


        protected void rptForums_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int forumId;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out forumId))
            {
                return;
            }


            switch (e.CommandName)
            {
                case "OpenForum":

                    Response.Redirect(
                        "~/Pages/Admin/AdminForum.aspx?forumId=" +
                        forumId
                    );

                    break;


                case "PauseForum":

                    communityController.SetForumStatus(
                        forumId,
                        "paused",
                        CurrentCustomerID
                    );

                    LoadForums();

                    break;


                case "ResumeForum":

                    communityController.SetForumStatus(
                        forumId,
                        "active",
                        CurrentCustomerID
                    );

                    LoadForums();

                    break;


                case "CloseForum":

                    communityController.SetForumStatus(
                        forumId,
                        "closed",
                        CurrentCustomerID
                    );

                    LoadForums();

                    break;


                case "ReopenForum":

                    communityController.SetForumStatus(
                        forumId,
                        "active",
                        CurrentCustomerID
                    );

                    LoadForums();

                    break;


                case "DeleteForum":

                    communityController.SetForumStatus(
                        forumId,
                        "deleted",
                        CurrentCustomerID
                    );

                    LoadForums();

                    break;
            }
        }


        private void ShowMessage(
            string message,
            string cssClass)
        {
            lblMessage.Text =
                HttpUtility.HtmlEncode(message);

            lblMessage.CssClass =
                "alert d-block " + cssClass;

            lblMessage.Visible = true;
        }
    }
}