<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master"
    AutoEventWireup="true" CodeBehind="Community.aspx.cs"
    Inherits="MarineCore.Pages.Customer.Community" %>

<%@ Import Namespace="MarineCore.DataAccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">

    Community

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    <div>
        <span class="community-eyebrow">
            <i class="bi bi-people"></i>
            MarineCore Community
        </span>

        <h1>Community Forum</h1>

        <p>
            Connect with other MarineCore customers,
            ask questions and share information.
        </p>
    </div>

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">

    <div class="community-tabs">

        <a class="community-tab active"
           href="<%= ResolveUrl("~/Pages/Customer/Community.aspx") %>">

            <i class="bi bi-chat-square-text"></i>

            Community

        </a>

        <a class="community-tab"
   href="<%= ResolveUrl("~/Pages/Customer/Messages.aspx") %>">

            <i class="bi bi-chat-dots"></i>

    Messages

            <asp:Label
        ID="lblMessagesTabBadge"
        runat="server"
        CssClass="community-tab-badge"
        Visible="false" />

        </a>

    </div>

</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <link href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>"
          rel="stylesheet" />


    <div class="container-fluid px-0">

        <div class="row g-4">

            
            <div class="col-lg-4">

                <div class="community-card">

                    <div class="community-card-header">

                        <div>
                            <span class="small-label">
                                DISCUSSIONS
                            </span>

                            <h3>Forums</h3>
                        </div>

                        <asp:Button
                            ID="btnCreateForum"
                            runat="server"
                            Text="Create"
                            CssClass="btn btn-sm btn-primary"
                            OnClick="btnCreateForum_Click" />

                    </div>


                    <asp:Repeater
                        ID="rptForums"
                        runat="server"
                        OnItemCommand="rptForums_ItemCommand">

                        <ItemTemplate>

                            <div class="forum-list-item
                                <%# Convert.ToBoolean(Eval("IsMember"))
                                    ? "forum-list-item-active"
                                    : "" %>">

                                <div class="forum-icon">
                                    <i class="bi bi-chat-square-dots"></i>
                                </div>


                                <div class="forum-list-content">

                                    <asp:LinkButton
                                        ID="btnForum"
                                        runat="server"
                                        CommandName="SelectForum"
                                        CommandArgument='<%# Eval("ForumID") %>'
                                        CssClass="forum-name">

                                        <%# Server.HtmlEncode(
                                                Convert.ToString(
                                                    Eval("ForumName"))) %>

                                    </asp:LinkButton>


                                    <div class="forum-description">

                                        <%# Server.HtmlEncode(
                                            Convert.ToString(
                                                Eval("Description"))) %>

                                    </div>


                                    <div class="forum-meta">

                                        <span>
                                            <i class="bi bi-people"></i>

                                            <%# Eval("MemberCount") %>
                                        </span>

                                        <span>
                                            <i class="bi bi-chat"></i>

                                            <%# Eval("PostCount") %>
                                        </span>

                                    </div>

                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                </div>

            </div>


            <!-- =================================================
                 SELECTED FORUM
                 ================================================= -->

            <div class="col-lg-8">

                <asp:Panel
                    ID="pnlNoForum"
                    runat="server"
                    CssClass="community-card empty-community"
                    Visible="true">

                    <i class="bi bi-chat-square-heart"></i>

                    <h3>Choose a forum</h3>

                    <p>
                        Select a community forum on the left
                        to view its discussions.
                    </p>

                </asp:Panel>


                <asp:Panel
                    ID="pnlForum"
                    runat="server"
                    Visible="false">


                    <!-- FORUM HEADER -->

                    <div class="community-card mb-4">

                        <div class="forum-header">

                            <div>

                                <span class="small-label">
                                    COMMUNITY
                                </span>

                                <h2>
                                    <asp:Label
                                        ID="lblForumName"
                                        runat="server" />
                                </h2>

                                <p>
                                    <asp:Label
                                        ID="lblForumDescription"
                                        runat="server" />
                                </p>

                            </div>


                            <div class="forum-header-actions">

                                <asp:Button ID="btnJoinForum"
    runat="server"
    Text="Join forum"
    CssClass="btn btn-primary"
    OnClientClick="openForumRulesModal(); return false;"
    UseSubmitBehavior="false" />

                                <asp:Button
                                    ID="btnLeaveForum"
                                    runat="server"
                                    Text="Leave"
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnLeaveForum_Click" />

                            </div>

                        </div>

                    </div>


                    <!-- PAUSED BANNER -->

                    <asp:Panel
                        ID="pnlForumPaused"
                        runat="server"
                        CssClass="community-card mb-4 paused-banner"
                        Visible="false">

                        <div class="paused-banner-inner">

                            <i class="bi bi-pause-circle-fill"></i>

                            <div>

                                <strong>This forum is paused</strong>

                                <p>
                                    An administrator has paused this forum.
                                    You can read existing posts, but new posts
                                    and replies are disabled until it is resumed.
                                </p>

                            </div>

                        </div>

                    </asp:Panel>


                    <!-- POST CREATION -->

                    <asp:Panel
                        ID="pnlCreatePost"
                        runat="server"
                        CssClass="community-card mb-4">

                        <div class="post-composer">

                            <div class="composer-avatar">

                                <asp:Label
                                    ID="lblComposerInitial"
                                    runat="server" />

                            </div>


                            <div class="composer-body">

                                <asp:TextBox
                                    ID="txtPost"
                                    runat="server"
                                    TextMode="MultiLine"
                                    Rows="4"
                                    CssClass="form-control"
                                    placeholder="Share something with the community..." />

                                <div class="composer-footer">

                                    <asp:Label
                                        ID="lblPostMessage"
                                        runat="server"
                                        CssClass="text-danger small" />

                                    <asp:Button
                                        ID="btnPost"
                                        runat="server"
                                        Text="Post"
                                        CssClass="btn btn-primary"
                                        OnClick="btnPost_Click" />

                                </div>

                            </div>

                        </div>

                    </asp:Panel>


                    <!-- ANNOUNCEMENTS -->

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


                    <!-- POSTS -->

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
                                                    Convert.ToString(
                                                        Eval("AuthorName"))) %>
                                            </strong>

                                            <div class="post-time">

                                                <%# Eval(
                                                    "CreatedAt",
                                                    "{0:dd MMM yyyy HH:mm}") %>

                                                <%# Convert.ToBoolean(
                                                        Eval("IsPinned"))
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


                                <!-- POST — VIEW MODE -->

                                <asp:Panel ID="pnlPostView" runat="server">

                                    <div class="post-content">

                                        <%# Server.HtmlEncode(
                                            Convert.ToString(
                                                Eval("Content"))) %>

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


                                <!-- POST — EDIT MODE -->

                                <asp:Panel ID="pnlPostEdit"
                                           runat="server"
                                           Visible="false"
                                           CssClass="edit-composer">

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


                                                <!-- REPLY — VIEW MODE -->

                                                <asp:Panel ID="pnlReplyView" runat="server">

                                                    <div class="reply-content">

                                                        <%# Server.HtmlEncode(
                                                            Convert.ToString(Eval("Content"))) %>

                                                    </div>

                                                </asp:Panel>


                                                <!-- REPLY — EDIT MODE -->

                                                <asp:Panel ID="pnlReplyEdit"
                                                           runat="server"
                                                           Visible="false"
                                                           CssClass="edit-composer">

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
                                                            CssClass="btn btn-sm btn-light"
                                                            CommandArgument='<%# Eval("ReplyID") %>'>

                                                            Cancel

                                                        </asp:LinkButton>

                                                    </div>

                                                </asp:Panel>

                                            </div>

                                        </div>

                                    </ItemTemplate>

                                </asp:Repeater>


                                <!-- REPLY BOX -->

                                <div class="reply-composer">

                                    <asp:TextBox
                                        ID="txtReply"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        placeholder="Write a reply..." />

                                    <asp:Button
                                        ID="btnReply"
                                        runat="server"
                                        Text="Reply"
                                        CssClass="btn btn-sm btn-outline-primary"
                                        CommandName="Reply"
                                        CommandArgument='<%# Eval("PostID") %>' />

                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                </asp:Panel>

            </div>

        </div>

    </div>


    <!-- ============================================================
         CREATE FORUM MODAL
         ============================================================ -->

    <div class="modal fade" id="createForumModal" tabindex="-1">

        <div class="modal-dialog">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title">
                        Create community forum
                    </h5>

                    <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <asp:TextBox
                        ID="txtForumName"
                        runat="server"
                        CssClass="form-control mb-3"
                        placeholder="Forum name" />

                    <asp:TextBox
                        ID="txtForumDescription"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="4"
                        CssClass="form-control"
                        placeholder="Forum description" />

                </div>


                <div class="modal-footer">

                    <button type="button"
                            class="btn btn-secondary"
                            data-bs-dismiss="modal">

                        Cancel

                    </button>


                    <asp:Button
                        ID="btnSaveForum"
                        runat="server"
                        Text="Create forum"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveForum_Click" />

                </div>

            </div>

        </div>

    </div>


    <!-- ============================================================
         NOTICE POPUP
         ============================================================ -->

    <div id="popupOverlay" class="overlay" style="display: none;">
        <div class="popup-box">

            <h2>Notice</h2>

            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

            <div class="popup-actions">

                <button type="button"
                        class="functioning_button_grey"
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
                    OnClick="btnConfirmYes_Community" />

                <button type="button"
                        class="functioning_button_grey"
                        onclick="hideConfirmPopup();">
                    Cancel
                </button>

            </div>
        </div>
    </div>
  
    <div class="modal fade" id="forumRulesModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
            <div class="modal-content rounded-4 border-0 shadow">

                <div class="modal-header border-0">
                    <h5 class="modal-title fw-bold">
                    Forum Rules
                    </h5>
                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal"
                        aria-label="Close">
                    </button>
                </div>

                <div class="modal-body">

                    <p class="mb-3">
                    Before joining this forum, please read and accept the
                    community rules.
                    </p>

                    <ul class="small">
                        <li>Be respectful to other members.</li>
                        <li>No advertising or spam.</li>
                        <li>Keep posts relevant to marine engines and the forum topic.</li>
                        <li>Do not share personal or sensitive information.</li>
                        <li>MarineCore may remove content that breaks these rules.</li>
                    </ul>

                    <div class="form-check mt-3">
                        <input class="form-check-input"
                           type="checkbox"
                           id="chkAcceptRules"
                           onclick="toggleJoinConfirm();" />

                        <label class="form-check-label" for="chkAcceptRules">
                        I have read and accept the forum rules.
                        </label>
                    </div>

                </div>

                <div class="modal-footer border-0">

                    <button type="button"
                        class="btn btn-secondary rounded-3"
                        data-bs-dismiss="modal">
                    Cancel
                    </button>

                    <asp:Button ID="btnConfirmJoin"
                    runat="server"
                    Text="Join forum"
                    CssClass="btn btn-primary rounded-3"
                    Enabled="false"
                    OnClick="btnConfirmJoin_Click" />

                </div>

            </div>
        </div>
    </div>

    <script>
        function toggleJoinConfirm() {
            var checkbox = document.getElementById('chkAcceptRules');
            var btn = document.getElementById('<%= btnConfirmJoin.ClientID %>');

            if (!checkbox || !btn) return;

            btn.disabled = !checkbox.checked;
        }

        function openForumRulesModal() {
            var modalEl = document.getElementById('forumRulesModal');

            if (!modalEl) return;

            var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
            modal.show();
        }
        function openCreateForum() {
            var modal = new bootstrap.Modal(
                document.getElementById('createForumModal'));
            modal.show();
        }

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