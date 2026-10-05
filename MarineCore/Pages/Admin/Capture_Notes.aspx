<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Capture_Notes.aspx.cs" Inherits="MarineCore.Pages.Admin.Capture_Notes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Note
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Capture Service Note
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/Stylesheet_Capture_Notes.css"/>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">

        <asp:Menu ID="Inside_Service_Menu" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Open Service Docket" ToolTip="Open Service Docket" Value="Open Service Docket" NavigateUrl="~/Pages/Admin/Open_Service_Docket.aspx"></asp:MenuItem>
                <asp:MenuItem Text="Update Service Request" ToolTip="Update Service Request" Value="Update Service Request" NavigateUrl="~/Pages/Admin/Update_Service_Request.aspx"></asp:MenuItem>
                <asp:MenuItem Text="Update Docket" ToolTip="Docket Update" Value="Update Docket" Selectable="False">
                    <asp:MenuItem Text="Capture Service Notes" ToolTip="Service Notes" Value="Capture Service Notes" NavigateUrl="~/Pages/Admin/Capture_Notes.aspx"></asp:MenuItem>
                    <asp:MenuItem Text="Record Parts Used" ToolTip="Used Parts" Value="Record Parts Used" NavigateUrl="~/Pages/Admin/Record_Part_Used.aspx"></asp:MenuItem>
                </asp:MenuItem>
            </Items>
        </asp:Menu>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="container-fluid">

        <div class="row g-4">

            <!-- Capture Service Note -->
            <div class="col-lg-7">

                <div class="similar_background_div">

                    <!-- Service ID stays OUTSIDE the workflow panel so we can read it -->
                    <asp:Label ID="lblServiceID"
                        runat="server"
                        Text="Service ID: ">
                    </asp:Label>
                    <br />

                    <asp:TextBox ID="txtServiceID"
                        runat="server"
                        ReadOnly="True"
                        CssClass="all_input_textboxes w-100">
                    </asp:TextBox>
                    <br />

                    <!-- Editable fields live inside the workflow panel -->
                    <asp:Panel ID="pnlWorkflowForm" runat="server">

                        <!-- Service Date and image in one row -->
                        <div class="row g-3 align-items-start">

                            <section class="col-md-5">

                                <asp:Label ID="lblServiceDate"
                                    runat="server"
                                    Text="Service Date:">
                                </asp:Label>
                                <br />

                                <asp:TextBox ID="txtServiceDate"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="all_input_textboxes w-100">
                                </asp:TextBox>
                                <br />

                            </section>

                            <section class="col-md-7 text-center">

                                <asp:Image ID="ImageCapture_Service"
                                    runat="server"
                                    ImageUrl="~/Assets/Images/Imgs_Used_In_UI_Designs/image_Capture_Service_Notes.jpg"
                                    AlternateText="Marine engine service work"
                                    CssClass="img-fluid rounded-4 w-100" />

                            </section>

                        </div>

                        <!-- Observations -->
                        <asp:Label ID="lblObservation"
                            runat="server"
                            Text="Observations: ">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtObservations"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="10"
                            Columns="40"
                            CssClass="all_textareas"
                            placeholder="The engine was rusty a little bit and it'll need maintenance soon.">
                        </asp:TextBox>
                        <br />

                        <!-- Guidelines -->
                        <asp:Label ID="lblGuidelines"
                            runat="server"
                            Text="Guidelines (Tips for customer): ">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtGuidelines"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="10"
                            Columns="40"
                            CssClass="all_textareas"
                            placeholder="Oil the Reed Valve after every 6 months and make sure to let the engine start for 5 minutes before using it in the sea.">
                        </asp:TextBox>
                        <br />

                        <!-- Work performed -->
                        <asp:Label ID="lblWorkPerformed"
                            runat="server"
                            Text="Work Performed: ">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtWorkPerformed"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="10"
                            Columns="40"
                            CssClass="all_textareas"
                            placeholder="Upgraded the engine Skeg...">
                        </asp:TextBox>
                        <br />

                        <!-- Capture button -->
                        <div class="similar_background_div_buttons">

                            <asp:Button ID="btnCapture_Service_Note"
                                runat="server"
                                ToolTip="Capture Service Note"
                                Text="Capture"
                                CssClass="functioning_button_purple"
                                OnClick="btnCapture_Service_Note_Click"
                                OnClientClick="showSpinner();" />

                        </div>

                    </asp:Panel>

                    <!-- Popup overlay stays OUTSIDE the panel -->
                    <div id="popupOverlay" class="overlay" style="display: none;">

                        <div class="popup-box">

                            <h2>Notice</h2>

                            <asp:Label ID="lblMessage"
                                runat="server"
                                Text="">
                            </asp:Label>

                            <div id="loadingContainer"
                                style="display: none; margin-top: 15px;">

                                <div class="loader-circle"></div>
                                <span>Loading data...</span>

                            </div>

                            <br />

                            <asp:Button ID="BtnClose"
                                runat="server"
                                Text="Close"
                                CssClass="functioning_button_purple"
                                OnClick="BtnClose_Click" />

                        </div>

                    </div>

                </div>

            </div>

            <!-- Previous Service Notes -->
            <div class="col-lg-5">

                <div class="card shadow-sm rounded-4 h-100">

                    <div class="card-header bg-white border-0 d-flex justify-content-between align-items-center pt-3">

                        <div>
                            <h6 class="fw-bold mb-0">Previous Service Notes</h6>
                            <small class="text-muted">
                                Notes recorded for this service
                            </small>
                        </div>

                    </div>

                    <div class="card-body pt-3">

                        <asp:Repeater ID="rptPreviousNotes"
                            runat="server"
                            OnItemCommand="rptPreviousNotes_ItemCommand">

                            <HeaderTemplate>
                                <div class="d-flex flex-column gap-3">
                            </HeaderTemplate>

                            <ItemTemplate>

                                <div class="card border-0 shadow-sm rounded-4">

                                    <div class="card-body p-3">

                                        <div class="d-flex justify-content-between align-items-start gap-2 mb-2">

                                            <div class="min-w-0">

                                                <h6 class="fw-bold mb-1 text-dark">
                                                    Note: <%# Eval("noteCode") %>
                                                </h6>

                                                <small class="text-muted">
                                                    Service date:
                                                    <%# Eval("serviceDate", "{0:dd-MM-yyyy}") %>
                                                </small>

                                            </div>

                                            <asp:LinkButton ID="btnViewNote"
                                                runat="server"
                                                Text="View"
                                                CssClass="btn btn-sm btn-secondary rounded-3 px-3 flex-shrink-0"
                                                CommandName="ViewNote"
                                                CommandArgument='<%# Eval("noteCode") + "|" + Eval("serviceID") %>' />

                                        </div>

                                        <div class="border-top pt-2">

                                            <small class="fw-semibold text-secondary d-block mb-1">
                                                Work performed
                                            </small>

                                            <p class="text-muted mb-0 text-truncate"
                                                title='<%# Eval("workPerformed") %>'>

                                                <%# Eval("workPerformed") %>

                                            </p>

                                        </div>

                                    </div>

                                </div>

                            </ItemTemplate>

                            <FooterTemplate>
                                </div>
                            </FooterTemplate>

                        </asp:Repeater>

                        <asp:Panel ID="pnlNoPreviousNotes"
                            runat="server"
                            Visible="false"
                            CssClass="text-center text-muted py-5">

                            <p class="mb-0">
                                No previous service notes found for this service.
                            </p>

                        </asp:Panel>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>