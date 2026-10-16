<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Search_Engine.aspx.cs" Inherits="MarineCore.Pages.Admin.Search_Engine" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Search Engine
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Engine Information
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
    
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <!-- SEARCH RESULTS -->
    <asp:Panel ID="pnlSearchResults" runat="server" Visible="false">
        <div class="white-background">

            <div class="customer-form-card card">

                <div class="card-header">
                    Engine Search Results
                </div>

                <div class="card-body">

                    <p>
                        Select an engine to view its details:
                    </p>

                    <asp:GridView ID="gvEngineResults"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="marine-table w-100"
                        OnRowCommand="gvEngineResults_RowCommand">

                        <Columns>

                            <asp:BoundField
                                DataField="EngineSerialNo"
                                HeaderText="Serial Number" />

                            <asp:BoundField
                                DataField="ModelNo"
                                HeaderText="Model" />

                            <asp:BoundField
                                DataField="YearOfManufacture"
                                HeaderText="Year" />

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>

                                    <asp:LinkButton
                                        ID="btnSelectEngine"
                                        runat="server"
                                        Text="View"
                                        CommandName="SelectEngine"
                                        CommandArgument='<%# Eval("EngineSerialNo") %>'
                                        CssClass="btn btn-outline-primary">
                                    </asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                    <asp:Label
                        ID="lblSearchMessage"
                        runat="server">
                    </asp:Label>

                </div>

            </div>

        </div>

    </asp:Panel>

    <%-- ==================== DETAILS VIEW (read-only) ==================== --%>
    <asp:Panel ID="pnlEngineDetails"
        runat="server"
        Visible="false">
        <div class="white-background">
            <div class="customer-form-card card">
                <div class="card-header">Engine details</div>
                <div class="card-body">
                    <div class="text-center mb-4">
                        <asp:Image ID="pictureEngine" runat="server" OnError="this.onerror=null; this.src='/Assets/Images/Engines/engine_picture.png';" CssClass="img-fluid rounded" style="max-height: 220px; object-fit: cover;" />
                        <i id="iconEngine" runat="server" class="bi bi-gear-wide-connected" style="font-size: 5rem; color: #5881A6;"></i>
                    </div>
                    <table class="marine-table no-th-border no-td-border w-100">
                        <tr>
                            <td>Serial Number</td>
                            <td>
                                <asp:Label ID="lblSerialNo" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Model</td>
                            <td>
                                <asp:Label ID="lblModelNo" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Year Manufactured</td>
                            <td>
                                <asp:Label ID="lblYear" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Horse Power</td>
                            <td>
                                <asp:Label ID="lblHorsePower" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>Fuel Type</td>
                            <td>
                                <asp:Label ID="lblFuelType" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
        
                    </table>
                </div>
                <asp:Label ID="lblMessage" runat="server" ></asp:Label>
                <div class="card-footer d-flex flex-wrap gap-2 justify-content-between customer-detail-actions">
        
        <%-- Hands off to A400 (View service status) for this engine --%>
                    <asp:HyperLink ID="lnkServiceHistory" runat="server" CssClass="btn btn-outline-primary">
            Service History
                    </asp:HyperLink>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

