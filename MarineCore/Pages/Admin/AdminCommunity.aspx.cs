using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using CustomerModel = MarineCore.Models.Customer;

namespace MarineCore.Pages.Admin
{
    public partial class AdminCommunity : System.Web.UI.Page
    {
        private readonly CommunityController communityController =
            new CommunityController();

        private readonly CustomerDataAccess customerDataAccess =
            new CustomerDataAccess();


        // =========================================================
        // SESSION
        // =========================================================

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


        // =========================================================
        // PAGE LOAD
        // =========================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentCustomerID == 0)
            {
                Response.Redirect(
                    "~/Pages/Authentication/Login.aspx");

                return;
            }


            CustomerModel currentCustomer =
                customerDataAccess.GetCustomerById(CurrentCustomerID);


            if (currentCustomer == null ||
                !string.Equals(
                    (currentCustomer.UserRole ?? "").Trim(),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect(
                    "~/Pages/Customer/CustomerDashboard.aspx");

                return;
            }


            if (!IsPostBack)
            {
                LoadForums();
            }
        }


        // =========================================================
        // LOAD FORUMS
        // =========================================================

        private void LoadForums()
        {
            List<Forum> forums =
                communityController.GetAllForumsForAdmin();

            rptForums.DataSource = forums;
            rptForums.DataBind();
        }


        // =========================================================
        // CREATE FORUM
        // =========================================================

        protected void btnCreateForum_Click(object sender, EventArgs e)
        {
            string forumName =
                txtForumName.Text.Trim();

            string description =
                txtDescription.Text.Trim();


            if (string.IsNullOrWhiteSpace(forumName))
            {
                ShowMessage(
                    "Please enter a forum name.",
                    "alert-danger");

                return;
            }


            try
            {
                int forumId =
                    communityController.CreateForum(
                        forumName,
                        description,
                        CurrentCustomerID);


                txtForumName.Text = "";
                txtDescription.Text = "";


                LoadForums();


                ShowMessage(
                    "Forum created successfully.",
                    "alert-success");
            }
            catch (Exception)
            {
                ShowMessage(
                    "The forum could not be created.",
                    "alert-danger");
            }
        }


        // =========================================================
        // FORUM REPEATER COMMANDS
        // =========================================================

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

            // Open / Resume / Reopen run immediately.
            // Pause / Close / Delete are handled via the confirm popup.
            if (e.CommandName == "OpenForum" ||
                e.CommandName == "ResumeForum" ||
                e.CommandName == "ReopenForum")
            {
                ExecuteForumCommand(e.CommandName, forumId);
            }
        }


        protected void rptForums_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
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

            Literal litForumName =
                e.Item.FindControl("litForumName") as Literal;

            if (litForumName != null)
            {
                litForumName.Text =
                    Server.HtmlEncode(forum.ForumName);
            }

            Literal litStatus =
                e.Item.FindControl("litStatus") as Literal;

            if (litStatus != null)
            {
                litStatus.Text =
                    Server.HtmlEncode(forum.Status);
            }

            Literal litDescription =
                e.Item.FindControl("litDescription") as Literal;

            if (litDescription != null)
            {
                litDescription.Text =
                    Server.HtmlEncode(forum.Description ?? "");
            }

            System.Web.UI.HtmlControls.HtmlGenericControl spanBadge =
                e.Item.FindControl("spanStatusBadge")
                as System.Web.UI.HtmlControls.HtmlGenericControl;

            if (spanBadge != null)
            {
                spanBadge.Attributes["class"] =
                    "badge " +
                    CommunityViewHelper.GetStatusBadgeClass(forum.Status);
            }
        }


        // =========================================================
        // CONFIRM POPUP — YES HANDLER
        // =========================================================

        protected void btnConfirmYes_AdminCommunity(
            object sender,
            EventArgs e)
        {
            string commandName = hdnCommandName.Value;
            string commandArgument = hdnCommandArgument.Value;

            // Clear hidden fields so a refresh doesn't re-trigger
            hdnCommandName.Value = "";
            hdnCommandArgument.Value = "";
            hdnCommandArgument2.Value = "";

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

            ExecuteForumCommand(commandName, forumId);
        }


        // =========================================================
        // FORUM COMMAND DISPATCH
        // =========================================================

        private void ExecuteForumCommand(
            string commandName,
            int forumId)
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


        // =========================================================
        // MESSAGE HELPER
        // =========================================================

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text =
                HttpUtility.HtmlEncode(message);

            lblMessage.CssClass =
                "alert d-block " + cssClass;

            lblMessage.Visible = true;
        }
    }
}