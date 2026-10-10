using MarineCore.DataAccess;
using MarineCore.MasterPages;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class Community : System.Web.UI.Page
    {
        private readonly CommunityController controller =
            new CommunityController();
        private readonly MessageController controllerTemp =
            new MessageController();


        // =========================================================
        // SESSION HELPERS
        // =========================================================

        private int CurrentCustomerID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(Session["CustomerID"]), out id)
                    ? id : 0;
            }
        }


        private bool IsOwner
        {
            get
            {
                string role = Convert.ToString(Session["UserRole"]);
                return role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                    || role.Equals("Owner", StringComparison.OrdinalIgnoreCase);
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


        private bool IsPaused
        {
            get
            {
                return ViewState["ForumIsPaused"] != null
                    && (bool)ViewState["ForumIsPaused"];
            }
            set { ViewState["ForumIsPaused"] = value; }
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
            // Load the tab badge count
            LoadMessagesTabBadge();
            if (!IsOwner)
            {
                btnCreateForum.Visible = false;
            }

            if (!IsPostBack)
            {
                LoadForums();

                int forumID;
                if (int.TryParse(Request.QueryString["forumID"], out forumID))
                {
                    SelectForum(forumID);
                }
            }
        }
       

        private void LoadMessagesTabBadge()
        {
            int unread = controllerTemp.GetUnreadCountForCustomer(CurrentCustomerID);

            if (unread > 0)
            {
                lblMessagesTabBadge.Text = unread.ToString();
                lblMessagesTabBadge.Visible = true;
            }
            else
            {
                lblMessagesTabBadge.Visible = false;
            }
        }

        // =========================================================
        // LOADING
        // =========================================================

        private void LoadForums()
        {
            rptForums.DataSource = controller.GetForums(CurrentCustomerID, IsOwner);
            rptForums.DataBind();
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

            rptPosts.DataSource = controller.GetPosts(SelectedForumID);
            rptPosts.DataBind();
        }


        private void SelectForum(int forumID)
        {
            Forum forum = controller.GetForum(forumID, CurrentCustomerID, IsOwner);

            if (forum == null)
            {
                pnlNoForum.Visible = true;
                pnlForum.Visible = false;
                return;
            }

            SelectedForumID = forumID;

            pnlNoForum.Visible = false;
            pnlForum.Visible = true;

            lblForumName.Text = Server.HtmlEncode(forum.ForumName);
            lblForumDescription.Text = Server.HtmlEncode(forum.Description ?? "");

            bool isMember = forum.IsMember;
            bool isPaused = string.Equals(
                forum.Status, "paused", StringComparison.OrdinalIgnoreCase);

            IsPaused = isPaused;
            bool hasAccepted = controller.HasAcceptedTerms(forumID, CurrentCustomerID);

            btnJoinForum.Visible = !hasAccepted && !isPaused;
            btnLeaveForum.Visible = hasAccepted && !isPaused;
            pnlCreatePost.Visible = hasAccepted && !isPaused;

            pnlForumPaused.Visible = isPaused;

            string customerName = Convert.ToString(Session["CustomerName"]);
            if (!string.IsNullOrWhiteSpace(customerName))
            {
                lblComposerInitial.Text =
                    customerName.Substring(0, 1).ToUpper();
            }

            LoadAnnouncements();
            LoadPosts();
        }


        // =========================================================
        // POPUP HELPERS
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

            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowPopup_" + Guid.NewGuid().ToString("N"),
                script,
                true);
        }


        // =========================================================
        // FORUM LIST COMMANDS
        // =========================================================

        protected void rptForums_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectForum")
            {
                SelectForum(Convert.ToInt32(e.CommandArgument));
            }
        }


        // =========================================================
        // CREATE FORUM (OWNER)
        // =========================================================

        protected void btnCreateForum_Click(object sender, EventArgs e)
        {
            if (!IsOwner) return;

            ClientScript.RegisterStartupScript(
                GetType(),
                "OpenForumModal",
                "openCreateForum();",
                true);
        }


        protected void btnSaveForum_Click(object sender, EventArgs e)
        {
            string name = txtForumName.Text.Trim();
            string description = txtForumDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name)) return;

            int forumID = controller.CreateForum(
                name, description, CurrentCustomerID);

            controller.JoinForum(forumID, CurrentCustomerID);

            txtForumName.Text = "";
            txtForumDescription.Text = "";

            LoadForums();
            SelectForum(forumID);
        }



        protected void btnConfirmJoin_Click(object sender, EventArgs e)
        {
            if (SelectedForumID == 0) return;

            controller.JoinForum(SelectedForumID, CurrentCustomerID);

            LoadForums();
            SelectForum(SelectedForumID);

            // Reset the checkbox in the browser
            string script =
                "var cb = document.getElementById('chkAcceptRules');" +
                "if (cb) cb.checked = false;" +
                "var b = document.getElementById('" + btnConfirmJoin.ClientID + "');" +
                "if (b) b.disabled = true;";

            ClientScript.RegisterStartupScript(
                GetType(),
                "ResetRulesCheckbox_" + Guid.NewGuid().ToString("N"),
                script,
                true);
        }


        protected void btnLeaveForum_Click(object sender, EventArgs e)
        {
            if (SelectedForumID == 0) return;

            string script = "showConfirmPopup('LeaveForum', " +
                SelectedForumID + ", 0, " +
                "'Leave this forum? You will need to rejoin to post again.');";

            ClientScript.RegisterStartupScript(
                GetType(),
                "ConfirmLeave",
                script,
                true);
        }


        // =========================================================
        // CREATE POST
        // =========================================================

        protected void btnPost_Click(object sender, EventArgs e)
        {
            string content = txtPost.Text.Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                lblPostMessage.Text = "Please enter something before posting.";
                return;
            }

            if (IsPaused)
            {
                ShowPopup("This forum is paused. You cannot post right now.");
                return;
            }

            int postID = controller.AddPost(
                SelectedForumID, CurrentCustomerID, content);

            if (postID == 0)
            {
                ShowPopup("You must join this active forum before posting.");
                return;
            }

            txtPost.Text = "";
            lblPostMessage.Text = "";

            LoadPosts();
            LoadForums();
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
                    if (IsOwner && !IsPaused)
                    {
                        controller.TogglePin(postID);
                        LoadPosts();
                    }
                    break;

                case "Reply":

                    if (IsPaused)
                    {
                        ShowPopup("This forum is paused. You cannot reply right now.");
                        return;
                    }

                    TextBox txtReply = e.Item.FindControl("txtReply") as TextBox;
                    if (txtReply == null) return;

                    string content = txtReply.Text.Trim();
                    if (string.IsNullOrWhiteSpace(content)) return;

                    int replyID = IsOwner
                        ? controller.AddReplyAsOwner(postID, CurrentCustomerID, content)
                        : controller.AddReply(postID, CurrentCustomerID, content);

                    if (replyID == 0)
                    {
                        ShowPopup("You must be a member of this forum to reply.");
                        return;
                    }

                    LoadPosts();
                    break;

                case "EditPost":
                    if (IsPaused)
                    {
                        ShowPopup("This forum is paused. You cannot edit posts right now.");
                        return;
                    }
                    EditingPostID = postID;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;

                case "SaveEditPost":

                    if (IsPaused)
                    {
                        ShowPopup("This forum is paused. You cannot edit posts right now.");
                        return;
                    }

                    TextBox txtEditPost =
                        e.Item.FindControl("txtEditPost") as TextBox;
                    if (txtEditPost == null) return;
                    // Always pass false — even if the current user is an admin,
                    // the SQL only matches when they are the author.
                    string newPostContent = (txtEditPost.Text ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(newPostContent)) return;

                    controller.UpdatePost(
                        postID, CurrentCustomerID, false, newPostContent);

                    EditingPostID = 0;
                    LoadPosts();
                    break;

                case "CancelEdit":
                    EditingPostID = 0;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;
            }
        }


        // =========================================================
        // ITEM DATA BOUND — POSTS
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

            Repeater rptReplies =
                e.Item.FindControl("rptReplies") as Repeater;

            if (rptReplies != null)
            {
                rptReplies.DataSource = controller.GetReplies(post.PostID);
                rptReplies.DataBind();
            }

            LinkButton btnPin = e.Item.FindControl("btnPin") as LinkButton;
            if (btnPin != null)
            {
                btnPin.Visible = IsOwner && !IsPaused;
            }

            LinkButton btnDeletePost =
                e.Item.FindControl("btnDeletePost") as LinkButton;

            if (btnDeletePost != null)
            {
                btnDeletePost.Visible =
                    (post.CustomerID == CurrentCustomerID || IsOwner)
                    && !IsPaused;
            }

            Panel pnlPostView =
                e.Item.FindControl("pnlPostView") as Panel;

            Panel pnlPostEdit =
                e.Item.FindControl("pnlPostEdit") as Panel;

            LinkButton btnEditPost =
                e.Item.FindControl("btnEditPost") as LinkButton;

            bool editingThisPost = (EditingPostID == post.PostID);

            if (pnlPostView != null)
                pnlPostView.Visible = !editingThisPost;

            if (pnlPostEdit != null)
                pnlPostEdit.Visible = editingThisPost;

            if (btnEditPost != null)
            {
                // Edit is author-only — admins cannot edit
                btnEditPost.Visible = (post.CustomerID == CurrentCustomerID)
                                      && !IsPaused;
            }

            if (IsPaused)
            {
                TextBox txtReply = e.Item.FindControl("txtReply") as TextBox;
                if (txtReply != null)
                {
                    txtReply.Enabled = false;
                    txtReply.Attributes["placeholder"] =
                        "This forum is paused.";
                }

                Button btnReply = e.Item.FindControl("btnReply") as Button;
                if (btnReply != null) btnReply.Enabled = false;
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
                case "EditReply":
                    if (IsPaused)
                    {
                        ShowPopup("This forum is paused.");
                        return;
                    }
                    EditingReplyID = replyID;
                    EditingPostID = 0;
                    LoadPosts();
                    break;

                case "SaveEditReply":

                    if (IsPaused)
                    {
                        ShowPopup("This forum is paused.");
                        return;
                    }

                    TextBox txtEditReply =
                        e.Item.FindControl("txtEditReply") as TextBox;
                    if (txtEditReply == null) return;

                    string newContent = (txtEditReply.Text ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(newContent)) return;

                    controller.UpdateReply(
                        replyID, CurrentCustomerID, false, newContent);

                    EditingReplyID = 0;
                    LoadPosts();
                    break;

                case "CancelEdit":
                    EditingPostID = 0;
                    EditingReplyID = 0;
                    LoadPosts();
                    break;
            }
        }


        // =========================================================
        // ITEM DATA BOUND — REPLIES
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

            Literal litReplyInitials =
                e.Item.FindControl("litReplyInitials") as Literal;

            if (litReplyInitials != null)
            {
                litReplyInitials.Text = Server.HtmlEncode(
                    CommunityViewHelper.GetInitials(reply.AuthorName));
            }

            LinkButton btnDeleteReply =
                e.Item.FindControl("btnDeleteReply") as LinkButton;

            if (btnDeleteReply != null)
            {
                btnDeleteReply.Visible =
                    (reply.CustomerID == CurrentCustomerID || IsOwner)
                    && !IsPaused;
            }

            Panel pnlReplyView =
                e.Item.FindControl("pnlReplyView") as Panel;

            Panel pnlReplyEdit =
                e.Item.FindControl("pnlReplyEdit") as Panel;

            LinkButton btnEditReply =
                e.Item.FindControl("btnEditReply") as LinkButton;

            bool editingThisReply = (EditingReplyID == reply.ReplyID);

            if (pnlReplyView != null)
                pnlReplyView.Visible = !editingThisReply;

            if (pnlReplyEdit != null)
                pnlReplyEdit.Visible = editingThisReply;

            if (btnEditReply != null)
            {
                btnEditReply.Visible = (reply.CustomerID == CurrentCustomerID)
                                       && !IsPaused;
            }
        }


        // =========================================================
        // CONFIRM POPUP — YES HANDLER
        // =========================================================

        protected void btnConfirmYes_Community(object sender, EventArgs e)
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
                    controller.DeletePost(arg1, CurrentCustomerID, IsOwner);
                    LoadPosts();
                    LoadForums();
                    break;

                case "DeleteReply":
                    controller.DeleteReply(arg1, CurrentCustomerID, IsOwner);
                    LoadPosts();
                    break;

                case "LeaveForum":
                    controller.LeaveForum(SelectedForumID, CurrentCustomerID);
                    LoadForums();
                    SelectForum(SelectedForumID);
                    break;
            }
        }
        protected void rptAnnouncements_ItemDataBound(
    object sender,
    RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            ForumAnnouncement announcement = e.Item.DataItem as ForumAnnouncement;
            if (announcement == null) return;

            if (string.IsNullOrWhiteSpace(announcement.AttachmentName))
            {
                return;
            }

            // Split "uniqueFileName|originalName"
            string[] parts = announcement.AttachmentName.Split('|');

            string storedName = parts[0];
            string displayName = parts.Length > 1 ? parts[1] : parts[0];

            Panel pnl = e.Item.FindControl("pnlAnnouncementAttachment") as Panel;
            System.Web.UI.HtmlControls.HtmlAnchor lnk =
                e.Item.FindControl("lnkAnnouncementAttachment")
                as System.Web.UI.HtmlControls.HtmlAnchor;
            Label lbl = e.Item.FindControl("lblAnnouncementAttachmentName") as Label;

            if (pnl != null) pnl.Visible = true;

            if (lnk != null)
            {
                lnk.HRef = ResolveUrl(
                    "~/Assets/Images/Uploads/Announcements/" + storedName);
            }

            if (lbl != null)
            {
                lbl.Text = Server.HtmlEncode(displayName);
            }
        }
    }
}