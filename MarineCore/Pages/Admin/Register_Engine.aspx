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
    <asp:Table ID="Table1" runat="server">
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblSerialNo" runat="server" Text="Serial Number:*"></asp:Label>
            </asp:TableCell>
            <asp:TableCell>
                <asp:Label ID="lblModel" runat="server" Text="Engine Model:"></asp:Label>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:TextBox ID="txtSerialNo" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
            <asp:TableCell>
                <asp:TextBox ID="txtModel" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblYear" runat="server" Text="Year manufactured:"></asp:Label>
            </asp:TableCell>
            <asp:TableCell>
                <asp:Label ID="lblFuelType" runat="server" Text="Fuel Type:"></asp:Label>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:TextBox ID="txtYear" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
            <asp:TableCell>
                <asp:TextBox ID="txtFuelType" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblHorsepower" runat="server" Text="Horsepower rating:"></asp:Label>
            </asp:TableCell>
            <asp:TableCell>
                <asp:Label ID="lblImage" runat="server" Text="Add engine image:"></asp:Label>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:TextBox ID="txtHorsepower" runat="server" CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
            <asp:TableCell>
               <!-- add image here-->
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:TextBox ID="txtNotes" runat="server"  CssClass="all_input_textbox"></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" />
    <br />

    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

</asp:Content>
