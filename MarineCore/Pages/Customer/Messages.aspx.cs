using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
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

        // NOTE: must be protected so the .aspx markup can access it.
        public int CurrentCustomerID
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
        // SELECTED CUSTOMER
        // =========================================================

        private int SelectedCustomerID
        {
            get
            {
                int customerID;

                if (!int.TryParse(
                    Convert.ToString(
                        ViewState["SelectedCustomerID"]),
                    out customerID))
                {
                    return 0;
                }

                return customerID;
            }

            set
            {
                ViewState["SelectedCustomerID"] =
                    value;
            }
        }


        // =========================================================
        // PAGE LOAD
        // =========================================================

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (CurrentCustomerID == 0)
            {
                Response.Redirect(
                    "~/Pages/Authentication/Login.aspx");

                return;
            }

            if (!IsPostBack)
            {
                LoadContacts();

                int customerID;

                if (int.TryParse(
                    Request.QueryString["customerID"],
                    out customerID))
                {
                    OpenConversation(customerID);
                }
            }
        }


        // =========================================================
        // LOAD CONTACTS
        // =========================================================

        private void LoadContacts()
        {
            List<DirectMessage> contacts =
                controller.GetContacts(
                    CurrentCustomerID);

            rptContacts.DataSource =
                contacts;

            rptContacts.DataBind();
        }


        // =========================================================
        // OPEN CONVERSATION
        // =========================================================

        private void OpenConversation(
            int customerID)
        {
            if (customerID ==
                CurrentCustomerID)
            {
                return;
            }

            SelectedCustomerID =
                customerID;

            List<DirectMessage> messages =
                controller.GetConversation(
                    CurrentCustomerID,
                    customerID);

            pnlNoConversation.Visible =
                false;

            pnlConversation.Visible =
                true;

            rptMessages.DataSource =
                messages;

            rptMessages.DataBind();


            string otherName =
                "";

            if (messages.Count > 0)
            {
                DirectMessage lastMessage =
                    messages[messages.Count - 1];

                if (lastMessage.SenderCustomerID ==
                    customerID)
                {
                    otherName =
                        lastMessage.SenderName;
                }
                else
                {
                    otherName =
                        lastMessage.ReceiverName;
                }
            }
            else
            {
                otherName =
                    "Customer";
            }

            lblConversationName.Text =
                Server.HtmlEncode(
                    otherName);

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
            if (e.CommandName ==
                "OpenConversation")
            {
                int customerID =
                    Convert.ToInt32(
                        e.CommandArgument);

                OpenConversation(customerID);
            }
        }


        // =========================================================
        // SEND MESSAGE
        // =========================================================

        protected void btnSendMessage_Click(
            object sender,
            EventArgs e)
        {
            string message =
                txtMessage.Text.Trim();

            if (SelectedCustomerID == 0)
            {
                lblMessageError.Text =
                    "Select a conversation first.";

                return;
            }

            if (string.IsNullOrWhiteSpace(
                message))
            {
                lblMessageError.Text =
                    "Enter a message.";

                return;
            }

            controller.SendMessage(
                CurrentCustomerID,
                SelectedCustomerID,
                message);

            txtMessage.Text = "";

            lblMessageError.Text = "";

            LoadContacts();

            OpenConversation(
                SelectedCustomerID);
        }


        // =========================================================
        // INITIALS  (kept for backward compatibility;
        //            the shared helper is now the canonical one)
        // =========================================================

        protected string GetInitials(string name)
        {
            return DataAccess.CommunityViewHelper.GetInitials(name);
        }
        protected string GetMessageRowClass(object senderCustomerId)
        {
            int senderId;
            if (!int.TryParse(Convert.ToString(senderCustomerId), out senderId))
            {
                return "message-row theirs";
            }

            return senderId == CurrentCustomerID
                ? "message-row mine"
                : "message-row theirs";
        }
        protected void rptMessages_ItemDataBound(object sender, RepeaterItemEventArgs e)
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

            Panel pnlMessageRow = e.Item.FindControl("pnlMessageRow") as Panel;

            if (pnlMessageRow == null)
            {
                return;
            }

            pnlMessageRow.CssClass = message.SenderCustomerID == CurrentCustomerID
                ? "message-row mine"
                : "message-row theirs";
        }
        protected void rptContacts_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DirectMessage contact = e.Item.DataItem as DirectMessage;

            if (contact == null)
            {
                return;
            }

            Literal lit = e.Item.FindControl("litContactInitials") as Literal;

            if (lit != null)
            {
                lit.Text = Server.HtmlEncode(
                    DataAccess.CommunityViewHelper.GetInitials(contact.ReceiverName));
            }
        }

    }
}