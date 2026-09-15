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


        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentCustomerID == 0)
            {
                Response.Redirect(
                    "~/Pages/Authentication/Login.aspx"
                );

                return;
            }


            MarineCore.Models.Customer currentCustomer =
    customerDataAccess.GetCustomerById(CurrentCustomerID);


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


        protected void rptForums_ItemCommand(object source,RepeaterCommandEventArgs e)
        {
            int forumId;
            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out forumId))
            {
                return;
            }

            // These commands run immediately without confirmation.
            // Pause/Close/Delete are now triggered via the popup's Yes button.
            if (e.CommandName == "OpenForum" ||
                e.CommandName == "ResumeForum" ||
                e.CommandName == "ReopenForum")
            {
                ExecuteForumCommand(e.CommandName, forumId);
            }
        }
        /*protected void rptForums_ItemCommand(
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
        }*/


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
        protected void rptForums_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            Forum forum = e.Item.DataItem as Forum;

            if (forum == null)
            {
                return;
            }

            Literal litForumName = e.Item.FindControl("litForumName") as Literal;
            if (litForumName != null)
            {
                litForumName.Text = Server.HtmlEncode(forum.ForumName);
            }

            Literal litStatus = e.Item.FindControl("litStatus") as Literal;
            if (litStatus != null)
            {
                litStatus.Text = Server.HtmlEncode(forum.Status);
            }

            Literal litDescription = e.Item.FindControl("litDescription") as Literal;
            if (litDescription != null)
            {
                litDescription.Text = Server.HtmlEncode(forum.Description ?? "");
            }

            System.Web.UI.HtmlControls.HtmlGenericControl spanBadge =
                e.Item.FindControl("spanStatusBadge") as System.Web.UI.HtmlControls.HtmlGenericControl;

            if (spanBadge != null)
            {
                spanBadge.Attributes["class"] =
                    "badge " + DataAccess.CommunityViewHelper.GetStatusBadgeClass(forum.Status);
            }
        }
        protected void btnOpenCreateModal_Click(object sender, EventArgs e)
        {
            string script = @"
        var modalEl = document.getElementById('createForumModal');
        var modal = new bootstrap.Modal(modalEl);
        modal.show();
    ";

            ClientScript.RegisterStartupScript(
                GetType(),
                "OpenCreateForumModal",
                script,
                true);
        }
        protected void btnConfirmYes_Click(object sender, EventArgs e)
        {
            string commandName = hdnCommandName.Value;
            string commandArgument = hdnCommandArgument.Value;

            // Clear the hidden fields so a refresh doesn't re-trigger
            hdnCommandName.Value = "";
            hdnCommandArgument.Value = "";

            if (string.IsNullOrWhiteSpace(commandName) ||
                string.IsNullOrWhiteSpace(commandArgument))
            {
                return;
            }

            int forumId;
            if (!int.TryParse(commandArgument, out forumId))
            {
                return;
            }

            // Reuse the existing switch logic
            ExecuteForumCommand(commandName, forumId);
        }
        private void ExecuteForumCommand(string commandName, int forumId)
        {
            switch (commandName)
            {
                case "OpenForum":

                    Response.Redirect(
                        "~/Pages/Admin/AdminForum.aspx?forumID=" + forumId);
                    break;

                case "PauseForum":
                    communityController.SetForumStatus(
                        forumId, "paused", CurrentCustomerID);
                    LoadForums();
                    break;

                case "ResumeForum":
                    communityController.SetForumStatus(
                        forumId, "active", CurrentCustomerID);
                    LoadForums();
                    break;

                case "CloseForum":
                    communityController.SetForumStatus(
                        forumId, "closed", CurrentCustomerID);
                    LoadForums();
                    break;

                case "ReopenForum":
                    communityController.SetForumStatus(
                        forumId, "active", CurrentCustomerID);
                    LoadForums();
                    break;

                case "DeleteForum":
                    communityController.SetForumStatus(
                        forumId, "deleted", CurrentCustomerID);
                    LoadForums();
                    break;
            }
        }
    }
}