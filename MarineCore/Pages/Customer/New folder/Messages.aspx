<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="Messages.aspx.cs" Inherits="MarineCore.Pages.Customer.Messages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Messages
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    <div>

        <span class="community-eyebrow">

            <i class="bi bi-chat-dots"></i>

            MarineCore Community

        </span>

        <h1>Messages</h1>

        <p>
            Send private messages to other customers.
        </p>

    </div>

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">

    <div class="community-tabs">

        <a class="community-tab"
           href="<%= ResolveUrl("~/Pages/Customer/Community.aspx") %>">

            <i class="bi bi-chat-square-text"></i>

            Community

        </a>


        <a class="community-tab active"
           href="<%= ResolveUrl("~/Pages/Customer/Messages.aspx") %>">

            <i class="bi bi-chat-dots"></i>

            Messages

        </a>

    </div>

</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <link href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>"
          rel="stylesheet" />


    <div class="message-container">


        <!-- =====================================================
             CONTACTS
             ===================================================== -->

        <div class="message-contacts">

            <div class="message-panel-header">

                <div>

                    <span class="small-label">
                        PRIVATE CHAT
                    </span>

                    <h3>Messages</h3>

                </div>

            </div>


            <asp:Repeater
                ID="rptContacts"
                runat="server"
                OnItemCommand="rptContacts_ItemCommand">

                <ItemTemplate>

                    <asp:LinkButton
                        ID="btnContact"
                        runat="server"
                        CommandName="OpenConversation"
                        CommandArgument='<%# Eval("ReceiverCustomerID") %>'
                        CssClass="contact-item">

                        <div class="avatar">

                            <%# GetInitials(Convert.ToString(Eval("ReceiverName"))) %>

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

                                <%# Eval(
                                    "SentAt",
                                    "{0:dd MMM HH:mm}") %>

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

                <h3>Select a conversation</h3>

                <p>
                    Select someone from your messages
                    to start chatting.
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

                            <span>
                                Customer
                            </span>

                        </div>

                    </div>

                </div>


                <!-- MESSAGES -->

                <div class="message-list">

                    <asp:Repeater
                        ID="rptMessages"
                        runat="server">

                        <ItemTemplate>

                            <div class='<%#
                                Convert.ToInt32(
                                    Eval("SenderCustomerID"))
                                    ==
                                    CurrentCustomerID
                                    ? "message-row mine"
                                    : "message-row theirs"
                                %>'>


                                <div class="message-bubble">

                                    <div class="message-text">

                                        <%# Server.HtmlEncode(
                                            Convert.ToString(
                                                Eval("MessageText"))) %>

                                    </div>


                                    <div class="message-time">

                                        <%# Eval(
                                            "SentAt",
                                            "{0:dd MMM HH:mm}") %>

                                    </div>

                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                </div>


                <!-- SEND -->

                <div class="message-composer">

                    <asp:TextBox
                        ID="txtMessage"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Write a message..."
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

</asp:Content>
