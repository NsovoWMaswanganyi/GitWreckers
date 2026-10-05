<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Record_Part_Used.aspx.cs" Inherits="MarineCore.Pages.Admin.Record_Part_Used" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Used Parts
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Record Part Used
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/StyleSheet_Record_Parts_Used.css"/>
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

    <asp:Panel ID="pnlWorkflowForm" runat="server">

        <div class="search-bar-wrapper mb-3">
            <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
                <asp:TextBox ID="txtSearch" runat="server"
                    AutoPostBack="true"
                    class="form-control border-0"
                    placeholder="Search by Part Name or ID"
                    OnTextChanged="btnSearch_Click">
                </asp:TextBox>
                <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" autopostback="True" onserverclick="btnSearch_Click">
                    <i class="bi bi-search animated-icon"></i>
                </button>
            </div>
        </div>

        <div class="similar_background_div">

            <div class="service_parts_used">
                <section>
                    <div style="max-height: 650px; overflow-y: auto;">
                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:Repeater ID="rptFields_Parts" runat="server">
                                    <ItemTemplate>
                                        <div class="used_part_entry">
                                            <asp:LinkButton ID="LbtnDelete_Parts" runat="server" CausesValidation="false" OnClick="LbtnDelete_Parts_Click" CssClass="notification_sample"><i class="bi bi-dash-circle"></i></asp:LinkButton>
                                            <asp:Label ID="lblserviceID" runat="server" Text="Service ID: "></asp:Label><br />
                                            <asp:TextBox ID="txtServiceID" runat="server" ReadOnly="True" Text='<%# Eval("serviceID") %>'></asp:TextBox><br />
                                            <asp:Label ID="lblDocketID" runat="server" Text="Docket ID: "></asp:Label><br />
                                            <asp:DropDownList ID="DropDownList_docketID" runat="server" CssClass="form-select form-select-md" DataSourceID="srcFilteredDropdown" DataTextField="docketID">
                                            </asp:DropDownList><br />
                                            <asp:SqlDataSource ID="srcFilteredDropdown" runat="server" ConnectionString="<%$ ConnectionStrings:MarineCoreDB %>" ProviderName="<%$ ConnectionStrings:MarineCoreDB.ProviderName %>" SelectCommand="SELECT docketID FROM ServiceDocket WHERE (serviceID LIKE '%' + @FilterText + '%');">
                                                <SelectParameters>
                                                    <asp:ControlParameter ControlID="txtServiceID" Name="FilterText" PropertyName="Text" Type="String" ConvertEmptyStringToNull="false"/>
                                                </SelectParameters>
                                            </asp:SqlDataSource><br/>
                                            <asp:Label ID="lblPartID" runat="server" Text="Part ID: "></asp:Label><br />
                                            <asp:TextBox ID="txtPartID" runat="server" Text='<%# Eval("partID") %>'></asp:TextBox><br />
                                            <asp:Label ID="lblPartName" runat="server" Text="Part Name: "></asp:Label><br />
                                            <asp:TextBox ID="txtPartName" runat="server" Text='<%# Eval("partName") %> '></asp:TextBox><br />
                                            <asp:Label ID="lblPartQuantity" runat="server" Text="Quantity: "></asp:Label><br />
                                            <asp:TextBox ID="txtPartQuantity" runat="server" TextMode="Number" AutoPostBack="true" min="0"></asp:TextBox><br />
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </section>
                <section>
                    <div style="max-height: 650px; overflow-y: auto; overflow-x: hidden;">
                        <asp:DataList ID="DataList_engine_parts" runat="server" RepeatDirection="Horizontal" RepeatColumns="4" OnItemCommand="DataList_engine_parts_ItemCommand" CssClass="engine_parts_datalist">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnCell" runat="server" CausesValidation="false" CommandName="CellClick" CommandArgument='<%# Eval("partID") + "," + Eval("partName") %>' CssClass="engine_part_btn">
                                    <asp:Image ID="imgEnginePart" runat="server" ImageUrl='<%# ResolveUrl("~/Handlers/ImageHandler.ashx?entity=part&id=" + Eval("partID")) %>' Width="80px" AlternateText="Engine Part Image"/>
                                    <p><%# Eval("partName") %></p>
                                    <div class="tooltip_text_dataList">
                                        Part ID: <%# Eval("partID") %><br />
                                        Unit Cost: R<%# Eval("unitCost") %><br />
                                        Markup %: R<%# Eval("markupPercentage") %><br />
                                        Total quantity: <%# Eval("quantityInHand") %>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </section>
            </div>

            <asp:LinkButton ID="LbtnAdd_Parts" runat="server" CausesValidation="false" OnClick="LbtnAdd_Parts_Click" CssClass="service_part_used_add_another"><i class="bi bi-plus-circle"></i>Add other parts used</asp:LinkButton>

            <div class="similar_background_div_buttons">
                <asp:Button ID="btnRecord_Service" runat="server" Text="Record" CssClass="functioning_button_purple" OnClick="btnRecord_Service_Click" OnClientClick="showSpinner();"/>
            </div>

        </div>

    </asp:Panel>

    <!-- Popup overlay stays OUTSIDE the panel -->
    <div id="popupOverlay" class="overlay" style="display: none;">
        <div class="popup-box">
            <h2>Notice</h2>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

            <div id="loadingContainer" style="display: none; margin-top: 15px;">
                <div class="loader-circle"></div>
                <span>Loading data...</span>
            </div>
            <br />

            <asp:Button ID="BtnClose" runat="server" Text="Close" CssClass="functioning_button_purple" OnClick="BtnClose_Click"/>
        </div>
    </div>

    <!-- Parts Used list (read-only, always visible) -->
    <div class="card shadow-sm rounded-4 border-0 mt-4">
        <div class="card-header bg-white border-0 d-flex justify-content-between align-items-center pt-3">
            <div>
                <h5 class="fw-bold mb-1">Parts Used</h5>
                <small class="text-muted">Parts used for each docket linked to this service</small>
            </div>
        </div>

        <div class="card-body pt-3">

            <asp:Repeater ID="rptDocketsWithParts" runat="server" OnItemDataBound="rptDocketsWithParts_ItemDataBound">
                <HeaderTemplate>
                    <div class="d-flex flex-column gap-3">
                </HeaderTemplate>

                <ItemTemplate>
                    <div class="card border-0 shadow-sm rounded-4">
                        <div class="card-body p-3">

                            <div class="d-flex justify-content-between align-items-start mb-3">
                                <div>
                                    <h6 class="fw-bold mb-1">Docket: <%# Eval("docketID") %></h6>
                                    <small class="text-muted">Service ID: <%# Eval("serviceID") %></small>
                                </div>
                                <small class="text-muted">Finished: <%# Eval("endDate", "{0:dd-MM-yyyy}") %></small>
                            </div>

                            <div class="border-top pt-3">
                                <small class="fw-semibold text-secondary d-block mb-2">Parts used for this docket</small>

                                <asp:HiddenField ID="hfDocketID" runat="server" Value='<%# Eval("docketID") %>'></asp:HiddenField>

                                <asp:Repeater ID="rptDocketParts" runat="server">
                                    <HeaderTemplate>
                                        <div class="row fw-semibold text-secondary border-bottom pb-2 mb-2">
                                            <div class="col-md-5">Part</div>
                                            <div class="col-md-3">Part ID</div>
                                            <div class="col-md-2">Quantity</div>
                                            <div class="col-md-2 text-md-end">Unit Cost</div>
                                        </div>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div class="row align-items-center py-2 border-bottom">
                                            <div class="col-md-5"><span class="fw-semibold text-dark"><%# Eval("partName") %></span></div>
                                            <div class="col-md-3"><span class="text-secondary"><%# Eval("partID") %></span></div>
                                            <div class="col-md-2"><span class="text-dark"><%# Eval("quantityUsed") %></span></div>
                                            <div class="col-md-2 text-md-end"><span class="text-secondary">R <%# Eval("unitCost", "{0:N2}") %></span></div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>

                                <asp:Panel ID="pnlNoPartsForDocket" runat="server" Visible="false" CssClass="text-muted small py-2">
                                    No parts were recorded for this docket.
                                </asp:Panel>
                            </div>

                        </div>
                    </div>
                </ItemTemplate>

                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlNoPartsUsed" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                <p class="mb-0">No parts have been recorded for this service.</p>
            </asp:Panel>

        </div>
    </div>

</asp:Content>