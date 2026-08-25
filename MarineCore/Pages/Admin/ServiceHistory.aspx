<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ServiceHistory.aspx.cs" Inherits="MarineCore.Pages.Admin.ServiceHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CustomCSS" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <h2>Service Notes</h2>
    <asp:GridView ID="gvServiceNotes" runat="server" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Guideline" HeaderText="Guideline" />
            <asp:BoundField DataField="Observations" HeaderText="Observations" />
            <asp:BoundField DataField="WorkPerformed" HeaderText="Work Performed" />
        </Columns>
    </asp:GridView>

    <h2>Parts Used</h2>
    <asp:GridView ID="gvPartsUsed" runat="server" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="PartID" HeaderText="Part ID" />
            <asp:BoundField DataField="QuantityUsed" HeaderText="Quantity Used" />
        </Columns>
    </asp:GridView>
</asp:Content>
