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
                    Convert.ToString(Session["CustomerID"]), out id)
                    ? id : 0;
            }
        }


        private int SelectedForumID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["SelectedForumID"]), out id)
                    ? id : 0;
            }
            set { ViewState["SelectedForumID"] = value; }
        }


        private int EditingPostID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["EditingPostID"]), out id)
                    ? id : 0;
            }
            set { ViewState["EditingPostID"] = value; }
        }


        private int EditingReplyID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["EditingReplyID"]), out id)
                    ? id : 0;
            }
            set { ViewState["EditingReplyID"] = value; }
        }


        // =========================================================
        // PAGE LOAD
        // =========================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentCustomerID == 0)
            {
                Response.Redirect("~/Pages/Authentication/Login.aspx");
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
                    Request.QueryString["forumID"], out forumID))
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
        // LOADING
        // =========================================================

        private void LoadForum(int forumID)
        {
            Forum forum =
                controller.GetForum(forumID, CurrentCustomerID, true);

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
                Server.HtmlEncode((forum.Status ?? "").ToUpper());

            lblForumStatus.CssClass =
                "badge " +
                CommunityViewHelper.GetStatusBadgeClass(forum.Status);

            LoadAnnouncements();
            LoadPosts();
        }


        private void LoadAnnouncements()
        {
            if (SelectedForumID == 0) return;

            rptAnnouncements.DataSource =
                controller.GetAnnouncements(SelectedForumID);

            rptAnnouncements.DataBind();
        }


        private void LoadPosts()
        {
            if (SelectedForumID == 0) return;

            rptPosts.DataSource =
                controller.GetPosts(SelectedForumID);

            rptPosts.DataBind();
        }


        // =========================================================
        // ANNOUNCEMENTS
        // =========================================================

        protected void btnPostAnnouncement_Click(object sender, EventArgs e)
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
                SelectedForumID, CurrentCustomerID, content);

            txtAnnouncement.Text = "";
            lblAnnouncementMessage.Text = "";

            LoadAnnouncements();
        }


        protected void rptAnnouncements_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            // Deletions are dispatched via the confirm popup.
        }


        // =========================================================
        // POST COMMANDS
        // =========================================================

        protected void rptPosts_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int postID = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "Pin":

                    controller.TogglePin(postID);
                    LoadPosts();
                    break;


                case "AdminReply":

                    TextBox txtAdminReply =
                        e.Item.FindControl("txtAdminReply") as TextBox;

                    if (txtAdminReply == null) return;

                    string content =
                        (txtAdminReply.Text ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(content)) return;

                    int replyID = controller.AddReplyAsOwner(
                        postID, CurrentCustomerID, content);

                    if (replyID == 0)
                    {
                        ShowPopup("Could not post reply. Please try again.");
                        return;
                    }

                    LoadPosts();
                    break;


                /*case "EditPost":

                    EditingPostID = postID;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;


                case "SaveEditPost":

                    TextBox txtEditPost =
                        e.Item.FindControl("txtEditPost") as TextBox;

                    if (txtEditPost == null) return;

                    string newPostContent =
                        (txtEditPost.Text ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(newPostContent)) return;

                    controller.UpdatePost(
                        postID, CurrentCustomerID, true, newPostContent);

                    EditingPostID = 0;
                    LoadPosts();
                    break;
                */
                case "EditPost":
                    ShowPopup("Only the author can edit this post.");
                    return;

                case "SaveEditPost":
                    ShowPopup("Only the author can edit this post.");
                    return;

                case "CancelEdit":

                    EditingPostID = 0;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;
            }
        }


        // =========================================================
        // POST DATA BOUND
        // =========================================================

        protected void rptPosts_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            ForumPost post = e.Item.DataItem as ForumPost;
            if (post == null) return;


            // Post author initials
            Literal litPostInitials =
                e.Item.FindControl("litPostInitials") as Literal;

            if (litPostInitials != null)
            {
                litPostInitials.Text = Server.HtmlEncode(
                    CommunityViewHelper.GetInitials(post.AuthorName));
            }


            // Replies for this post
            Repeater rptReplies =
                e.Item.FindControl("rptReplies") as Repeater;

            if (rptReplies != null)
            {
                rptReplies.DataSource =
                    controller.GetReplies(post.PostID);

                rptReplies.DataBind();
            }


            // View / edit switch for the post itself
            Panel pnlPostView =
                e.Item.FindControl("pnlPostView") as Panel;

            Panel pnlPostEdit =
                e.Item.FindControl("pnlPostEdit") as Panel;

            bool editingThisPost = (EditingPostID == post.PostID);

            if (pnlPostView != null)
                pnlPostView.Visible = !editingThisPost;

            if (pnlPostEdit != null)
                pnlPostEdit.Visible = editingThisPost;
            LinkButton btnEditPost =e.Item.FindControl("btnEditPost") as LinkButton;

            if (btnEditPost != null)
            {
                // Admin view: never show edit — admins can delete but not edit.
                btnEditPost.Visible = false;
            }
        }


        // =========================================================
        // REPLY COMMANDS
        // =========================================================

        protected void rptReplies_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int replyID = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                /*case "EditReply":

                    EditingReplyID = replyID;
                    EditingPostID = 0;
                    LoadPosts();
                    break;


                case "SaveEditReply":

                    TextBox txtEditReply =
                        e.Item.FindControl("txtEditReply") as TextBox;

                    if (txtEditReply == null) return;

                    string newContent =
                        (txtEditReply.Text ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(newContent)) return;

                    controller.UpdateReply(
                        replyID, CurrentCustomerID, true, newContent);

                    EditingReplyID = 0;
                    LoadPosts();
                    break;*/
                case "EditReply":
                    ShowPopup("Only the author can edit this reply.");
                    return;

                case "SaveEditReply":
                    ShowPopup("Only the author can edit this reply.");
                    return;


                case "CancelEdit":

                    EditingPostID = 0;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;
            }
        }


        // =========================================================
        // REPLY DATA BOUND
        // =========================================================

        protected void rptReplies_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            ForumReply reply = e.Item.DataItem as ForumReply;
            if (reply == null) return;


            Literal lit =
                e.Item.FindControl("litReplyInitials") as Literal;

            if (lit != null)
            {
                lit.Text = Server.HtmlEncode(
                    CommunityViewHelper.GetInitials(reply.AuthorName));
            }


            Panel pnlReplyView =
                e.Item.FindControl("pnlReplyView") as Panel;

            Panel pnlReplyEdit =
                e.Item.FindControl("pnlReplyEdit") as Panel;

            bool editingThisReply = (EditingReplyID == reply.ReplyID);

            if (pnlReplyView != null)
                pnlReplyView.Visible = !editingThisReply;

            if (pnlReplyEdit != null)
                pnlReplyEdit.Visible = editingThisReply;
            LinkButton btnEditReply =e.Item.FindControl("btnEditReply") as LinkButton;

            if (btnEditReply != null)
            {
                btnEditReply.Visible = false;
            }
        }


        // =========================================================
        // CONFIRM POPUP — YES HANDLER
        // =========================================================

        protected void btnConfirmYes_AdminForum(
            object sender,
            EventArgs e)
        {
            string commandName = hdnCommandName.Value;
            string arg1Str = hdnCommandArgument.Value;
            string arg2Str = hdnCommandArgument2.Value;

            hdnCommandName.Value = "";
            hdnCommandArgument.Value = "";
            hdnCommandArgument2.Value = "";

            if (string.IsNullOrWhiteSpace(commandName)) return;

            int arg1 = 0;
            int arg2 = 0;
            int.TryParse(arg1Str, out arg1);
            int.TryParse(arg2Str, out arg2);

            switch (commandName)
            {
                case "DeletePost":

                    controller.DeletePost(arg1, CurrentCustomerID, true);
                    LoadPosts();
                    break;


                case "DeleteReply":

                    controller.DeleteReply(arg1, CurrentCustomerID, true);
                    LoadPosts();
                    break;


                case "DeleteAnnouncement":

                    controller.DeleteAnnouncement(
                        arg1, CurrentCustomerID, true);

                    LoadAnnouncements();
                    break;
            }
        }


        // =========================================================
        // POPUP HELPER
        // =========================================================

        private void ShowPopup(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            string script = @"
                (function () {
                    var o = document.getElementById('popupOverlay');
                    if (o) { o.style.display = 'flex'; }
                })();
            ";

            if (ScriptManager.GetCurrent(Page) != null)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "ShowPopup_" + Guid.NewGuid().ToString("N"),
                    script,
                    true);
            }
            else
            {
                ClientScript.RegisterStartupScript(
                    GetType(),
                    "ShowPopup_" + Guid.NewGuid().ToString("N"),
                    script,
                    true);
            }
        }
    }
}