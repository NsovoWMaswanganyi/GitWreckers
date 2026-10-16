<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master"
    AutoEventWireup="true" CodeBehind="AdminManageMessages.aspx.cs"
    Inherits="MarineCore.Pages.Admin.AdminManageMessages" %>

<%@ Import Namespace="MarineCore.DataAccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Support Messages
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    <div>

        <span class="community-eyebrow">
            <i class="bi bi-chat-dots"></i>
            MarineCore Admin
        </span>

        <h1>Support Messages</h1>

        <p>
            Respond to customer queries and support requests.
        </p>

    </div>

</asp:Content>


<asp:Content ID="Content5" ContentPlaceHolderID="CustomCSS" runat="server">

    <link href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>"
          rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="message-container">

        <!-- =====================================================
             CUSTOMER INBOX
             ===================================================== -->

        <div class="message-contacts">

            <div class="message-panel-header">

                <div>

                    <span class="small-label">
                        SUPPORT INBOX
                    </span>

                    <h3>Customers</h3>

                </div>

            </div>


            <asp:Repeater
                ID="rptContacts"
                runat="server"
                OnItemCommand="rptContacts_ItemCommand"
                OnItemDataBound="rptContacts_ItemDataBound">

                <ItemTemplate>

                    <asp:LinkButton
                        ID="btnContact"
                        runat="server"
                        CommandName="OpenConversation"
                        CommandArgument='<%# Eval("ReceiverCustomerID") %>'
                        CssClass="contact-item">

                        <div class="avatar">
                            <asp:Literal ID="litContactInitials" runat="server" />
                        </div>


                        <div class="contact-details">

                            <strong>
                                <%# Server.HtmlEncode(
                                    Convert.ToString(
                                        Eval("ReceiverName"))) %>
                            </strong>

                            <span>
                                <%# Server.HtmlEncode(
                                    Convert.ToString(
                                        Eval("MessageText"))) %>
                            </span>

                            <small>
                                <%# Eval("SentAt", "{0:dd MMM HH:mm}") %>
                            </small>

                        </div>

                    </asp:LinkButton>

                </ItemTemplate>

            </asp:Repeater>

        </div>


        <!-- =====================================================
             CONVERSATION
             ===================================================== -->

        <div class="message-conversation">

            <asp:Panel
                ID="pnlNoConversation"
                runat="server"
                CssClass="empty-message">

                <i class="bi bi-chat-heart"></i>

                <h3>Select a customer</h3>

                <p>
                    Choose a customer from the inbox
                    to view and respond to their messages.
                </p>

            </asp:Panel>


            <asp:Panel
                ID="pnlConversation"
                runat="server"
                Visible="false"
                CssClass="conversation-panel">

                <!-- HEADER -->

                <div class="conversation-header">

                    <div class="conversation-user">

                        <div class="avatar">
                            <asp:Label
                                ID="lblConversationInitial"
                                runat="server" />
                        </div>

                        <div>

                            <strong>
                                <asp:Label
                                    ID="lblConversationName"
                                    runat="server" />
                            </strong>

                            <span>Customer</span>

                        </div>

                    </div>

                </div>


                <!-- MESSAGES -->

                <div class="message-list">

                    <asp:Repeater
                        ID="rptMessages"
                        runat="server"
                        OnItemDataBound="rptMessages_ItemDataBound">

                        <ItemTemplate>

                            <asp:Panel
                                ID="pnlMessageRow"
                                runat="server"
                                CssClass="message-row theirs">

                                <div class="message-bubble">

                                    <div class="message-text">
                                        <%# Server.HtmlEncode(
                                            Convert.ToString(
                                                Eval("MessageText"))) %>
                                    </div>

                                    <div class="message-time">
                                        <%# Eval("SentAt", "{0:dd MMM HH:mm}") %>

                                        <asp:LinkButton
                                            ID="btnDeleteMessage"
                                            runat="server"
                                            CssClass="message-delete-link"
                                            OnClientClick='<%# "showConfirmPopup(\"DeleteMessage\", " + Eval("MessageID") + ", 0, \"Delete this message? This cannot be undone.\"); return false;" %>'

                                            Visible="false">
                                            <i class="bi bi-trash"></i>

                                        </asp:LinkButton>

                                    </div>

                                </div>

                            </asp:Panel>

                        </ItemTemplate>

                    </asp:Repeater>

                </div>


                <!-- SEND -->

                <div class="message-composer">

                    <asp:TextBox
                        ID="txtMessage"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Reply to customer..."
                        TextMode="MultiLine"
                        Rows="2" />

                    <asp:Button
                        ID="btnSendMessage"
                        runat="server"
                        Text="Send"
                        CssClass="btn btn-primary"
                        OnClick="btnSendMessage_Click" />

                </div>

                <asp:Label
                    ID="lblMessageError"
                    runat="server"
                    CssClass="text-danger small" />

            </asp:Panel>

        </div>

    </div>


    <!-- ============================================================
         CONFIRMATION POPUP
         ============================================================ -->

    <asp:HiddenField ID="hdnCommandName" runat="server" />
    <asp:HiddenField ID="hdnCommandArgument" runat="server" />
    <asp:HiddenField ID="hdnCommandArgument2" runat="server" />

    <div id="confirmOverlay" class="overlay" style="display: none;">
        <div class="popup-box">
            <h2>Please confirm</h2>

            <asp:Label
                ID="lblConfirmMessage"
                runat="server"
                Text="">
            </asp:Label>

            <div class="popup-actions">

                <asp:Button
                    ID="btnConfirmYes"
                    runat="server"
                    Text="Yes, continue"
                    CssClass="btn btn-primary"
                    OnClientClick="fillHiddenFields();"
                    OnClick="btnConfirmYes_AdminManageMessages" />

                <button
                    type="button"
                    class="functioning_button_grey"
                    onclick="hideConfirmPopup();">
                    Cancel
                </button>

            </div>
        </div>
    </div>


    <script>
        var pendingCommandName = null;
        var pendingCommandArgument = null;
        var pendingCommandArgument2 = null;

        function showConfirmPopup(commandName, arg1, arg2, message) {
            pendingCommandName = commandName;
            pendingCommandArgument = arg1;
            pendingCommandArgument2 = arg2;

            document.getElementById('<%= lblConfirmMessage.ClientID %>').textContent = message;
            document.getElementById('confirmOverlay').style.display = 'flex';
        }

        function hideConfirmPopup() {
            document.getElementById('confirmOverlay').style.display = 'none';
            pendingCommandName = null;
            pendingCommandArgument = null;
            pendingCommandArgument2 = null;
        }

        function fillHiddenFields() {
            document.getElementById('<%= hdnCommandName.ClientID %>').value = pendingCommandName || '';
            document.getElementById('<%= hdnCommandArgument.ClientID %>').value = pendingCommandArgument || '';
            document.getElementById('<%= hdnCommandArgument2.ClientID %>').value = pendingCommandArgument2 || '';
            return true;
        }
    </script>

</asp:Content>
