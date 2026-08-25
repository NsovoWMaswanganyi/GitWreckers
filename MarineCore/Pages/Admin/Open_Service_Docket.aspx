<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Open_Service_Docket.aspx.cs" Inherits="MarineCore.Pages.Admin.Open_Service_Docket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Open Service Docket
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Service Docket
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

        
        
        <asp:Label ID="lblServiceID" runat="server" Text="Service ID: "></asp:Label><br />
        <asp:TextBox ID="txtServiceID" runat="server" ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox><br />
        <asp:Label ID="lblDateFinished" runat="server" Text="Date Finished:" ></asp:Label><br />
        <asp:TextBox ID="txtDateFinished" runat="server" TextMode="Date" CssClass="all_input_textbox"></asp:TextBox><br />
        
        
        <asp:Label ID="lblServiceTypePerformed" runat="server" Text="Service type: " ></asp:Label><br />
        <asp:DropDownList ID="DropDownListService" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DropDownListService_SelectedIndexChanged" CssClass="form-select form-select-md">
            <asp:ListItem>Routine Maintanance</asp:ListItem>
            <asp:ListItem>Inspection</asp:ListItem>
            <asp:ListItem>Repair</asp:ListItem>
            <asp:ListItem>Overhaul</asp:ListItem>
            <asp:ListItem>Other</asp:ListItem>
        </asp:DropDownList><br />
        <asp:Label ID="lblOtherService" runat="server" Text="Specify the type of service:" Visible="False" ></asp:Label><br />
        <asp:TextBox ID="txtOtherService" runat="server" CssClass="all_input_textbox" Visible="False"></asp:TextBox><br />
        <asp:Label ID="lblServicePrice" runat="server" Text="Service Price: " ></asp:Label><br />
        <asp:TextBox ID="txtServicePrice" runat="server" TextMode="Number" CssClass="all_input_textbox"></asp:TextBox><br />
        <asp:Label ID="lblProbSolved" runat="server" Text="Problem Solved:" ></asp:Label><br />
        <asp:TextBox ID="txtProbSolved" runat="server" CssClass="all_input_textbox"></asp:TextBox><br />

        <asp:Label ID="lblAddiditional" runat="server" Text="Additional problems (If any): "></asp:Label><br />
        <asp:TextBox ID="txtAddProblems" runat="server" TextMode="MultiLine" Rows="10" Columns="50" CssClass="all_input_textbox" placeholder="The engine has some stones inside it causing it to make wierd noises." ></asp:TextBox><br />

        <div class="similar_background_div_buttons">
        <asp:Button ID="btnOpenDocket" runat="server" Text="Submit" OnClick="Open_Docket_Service_Click" CssClass="functioning_button_purple" OnClientClick="showSpinner();"/>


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
