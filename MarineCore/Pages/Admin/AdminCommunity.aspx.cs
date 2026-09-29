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
        // FIELD — add near the top of the class
        // =========================================================

        private readonly MessageController messageController =
            new MessageController();


        // =========================================================
        // SUPPORT SIDEBAR
        // =========================================================

        private int SelectedSupportCustomerID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["SelectedSupportCustomerID"]), out id)
                    ? id : 0;
            }
            set
            {
                ViewState["SelectedSupportCustomerID"] = value;
            }
        }


        private void LoadSupportInbox()
        {
            List<DirectMessage> contacts =
                messageController.GetAdminInbox(CurrentCustomerID);

            // Fetch unread counts per sender
            Dictionary<int, int> unreadCounts =
                messageController.GetUnreadCountsBySender(CurrentCustomerID);

            // Mark each contact with a HasUnread flag
            foreach (DirectMessage contact in contacts)
            {
                if (unreadCounts.ContainsKey(contact.ReceiverCustomerID))
                {
                    contact.HasUnread = true;
                }
            }

            rptSupportContacts.DataSource = contacts;
            rptSupportContacts.DataBind();

            pnlNoSupportContacts.Visible = contacts.Count == 0;

            // Update the tab badge
            int totalUnread = messageController.GetTotalUnreadCount(CurrentCustomerID);

            if (totalUnread > 0)
            {
                lblSupportBadge.Text = totalUnread.ToString();
                lblSupportBadge.Visible = true;
            }
            else
            {
                lblSupportBadge.Visible = false;
            }
        }


        private void OpenSupportConversation(int customerID)
        {
            if (customerID == CurrentCustomerID) return;

            SelectedSupportCustomerID = customerID;
            SupportView = "conversation";

            List<DirectMessage> messages =
                messageController.GetConversation(CurrentCustomerID, customerID);

            pnlNoSupportConversation.Visible = false;
            pnlSupportConversation.Visible = true;

            rptSupportMessages.DataSource = messages;
            rptSupportMessages.DataBind();


            string otherName = "Customer";

            if (messages.Count > 0)
            {
                DirectMessage last = messages[messages.Count - 1];

                otherName = last.SenderCustomerID == customerID
                    ? last.SenderName
                    : last.ReceiverName;
            }

            lblSupportConversationName.Text = Server.HtmlEncode(otherName);

            messageController.MarkConversationRead(
                CurrentCustomerID,
                customerID);
            ShowSupportConversationView();
        }


        protected void rptSupportContacts_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "OpenSupportConversation")
            {
                int customerID = Convert.ToInt32(e.CommandArgument);
                OpenSupportConversation(customerID);
            }
        }


        protected void rptSupportContacts_ItemDataBound(
    object sender,
    RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DirectMessage contact = e.Item.DataItem as DirectMessage;
            if (contact == null) return;

            // Initials literal
            Literal lit = e.Item.FindControl("litSupportContactInitials") as Literal;
            if (lit != null)
            {
                lit.Text = Server.HtmlEncode(
                    CommunityViewHelper.GetInitials(contact.ReceiverName));
            }

            // Apply unread styling to the contact LinkButton
            LinkButton btnContact =
                e.Item.FindControl("btnSupportContact") as LinkButton;

            if (btnContact != null && contact.HasUnread)
            {
                btnContact.CssClass += " contact-item-unread";
            }
        }


        protected void rptSupportMessages_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DirectMessage message = e.Item.DataItem as DirectMessage;
            if (message == null) return;

            Panel pnlSupportMessageRow =
                e.Item.FindControl("pnlSupportMessageRow") as Panel;

            if (pnlSupportMessageRow != null)
            {
                pnlSupportMessageRow.CssClass =
                    message.SenderCustomerID == CurrentCustomerID
                        ? "message-row mine"
                        : "message-row theirs";
            }
        }


        protected void btnSupportReply_Click(object sender, EventArgs e)
        {
            if (SelectedSupportCustomerID == 0)
            {
                lblSupportError.Text = "Select a customer first.";
                return;
            }

            string text = txtSupportReply.Text.Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                lblSupportError.Text = "Enter a reply.";
                return;
            }

            messageController.SendMessage(
                CurrentCustomerID,
                SelectedSupportCustomerID,
                text);

            txtSupportReply.Text = "";
            lblSupportError.Text = "";

            LoadSupportInbox();
            OpenSupportConversation(SelectedSupportCustomerID);
        }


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
                Response.Redirect("~/Pages/Authentication/Login.aspx");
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
                Response.Redirect("~/Pages/Customer/CustomerDashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadForums();
            }

            // Always load support inbox (and conversation, if one is selected)
            LoadSupportInbox();


            if (SelectedSupportCustomerID != 0)
            {
                OpenSupportConversation(SelectedSupportCustomerID);
            }
            else
            {
                ShowSupportInboxView();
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
        // =========================================================
        // SIDEBAR VISIBILITY STATE
        // =========================================================

        private bool SupportSidebarOpen
        {
            get
            {
                return ViewState["SupportSidebarOpen"] != null
                    && (bool)ViewState["SupportSidebarOpen"];
            }
            set
            {
                ViewState["SupportSidebarOpen"] = value;
            }
        }


        protected string SupportSidebarCssClass
        {
            get
            {
                return SupportSidebarOpen
                    ? "support-sidebar open"
                    : "support-sidebar";
            }
        }


        protected string SupportTabCssClass
        {
            get
            {
                string css = "support-tab";

                if (SupportSidebarOpen)
                {
                    css += " sidebar-open";
                }

                int totalUnread = messageController.GetTotalUnreadCount(CurrentCustomerID);
                if (totalUnread > 0 && !SupportSidebarOpen)
                {
                    css += " has-unread";
                }

                return css;
            }
        }


        // Tracks which support view we're showing: "inbox" or "conversation"
        private string SupportView
        {
            get
            {
                return Convert.ToString(ViewState["SupportView"]) ?? "inbox";
            }
            set
            {
                ViewState["SupportView"] = value;
            }
        }
        protected void btnToggleSupportSidebar_Click(object sender, EventArgs e)
        {
            SupportSidebarOpen = !SupportSidebarOpen;

            LoadSupportInbox();
        }
        protected void btnBackToInbox_Click(object sender, EventArgs e)
        {
            SelectedSupportCustomerID = 0;
            ShowSupportInboxView();

            LoadSupportInbox();
        }
        private void ShowSupportInboxView()
        {
            pnlSupportInbox.Visible = true;
            pnlSupportConversation.Visible = false;
        }


        private void ShowSupportConversationView()
        {
            pnlSupportInbox.Visible = false;
            pnlSupportConversation.Visible = true;
        }
    }
}