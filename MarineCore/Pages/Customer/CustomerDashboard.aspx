<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="CustomerDashboard.aspx.cs" Inherits="MarineCore.Pages.Customer.CustomerDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Dashboard
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

<div class="container-fluid px-0 mt-4">
        
    <!-- top part of the dashboard -->
 <div class="card shadow-sm rounded-0 mb-0.5">

   <div class="card-header bg-light">
     <h5 class="mb-0">My Service Portal</h5>
     <small class="text-muted">Summary of your engine services and service requests</small>
   </div>

   <div class="card-body">
     <div class="row">

      <div class="col-md-4 mb-3 mb-md-0">
        <div class="card shadow-sm text-center h-100">
           <div class="card-body">
              <small class="text-muted">My Engines</small>
              <h2 class="display-4 fw-bold mb-0">
                  <asp:Label ID="lblTotalEngines" runat="server" Text="0"></asp:Label>
              </h2>
              <small class="text-muted">Engines registered with us</small>
           </div>
        </div>
      </div>

      <div class="col-md-4 mb-3 mb-md-0">
        <div class="card shadow-sm text-center h-100">
          <div class="card-body">
             <small class="text-muted">Active Jobs</small>
             <h2 class="display-4 fw-bold mb-0">
                 <asp:Label ID="lblActiveJobs" runat="server" Text="0"></asp:Label>
             </h2>
             <small class="text-muted">Currently being serviced</small>
          </div>
        </div>
      </div>

     <div class="col-md-4">
       <div class="card shadow-sm text-center h-100">
         <div class="card-body">
            <small class="text-muted">Outstanding Finalised Invoices</small>
            <h2 class="display-4 fw-bold mb-0">
                <asp:Label ID="lblNumOutstandingInvoices" runat="server" Text="0"></asp:Label>
            </h2>

            <small class="text-muted">Total Outstanding : 
                <asp:Label ID="lblTotalOutstanding" runat="server" Text="R0"></asp:Label>
            </small>
         </div>
       </div>
     </div>

     </div>
   </div>
</div>

    <!-- Currently being serviced Card -->
<div class="card shadow-sm rounded-0 mb-0.5">

 <div class="card-header bg-light fw-bold">
   Currently being serviced
 </div>

 <div class="card-body">
   I will add a view here
 </div>
</div>


    <!-- last serviced engine -->
  <div class ="card shadow-sm rounded-0">

      <div class="card-header bg-light fw-bold">
          Last successfully serviced engine
      </div>

      <div class="card-body">
          <asp:Image ID="imgLastServiced" runat="server" />

          <h6>
               Engine Name: 
              <asp:Label ID="lblEngineName" CssClass="fw-bold" runat="server" Text="EngineName"></asp:Label>
          </h6>

          <h6>
               Date Serviced: 
               <asp:Label ID="lblDateServiced" runat="server" Text="Date"></asp:Label>
          </h6>

           <h6>
              Service Type: 
              <asp:Label ID="lblServiceType" runat="server" Text="type"></asp:Label>
          </h6>

      </div>

  </div>

</div>
</asp:Content>
