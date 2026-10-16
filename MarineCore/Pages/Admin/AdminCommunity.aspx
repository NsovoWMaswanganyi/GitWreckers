<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master"
    AutoEventWireup="true" CodeBehind="AdminCommunity.aspx.cs"
    Inherits="MarineCore.Pages.Admin.AdminCommunity" %>

<%@ Import Namespace="MarineCore.DataAccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">

    Community Management

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    Community Management

</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="CustomCSS" runat="server">

    <link rel="Stylesheet" type="text/css"
          href="<%= ResolveUrl("~/Assets/CSS/CommunityMessages.css") %>" />

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    
    <div class="container-fluid py-4">

        <div class="d-flex justify-content-between align-items-center mb-4">

            <div>
                <h2 class="fw-bold mb-1">
                    Community Forums
                </h2>

                <p class="text-muted mb-0">
                    Create and manage customer discussion forums.
                </p>
            </div>

            <button
                type="button"
                class="btn btn-primary"
                data-bs-toggle="modal"
                data-bs-target="#createForumModal">

                <i class="bi bi-plus-lg"></i>
                Create Forum

            </button>

        </div>


        <!-- MESSAGE -->

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="alert alert-info d-block"
            Visible="false">
        </asp:Label>


        <!-- FORUMS -->

        <div class="row g-4">

            <asp:Repeater
                ID="rptForums"
                runat="server"
                OnItemCommand="rptForums_ItemCommand"
                OnItemDataBound="rptForums_ItemDataBound">

                <ItemTemplate>

                    <div class="col-md-6 col-xl-4">

                        <div class="card h-100 shadow-sm border-0">

                            <div class="card-body">

                                <div class="d-flex justify-content-between align-items-start mb-3">

                                    <h5 class="card-title fw-bold mb-0">
                                        <asp:Literal ID="litForumName" runat="server" />
                                    </h5>

                                    <span ID="spanStatusBadge" runat="server" class="badge">
                                        <asp:Literal ID="litStatus" runat="server" />
                                    </span>

                                </div>


                                <p class="text-muted">
                                    <asp:Literal ID="litDescription" runat="server" />
                                </p>


                                <div class="small text-muted mb-3">

                                    <div>
                                        <strong>Members:</strong>
                                        <%# Eval("MemberCount") %>
                                    </div>

                                    <div>
                                        <strong>Posts:</strong>
                                        <%# Eval("PostCount") %>
                                    </div>

                                    <div>
                                        <strong>Announcements:</strong>
                                        <%# Eval("AnnouncementCount") %>
                                    </div>

                                </div>


                                <div class="d-flex gap-2 flex-wrap">

                                    <asp:LinkButton
                                        ID="btnOpen"
                                        runat="server"
                                        CssClass="btn btn-outline-primary btn-sm"
                                        CommandName="OpenForum"
                                        CommandArgument='<%# Eval("ForumID") %>'>

                                        Open

                                    </asp:LinkButton>


                                    <asp:LinkButton
                                        ID="btnPause"
                                        runat="server"
                                        Visible='<%# Convert.ToString(Eval("Status")) == "active" %>'
                                        CssClass="btn btn-outline-warning btn-sm"
                                        CommandName="PauseForum"
                                        CommandArgument='<%# Eval("ForumID") %>'
                                        OnClientClick='<%# "showConfirmPopup(\"PauseForum\", " + Eval("ForumID") + ", 0, \"Pause this forum? Customers will be able to view it but will not be able to post.\"); return false;" %>'>

                                        Pause

                                    </asp:LinkButton>


                                    <asp:LinkButton
                                        ID="btnResume"
                                        runat="server"
                                        Visible='<%# Convert.ToString(Eval("Status")) == "paused" %>'
                                        CssClass="btn btn-outline-success btn-sm"
                                        CommandName="ResumeForum"
                                        CommandArgument='<%# Eval("ForumID") %>'>

                                        Resume

                                    </asp:LinkButton>


                                    <asp:LinkButton
                                        ID="btnClose"
                                        runat="server"
                                        Visible='<%# 
                                            Convert.ToString(Eval("Status")) == "active" ||
                                            Convert.ToString(Eval("Status")) == "paused"
                                        %>'
                                        CssClass="btn btn-outline-secondary btn-sm"
                                        CommandName="CloseForum"
                                        CommandArgument='<%# Eval("ForumID") %>'
                                        OnClientClick='<%# "showConfirmPopup(\"CloseForum\", " + Eval("ForumID") + ", 0, \"Close this forum? Customers will no longer see it.\"); return false;" %>'>

                                        Close

                                    </asp:LinkButton>


                                    <asp:LinkButton
                                        ID="btnReopen"
                                        runat="server"
                                        Visible='<%# Convert.ToString(Eval("Status")) == "closed" %>'
                                        CssClass="btn btn-outline-success btn-sm"
                                        CommandName="ReopenForum"
                                        CommandArgument='<%# Eval("ForumID") %>'>

                                        Reopen

                                    </asp:LinkButton>


                                    <asp:LinkButton
                                        ID="btnDelete"
                                        runat="server"
                                        CssClass="btn btn-outline-danger btn-sm"
                                        CommandName="DeleteForum"
                                        CommandArgument='<%# Eval("ForumID") %>'
                                        OnClientClick='<%# "showConfirmPopup(\"DeleteForum\", " + Eval("ForumID") + ", 0, \"Delete this forum and its posts? This cannot be undone.\"); return false;" %>'>

Delete

                                    </asp:LinkButton>

                                </div>

                            </div>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

    </div>


    <!-- ============================================================
         CREATE FORUM MODAL
         ============================================================ -->

    <div
        class="modal fade"
        id="createForumModal"
        tabindex="-1"
        aria-hidden="true">

        <div class="modal-dialog">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title">
                        Create Forum
                    </h5>

                    <button
                        type="button"
                        class="btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <div class="mb-3">

                        <label class="form-label">
                            Forum name
                        </label>

                        <asp:TextBox
                            ID="txtForumName"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="150">
                        </asp:TextBox>

                    </div>


                    <div class="mb-3">

                        <label class="form-label">
                            Description
                        </label>

                        <asp:TextBox
                            ID="txtDescription"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="4"
                            MaxLength="500">
                        </asp:TextBox>

                    </div>

                </div>


                <div class="modal-footer">

                    <button
                        type="button"
                        class="btn btn-secondary"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>


                    <asp:Button
                        ID="btnCreateForum"
                        runat="server"
                        Text="Create Forum"
                        CssClass="btn btn-primary"
                        OnClick="btnCreateForum_Click" />

                </div>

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
                    OnClick="btnConfirmYes_AdminCommunity" />

                <button
                    type="button"
                    class="functioning_button_grey"
                    onclick="hideConfirmPopup();">
                    Cancel
                </button>

            </div>
        </div>
    </div>
    <!-- ============================================================
     SUPPORT MESSAGES SIDEBAR — SLIDE-OUT FROM LEFT
     ============================================================ -->

<!-- The tab that sits on the left edge -->
    <button
    type="button"
    id="supportTab"
    class='<%= SupportTabCssClass %>'
    onclick="toggleSupportSidebar();">

        <i class="bi bi-chat-dots-fill"></i>
        <span class="support-tab-label">Support</span>

        <asp:Label
        ID="lblSupportBadge"
        runat="server"
        CssClass="support-tab-badge"
        Visible="false" />

    </button>


<!-- The sidebar itself -->
    <div id="supportSidebar" class='<%= SupportSidebarCssClass %>'>

        <div class="support-sidebar-header">
            <h4>Support Inbox</h4>
            <button type="button"
                class="support-sidebar-close"
                onclick="toggleSupportSidebar();">

                <i class="bi bi-x-lg"></i>

            </button>
        </div>


    <!-- Inbox -->
        <asp:Panel
    ID="pnlSupportInbox"
    runat="server"
    CssClass="support-sidebar-inbox">

            <asp:Repeater
            ID="rptSupportContacts"
            runat="server"
            OnItemCommand="rptSupportContacts_ItemCommand"
            OnItemDataBound="rptSupportContacts_ItemDataBound">

                <ItemTemplate>

                    <asp:LinkButton
                    ID="btnSupportContact"
                    runat="server"
                    CommandName="OpenSupportConversation"
                    CommandArgument='<%# Eval("ReceiverCustomerID") %>'
                    CssClass="contact-item">

                        <div class="avatar">
                            <asp:Literal ID="litSupportContactInitials" runat="server" />
                        </div>

                        <div class="contact-details">

                            <strong>
                            <%# Server.HtmlEncode(
                                Convert.ToString(Eval("ReceiverName"))) %>
                            </strong>

                            <span>
                            <%# Server.HtmlEncode(
                                Convert.ToString(Eval("MessageText"))) %>
                            </span>

                            <small>
                            <%# Eval("SentAt", "{0:dd MMM HH:mm}") %>
                            </small>

                        </div>

                    </asp:LinkButton>

                </ItemTemplate>

            </asp:Repeater>

            <asp:Panel
            ID="pnlNoSupportContacts"
            runat="server"
            Visible="false"
            CssClass="support-sidebar-empty">

                <i class="bi bi-inbox"></i>
                <p>No customer messages yet.</p>

            </asp:Panel>
        </asp:Panel>


    <!-- Conversation -->
    

        <asp:Panel
            ID="pnlNoSupportConversation"
            runat="server"
            CssClass="support-sidebar-empty">

            <i class="bi bi-chat-heart"></i>
            <p>Select a customer to reply.</p>

        </asp:Panel>


        <asp:Panel
            ID="pnlSupportConversation"
            runat="server"
            Visible="false"
            CssClass="support-conversation-panel">

            <div class="support-conversation-header">
                <asp:LinkButton
        ID="btnBackToInbox"
        runat="server"
        CssClass="support-back-button"
        OnClick="btnBackToInbox_Click">

                    <i class="bi bi-arrow-left"></i>

                </asp:LinkButton>

                <strong>
                    <asp:Label ID="lblSupportConversationName" runat="server" />
                </strong>
            </div>

       

            <div class="support-conversation-list">

                <asp:Repeater
                    ID="rptSupportMessages"
                    runat="server"
                    OnItemDataBound="rptSupportMessages_ItemDataBound">

                    <ItemTemplate>

                        <asp:Panel
                            ID="pnlSupportMessageRow"
                            runat="server"
                            CssClass="message-row theirs">

                            <div class="message-bubble">

                                <div class="message-text">
                                    <%# Server.HtmlEncode(
                                        Convert.ToString(Eval("MessageText"))) %>
                                </div>

                                <div class="message-time">
                                    <%# Eval("SentAt", "{0:dd MMM HH:mm}") %>
                                </div>

                            </div>

                        </asp:Panel>

                    </ItemTemplate>

                </asp:Repeater>

            </div>
            

            <div class="support-conversation-composer">

                <asp:TextBox
                    ID="txtSupportReply"
                    runat="server"
                    CssClass="form-control form-control-sm"
                    placeholder="Reply to customer..."
                    TextMode="MultiLine"
                    Rows="2" />

                <asp:Button
                    ID="btnSupportReply"
                    runat="server"
                    Text="Send"
                    CssClass="btn btn-sm btn-primary"
                    OnClick="btnSupportReply_Click" />

            </div>

            <asp:Label
                ID="lblSupportError"
                runat="server"
                CssClass="text-danger small" />

        </asp:Panel>

    </div>


    <asp:Button
    ID="btnToggleSupportSidebar"
    runat="server"
    Text=""
    OnClick="btnToggleSupportSidebar_Click"
    style="display: none;" />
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
        function toggleSupportSidebar() {
            var sidebar = document.getElementById('supportSidebar');
            var tab = document.getElementById('supportTab');

            if (!sidebar || !tab) return;

            var isOpen = sidebar.classList.contains('open');

            if (isOpen) {
                sidebar.classList.remove('open');
            } else {
                sidebar.classList.add('open');
            }

            // Persist the new state on the server so postbacks preserve it
            __doPostBack('<%= btnToggleSupportSidebar.UniqueID %>', '');
        }

        // Close on Escape key
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') {
                var sidebar = document.getElementById('supportSidebar');
                var tab = document.getElementById('supportTab');

                if (sidebar && sidebar.classList.contains('open')) {
                    sidebar.classList.remove('open');
                    if (tab) tab.classList.remove('sidebar-open');
                }
            }
        });

        // Close when clicking outside the sidebar
        document.addEventListener('click', function (e) {
            var sidebar = document.getElementById('supportSidebar');
            var tab = document.getElementById('supportTab');

            if (!sidebar || !tab) return;
            if (!sidebar.classList.contains('open')) return;

            // If click is inside sidebar or on the tab, ignore
            if (sidebar.contains(e.target)) return;
            if (tab.contains(e.target)) return;

            sidebar.classList.remove('open');
            tab.classList.remove('sidebar-open');
        });
    </script>

</asp:Content>