using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

using CustomerModel = MarineCore.Models.Customer;

namespace MarineCore.Pages.Admin
{
    public partial class AdminManageMessages : System.Web.UI.Page
    {
        private readonly MessageController controller =
            new MessageController();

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


        private int SelectedCustomerID
        {
            get
            {
                int id;
                return int.TryParse(
                    Convert.ToString(ViewState["SelectedCustomerID"]), out id)
                    ? id : 0;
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
                LoadInbox();

                int customerID;
                if (int.TryParse(
                    Request.QueryString["customerID"], out customerID))
                {
                    OpenConversation(customerID);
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
        // INBOX
        // =========================================================

        private void LoadInbox()
        {
            List<DirectMessage> contacts =
                controller.GetAdminInbox(CurrentCustomerID);

            rptContacts.DataSource = contacts;
            rptContacts.DataBind();
        }


        // =========================================================
        // OPEN CONVERSATION
        // =========================================================

        private void OpenConversation(int customerID)
        {
            if (customerID == CurrentCustomerID) return;

            SelectedCustomerID = customerID;

            List<DirectMessage> messages =
                controller.GetConversation(CurrentCustomerID, customerID);

            pnlNoConversation.Visible = false;
            pnlConversation.Visible = true;

            rptMessages.DataSource = messages;
            rptMessages.DataBind();


            string otherName = "Customer";

            if (messages.Count > 0)
            {
                DirectMessage lastMessage = messages[messages.Count - 1];

                otherName = lastMessage.SenderCustomerID == customerID
                    ? lastMessage.SenderName
                    : lastMessage.ReceiverName;
            }

            lblConversationName.Text = Server.HtmlEncode(otherName);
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
                lit.Text = Server.HtmlEncode(                    DataAccess.CommunityViewHelper.GetInitials(
                        contact.ReceiverName));
            }
        }


        // =========================================================
        // SEND MESSAGE
        // =========================================================

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (SelectedCustomerID == 0)
            {
                lblMessageError.Text = "Select a customer first.";
                return;
            }

            string message = txtMessage.Text.Trim();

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

            LoadInbox();
            OpenConversation(SelectedCustomerID);
        }


        // =========================================================
        // MESSAGE DATA BOUND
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
            if (message == null) return;

            Panel pnlMessageRow =
                e.Item.FindControl("pnlMessageRow") as Panel;

            if (pnlMessageRow != null)
            {
                pnlMessageRow.CssClass =
                    message.SenderCustomerID == CurrentCustomerID
                        ? "message-row mine"
                        : "message-row theirs";
            }

            LinkButton btnDeleteMessage =
                e.Item.FindControl("btnDeleteMessage") as LinkButton;

            if (btnDeleteMessage != null)
            {
                btnDeleteMessage.Visible =
                    message.SenderCustomerID == CurrentCustomerID;
            }
        }


        // =========================================================
        // CONFIRM POPUP — YES
        // =========================================================

        protected void btnConfirmYes_AdminManageMessages(
            object sender,
            EventArgs e)
        {
            string commandName = hdnCommandName.Value;
            string arg1Str = hdnCommandArgument.Value;

            hdnCommandName.Value = "";
            hdnCommandArgument.Value = "";
            hdnCommandArgument2.Value = "";

            if (string.IsNullOrWhiteSpace(commandName)) return;

            int arg1 = 0;
            int.TryParse(arg1Str, out arg1);

            switch (commandName)
            {
                case "DeleteMessage":

                    controller.DeleteMessage(arg1, CurrentCustomerID);

                    LoadInbox();

                    if (SelectedCustomerID != 0)
                    {
                        OpenConversation(SelectedCustomerID);
                    }

                    break;
            }
        }
    }
}