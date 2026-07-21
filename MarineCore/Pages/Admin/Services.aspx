 <%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Services.aspx.cs" Inherits="MarineCore.Pages.Admin.Services" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Manage Services
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Services
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <div class="search-container">
            <asp:TextBox ID="txtSearchService" runat="server" placeholder="Engine SerialNo." TextMode="Search" AutoPostBack="True"></asp:TextBox>
            <!--<button onclick="searchEngine()"><i class="bi bi-search"></i></button>-->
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
    <div>
        <asp:Button ID="btnNew_Service" runat="server" Text="+New Service" OnClick="btnNew_Service_Click" />
        <asp:ListView ID="ListViewService" runat="server" DataSourceID="service_div_engine" DataKeyNames="serviceID" OnItemCommand="ListViewService_ItemCommand" OnSelectedIndexChanged="ListViewService_SelectedIndexChanged">
                <LayoutTemplate>
            <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
        </LayoutTemplate>
        <ItemTemplate>
            <div class="small_div_engine_picture">
                <p>
                    <%# Container.DataItemIndex +1+":  "+Eval("serviceID") +"--> "+Eval("engineSerialNo")  %>
                </p>
                <section>
                    
                    <asp:LinkButton ID="btnSelect1" runat="server" CommandName="Select" CommandArgument='<%# Eval("serviceID") %>' CssClass="div_select_service">
                        <article class="service_article">
                        <asp:Image ID="imgEngine" runat="server" ImageUrl='<%# "data:image/png;base64," + Convert.ToBase64String((byte[])Eval("pictureOfEngine")) %>' Width="100px" AlternateText="Engine Image"/>
                      <!--     <%# Eval("pictureOfEngine") %> -->
                    </article>
                    <div class="each_other_purple_buttons">
                        <asp:Button ID="btnService_Details" runat="server" Text="View Details" OnClientClick='<%# "return viewDetailsForSpecificService(\"" + Eval("serviceID") + "\");" %>' CssClass="functioning_button_purple" /><!--CommandName="view_details_service" CommandArgurment=' <%# Eval("serviceID") %>' -->
                        <!--<asp:Button ID="btnService_Select" runat="server" Text="Select Service" OnClientClick='<%# "return saveAndGo(\"" +Eval("serviceID") + "\");" %>' CssClass="functioning_button_purple" /><!--CommandName="view_details_service" CommandArgurment=' <%# Eval("serviceID") %>' -->
                     <!--<asp:Button ID="btnSelect" runat="server" Text="Select" CommandName="Select" CommandArgument='<%# Eval("serviceID") %>'  CssClass="functioning_button_purple" />-->
                    </div>
                    </asp:LinkButton>
                </section>
            </div>
            
        </ItemTemplate>
            <SelectedItemTemplate>
                <div class="selction_of_service">
                     <div class="small_div_engine_picture">
                <p>
                    <%# Container.DataItemIndex +1+":  "+Eval("serviceID") +"--> "+Eval("engineSerialNo")%>
                </p>
                <section>
                     <asp:LinkButton ID="Button21" runat="server" CommandName="Deselect" CommandArgument='<%# Eval("serviceID") %>' CssClass="div_select_service">
                     <article class="service_article">
                     <asp:Image ID="Image1" runat="server" ImageUrl='<%# "data:image/png;base64," + Convert.ToBase64String((byte[])Eval("pictureOfEngine")) %>' Width="100px" AlternateText="Engine Image"/>
                    <!--     <%# Eval("pictureOfEngine") %> -->
                     </article>
                    <div class="each_other_purple_buttons">
                    <asp:Button ID="Button1" runat="server" Text="View Details" OnClientClick='<%# "return viewDetailsForSpecificService(\"" + Eval("serviceID") + "\");" %>' CssClass="functioning_button_purple" /><!--CommandName="view_details_service" CommandArgurment=' <%# Eval("serviceID") %>' -->
                    <!--<asp:Button ID="Button2" runat="server" Text="[X] Cancel" CommandName="Deselect" CssClass="functioning_button_purple" />-->
                    </div>
                     </asp:LinkButton>
                </section>
                
            </div>   
                    <!--<span>Selected!</span>-->
                </div>
                    
            </SelectedItemTemplate>
            <EmptyDataTemplate>
                <div class="empty_Service">
                    <p><i>No Services</i></p>
                </div>
            </EmptyDataTemplate>
            
        </asp:ListView>
        
        <!--<AlternartingItemTemplate></AlternartingItemTemplate>--><!-- This automatically grabs the text from the TextBox -->
        
        <asp:SqlDataSource ID="service_div_engine" runat="server" ConnectionString="<%$ ConnectionStrings:MarineCoreDBConnectionString %>" ProviderName="<%$ ConnectionStrings:MarineCoreDBConnectionString.ProviderName %>" SelectCommand="SELECT Engine.engineSerialNo, Engine.pictureOfEngine, Service.serviceID FROM Engine INNER JOIN Service ON Engine.engineSerialNo=Service.engineSerialNo WHERE (Engine.engineSerialNo LIKE '%' + @SearchService + '%');">
            <SelectParameters>
                <asp:ControlParameter ControlID="menuLinks$txtSearchService" Name="SearchService" PropertyName="Text" Type="String" ConvertEmptyStringToNull="false" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
    <script type="text/javascript">
        function viewDetailsForSpecificService(itemId) {
        alert("Front-end caught the ID: " + itemId);
        
        // Return false if you want to stop the page from reloading
            return false; 

        }
        
    </script>
    


</asp:Content>
