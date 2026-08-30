<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="View_Service_Note.aspx.cs" Inherits="MarineCore.Pages.Admin.View_Service_Note" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Existing Service Note
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CustomCSS" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="PageTitle" runat="server">
        View Service Note
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    
    <div class="container-fluid py-4">

        <div class="row justify-content-center">

            <div class="col-lg-10 col-xl-9">

                <!-- Main service-note details card -->
                <div class="card shadow-sm rounded-4 border-0">

                    <!-- Page heading -->
                    <div class="card-header bg-white border-0 d-flex justify-content-between align-items-center pt-4 px-4">

                        <div>

                            <h4 class="fw-bold mb-1">
                                Service Note Details
                            </h4>

                            <small class="text-muted">
                                View the complete recorded service-note information
                            </small>

                        </div>

                        <!-- Returns to previous page -->
                        <asp:Button ID="btnBack"
                            runat="server"
                            Text="Back"
                            CssClass="btn btn-sm btn-outline-secondary rounded-3 px-3"
                            OnClick="btnBack_Click" />

                    </div>

                    <div class="card-body p-4">

                        <!-- Displayed when a valid note has been found -->
                        <asp:Panel ID="pnlServiceNote"
                            runat="server"
                            Visible="false">

                            <!-- Note code, service ID and service date -->
                            <div class="row g-3 mb-4">

                                <div class="col-md-4">

                                    <div class="border rounded-4 p-3 h-100 bg-light">

                                        <small class="text-muted d-block mb-1">
                                            Note Code
                                        </small>

                                        <asp:Label ID="lblNoteCode"
                                            runat="server"
                                            CssClass="fw-bold text-dark">
                                        </asp:Label>

                                    </div>

                                </div>

                                <div class="col-md-4">

                                    <div class="border rounded-4 p-3 h-100 bg-light">

                                        <small class="text-muted d-block mb-1">
                                            Service ID
                                        </small>

                                        <asp:Label ID="lblServiceID"
                                            runat="server"
                                            CssClass="fw-bold text-dark">
                                        </asp:Label>

                                    </div>

                                </div>

                                <div class="col-md-4">

                                    <div class="border rounded-4 p-3 h-100 bg-light">

                                        <small class="text-muted d-block mb-1">
                                            Service Date
                                        </small>

                                        <asp:Label ID="lblServiceDate"
                                            runat="server"
                                            CssClass="fw-bold text-dark">
                                        </asp:Label>

                                    </div>

                                </div>

                            </div>

                            <!-- Guideline -->
                            <div class="card border-0 bg-light rounded-4 mb-3">

                                <div class="card-body p-4">

                                    <h6 class="fw-bold mb-3">
                                        Guidelines
                                    </h6>

                                    <asp:Label ID="lblGuideline"
                                        runat="server"
                                        CssClass="text-secondary text-break">
                                    </asp:Label>

                                </div>

                            </div>

                            <!-- Observations -->
                            <div class="card border-0 bg-light rounded-4 mb-3">

                                <div class="card-body p-4">

                                    <h6 class="fw-bold mb-3">
                                        Observations
                                    </h6>

                                    <asp:Label ID="lblObservations"
                                        runat="server"
                                        CssClass="text-secondary text-break">
                                    </asp:Label>

                                </div>

                            </div>

                            <!-- Work performed -->
                            <div class="card border-0 bg-light rounded-4">

                                <div class="card-body p-4">

                                    <h6 class="fw-bold mb-3">
                                        Work Performed
                                    </h6>

                                    <asp:Label ID="lblWorkPerformed"
                                        runat="server"
                                        CssClass="text-secondary text-break">
                                    </asp:Label>

                                </div>

                            </div>

                        </asp:Panel>

                        <!-- Displayed if no note exists for the requested noteCode -->
                        <asp:Panel ID="pnlNoteNotFound"
                            runat="server"
                            Visible="false"
                            CssClass="text-center py-5">

                            <h5 class="fw-bold text-dark mb-2">
                                Service Note Not Found
                            </h5>

                            <p class="text-muted mb-4">
                                The requested service note does not exist or is no longer available.
                            </p>

                            <asp:Button ID="btnBackNotFound"
                                runat="server"
                                Text="Back to Capture Service Note"
                                CssClass="btn btn-secondary rounded-3 px-4"
                                OnClick="btnBack_Click" />

                        </asp:Panel>

                    </div>

                </div>

            </div>

        </div>

    </div>
</asp:Content>
