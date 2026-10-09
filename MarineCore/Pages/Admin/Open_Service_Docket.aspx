<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Open_Service_Docket.aspx.cs" Inherits="MarineCore.Pages.Admin.Open_Service_Docket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Open Service Docket
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Service Docket
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/Stylesheet_Open_Docket.css"/>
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

            <!-- LEFT: Create Service Docket -->
            <div class="col-lg-7">

                <div class="similar_background_div">

                    <!-- Service ID stays OUTSIDE the workflow panel -->
                    <asp:Label ID="lblServiceID"
                        runat="server"
                        Text="Service ID: ">
                    </asp:Label>
                    <br />

                    <asp:TextBox ID="txtServiceID"
                        runat="server"
                        ReadOnly="True"
                        CssClass="all_input_textbox w-100">
                    </asp:TextBox>
                    <br />

                    <!-- Everything editable goes inside the panel -->
                    <asp:Panel ID="pnlWorkflowForm" runat="server">

                        <div class="row g-3 align-items-start">

                            <section class="col-md-5">

                                <asp:Label ID="lblDateFinished"
                                    runat="server"
                                    Text="Date Finished:">
                                </asp:Label>
                                <br />

                                <asp:TextBox ID="txtDateFinished"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="all_input_textbox w-100">
                                </asp:TextBox>
                                <br />

                            </section>

                            <!--<section class="col-md-7 d-flex align-items-center justify-content-center">

                                <div class="text-center text-muted p-4">

                                    <div class="fs-1 mb-2">
                                        ⚓
                                    </div>

                                    <p class="mb-0">
                                        Complete the service docket details.
                                    </p>

                                </div>

                            </section>!-->

                        </div>

                        <!-- Service type -->
                        <asp:Label ID="lblServiceTypePerformed"
                            runat="server"
                            Text="Service type:">
                        </asp:Label>
                        <br />

                        <asp:DropDownList ID="DropDownListService"
                            runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="DropDownListService_SelectedIndexChanged"
                            CssClass="form-select form-select-md w-100">

                            <asp:ListItem>Routine Maintenance</asp:ListItem>
                            <asp:ListItem>Inspection</asp:ListItem>
                            <asp:ListItem>Repair</asp:ListItem>
                            <asp:ListItem>Overhaul</asp:ListItem>
                            <asp:ListItem>Other</asp:ListItem>

                        </asp:DropDownList>
                        <br />

                        <asp:Label ID="lblOtherService"
                            runat="server"
                            Text="Specify the type of service:"
                            Visible="False">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtOtherService"
                            runat="server"
                            CssClass="all_input_textbox w-100"
                            Visible="False">
                        </asp:TextBox>
                        <br />

                        <!-- Price -->
                        <asp:Label ID="lblServicePrice"
                            runat="server"
                            Text="Service Price:">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtServicePrice"
                            runat="server"
                            TextMode="Number"
                            CssClass="all_input_textbox w-100"
                            placeholder="R0.00" min="0">
                        </asp:TextBox>
                        <br />

                        <!-- Problem solved -->
                        <asp:Label ID="lblProbSolved"
                            runat="server"
                            Text="Problem Solved:">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtProbSolved"
                            runat="server"
                            CssClass="all_input_textbox w-100"
                            placeholder="Describe the issue that was resolved.">
                        </asp:TextBox>
                        <br />

                        <!-- Additional problems -->
                        <asp:Label ID="lblAddiditional"
                            runat="server"
                            Text="Additional problems (if any):">
                        </asp:Label>
                        <br />

                        <asp:TextBox ID="txtAddProblems"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="10"
                            CssClass="all_input_textbox w-100"
                            placeholder="The engine has some stones inside it causing it to make unusual noises.">
                        </asp:TextBox>
                        <br />

                        <!-- Submit -->
                        <div class="similar_background_div_buttons">

                            <asp:Button ID="btnOpenDocket"
                                runat="server"
                                Text="Submit"
                                OnClick="Open_Docket_Service_Click"
                                CssClass="functioning_button_purple"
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

            <!-- RIGHT: Previous Service Dockets -->
            <div class="col-lg-5">

                <div class="card shadow-sm rounded-4 h-100 border-0">

                    <div class="card-header bg-white border-0 d-flex justify-content-between align-items-center pt-3">

                        <div>

                            <h6 class="fw-bold mb-0">
                                Previous Service Dockets
                            </h6>

                            <small class="text-muted">
                                Dockets recorded for this service
                            </small>

                        </div>

                    </div>

                    <div class="card-body pt-3">

                        <asp:Repeater ID="rptPreviousDockets"
                            runat="server"
                            OnItemCommand="rptPreviousDockets_ItemCommand">

                            <HeaderTemplate>
                                <div class="d-flex flex-column gap-3">
                            </HeaderTemplate>

                            <ItemTemplate>

                                <div class="card border-0 shadow-sm rounded-4">

                                    <div class="card-body p-3">

                                        <div class="d-flex justify-content-between align-items-start gap-2 mb-2">

                                            <div class="flex-grow-1">

                                                <h6 class="fw-bold mb-1 text-dark">
                                                    Docket: <%# Eval("docketID") %>
                                                </h6>

                                                <small class="text-muted">
                                                    Date finished:
                                                    <%# Eval("endDate", "{0:dd-MM-yyyy}") %>
                                                </small>

                                            </div>

                                            <asp:LinkButton ID="btnViewDocket"
                                                runat="server"
                                                Text="View"
                                                CssClass="btn btn-sm btn-secondary rounded-3 px-3 flex-shrink-0"
                                                CommandName="ViewDocket"
                                                CommandArgument='<%# Eval("docketID") %>'
                                                CausesValidation="false" />

                                        </div>

                                        <div class="border-top pt-2">

                                            <small class="fw-semibold text-secondary d-block mb-1">
                                                Service Type
                                            </small>

                                            <p class="text-muted mb-3 text-break">
                                                <%# Eval("serviceTypePerformed") %>
                                            </p>

                                            <small class="fw-semibold text-secondary d-block mb-1">
                                                Problem Solved
                                            </small>

                                            <p class="text-muted mb-0 text-break">
                                                <%# Eval("problemSolved") %>
                                            </p>

                                        </div>

                                    </div>

                                </div>

                            </ItemTemplate>

                            <FooterTemplate>
                                </div>
                            </FooterTemplate>

                        </asp:Repeater>

                        <asp:Panel ID="pnlNoPreviousDockets"
                            runat="server"
                            Visible="false"
                            CssClass="text-center text-muted py-5">

                            <p class="mb-0">
                                No previous service dockets found for this service.
                            </p>

                        </asp:Panel>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>