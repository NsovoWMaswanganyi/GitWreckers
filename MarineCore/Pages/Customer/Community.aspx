<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="Community.aspx.cs" Inherits="MarineCore.Pages.Customer.Community" %>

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

        </a>

    </div>

</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <link href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>" rel="stylesheet" />


    <div class="container-fluid px-0">

        <div class="row g-4">

            <!-- =================================================
                 FORUM LIST
                 ================================================= -->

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

                                <asp:Button
                                    ID="btnJoinForum"
                                    runat="server"
                                    Text="Join forum"
                                    CssClass="btn btn-primary"
                                    OnClick="btnJoinForum_Click" />

                                <asp:Button
                                    ID="btnLeaveForum"
                                    runat="server"
                                    Text="Leave"
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnLeaveForum_Click" />

                            </div>

                        </div>

                    </div>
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
                You can read existing posts, but new posts and replies
                are disabled until it is resumed.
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
                                            OnClientClick="return confirm('Delete this post?');">

                                            <i class="bi bi-trash"></i>

                                        </asp:LinkButton>

                                    </div>

                                </div>


                                <div class="post-content">

                                    <%# Server.HtmlEncode(
                                        Convert.ToString(
                                            Eval("Content"))) %>

                                </div>


                                <!-- REPLIES -->

                                <asp:Repeater
    ID="rptReplies"
    runat="server"
    OnItemCommand="rptReplies_ItemCommand"
    OnItemDataBound="rptReplies_ItemDataBound">

                                    <ItemTemplate>

                                        <div class="reply">

                                            <div class="avatar avatar-small">

                                                <%# CommunityViewHelper.GetInitials(
                                                    Convert.ToString(
                                                        Eval("AuthorName"))) %>

                                            </div>


                                            <div class="reply-body">

                                                <div class="reply-header">

                                                    <strong>
                                                        <%# Server.HtmlEncode(
                                                            Convert.ToString(
                                                                Eval("AuthorName"))) %>
                                                    </strong>

                                                    <span>
                                                        <%# Eval(
                                                            "CreatedAt",
                                                            "{0:dd MMM yyyy HH:mm}") %>
                                                    </span>

                                                </div>


                                                <div class="reply-content">

                                                    <%# Server.HtmlEncode(
                                                        Convert.ToString(
                                                            Eval("Content"))) %>

                                                </div>


                                                <asp:LinkButton
                                                    ID="btnDeleteReply"
                                                    runat="server"
                                                    CommandName="DeleteReply"
                                                    CommandArgument='<%# Eval("ReplyID") %>'
                                                    CssClass="btn btn-link btn-sm text-danger p-0"
                                                    OnClientClick="return confirm('Delete this reply?');">

                                                    Delete

                                                </asp:LinkButton>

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


    <!-- CREATE FORUM MODAL -->

    <div class="modal fade"
         id="createForumModal"
         tabindex="-1">

        <div class="modal-dialog">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title">
                        Create community forum
                    </h5>

                    <button
                        type="button"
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

                    <button
                        type="button"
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
    <!-- The Popup Overlay (Hidden by default) -->
<div id="popupOverlay" class="overlay">
  <div class="popup-box">
    <h2>Notice</h2>
       <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

      <!-- The Spinner Container (Hidden by default via inline CSS) -->
<div id="loadingContainer" style="display: none; margin-top: 15px;">
    <div class="loader-circle"></div>
    <span>Loading data...</span>
</div><br />
   <asp:Button ID="BtnClose" runat="server" Text="Close" CssClass="functioning_button_purple" OnClick="BtnClose_Click"/>
  </div>
</div>


    <script>
        function openCreateForum() {

            var modal =
                new bootstrap.Modal(
                    document.getElementById(
                        'createForumModal'
                    )
                );

            modal.show();
        }
    </script>

</asp:Content>