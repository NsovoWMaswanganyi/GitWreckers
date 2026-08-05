<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Register_Engine.aspx.cs" Inherits="MarineCore.Pages.Admin.Register_Customer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Engine Registration Form:
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    *= Required
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <table>
        <tr>
            <td>
                Serial Number:*
            </td>
            <td>
                Engine Model:
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtSerialNo" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </td>
            <td>
                <asp:TextBox ID="txtModel" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Year manufactured:
            </td>
            <td>
                Fuel Type:
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtYear" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </td>
            <td>
                <asp:DropDownList ID="ddlFuelType" runat="server" CssClass="all_input_textbox">
                    <asp:ListItem>Petrol</asp:ListItem>
                    <asp:ListItem>Diesel</asp:ListItem>
                    <asp:ListItem>Hybrid</asp:ListItem>
                    <asp:ListItem>Electric</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Horsepower rating:
            </td>
            <td>
                Add engine image:
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtHorsepower" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </td>
            <td>
               <!-- add image here-->
                <asp:FileUpload ID="enginePicture" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                Notes:
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="5" CssClass="all_input_textbox"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:Button ID="btnRegiter" runat="server" Text="Submit" OnClick="btnRegister_Click" />
            </td>
        </tr>
    </table>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

</asp:Content>
