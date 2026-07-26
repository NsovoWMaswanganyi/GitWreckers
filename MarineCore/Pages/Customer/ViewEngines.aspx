<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="ViewEngines.aspx.cs" Inherits="MarineCore.Pages.Customer.ViewEngines" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">

    <h2 class="mb-4 text-center">Registered Engines</h2>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>


<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="container mt-4">

        

        <%-- ==================== LIST VIEW ==================== --%>
        <asp:Panel ID="pnlList" runat="server">

            <%-- Shown only when the customer has no engines registered --%>
            <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="alert alert-info text-center">
                You don't have any registered engines yet.
                <a href="RegisterEngine.aspx" class="alert-link">Register one now</a>.
            </asp:Panel>

            <asp:Repeater ID="rptEngines" runat="server" OnItemCommand="rptEngines_ItemCommand">
                <HeaderTemplate>
                    <div class="row row-cols-1 row-cols-md-3 g-4">
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="col">
                        <div class="card h-100 shadow-sm">
                            <div class="card-body text-center">
                                <div class="mb-3">
                                    <%-- Real picture, only rendered when the engine actually has one --%>
                                    <asp:Image ID="imgEngine" runat="server" CssClass="img-fluid rounded"
                                        style="max-height: 150px; object-fit: cover;"
                                        Visible='<%# Convert.ToBoolean(Eval("HasPicture")) %>'
                                        ImageUrl='<%# "~/Handlers/ImageHandler.ashx?entity=engine&id=" + Server.UrlEncode(Eval("EngineSerialNo").ToString()) %>'
                                        AlternateText='<%# Eval("ModelNo") %>' />

                                    <%-- Fallback icon when no picture is stored for this engine --%>
                                    <i class="bi bi-gear-wide-connected" style="font-size: 3rem; color: #5881A6;"
                                        runat="server" Visible='<%# !Convert.ToBoolean(Eval("HasPicture")) %>'></i>
                                </div>
                                <h5 class="card-title"><%# Eval("ModelNo") %></h5>
                                <p class="card-text text-muted mb-1">
                                    Serial No: <strong><%# Eval("EngineSerialNo") %></strong>
                                </p>
                                <p class="card-text text-muted">
                                    <%# Eval("YearOfManufacture") %> &bull; <%# Eval("Horsepower") %> HP
                                </p>
                                <asp:LinkButton ID="btnViewDetails" runat="server" CssClass="btn btn-outline-primary"
                                    CommandName="ViewDetails" CommandArgument='<%# Eval("EngineSerialNo") %>'>
                                    View Details
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>

        </asp:Panel>

        <%-- ==================== DETAILS VIEW (read-only) ==================== --%>
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="card shadow-sm">
                <div class="card-header bg-secondary text-white">
                    Engine Details
                </div>
                <div class="card-body">

                    <div class="text-center mb-4">
                        <asp:Image ID="imgEngineDetail" runat="server" CssClass="img-fluid rounded"
                            style="max-height: 220px; object-fit: cover;" />
                        <i id="iconEngineDetail" runat="server" class="bi bi-gear-wide-connected"
                            style="font-size: 5rem; color: #5881A6;"></i>
                    </div>

                    <dl class="row mb-0">
                        <dt class="col-sm-4">Serial Number</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litSerialNo" runat="server" /></dd>

                        <dt class="col-sm-4">Model</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litModel" runat="server" /></dd>

                        <dt class="col-sm-4">Year Manufactured</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litYear" runat="server" /></dd>

                        <dt class="col-sm-4">Horsepower</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litHorsepower" runat="server" /></dd>

                        <dt class="col-sm-4">Fuel Type</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litFuelType" runat="server" /></dd>

                        <dt class="col-sm-4">Notes</dt>
                        <dd class="col-sm-8"><asp:Literal ID="litNotes" runat="server" /></dd>
                    </dl>
                </div>
                <div class="card-footer d-flex justify-content-between">
                    <asp:Button ID="btnBackToList" runat="server" CssClass="btn btn-secondary"
                        Text="Back to List" OnClick="btnBackToList_Click" />

                    <%-- Hands off to A400 (View service status) for this engine --%>
                    <asp:HyperLink ID="lnkViewServiceStatus" runat="server" CssClass="btn"
                        Style="background-color:#887bb0; color:white;">
                        View Service Status
                    </asp:HyperLink>
                </div>
            </div>
        </asp:Panel>

    </div>

</asp:Content>
