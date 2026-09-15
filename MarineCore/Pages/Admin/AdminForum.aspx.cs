using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

using CustomerModel = MarineCore.Models.Customer;

namespace MarineCore.Pages.Admin
{
    public partial class AdminForum : System.Web.UI.Page
    {
        private readonly CommunityController controller =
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
                int id;
                return int.TryParse(
                    Convert.ToString(Session["CustomerID"]),
                    out id)
                    ? id
                    : 0;
            }
        }


        private int SelectedForumID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["SelectedForumID"]),
                    out id)
                    ? id
                    : 0;
            }
            set
            {
                ViewState["SelectedForumID"] = value;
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


            CustomerModel me =
                customerDataAccess.GetCustomerById(CurrentCustomerID);


            if (me == null || !IsAdmin(me.UserRole))
            {
                Response.Redirect(
                    "~/Pages/Customer/CustomerDashboard.aspx");
                return;
            }


            if (!IsPostBack)
            {
                int forumID;

                if (int.TryParse(
                    Request.QueryString["forumID"],
                    out forumID))
                {
                    LoadForum(forumID);
                }
                else
                {
                    pnlNoForum.Visible = true;
                    pnlForum.Visible = false;
                }
            }
        }


        private static bool IsAdmin(string role)
        {
            role = (role ?? "").Trim();

            return role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                || role.Equals("Owner", StringComparison.OrdinalIgnoreCase);
        }


        // =========================================================
        // LOAD FORUM
        // =========================================================

        private void LoadForum(int forumID)
        {
            // Admin view uses isOwner: true — must be able to see the
            // forum even if it is paused or closed.
            Forum forum =
                controller.GetForum(
                    forumID,
                    CurrentCustomerID,
                    isOwner: true);

            if (forum == null)
            {
                pnlNoForum.Visible = true;
                pnlForum.Visible = false;
                return;
            }

            SelectedForumID = forumID;

            pnlNoForum.Visible = false;
            pnlForum.Visible = true;

            lblForumName.Text =
                Server.HtmlEncode(forum.ForumName);

            lblForumDescription.Text =
                Server.HtmlEncode(forum.Description ?? "");

            lblForumStatus.Text =
                Server.HtmlEncode(
                    (forum.Status ?? "").ToUpper());

            lblForumStatus.CssClass =
                "badge " +
                CommunityViewHelper.GetStatusBadgeClass(forum.Status);

            LoadAnnouncements();
            LoadPosts();
        }


        private void LoadAnnouncements()
        {
            rptAnnouncements.DataSource =
                controller.GetAnnouncements(SelectedForumID);

            rptAnnouncements.DataBind();
        }


        private void LoadPosts()
        {
            rptPosts.DataSource =
                controller.GetPosts(SelectedForumID);

            rptPosts.DataBind();
        }


        // =========================================================
        // ANNOUNCEMENTS
        // =========================================================

        protected void btnPostAnnouncement_Click(
            object sender,
            EventArgs e)
        {
            string content =
                (txtAnnouncement.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                lblAnnouncementMessage.Text =
                    "Please enter an announcement before publishing.";

                return;
            }

            controller.AddAnnouncement(
                SelectedForumID,
                CurrentCustomerID,
                content);

            txtAnnouncement.Text = "";
            lblAnnouncementMessage.Text = "";

            LoadAnnouncements();
        }


        protected void rptAnnouncements_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAnnouncement")
            {
                int announcementID =
                    Convert.ToInt32(e.CommandArgument);

                controller.DeleteAnnouncement(
                    announcementID,
                    CurrentCustomerID,
                    isOwner: true);

                LoadAnnouncements();
            }
        }


        protected void rptAnnouncements_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            // Nothing extra needed — the author is already announced
            // as "admin" by the label. Leave the hook for future use
            // (e.g. adding edit controls).
        }


        // =========================================================
        // POSTS
        // =========================================================

        protected void rptPosts_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int postID =
                Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "DeletePost":

                    controller.DeletePost(
                        postID,
                        CurrentCustomerID,
                        isOwner: true);

                    LoadPosts();
                    break;


                case "Pin":

                    controller.TogglePin(postID);
                    LoadPosts();
                    break;


                case "AdminReply":

                    TextBox txtAdminReply =
                        e.Item.FindControl("txtAdminReply") as TextBox;

                    if (txtAdminReply == null)
                    {
                        return;
                    }

                    string content =
                        (txtAdminReply.Text ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(content))
                    {
                        ShowPopup("Please enter a reply before submitting.");
                        return;
                    }

                    int replyID = controller.AddReplyAsOwner(
                        postID,
                        CurrentCustomerID,
                        content);

                    if (replyID == 0)
                    {
                        ShowPopup("Could not post reply. Please try again.");
                        return;
                    }

                    LoadPosts();
                    break;
            }
        }


        protected void rptPosts_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }


            ForumPost post =
                e.Item.DataItem as ForumPost;

            if (post == null)
            {
                return;
            }


            Literal litPostInitials =
                e.Item.FindControl("litPostInitials")
                as Literal;

            if (litPostInitials != null)
            {
                litPostInitials.Text =
                    Server.HtmlEncode(
                        CommunityViewHelper.GetInitials(
                            post.AuthorName));
            }


            Repeater rptReplies =
                e.Item.FindControl("rptReplies")
                as Repeater;

            if (rptReplies != null)
            {
                rptReplies.DataSource =
                    controller.GetReplies(post.PostID);

                rptReplies.DataBind();
            }
        }


        // =========================================================
        // REPLIES
        // =========================================================

        protected void rptReplies_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteReply")
            {
                int replyID =
                    Convert.ToInt32(e.CommandArgument);

                controller.DeleteReply(
                    replyID,
                    CurrentCustomerID,
                    isOwner: true);

                LoadPosts();
            }
        }


        protected void rptReplies_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }


            ForumReply reply =
                e.Item.DataItem as ForumReply;

            if (reply == null)
            {
                return;
            }


            Literal lit =
                e.Item.FindControl("litReplyInitials")
                as Literal;

            if (lit != null)
            {
                lit.Text =
                    Server.HtmlEncode(
                        CommunityViewHelper.GetInitials(
                            reply.AuthorName));
            }
        }


        // =========================================================
        // POPUP (optional helper)
        // =========================================================

        private void ShowPopup(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            string script = @"
                (function () {
                    var overlay = document.getElementById('popupOverlay');
                    if (overlay) { overlay.style.display = 'flex'; }
                })();
            ";

            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowPopup_" + Guid.NewGuid().ToString("N"),
                script,
                true);
        }
    }
}