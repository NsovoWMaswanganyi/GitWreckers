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
    <div class="customer-usecase-page">

        <asp:Panel ID="pnlDetails" runat="server" Visible="false">

            <div class="customer-form-card card">

                <div class="card-header">Service history</div>

                <div class="card-body">

                    <%-- Engine details --%>
                    <div class="customer-summary-strip">

                        <div class="customer-summary-item">
                            <small>Engine model</small>
                            <strong>
                                <asp:Literal ID="litModel" runat="server" />
                            </strong>
                        </div>

                        <div class="customer-summary-item">
                            <small>Serial number</small>
                            <strong>
                                <asp:Literal ID="litSerialNo" runat="server" />
                            </strong>
                        </div>

                    </div>

                    <%-- Latest service status --%>
                    <div class="text-center my-4">
                        <asp:Label ID="lblStatusBadge"
                            runat="server"
                            CssClass="badge fs-6 px-3 py-2" />
                    </div>

                    <%-- All services for this engine --%>
                    <div class="table-responsive">

                        <asp:GridView ID="gvServiceHistory"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table marine-table"
                            GridLines="None"
                            EmptyDataText="No services found for this engine.">

                            <Columns>

                                <asp:BoundField
                                    DataField="ReasonForService"
                                    HeaderText="Reason for Service" />

                                <asp:BoundField
                                    DataField="DateReceived"
                                    HeaderText="Date Received"
                                    DataFormatString="{0:dd MMM yyyy}" />

                                <asp:BoundField
                                    DataField="EstimatedCompletionDate"
                                    HeaderText="Estimated Completion"
                                    DataFormatString="{0:dd MMM yyyy}" />

                                <asp:BoundField
                                    DataField="ServiceStatus"
                                    HeaderText="Status" />
                            </Columns>

                        </asp:GridView>

                    </div>

                </div>
            </div>

        </asp:Panel>

    </div>

</asp:Content>
