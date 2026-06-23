<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="MarineCore.Pages.Admin.AdminDashboard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    <%-- I'll Add Page Title --%>
    Dashboard
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <%-- I think this is supposed to be Page Heading --%>
    Dashboard
</asp:Content>



<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="container-fluid mt-4">

    <!-- Dashboard Title -->
    <div class="text-center mb-4">
        <!--<h2 class="fw-bold">Dashboard</h2>-->
    </div>

    <!-- Section Header -->
    <div class="card shadow-sm">

        <div class="card-header bg-light d-flex justify-content-between align-items-center">

            <div>
                <h5 class="mb-0">Service Management</h5>
                <small class="text-muted">
                    Overview of all active engine maintenance and repair requests
                </small>
            </div>

            <div>

                <asp:Button
                    ID="btnFilter"
                    runat="server"
                    CssClass="btn btn-outline-secondary btn-sm"
                    Text="Filter" />

                <asp:Button
                    ID="btnNewRequest"
                    runat="server"
                    CssClass="btn btn-dark btn-sm ms-2"
                    Text="+ New Request" />

            </div>

        </div>

        <div class="card-body">

            <!-- Summary Cards -->

            <div class="row mb-4">

                <div class="col-md-3">

                    <div class="card shadow-sm">

                        <div class="card-body">

                            <small>Total Requests</small>

                            <h2>24</h2>

                            <small class="text-muted">
                                +3 since last week
                            </small>

                        </div>

                    </div>

                </div>

                <div class="col-md-3">

                    <div class="card shadow-sm">

                        <div class="card-body">

                            <small>In Progress</small>

                            <h2>8</h2>

                            <small class="text-muted">
                                Active
                            </small>

                        </div>

                    </div>

                </div>

                <div class="col-md-3">

                    <div class="card shadow-sm">

                        <div class="card-body">

                            <small>Awaiting Parts</small>

                            <h2>5</h2>

                            <small class="text-muted">
                                Delivery pending
                            </small>

                        </div>

                    </div>

                </div>

                <div class="col-md-3">

                    <div class="card shadow-sm">

                        <div class="card-body">

                            <small>Completed</small>

                            <h2>11</h2>

                            <small class="text-muted">
                                Last 30 days
                            </small>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Main Dashboard -->

            <div class="row">

                <!-- Left Column -->

                <div class="col-lg-8">

                    <div class="row">

                        <!-- Pending -->

                        <div class="col-md-6 mb-3">

                            <div class="card shadow-sm h-100">

                                <div class="card-header fw-bold">
                                    Pending (6)
                                </div>

                                <div class="card-body">

                                    <div class="border rounded p-2 mb-3">

                                        <small>#REQ-4032</small>

                                        <h6 class="mt-2">
                                            Engine Overheating
                                        </h6>

                                        <p class="text-muted mb-1">
                                            Vessel: Sea Whisper
                                        </p>

                                    </div>

                                    <div class="border rounded p-2">

                                        <small>#REQ-4025</small>

                                        <h6 class="mt-2">
                                            100-Hour Service
                                        </h6>

                                        <p class="text-muted mb-1">
                                            Vessel: Blue Horizon
                                        </p>

                                    </div>

                                </div>

                            </div>

                        </div>

                        <!-- In Progress -->

                        <div class="col-md-6 mb-3">

                            <div class="card shadow-sm">

                                <div class="card-header fw-bold">
                                    In Progress (8)
                                </div>

                                <div class="card-body">

                                    <small>#REQ-3998</small>

                                    <h6 class="mt-2">
                                        Fuel Injector Replacement
                                    </h6>

                                    <p class="text-muted">
                                        Vessel: Island Hopper
                                    </p>

                                    <div class="progress">

                                        <div
                                            class="progress-bar"
                                            role="progressbar"
                                            style="width:70%">
                                        </div>

                                    </div>

                                </div>

                            </div>

                            <%--<div class="card shadow-sm mt-3">

                                <div class="card-header fw-bold">
                                    Awaiting Parts (5)
                                </div>

                                <div class="card-body">

                                    <small>#REQ-3881</small>

                                    <h6 class="mt-2">
                                        Propeller Shaft Repair
                                    </h6>

                                    <p class="text-muted">
                                        ETA: Oct 24th
                                    </p>

                                </div>

                            </div>--%>

                        </div>


                        <div class ="col-md-6 mb-3">
                             <div class="card shadow-sm mt-3">

                                   <div class="card-header fw-bold">
                                       Awaiting Parts (5)
                                   </div>

                                   <div class="card-body">

                                       <small>#REQ-3881</small>

                                       <h6 class="mt-2">
                                           Propeller Shaft Repair
                                       </h6>

                                       <p class="text-muted">
                                           ETA: Oct 24th
                                       </p>

                                   </div>

                               </div>
                        </div>

                    </div>

                </div>

                <!-- Right Column -->

                 <%--<div class="col-lg-4 text-center">--%>

                     <%--<div class ="col-md-6 mb-3">
                          <div class="card shadow-sm mt-3">

                                <div class="card-header fw-bold">
                                    Awaiting Parts (5)
                                </div>

                                <div class="card-body">

                                    <small>#REQ-3881</small>

                                    <h6 class="mt-2">
                                        Propeller Shaft Repair
                                    </h6>

                                    <p class="text-muted">
                                        ETA: Oct 24th
                                    </p>

                                </div>

                            </div>
                     </div>--%>

                     

                    <%--<div
                        class="border rounded d-flex justify-content-center align-items-center"
                        style="height:500px;">

                        <!-- Image goes here -->

                        <span class="text-muted">
                            Engine Image
                        </span>

                    </div>--%>

                <%--</div>--%>

                <%--<div class="col-lg-4 text-center">

                    <div
                        class="border rounded d-flex justify-content-center align-items-center"
                        style="height:500px;">

                        <!-- Image goes here -->

                        <span class="text-muted">
                            Engine Image
                        </span>

                    </div>

                </div>--%>

            </div>

        </div>

    </div>

</div>
</asp:Content>
