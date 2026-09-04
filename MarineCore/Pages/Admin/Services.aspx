 <%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Services.aspx.cs" Inherits="MarineCore.Pages.Admin.Services" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Manage Services
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Services
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="admin-toolbar admin-toolbar--services">
        <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
            <asp:TextBox ID="txtSearchService" runat="server" CssClass="form-control border-0" placeholder="Search by service ID or engine serial" TextMode="Search" AutoPostBack="True"></asp:TextBox>
            <button class="btn btn-light py-0 search-btn" type="button" onclick="document.getElementById('<%= txtSearchService.ClientID %>').focus();">
                <i class="bi bi-search animated-icon"></i>
            </button>
        </div>

        <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar admin-filter-bar">
            <span class="input-group-text border-0 bg-white fw-semibold"><i class="bi bi-filter"></i></span>
            <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select border-0" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                <asp:ListItem Text="All Statuses" Value=""></asp:ListItem>
                <asp:ListItem Text="Received" Value="Received"></asp:ListItem>
                <asp:ListItem Text="In Progress" Value="In Progress"></asp:ListItem>
                <asp:ListItem Text="Awaiting parts" Value="Awaiting parts"></asp:ListItem>
                <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                <asp:ListItem Text="Collected" Value="Collected"></asp:ListItem>
            </asp:DropDownList>
        </div>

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
    <div class="services-engine-list">
        <asp:ListView ID="ListViewService" runat="server" DataSourceID="service_div_engine" DataKeyNames="serviceID" OnItemCommand="ListViewService_ItemCommand" OnSelectedIndexChanged="ListViewService_SelectedIndexChanged">
                <LayoutTemplate>
            <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
        </LayoutTemplate>
        <ItemTemplate>
            <div class="small_div_engine_picture">
                <p>
                    <span>#<%# Container.DataItemIndex +1+"  |  "+Eval("serviceID") +"  |  "+Eval("engineSerialNo")  %></span> &emsp;                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("serviceStatus") %>' CssClass='<%# GetStatusCssClass(Eval("serviceStatus").ToString()) %>'></asp:Label>

                </p>

                <section>
                    
                    <asp:LinkButton ID="btnSelect1" runat="server" CommandName="Select" CommandArgument='<%# Eval("serviceID") %>' CssClass="div_select_service">
                        <article class="service_article">
                        <asp:Image ID="imgEngine" runat="server" ImageUrl='<%# ResolveUrl("~/Handlers/ImageHandler.ashx?entity=engine&id=" + Eval("engineSerialNo")) %>' Width="100px" AlternateText="Engine Image"/>
                    </article>
                    <div class="each_other_purple_buttons">
                        <asp:Button ID="btnService_Details" runat="server" Text="View Details" OnClientClick='<%# "return viewDetailsForSpecificService(\"" + Eval("serviceID") + "\");" %>' CssClass="functioning_button_purple" /><!--CommandName="view_details_service" CommandArgurment=' <%# Eval("serviceID") %>' -->
                        </div>
                    </asp:LinkButton>
                </section>
            </div>
            
        </ItemTemplate>
            <SelectedItemTemplate>
                <div class="selction_of_service">
                     <div class="small_div_engine_picture">
                <p>
                    <span>#<%# Container.DataItemIndex +1+"  |  "+Eval("serviceID") +"  |  "+Eval("engineSerialNo")  %></span> &emsp;                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("serviceStatus") %>' CssClass='<%# GetStatusCssClass(Eval("serviceStatus").ToString()) %>'></asp:Label>
                </p>
                <section>
                     <asp:LinkButton ID="Button21" runat="server" CommandName="Deselect" CommandArgument='<%# Eval("serviceID") %>' CssClass="div_select_service">
                     <article class="service_article">
                     <asp:Image ID="Image1" runat="server" ImageUrl='<%# ResolveUrl("~/Handlers/ImageHandler.ashx?entity=engine&id=" + Eval("engineSerialNo")) %>' Width="100px" AlternateText="Engine Image"/>
                     </article>
                    <div class="each_other_purple_buttons">
                    <asp:Button ID="Button3" runat="server" Text="View Details" OnClientClick="window.location.href='~/Pages/Admin/ServiceHistory.aspx'; return false;" CssClass="functioning_button_purple" />
                    </div>
                     </asp:LinkButton>
                </section>
                
            </div>   
                </div>
                    
            </SelectedItemTemplate>
            <EmptyDataTemplate>
                <div class="col-12">
<div class="alert alert-info mb-0">No services were found for the selected search text and status.</div>
</div>
            </EmptyDataTemplate>

            
        </asp:ListView>
        
        
        <!--<AlternartingItemTemplate></AlternartingItemTemplate>--><!-- This automatically grabs the text from the TextBox -->
        
        <asp:SqlDataSource ID="service_div_engine" runat="server" ConnectionString="<%$ ConnectionStrings:MarineCoreDB %>" ProviderName="<%$ ConnectionStrings:MarineCoreDB.ProviderName %>" SelectCommand="SELECT Engine.engineSerialNo, Engine.pictureOfEngine, Service.serviceID, Service.serviceStatus FROM Engine INNER JOIN Service ON Engine.engineSerialNo=Service.engineSerialNo WHERE ((Engine.engineSerialNo LIKE '%' + @SearchService + '%') OR (Service.serviceID LIKE '%' + @SearchService + '%')) AND (Service.serviceStatus<>'Collected') AND (@FilterStatus = '' OR Service.serviceStatus = @FilterStatus);" OnSelecting="service_div_engine_Selecting">
            <SelectParameters>
                <asp:ControlParameter ControlID="menuLinks$txtSearchService" Name="SearchService" PropertyName="Text" Type="String" ConvertEmptyStringToNull="false" />
            <asp:SessionParameter Name="FilterStatus" SessionField="SelectedServiceStatus" Type="String" DefaultValue="" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
    


</asp:Content>
