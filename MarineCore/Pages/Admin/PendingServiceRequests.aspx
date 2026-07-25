<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="PendingServiceRequests.aspx.cs" Inherits="MarineCore.Pages.Admin.PendingServiceRequests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Pending Service Requests
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Pending Service Requests
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="content-card">

        <div class="input-group mb-1 shadow-sm rounded-pill overflow-hidden search-bar">
            <input type="text" class="form-control border-0" placeholder="Search"/>
            <button class="btn btn-light py-0 search-btn" type="button">
                   <i class="bi bi-search animated-icon"></i>
             </button>
        </div>

       <div class="white-background">
            <asp:GridView ID="gvRequests" runat="server" CssClass="marine-table"> </asp:GridView>
       </div>

        <!--<div class="page-message">
            <p>Click on a specific Service Request to edit.</p>
        </div>-->
        

    </div>
</asp:Content>
