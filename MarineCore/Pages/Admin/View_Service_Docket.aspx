<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="View_Service_Docket.aspx.cs" Inherits="MarineCore.Pages.Admin.View_Service_Docket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Existing Service Docket
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CustomCSS" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="PageTitle" runat="server">
    View Service Docket
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="container-fluid py-4">
        <div class="row justify-content-center">
            <div class="col-lg-10 col-xl-9">

                <div class="card shadow-sm rounded-4 border-0">

                    <div class="card-header bg-white border-0 d-flex justify-content-between align-items-center pt-4 px-4">
                        <div>
                            <h4 class="fw-bold mb-1">Service Docket Details</h4>
                            <small class="text-muted">View the complete service docket information</small>
                        </div>
                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-sm btn-outline-secondary rounded-3 px-3" OnClick="btnBack_Click" CausesValidation="false" />
                    </div>

                    <div class="card-body p-4">

                        <asp:Panel ID="pnlDocketDetails" runat="server" Visible="false">

                            <div class="row g-3 mb-4">

                                <div class="col-md-4">
                                    <div class="border rounded-4 p-3 h-100 bg-light">
                                        <small class="text-muted d-block mb-1">Docket Code</small>
                                        <asp:Label ID="lblDocketCode" runat="server" CssClass="fw-bold text-dark"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="border rounded-4 p-3 h-100 bg-light">
                                        <small class="text-muted d-block mb-1">Service ID</small>
                                        <asp:Label ID="lblServiceID" runat="server" CssClass="fw-bold text-dark"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="border rounded-4 p-3 h-100 bg-light">
                                        <small class="text-muted d-block mb-1">Date Finished</small>
                                        <asp:Label ID="lblDateFinished" runat="server" CssClass="fw-bold text-dark"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="row g-3 mb-3">

                                <div class="col-md-6">
                                    <div class="card border-0 bg-light rounded-4 h-100">
                                        <div class="card-body p-4">
                                            <h6 class="fw-bold mb-3">Service Type</h6>
                                            <asp:Label ID="lblServiceTypePerformed" runat="server" CssClass="text-secondary text-break"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="card border-0 bg-light rounded-4 h-100">
                                        <div class="card-body p-4">
                                            <h6 class="fw-bold mb-3">Service Price</h6>
                                            <asp:Label ID="lblServicePrice" runat="server" CssClass="text-secondary text-break"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <div class="card border-0 bg-light rounded-4 mb-3">
                                <div class="card-body p-4">
                                    <h6 class="fw-bold mb-3">Problem Solved</h6>
                                    <asp:Label ID="lblProblemSolved" runat="server" CssClass="text-secondary text-break"></asp:Label>
                                </div>
                            </div>

                            <div class="card border-0 bg-light rounded-4">
                                <div class="card-body p-4">
                                    <h6 class="fw-bold mb-3">Additional Problems</h6>
                                    <asp:Label ID="lblAdditionalProblems" runat="server" CssClass="text-secondary text-break"></asp:Label>
                                </div>
                            </div>

                        </asp:Panel>

                        <asp:Panel ID="pnlDocketNotFound" runat="server" Visible="false" CssClass="text-center py-5">
                            <h5 class="fw-bold text-dark mb-2">Service Docket Not Found</h5>
                            <p class="text-muted mb-4">The requested service docket does not exist or could not be loaded.</p>
                            <asp:Label ID="lblDebug" runat="server" Text="Text" CssClass="text-secondary text-break"></asp:Label>

                            <asp:Button ID="btnBackNotFound" runat="server" Text="Back to Service Dockets" CssClass="btn btn-secondary rounded-3 px-4" OnClick="btnBack_Click" CausesValidation="false" />
                        </asp:Panel>

                    </div>

                </div>

            </div>
        </div>
    </div>

</asp:Content>
