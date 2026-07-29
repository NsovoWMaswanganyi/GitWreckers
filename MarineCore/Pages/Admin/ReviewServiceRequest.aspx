<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="ReviewServiceRequest.aspx.cs" Inherits="MarineCore.Pages.Admin.ReviewServiceRequest" %>
     <asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server"> 
         Review Service Request 
 </asp:Content> 

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server"> 
     Review Service Request 
</asp:Content> 

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server"> 
</asp:Content> 

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server"> 
              <div class="content-card"> 
                   <!-- WHITE BACKGROUND --> 
              <div class="white-background mt-4"> 
                   <div class="request-header m-2"> 
                      <h4 class="mb-0">Service Request: <asp:Label ID="lblRequestID" runat="server" Text=""></asp:Label></h4> 
              </div> 
 
              <div class="row p-3"> 
 
                   <!-- LEFT COLUMN: Customer & Engine Details --> 
              <div class="col-md-6 p-1"> 
 
                    <div class="details-section pb-3"> 
                         <h5 class="details-title fw-bold "><i class="bi bi-person fs-4"></i> Customer Information</h5> 

                         <div class="details-row"> 
                            <span class="details-label">Customer:</span> 
                            <asp:Label ID="lblCustomer" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Email:</span> 
                            <asp:Label ID="lblEmail" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Phone:</span> 
                            <asp:Label ID="lblPhone" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row "> 
                            <span class="details-label">Address:</span> 
                            <asp:Label ID="lblAddress" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                    </div> 
 
                    <div class="details-section"> 
                        <h5 class="details-title fw-bold"><i class="bi bi-gear fs-4"></i> Engine Information</h5> 
                        <div class="details-row"> 
                            <span class="details-label">Engine Model:</span> 
                            <asp:Label ID="lblEngineModel" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Serial No:</span> 
                            <asp:Label ID="lblSerialNo" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Horsepower:</span> 
                            <asp:Label ID="lblHorsepower" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Fuel Type:</span> 
                            <asp:Label ID="lblFuelType" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Year:</span> 
                            <asp:Label ID="lblYear" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                    </div> 
 
                </div> 
 
                <!-- RIGHT COLUMN --> 
                <div class="col-md-6 p-1"> 
 
                    <div class="details-section"> 
                        <h5 class="details-title fw-bold"><i class="bi bi-clipboard fs-4"></i> Service Details</h5> 
                        <div class="details-row"> 
                            <span class="details-label">Description:</span> 
                            <asp:Label ID="lblDescription" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                        <div class="details-row"> 
                            <span class="details-label">Request Type:</span> 
                            <asp:Label ID="lblRequestType" runat="server" CssClass="details-value" Text=""></asp:Label> 
                        </div> 
                    </div> 
 
                    <div class="reason-section pt-5"> 
                       <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control reason-textbox" placeholder="Please provide a reason for your final decision:"></asp:TextBox> 
                        <asp:RequiredFieldValidator ID="rfvReason" runat="server" ControlToValidate="txtReason" ErrorMessage="Please provide a reason to proceed with submitting your decision." CssClass="text-danger" Display="Dynamic" /> 
                    </div> 
 
                    <!-- Action Buttons --> 
                    <div class="action-buttons pt-3"> 
                        <asp:Button ID="btnAccept" runat="server" Text="Accept" CssClass="btn btn-success me-2" OnClick="btnAccept_Click" /> 
                        <asp:Button ID="btnDecline" runat="server" Text="Decline" CssClass="btn btn-danger me-2" OnClick="btnDecline_Click" /> 
                    </div> 
 
                    <!-- Feedback Message --> 
                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block" Visible="true" Text=""></asp:Label> 
 
                </div> 
 
            </div> 
 
        </div> 
 
    </div> 
  <div/> 
 
</asp:Content>
