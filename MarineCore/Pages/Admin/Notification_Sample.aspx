<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Notification_Sample.aspx.cs" Inherits="MarineCore.Pages.Admin.Notification_Sample" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Notification Sample
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Customer Notification
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="search_bar_menu_links">
        <div>
            <asp:LinkButton ID="btnBack" runat="server" ToolTip="Go to Service Request" CssClass="back_to_search_service" PostBackUrl="~/Pages/Admin/Update_Service_Request.aspx"><i class="bi bi-caret-left"></i>Back</asp:LinkButton>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="similar_background_div">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblJobNumber" runat="server" Text="Job Number: "></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtJobNumber" runat="server" ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox>

                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblAmountDue" runat="server" Text="Amount Due:" ></asp:Label>

                </td>
                <td>
                    <asp:TextBox ID="txtAmountDue" runat="server"  ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox>

                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblWorkSummary" runat="server" Text="Work Completed Summary: "></asp:Label>

                </td>
                <td>
                    <asp:TextBox ID="txtWorkSummary" runat="server" TextMode="MultiLine" Rows="10" Columns="50" ReadOnly="True" CssClass="all_input_textbox"></asp:TextBox>

                </td>
            </tr>
        </table>
        <div class="notification_animation_sent">
            <div class="envelope">
                <div class="flap"></div>
                <div class="paper"></div>
                <div class="body"></div>
            </div>
                <asp:Label ID="lblMessage" runat="server" Text="Service Completed, Notification sent."></asp:Label>
            
        </div>


        <div class="similar_background_div_buttons">
        <asp:Button ID="btnDone_Notification_View" runat="server" ToolTip="[X] Close notification view" Text="Done" CssClass="functioning_button_purple" OnClick="btnDone_Notification_View_Click" />
    </div>
    </div>
    
</asp:Content>
