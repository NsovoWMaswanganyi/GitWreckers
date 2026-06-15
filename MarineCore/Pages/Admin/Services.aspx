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
            <asp:TextBox ID="TextBox1" runat="server" placeholder="Service ID" TextMode="Search"></asp:TextBox>
            <button onclick="searchEngine()"><i class="bi bi-search"></i></button>
        </div>
        <asp:Menu ID="Menu1" runat="server" Orientation="Horizontal" CssClass="second_action_purple_menu_links" StaticDisplayLevels="1">
            <Items>
                <asp:MenuItem Text="Open Service Docket" ToolTip="Open Service Docket" Value="Open Service Docket"></asp:MenuItem>
                <asp:MenuItem Text="Update Service Request" ToolTip="Update Service Request" Value="Update Service Request"></asp:MenuItem>
                <asp:MenuItem Text="Update Docket" ToolTip="Docket Update" Value="Update Docket">
                    <asp:MenuItem Text="Capture Service Notes" ToolTip="Service Notes" Value="Capture Service Notes"></asp:MenuItem>
                    <asp:MenuItem Text="Record Parts Used" ToolTip="Used Parts" Value="Record Parts Used"></asp:MenuItem>
                </asp:MenuItem>
            </Items>
        </asp:Menu>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div>
        <asp:ListView ID="ListView1" runat="server" DataSourceID="service_div_engine">
                <LayoutTemplate>
            <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
        </LayoutTemplate>
        <ItemTemplate>
            <div class="small_div_engine_picture">
                <ol>
                    <li> <%# "Service ID: "+Eval("serviceID") %></li>
                </ol>
                <section>
                    <article>
                        <asp:Image ID="imgEngine" runat="server" ImageUrl='<%# "data:image/png;base64," + Convert.ToBase64String((byte[])Eval("pictureOfEngine")) %>' Width="100px" AlternateText="Engine Image"/>
                      <!--     <%# Eval("pictureOfEngine") %> -->
                    </article>
                    <asp:Button ID="btnService_Details" runat="server" Text="View Details" CssClass="functioning_button_purple" />
                </section>
            </div>
        </ItemTemplate>
        </asp:ListView>
        
        <!--<AlternartingItemTemplate></AlternartingItemTemplate>-->
        <asp:SqlDataSource ID="service_div_engine" runat="server" ConnectionString="<%$ ConnectionStrings:MarineCoreDBConnectionString %>" ProviderName="<%$ ConnectionStrings:MarineCoreDBConnectionString.ProviderName %>" SelectCommand="SELECT Engine.pictureOfEngine, Service.serviceID FROM Engine INNER JOIN Service ON Engine.engineSerialNo=Service.engineSerialNo;"></asp:SqlDataSource>
    </div>

    


</asp:Content>
