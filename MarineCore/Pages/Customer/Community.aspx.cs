using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace MarineCore.Pages.Customer
{
    public partial class Community : System.Web.UI.Page
    {
        private readonly CommunityController controller =
            new CommunityController();


        // =========================================================
        // CURRENT CUSTOMER
        // =========================================================

        private int CurrentCustomerID
        {
            get
            {
                int customerID;

                if (!int.TryParse(
                    Convert.ToString(
                        Session["CustomerID"]),
                    out customerID))
                {
                    return 0;
                }

                return customerID;
            }
        }


        // =========================================================
        // OWNER / ADMIN
        // =========================================================

        private bool IsOwner
        {
            get
            {
                string role =
                    Convert.ToString(
                        Session["UserRole"]);

                return role.Equals(
                           "Admin",
                           StringComparison.OrdinalIgnoreCase)
                       ||
                       role.Equals(
                           "Owner",
                           StringComparison.OrdinalIgnoreCase);
            }
        }


        // =========================================================
        // SELECTED FORUM
        // =========================================================

        private int SelectedForumID
        {
            get
            {
                int forumID;

                if (!int.TryParse(
                    Convert.ToString(
                        ViewState["SelectedForumID"]),
                    out forumID))
                {
                    return 0;
                }

                return forumID;
            }

            set
            {
                ViewState["SelectedForumID"] =
                    value;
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

            if (!IsOwner)
            {
                btnCreateForum.Visible = false;
            }

            if (!IsPostBack)
            {
                LoadForums();

                string forum = Request.QueryString["forumID"];

                int forumID;

                if (int.TryParse(forum, out forumID))
                {
                    SelectForum(forumID);
                }
            }
        }


        // =========================================================
        // LOAD FORUMS
        // =========================================================

        private void LoadForums()
        {
            List<Forum> forums =
                controller.GetForums(
                    CurrentCustomerID,
                    IsOwner);

            rptForums.DataSource = forums;

            rptForums.DataBind();
        }


        // =========================================================
        // SELECT FORUM
        // =========================================================

        private void SelectForum(
            int forumID)
        {
            Forum forum =
                controller.GetForum(
                    forumID,
                    CurrentCustomerID,
                    IsOwner);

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
                Server.HtmlEncode(
                    forum.ForumName);

            lblForumDescription.Text =
                Server.HtmlEncode(
                    forum.Description ?? "");

            bool isMember =
                forum.IsMember;

            btnJoinForum.Visible =
                !isMember;

            btnLeaveForum.Visible =
                isMember;

            pnlCreatePost.Visible =
                isMember;

            string customerName =
                Convert.ToString(
                    Session["CustomerName"]);

            if (!string.IsNullOrWhiteSpace(
                customerName))
            {
                lblComposerInitial.Text =
                    customerName.Substring(
                        0,
                        1)
                    .ToUpper();
            }

            LoadPosts();
            LoadAnnouncements();
            bool isPaused = string.Equals(
    forum.Status,
    "paused",
    StringComparison.OrdinalIgnoreCase);

            // Show/hide the paused banner
            pnlForumPaused.Visible = isPaused;

            // If paused, hide the composer and reply boxes
            if (isPaused)
            {
                btnJoinForum.Visible = false;
                btnLeaveForum.Visible = false;
                pnlCreatePost.Visible = false;
            }
        }


        // =========================================================
        // LOAD POSTS
        // =========================================================

        private void LoadPosts()
        {
            List<ForumPost> posts =
                controller.GetPosts(
                    SelectedForumID);

            rptPosts.DataSource = posts;

            rptPosts.DataBind();
        }


        // =========================================================
        // FORUM SELECT COMMAND
        // =========================================================

        protected void rptForums_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName ==
                "SelectForum")
            {
                int forumID =
                    Convert.ToInt32(
                        e.CommandArgument);

                SelectForum(forumID);
            }
        }


        // =========================================================
        // CREATE FORUM BUTTON
        // =========================================================

        protected void btnCreateForum_Click(object sender, EventArgs e)
        {
            if (!IsOwner)
            {
                return;
            }

            string script = "openCreateForum();";

            ClientScript.RegisterStartupScript(
                GetType(),
                "OpenForumModal",
                script,
                true);
        }


        // =========================================================
        // SAVE FORUM
        // =========================================================

        protected void btnSaveForum_Click(
            object sender,
            EventArgs e)
        {
            string name =
                txtForumName.Text.Trim();

            string description =
                txtForumDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            int forumID =
                controller.CreateForum(
                    name,
                    description,
                    CurrentCustomerID);

            controller.JoinForum(
                forumID,
                CurrentCustomerID);

            txtForumName.Text = "";

            txtForumDescription.Text = "";

            LoadForums();

            SelectForum(forumID);
        }


        // =========================================================
        // JOIN FORUM
        // =========================================================

        protected void btnJoinForum_Click(
            object sender,
            EventArgs e)
        {
            if (SelectedForumID == 0)
            {
                return;
            }

            controller.JoinForum(
                SelectedForumID,
                CurrentCustomerID);

            LoadForums();

            SelectForum(
                SelectedForumID);
        }


        // =========================================================
        // LEAVE FORUM
        // =========================================================

        protected void btnLeaveForum_Click(
            object sender,
            EventArgs e)
        {
            if (SelectedForumID == 0)
            {
                return;
            }

            controller.LeaveForum(
                SelectedForumID,
                CurrentCustomerID);

            LoadForums();

            SelectForum(
                SelectedForumID);
        }


        // =========================================================
        // CREATE POST
        // =========================================================

        protected void btnPost_Click(object sender, EventArgs e)
        {
            string content = txtPost.Text.Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                ShowPopup("Please enter something before posting.");
                return;
            }

            int postID =controller.AddPost(SelectedForumID,CurrentCustomerID,content);

            if (postID == 0)
            {
                ShowPopup("You must join this active forum before posting.");
                return;
            }
            NormalizePostContent(txtPost.Text);
            txtPost.Text = "";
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

            // ----- Delete Post -----
            if (e.CommandName == "DeletePost")
            {
                if (IsForumPaused())
                {
                    ShowPopup("This forum has been paused. You can't delete posts right now.");
                    return;
                }

                controller.DeletePost(
                    postID,
                    CurrentCustomerID,
                    IsOwner);

                LoadPosts();
                LoadForums();
                return;
            }

            // ----- Pin -----
            if (e.CommandName == "Pin")
            {
                if (!IsOwner) return;

                if (IsForumPaused())
                {
                    ShowPopup("This forum has been paused. You can't pin posts right now.");
                    return;
                }

                controller.TogglePin(postID);
                LoadPosts();
                return;
            }

            // ----- Reply -----
            if (e.CommandName == "Reply")
            {
                TextBox txtReply = e.Item.FindControl("txtReply") as TextBox;
                if (txtReply == null) return;

                string content = txtReply.Text.Trim();
                if (string.IsNullOrWhiteSpace(content)) return;

                if (IsForumPaused())
                {
                    ShowPopup("This forum has been paused. You can't reply right now.");
                    return;
                }

                int replyID = controller.AddReply(postID, CurrentCustomerID, content);

                if (replyID == 0)
                {
                    ShowPopup("You must be a member of this forum to reply.");
                    return;
                }

                LoadPosts();
            }
        }


        // =========================================================
        // LOAD REPLIES INTO EACH POST
        // =========================================================

        protected void rptPosts_ItemDataBound(object sender,RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType !=
                    ListItemType.Item
                &&
                e.Item.ItemType !=
                    ListItemType.AlternatingItem)
            {
                return;
            }

            ForumPost post =
                e.Item.DataItem
                as ForumPost;

            if (post == null)
            {
                return;
            }

            Repeater rptReplies =
                e.Item.FindControl(
                    "rptReplies")
                as Repeater;

            if (rptReplies == null)
            {
                return;
            }

            List<ForumReply> replies = controller.GetReplies(post.PostID);

            rptReplies.DataSource =
                replies;

            rptReplies.DataBind();


            LinkButton btnPin =
                e.Item.FindControl(
                    "btnPin")
                as LinkButton;

            if (btnPin != null)
            {
                btnPin.Visible =
                    IsOwner;
            }


            LinkButton btnDeletePost =
                e.Item.FindControl(
                    "btnDeletePost")
                as LinkButton;

            if (btnDeletePost != null)
            {
                /*btnDeletePost.Visible =
                    post.CustomerID ==
                        CurrentCustomerID
                    ||
                    IsOwner;*/
                btnDeletePost.Visible =
                    (post.CustomerID == CurrentCustomerID || IsOwner)
                    && !IsForumPaused();
            }
            Literal litPostInitials = e.Item.FindControl("litPostInitials") as Literal;

            if (litPostInitials != null)
            {
                litPostInitials.Text = Server.HtmlEncode(
                    DataAccess.CommunityViewHelper.GetInitials(post.AuthorName));
            }
            

            // ---- disable reply box if forum is paused ----
            if (IsForumPaused())
            {
                TextBox txtReply = e.Item.FindControl("txtReply") as TextBox;
                if (txtReply != null)
                {
                    txtReply.Enabled = false;
                    txtReply.Attributes["placeholder"] =
                        "This forum is paused. Replies are disabled.";
                }

                Button btnReply = e.Item.FindControl("btnReply") as Button;
                if (btnReply != null)
                {
                    btnReply.Enabled = false;
                }
            }
        }


        // =========================================================
        // REPLY COMMANDS
        // =========================================================

        protected void rptReplies_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName ==
                "DeleteReply")
            {
                int replyID =
                    Convert.ToInt32(
                        e.CommandArgument);

                controller.DeleteReply(
                    replyID,
                    CurrentCustomerID,
                    IsOwner);

                LoadPosts();
            }
        }


        // =========================================================
        // INITIALS  (kept for backward compatibility;
        //            the shared helper is now the canonical one)
        // =========================================================

        protected string GetInitials(string name)
        {
            return DataAccess.CommunityViewHelper.GetInitials(name);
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

            ForumReply reply = e.Item.DataItem as ForumReply;
            if (reply == null) return;

            // Set the initials literal (if you moved to Literal earlier)
            Literal litReplyInitials = e.Item.FindControl("litReplyInitials") as Literal;
            if (litReplyInitials != null)
            {
                litReplyInitials.Text = Server.HtmlEncode(
                    DataAccess.CommunityViewHelper.GetInitials(reply.AuthorName));
            }

            // Hide delete button when forum is paused
            if (IsForumPaused())
            {
                LinkButton btnDeleteReply = e.Item.FindControl("btnDeleteReply") as LinkButton;
                if (btnDeleteReply != null)
                {
                    btnDeleteReply.Visible = false;
                }
            }
        }
        private void ShowPopup(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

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
        protected void BtnClose_Click(object sender, EventArgs e)
        {
            string script = @"
        (function () {
            var overlay = document.getElementById('popupOverlay');
            if (overlay) { overlay.style.display = 'none'; }
        })();
    ";

            ClientScript.RegisterStartupScript(
                GetType(),
                "HidePopup",
                script,
                true);
        }
        private bool IsForumPaused()
        {
            return ViewState["ForumIsPaused"] != null
                && (bool)ViewState["ForumIsPaused"];
        }
        private static string NormalizePostContent(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            string s = raw.Replace("\r\n", "\n").Replace("\r", "\n");

            while (s.Contains("\n\n\n"))
            {
                s = s.Replace("\n\n\n", "\n\n");
            }

            return s.Trim('\n', ' ', '\t');
        }
        private void LoadAnnouncements()
        {
            rptAnnouncements.DataSource =
                controller.GetAnnouncements(SelectedForumID);

            rptAnnouncements.DataBind();
        }

    }

}