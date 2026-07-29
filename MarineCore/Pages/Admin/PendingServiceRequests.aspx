<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="PendingServiceRequests.aspx.cs" Inherits="MarineCore.Pages.Admin.PendingServiceRequests" EnableEventValidation="false" %>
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

        <div class="input-group mb-4 shadow-sm rounded-pill overflow-hidden search-bar">
            <input type="text" class="form-control border-0" placeholder="Search" id="txtSearch" runat="server"/>
            <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click">
                   <i class="bi bi-search animated-icon"></i>
             </button>
        </div>


        <div class="page-message">
            <p>Click on a specific service request to see possible actions.</p>
        </div>
       <div class="white-background">
            <asp:GridView ID="gvRequests" runat="server" CssClass="marine-table w-100" AutoGenerateColumns="false" OnRowDataBound="gvRequests_RowDataBound" OnSelectedIndexChanged="gvRequests_SelectedIndexChanged" EmptyDataText="No Pending service requests found." DataKeyNames="RequestID"> 

                <Columns>
                    <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                    <asp:BoundField DataField="Customer" HeaderText="Customer" />
                    <asp:BoundField DataField="Issue" HeaderText="Service Description" />
                    <asp:BoundField DataField="EngineModel" HeaderText="Engine Model" />

                </Columns>
            </asp:GridView>
       </div>

       
        

    </div>
</asp:Content>
