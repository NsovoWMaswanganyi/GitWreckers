<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ServiceRequests.aspx.cs" Inherits="MarineCore.Pages.Admin.ServiceRequests" EnableEventValidation="false" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Service Requests
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Service Requests
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/Stylesheet_Service_Request.css"/>  
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    <div class="input-group mb-3 shadow-sm rounded-pill overflow-hidden search-bar">
   <input type="text" class="form-control border-0" placeholder="Search" id="txtSearch" runat="server"/>
      <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click">
        <i class="bi bi-search animated-icon"></i>
      </button>
   </div>
</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    

    <div class="page-message">
        <p>Click on a specific service request to see possible actions.</p>
    </div>



   <div class="white-background">
    <div class="dashboard-card-heading mb-3">
     <div>
           <span>Service Requests</span>
           <h3>All service requests</h3>
         </div>
       <i class="bi bi-clipboard-check fs-4 text-secondary"></i>
    </div>

            <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar mb-3">
                <input type="text" class="form-control border-0" placeholder="Search" id="Text1" runat="server" />
                <button class="btn btn-light py-0 search-btn" type="button" id="Button1" runat="server" onserverclick="btnSearch_Click">
                    <i class="bi bi-search animated-icon"></i>
                </button>
            </div>

        <asp:GridView ID="gvRequests" runat="server" CssClass="marine-table w-100" AutoGenerateColumns="false" OnRowDataBound="gvRequests_RowDataBound" OnSelectedIndexChanged="gvRequests_SelectedIndexChanged" EmptyDataText="No service requests found." DataKeyNames="RequestID"> 

            <Columns>
                <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                <asp:BoundField DataField="Customer" HeaderText="Customer" />
                <asp:BoundField DataField="EngineModel" HeaderText="Engine Model" />
                <asp:BoundField DataField="Status" HeaderText="Status" />


            </Columns>
        </asp:GridView>
</div>
</asp:Content>
