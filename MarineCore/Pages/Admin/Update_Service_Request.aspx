<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Update_Service_Request.aspx.cs" Inherits="MarineCore.Pages.Admin.Update_Service_Request" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Update Service Request
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Status Update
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
    <div class="similar_background_div position-relative">

        <!-- Status badge: top center -->
<div class="position-absolute top-0 start-50 translate-middle-x m-3">
    <asp:Label ID="lblServiceStatus" runat="server" CssClass="badge rounded-pill px-3 py-2"></asp:Label>
</div>

        <asp:Label ID="lblService" runat="server" Text="Service ID: "></asp:Label>
        <div>

        
            <asp:LinkButton ID="LbtnNotification" runat="server" ToolTip="View Sent Notification" CssClass="notification_sample" Visible="false" PostBackUrl="~/Pages/Admin/Notification_Sample.aspx">
                <span class="bell-wrap">
                    <i class="bi bi-bell-fill"></i>
                    <span class="bell-dot"></span>
                </span>

            </asp:LinkButton>
        <br /></div>
        <asp:TextBox ID="txtServiceID" runat="server" ReadOnly="True"></asp:TextBox><br />
        <asp:Label ID="lblDate" runat="server" Text="Date: "></asp:Label><br />
        <asp:TextBox ID="txtDate" runat="server" TextMode="Date"></asp:TextBox><br />
        <!--<asp:Label ID="lblT" runat="server" Text="Label"></asp:Label>
        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>-->
        
        <asp:Label ID="lblStatus" runat="server" Text="Service Status: "></asp:Label><br />
        <asp:DropDownList ID="DropDownList_Status" runat="server" CssClass="form-select form-select-md">
            <asp:ListItem Text="Received" ></asp:ListItem>
            <asp:ListItem Text="In Progress" ></asp:ListItem>
            <asp:ListItem Text="Awaiting parts" ></asp:ListItem>
            <asp:ListItem Text="Completed" ></asp:ListItem>
            <asp:ListItem Text="Collected" ></asp:ListItem>
            </asp:DropDownList>
       
        <div class="similar_background_div_buttons">
            <asp:Button ID="btnViewInvoice" runat="server" Text="View Invoice generated" Visible="false" ClientIDMode="Static" CssClass="functioning_button_purple" OnClick="btnViewInvoice_Click"/>
            <asp:Button ID="btnUpdate_Service" runat="server" Text="Update" CssClass="functioning_button_purple" OnClick="btnUpdate_Service_Click" OnClientClick="showSpinner();"/>
        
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
