using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class Messages : System.Web.UI.Page
    {
        private readonly MessageController controller =
            new MessageController();


        // =========================================================
        // CURRENT CUSTOMER
        // =========================================================

        public int CurrentCustomerID
        {
            get
            {
                int customerID;

                if (!int.TryParse(
                    Convert.ToString(Session["CustomerID"]),
                    out customerID))
                {
                    return 0;
                }

                return customerID;
            }
        }


        private bool IsAdmin
        {
            get
            {
                string role = Convert.ToString(Session["UserRole"]);
                return role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                    || role.Equals("Owner", StringComparison.OrdinalIgnoreCase);
            }
        }


        // =========================================================
        // SELECTED CUSTOMER
        // =========================================================

        private int SelectedCustomerID
        {
            get
            {
                int customerID;

                if (!int.TryParse(
                    Convert.ToString(ViewState["SelectedCustomerID"]),
                    out customerID))
                {
                    return 0;
                }

                return customerID;
            }

            set
            {
                ViewState["SelectedCustomerID"] = value;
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

            // Load the tab badge count
            LoadMessagesTabBadge();

            if (!IsPostBack)
            {
                if (IsAdmin)
                {
                    LoadAdminInbox();
                }
                else
                {
                    LoadAdminContact();

                    int adminID = controller.GetAdminCustomerID();

                    if (adminID > 0 && adminID != CurrentCustomerID)
                    {
                        controller.EnsureWelcomeMessage(adminID, CurrentCustomerID);
                        OpenConversation(adminID);
                    }
                }
            }
        }


        private void LoadMessagesTabBadge()
        {
            int unread = controller.GetUnreadCountForCustomer(CurrentCustomerID);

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
        // LOAD CONTACTS — ADMIN
        // =========================================================

        private void LoadAdminInbox()
        {
            List<DirectMessage> contacts =
                controller.GetAdminInbox(CurrentCustomerID);

            rptContacts.DataSource = contacts;
            rptContacts.DataBind();
        }


        // =========================================================
        // LOAD CONTACTS — CUSTOMER
        // =========================================================

        private void LoadAdminContact()
        {
            int adminID = controller.GetAdminCustomerID();

            if (adminID <= 0)
            {
                rptContacts.DataSource = null;
                rptContacts.DataBind();
                return;
            }

            List<DirectMessage> messages =
                controller.GetConversation(CurrentCustomerID, adminID);

            string lastText = "";
            DateTime lastSent = DateTime.Now;

            if (messages.Count > 0)
            {
                DirectMessage last = messages[messages.Count - 1];
                lastText = last.MessageText;
                lastSent = last.SentAt;
            }

            int unread = controller.GetUnreadCountForCustomer(CurrentCustomerID);

            var contacts = new List<DirectMessage>
    {
        new DirectMessage
        {
            ReceiverCustomerID = adminID,
            ReceiverName = "MarineCore Support",
            MessageText = lastText,
            SentAt = lastSent,
            IsRead = unread == 0,
            HasUnread = unread > 0
        }
    };

            rptContacts.DataSource = contacts;
            rptContacts.DataBind();
        }


        // =========================================================
        // OPEN CONVERSATION
        // =========================================================

        private void OpenConversation(int customerID)
        {
            if (customerID == CurrentCustomerID)
            {
                return;
            }

            // Customers cannot talk to other customers — only the admin.
            if (!IsAdmin)
            {
                int adminID = controller.GetAdminCustomerID();

                if (adminID <= 0 || customerID != adminID)
                {
                    return;
                }
            }

            SelectedCustomerID = customerID;

            List<DirectMessage> messages =
                controller.GetConversation(
                    CurrentCustomerID,
                    customerID);

            pnlNoConversation.Visible = false;
            pnlConversation.Visible = true;

            rptMessages.DataSource = messages;
            rptMessages.DataBind();


            string otherName = "";

            if (messages.Count > 0)
            {
                DirectMessage lastMessage = messages[messages.Count - 1];

                if (lastMessage.SenderCustomerID == customerID)
                {
                    otherName = lastMessage.SenderName;
                }
                else
                {
                    otherName = lastMessage.ReceiverName;
                }
            }
            else
            {
                otherName = IsAdmin ? "Customer" : "MarineCore Support";
            }

            // For customers, always show "MarineCore Support" regardless of
            // who the admin actually is.
            if (!IsAdmin)
            {
                otherName = "MarineCore Support";
            }

            lblConversationName.Text =
                Server.HtmlEncode(otherName);

            lblConversationInitial.Text =
                DataAccess.CommunityViewHelper.GetInitials(otherName);

            controller.MarkConversationRead(
                CurrentCustomerID,
                customerID);
        }


        // =========================================================
        // CONTACT CLICK
        // =========================================================

        protected void rptContacts_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "OpenConversation")
            {
                int customerID = Convert.ToInt32(e.CommandArgument);
                OpenConversation(customerID);
            }
        }


        // =========================================================
        // SEND MESSAGE
        // =========================================================

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();

            if (SelectedCustomerID == 0)
            {
                lblMessageError.Text = "Select a conversation first.";
                return;
            }

            // Customers may only send messages to the admin.
            if (!IsAdmin)
            {
                int adminID = controller.GetAdminCustomerID();

                if (adminID <= 0 || SelectedCustomerID != adminID)
                {
                    lblMessageError.Text =
                        "You can only message MarineCore Support.";
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                lblMessageError.Text = "Enter a message.";
                return;
            }

            controller.SendMessage(
                CurrentCustomerID,
                SelectedCustomerID,
                message);

            txtMessage.Text = "";
            lblMessageError.Text = "";

            if (IsAdmin)
            {
                LoadAdminInbox();
            }
            else
            {
                LoadAdminContact();
            }

            OpenConversation(SelectedCustomerID);
        }


        // =========================================================
        // MESSAGE ROW ITEM DATA BOUND
        // =========================================================

        protected void rptMessages_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DirectMessage message = e.Item.DataItem as DirectMessage;

            if (message == null)
            {
                return;
            }

            Panel pnlMessageRow =
                e.Item.FindControl("pnlMessageRow") as Panel;

            if (pnlMessageRow == null)
            {
                return;
            }

            pnlMessageRow.CssClass =
                message.SenderCustomerID == CurrentCustomerID
                    ? "message-row mine"
                    : "message-row theirs";

            LinkButton btnDeleteMessage =
                e.Item.FindControl("btnDeleteMessage") as LinkButton;

            if (btnDeleteMessage != null)
            {
                btnDeleteMessage.Visible =
                    message.SenderCustomerID == CurrentCustomerID;
            }
        }


        // =========================================================
        // CONTACT ITEM DATA BOUND
        // =========================================================

        protected void rptContacts_ItemDataBound(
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

            Literal lit = e.Item.FindControl("litContactInitials") as Literal;
            if (lit != null)
            {
                lit.Text = Server.HtmlEncode(
                    DataAccess.CommunityViewHelper.GetInitials(
                        contact.ReceiverName));
            }

            // Apply unread styling to the contact LinkButton
            LinkButton btnContact =
                e.Item.FindControl("btnContact") as LinkButton;

            if (btnContact != null && contact.HasUnread)
            {
                btnContact.CssClass += " contact-item-unread";
            }
        }


        // =========================================================
        // CONFIRM POPUP — YES HANDLER
        // =========================================================

        protected void btnConfirmYes_Click(object sender, EventArgs e)
        {
            string commandName = hdnCommandName.Value;
            string arg1Str = hdnCommandArgument.Value;
            string arg2Str = hdnCommandArgument2.Value;

            hdnCommandName.Value = "";
            hdnCommandArgument.Value = "";
            hdnCommandArgument2.Value = "";

            if (string.IsNullOrWhiteSpace(commandName))
            {
                return;
            }

            int arg1 = 0;
            int arg2 = 0;
            int.TryParse(arg1Str, out arg1);
            int.TryParse(arg2Str, out arg2);

            switch (commandName)
            {
                case "DeleteMessage":

                    controller.DeleteMessage(
                        arg1,
                        CurrentCustomerID);

                    if (IsAdmin)
                    {
                        LoadAdminInbox();
                    }
                    else
                    {
                        LoadAdminContact();
                    }

                    if (SelectedCustomerID != 0)
                    {
                        OpenConversation(SelectedCustomerID);
                    }

                    break;
            }
        }


        // =========================================================
        // INITIALS (kept for backward compatibility)
        // =========================================================

        protected string GetInitials(string name)
        {
            return DataAccess.CommunityViewHelper.GetInitials(name);
        }
    }
}
