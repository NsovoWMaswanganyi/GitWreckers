<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Open_Service_Docket.aspx.cs" Inherits="MarineCore.Pages.Admin.Open_Service_Docket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Open Service Docket
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Service Docket
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <div>
            <asp:LinkButton ID="btnBack" runat="server" ToolTip="Go to Searching Service" CssClass="back_to_search_service" PostBackUrl="~/Pages/Admin/Services.aspx"><i class="bi bi-caret-left"></i>Back</asp:LinkButton>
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
    <div class="similar_background_div">

        
        
        <asp:Label ID="lblServiceID" runat="server" Text="Service ID: "></asp:Label><br />
        <asp:TextBox ID="txtServiceID" runat="server" ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox><br />
        
        <asp:Label ID="lblDateFinished" runat="server" Text="Date Finished:" ></asp:Label><br />
        <asp:TextBox ID="txtDateFinished" runat="server" TextMode="Date" CssClass="all_input_textbox"></asp:TextBox><br />
        <asp:Label ID="lblProblem" runat="server" Text="Problem Solvable: "></asp:Label><br />
        <asp:DropDownList ID="DropDownListSolvable" runat="server" CssClass="form-select form-select-md">
            <asp:ListItem>Yes</asp:ListItem>
            <asp:ListItem>No</asp:ListItem>
        </asp:DropDownList><br />
        <asp:Label ID="lblAddiditional" runat="server" Text="Additional problems (If any): "></asp:Label><br />
        <asp:TextBox ID="txtAddProblems" runat="server" TextMode="MultiLine" Rows="10" Columns="50" CssClass="all_input_textbox"></asp:TextBox><br />
       <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

        <div class="similar_background_div_buttons">
        <asp:Button ID="btnOpenDocket" runat="server" Text="Submit" OnClick="Open_Docket_Service_Click" CssClass="functioning_button_purple"/>


        </div>
    </div>
</asp:Content>
