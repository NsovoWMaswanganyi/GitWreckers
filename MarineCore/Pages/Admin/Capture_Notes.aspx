<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Capture_Notes.aspx.cs" Inherits="MarineCore.Pages.Admin.Capture_Notes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Note
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Capture Service Note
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
    <div class="similar_background_div">
        <div class="service_notes_capturing">
            <section>
                <asp:Label ID="lblServiceID" runat="server" Text="Service ID: "></asp:Label><br />
                <asp:TextBox ID="txtServiceID" runat="server" ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox><br />
                <asp:Label ID="lblServiceDate" runat="server" Text="Service Date:" ></asp:Label><br />
                <asp:TextBox ID="txtServiceDate" runat="server" TextMode="Date" CssClass="all_input_textbox"></asp:TextBox><br />
                
            </section>
            <section>
                <asp:Image ID="ImageCapture_Service" runat="server" ImageUrl="~/Assets/Images/Imgs_Used_In_UI_Designs/image_Capture_Service_Notes.jpg" />
            </section>
        </div>
            <asp:Label ID="lblObservation" runat="server" Text="Observations: "></asp:Label><br />
                <asp:TextBox ID="txtObservations" runat="server" TextMode="MultiLine" Rows="10" Columns="40" CssClass="all_input_textbox" placeholder="The engine was rusty a little bit and it'll need maintanance soon."></asp:TextBox><br />
                <asp:Label ID="lblGuidelines" runat="server" Text="Guidelines (Tips for customer): " ></asp:Label><br />
                <asp:TextBox ID="txtGuidelines" runat="server" TextMode="MultiLine" Rows="10" Columns="40" CssClass="all_input_textbox" placeholder="Oil the Reed Valve and after every 6 months and make sure to let the engine start for 5 minutes before using it in the sea."></asp:TextBox><br />
            <asp:Label ID="lblWorkPerformed" runat="server" Text="Worked Performed: "></asp:Label><br />
                <asp:TextBox ID="txtWorkPerformed" runat="server" TextMode="MultiLine" Rows="10" Columns="40" CssClass="all_input_textbox" placeholder="Upgraded the engine Skeg..."></asp:TextBox><br />
            <div class="similar_background_div_buttons">
                <asp:Button ID="btnCapture_Service_Note" runat="server" ToolTip="Capture Service Note" Text="Capture" CssClass="functioning_button_purple" OnClick="btnCapture_Service_Note_Click" OnClientClick="showSpinner();"/>
            </div>


        <!--The code for the pop-up button-->
        <div>
           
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
        </div>
   </div>

</asp:Content>
