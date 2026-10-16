<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master"
    AutoEventWireup="true" CodeBehind="AdminForum.aspx.cs"
    Inherits="MarineCore.Pages.Admin.AdminForum" %>

<%@ Import Namespace="MarineCore.DataAccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">

    Forum Moderation

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    Forum Moderation

</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="CustomCSS" runat="server">

    <link rel="stylesheet" type="text/css"
          href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>" />

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <!-- ============================================================
         BACK LINK
         ============================================================ -->

    <div class="mb-3">

        <a href="<%= ResolveUrl("~/Pages/Admin/AdminCommunity.aspx") %>"
           class="btn btn-outline-secondary btn-sm">

            <i class="bi bi-arrow-left"></i>
            Back to forums

        </a>

    </div>


    <!-- ============================================================
         FORUM NOT FOUND
         ============================================================ -->

    <asp:Panel
        ID="pnlNoForum"
        runat="server"
        CssClass="community-card empty-community"
        Visible="false">

        <i class="bi bi-chat-square-heart"></i>
        <h3>Forum not found</h3>
        <p>The forum may have been deleted, or the link is no longer valid.</p>

    </asp:Panel>


    <!-- ============================================================
         FORUM CONTENT
         ============================================================ -->

    <asp:Panel ID="pnlForum" runat="server" Visible="false">


        <!-- --------------------------------------------------------
             FORUM HEADER
             -------------------------------------------------------- -->

        <div class="community-card mb-4">

            <div class="forum-header">

                <div>

                    <span class="small-label">
                        COMMUNITY · MODERATION
                    </span>

                    <h2>
                        <asp:Label ID="lblForumName" runat="server" />
                    </h2>

                    <p>
                        <asp:Label ID="lblForumDescription" runat="server" />
                    </p>

                </div>

                <div class="forum-header-actions">

                    <asp:Label
                        ID="lblForumStatus"
                        runat="server"
                        CssClass="badge bg-secondary" />

                </div>

            </div>

        </div>


        <!-- --------------------------------------------------------
             ANNOUNCEMENT COMPOSER
             -------------------------------------------------------- -->

        <div class="community-card announcement-composer-card mb-4">

            <div class="announcement-composer-header">

                <i class="bi bi-megaphone-fill"></i>
                <span>Post an announcement</span>

            </div>

            <asp:TextBox
                ID="txtAnnouncement"
                runat="server"
                TextMode="MultiLine"
                Rows="3"
                CssClass="form-control"
                placeholder="Write an official announcement for this forum..." />
            <div class="mb-3 mt-3">
                <label class="form-label small text-secondary">
            Attachment (optional)
                </label>
                <asp:FileUpload
            ID="fuAnnouncementAttachment"
            runat="server"
            CssClass="form-control form-control-sm" />
                <small class="text-muted">
            Upload an image or pdf document (max 5 MB)
                </small>
            </div>
            <div class="announcement-composer-footer">

                <asp:Label
                    ID="lblAnnouncementMessage"
                    runat="server"
                    CssClass="text-danger small" />

                <asp:Button
                    ID="btnPostAnnouncement"
                    runat="server"
                    Text="Publish announcement"
                    CssClass="btn btn-warning"
                    OnClick="btnPostAnnouncement_Click" />

            </div>

        </div>


        <!-- --------------------------------------------------------
             ANNOUNCEMENTS
             -------------------------------------------------------- -->

        <asp:Repeater
    ID="rptAnnouncements"
    runat="server"
    OnItemDataBound="rptAnnouncements_ItemDataBound">

            <ItemTemplate>

                <div class="community-card announcement-card mb-3">

                    <div class="post-header">

                        <div class="post-user">

                            <div class="avatar avatar-announcement">
                                <i class="bi bi-megaphone-fill"></i>
                            </div>

                            <div>

                                <strong>
                                    <%# Server.HtmlEncode(
                                        Convert.ToString(Eval("AuthorName"))) %>
                                </strong>

                                <div class="post-time">

                                    <span class="announcement-tag">
                                        Announcement
                                    </span>

                                    <%# Eval("CreatedAt",
                                        "{0:dd MMM yyyy HH:mm}") %>

                                </div>

                            </div>

                        </div>

                        <div class="post-actions">

                            <asp:LinkButton
                                ID="btnDeleteAnnouncement"
                                runat="server"
                                CommandName="DeleteAnnouncement"
                                CommandArgument='<%# Eval("AnnouncementID") %>'
                                CssClass="btn btn-sm btn-light text-danger"
                                OnClientClick='<%# "showConfirmPopup(\"DeleteAnnouncement\", " + Eval("AnnouncementID") + ", 0, \"Delete this announcement? This cannot be undone.\"); return false;" %>'>

                                <i class="bi bi-trash"></i>

                            </asp:LinkButton>

                        </div>

                    </div>

                    <div class="post-content">

                        <%# Server.HtmlEncode(
                            Convert.ToString(Eval("Content"))) %>

                    </div>
                    <asp:Panel
    ID="pnlAnnouncementAttachment"
    runat="server"
    Visible="false"
    CssClass="announcement-attachment mt-2">

                        <a ID="lnkAnnouncementAttachment"
       runat="server"
       target="_blank"
       class="announcement-attachment-link">

                            <i class="bi bi-paperclip"></i>
                            <asp:Label ID="lblAnnouncementAttachmentName" runat="server" />

                        </a>

                    </asp:Panel>

                </div>

            </ItemTemplate>

        </asp:Repeater>


        <!-- --------------------------------------------------------
             POSTS
             -------------------------------------------------------- -->

        <asp:Repeater
            ID="rptPosts"
            runat="server"
            OnItemCommand="rptPosts_ItemCommand"
            OnItemDataBound="rptPosts_ItemDataBound">

            <ItemTemplate>

                <div class="community-card post-card mb-3">

                    <div class="post-header">

                        <div class="post-user">

                            <div class="avatar">
                                <asp:Literal ID="litPostInitials" runat="server" />
                            </div>

                            <div>

                                <strong>
                                    <%# Server.HtmlEncode(
                                        Convert.ToString(Eval("AuthorName"))) %>
                                </strong>

                                <div class="post-time">

                                    <%# Eval("CreatedAt",
                                        "{0:dd MMM yyyy HH:mm}") %>

                                    <%# Convert.ToBoolean(Eval("IsPinned"))
                                        ? " • Pinned"
                                        : "" %>

                                </div>

                            </div>

                        </div>

                        <div class="post-actions">

                            <asp:LinkButton
                                ID="btnPin"
                                runat="server"
                                CommandName="Pin"
                                CommandArgument='<%# Eval("PostID") %>'
                                CssClass="btn btn-sm btn-light">

                                <i class="bi bi-pin"></i>

                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnDeletePost"
                                runat="server"
                                CommandName="DeletePost"
                                CommandArgument='<%# Eval("PostID") %>'
                                CssClass="btn btn-sm btn-light text-danger"
                                OnClientClick='<%# "showConfirmPopup(\"DeletePost\", " + Eval("PostID") + ", 0, \"Delete this post? This cannot be undone.\"); return false;" %>'>

                                <i class="bi bi-trash"></i>

                            </asp:LinkButton>

                        </div>

                    </div>


                    <!-- POST — view mode -->

                    <asp:Panel ID="pnlPostView" runat="server">

                        <div class="post-content">

                            <%# Server.HtmlEncode(
                                Convert.ToString(Eval("Content"))) %>

                        </div>

                        <asp:LinkButton
                            ID="btnEditPost"
                            runat="server"
                            CommandName="EditPost"
                            CommandArgument='<%# Eval("PostID") %>'
                            CssClass="reply-delete-link">

                            Edit

                        </asp:LinkButton>

                    </asp:Panel>


                    <!-- POST — edit mode -->

                    <asp:Panel ID="pnlPostEdit" runat="server" Visible="false">

                        <asp:TextBox
                            ID="txtEditPost"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            Text='<%# Eval("Content") %>' />

                        <div class="edit-actions">

                            <asp:LinkButton
                                ID="btnSavePost"
                                runat="server"
                                CommandName="SaveEditPost"
                                CommandArgument='<%# Eval("PostID") %>'
                                CssClass="btn btn-sm btn-primary">

                                Save

                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnCancelEditPost"
                                runat="server"
                                CommandName="CancelEdit"
                                CssClass="btn btn-sm btn-light">

                                Cancel

                            </asp:LinkButton>

                        </div>

                    </asp:Panel>


                    <!-- REPLIES -->

                    <asp:Repeater
                        ID="rptReplies"
                        runat="server"
                        OnItemCommand="rptReplies_ItemCommand"
                        OnItemDataBound="rptReplies_ItemDataBound">

                        <ItemTemplate>

                            <div class="reply">

                                <div class="avatar avatar-small">
                                    <asp:Literal ID="litReplyInitials" runat="server" />
                                </div>

                                <div class="reply-body">

                                    <div class="reply-header">

                                        <strong>
                                            <%# Server.HtmlEncode(
                                                Convert.ToString(Eval("AuthorName"))) %>
                                        </strong>

                                        <span>
                                            <%# Eval("CreatedAt",
                                                "{0:dd MMM yyyy HH:mm}") %>
                                        </span>

                                        <asp:LinkButton
                                            ID="btnEditReply"
                                            runat="server"
                                            CommandName="EditReply"
                                            CommandArgument='<%# Eval("ReplyID") %>'
                                            CssClass="reply-delete-link">

                                            Edit

                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnDeleteReply"
                                            runat="server"
                                            CommandName="DeleteReply"
                                            CommandArgument='<%# Eval("ReplyID") %>'
                                            CssClass="reply-delete-link"
                                            OnClientClick='<%# "showConfirmPopup(\"DeleteReply\", " + Eval("ReplyID") + ", 0, \"Delete this reply? This cannot be undone.\"); return false;" %>'>

                                            <i class="bi bi-trash"></i>
                                        </asp:LinkButton>

                                    </div>


                                    <!-- REPLY — view mode -->

                                    <asp:Panel ID="pnlReplyView" runat="server">

                                        <div class="reply-content">

                                            <%# Server.HtmlEncode(
                                                Convert.ToString(Eval("Content"))) %>

                                        </div>

                                    </asp:Panel>


                                    <!-- REPLY — edit mode -->

                                    <asp:Panel ID="pnlReplyEdit" runat="server" Visible="false">

                                        <asp:TextBox
                                            ID="txtEditReply"
                                            runat="server"
                                            CssClass="form-control"
                                            TextMode="MultiLine"
                                            Rows="2"
                                            Text='<%# Eval("Content") %>' />

                                        <div class="edit-actions">

                                            <asp:LinkButton
                                                ID="btnSaveReply"
                                                runat="server"
                                                CommandName="SaveEditReply"
                                                CommandArgument='<%# Eval("ReplyID") %>'
                                                CssClass="btn btn-sm btn-primary">

                                                Save

                                            </asp:LinkButton>

                                            <asp:LinkButton
                                                ID="btnCancelEditReply"
                                                runat="server"
                                                CommandName="CancelEdit"
                                                CssClass="btn btn-sm btn-light">

                                                Cancel

                                            </asp:LinkButton>

                                        </div>

                                    </asp:Panel>

                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>


                    <!-- ADMIN REPLY BOX -->

                    <div class="reply-composer admin-reply-composer">

                        <asp:TextBox
                            ID="txtAdminReply"
                            runat="server"
                            CssClass="form-control form-control-sm"
                            placeholder="Reply as admin..." />

                        <asp:Button
                            ID="btnAdminReply"
                            runat="server"
                            Text="Reply"
                            CssClass="btn btn-sm btn-warning"
                            CommandName="AdminReply"
                            CommandArgument='<%# Eval("PostID") %>' />

                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

    </asp:Panel>


    <!-- ============================================================
         NOTICE POPUP
         ============================================================ -->

    <div id="popupOverlay" class="overlay" style="display: none;">
        <div class="popup-box">

            <h2>Notice</h2>

            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

            <div class="popup-actions">

                <button
                    type="button"
                    class="functioning_button_purple"
                    onclick="document.getElementById('popupOverlay').style.display='none';">

                    Close

                </button>

            </div>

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
                    OnClick="btnConfirmYes_AdminForum" />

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

        function showPopup(message) {
            document.getElementById('<%= lblMessage.ClientID %>').textContent = message;
            document.getElementById('popupOverlay').style.display = 'flex';
        }
    </script>

</asp:Content>