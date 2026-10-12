<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="ViewEngines.aspx.cs" Inherits="MarineCore.Pages.Customer.ViewEngines" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    My Engines
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    <h2>Registered Engines</h2>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker">Customer inventory</span>
                <h2>Your engines.</h2>
                <p>Browse registered engines and open details fast.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-gear-wide-connected"></i>
                <div>
                    <strong>Fast scan</strong>
                    <span>Each card shows the basics and a path to service history.</span>
                </div>
            </div>
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
        </section>

        <%-- ==================== LIST VIEW ==================== --%>
        <asp:Panel ID="pnlList" runat="server" CssClass="customer-section-card customer-list-group">
            <%-- Shown only when the customer has no engines registered --%>
            <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="customer-empty-panel" role="status">
                <i class="bi bi-gear-wide-connected"></i>
                <div>
                    <strong>You do not have any registered engines yet</strong>
                    <span>
                        <a href="RegisterEngine.aspx" class="alert-link">Register one now</a> to start tracking service history.
                    </span>
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptEngines" runat="server" OnItemCommand="rptEngines_ItemCommand">
                <HeaderTemplate>
                    <div class="customer-card-grid">
                </HeaderTemplate>
                <ItemTemplate>
                    <article class="customer-hero-card h-100">
                        <div class="text-center mb-3">
                            <%-- Real picture, only rendered when the engine actually has one --%>
                            <asp:Image ID="imgEngine"
                                runat="server"
                                CssClass="img-fluid rounded"
                                style="max-height: 150px; object-fit: cover;"
                                Visible='<%# Convert.ToBoolean(Eval("HasPicture")) %>'
                                ImageUrl='<%# MarineCore.Models.ImageHelper.GetEngineImageUrl(Page, Eval("enginePictureFileName")) %>'
                                AlternateText='<%# Eval("ModelNo") %>' 
                                OnError="this.onerror=null; this.src='/Assets/Images/Engines/engine_picture.png';" />


                            <%-- Fallback icon when no picture is stored for this engine --%>
                            <i class="bi bi-gear-wide-connected" style="font-size: 3rem; color: #5881A6;"
                                runat="server" Visible='<%# !Convert.ToBoolean(Eval("HasPicture")) %>'></i>
                        </div>

                        <h5 class="card-title text-center"><%# Eval("ModelNo") %></h5>
                        <p class="card-text text-muted mb-1 text-center">
                            Serial No: <strong><%# Eval("EngineSerialNo") %></strong>
                        </p>
                        <p class="card-text text-muted text-center">
                            <%# Eval("YearOfManufacture") %> &bull; <%# Eval("Horsepower") %> HP
                        </p>

                        <div class="d-flex justify-content-center mt-3">
                            <asp:LinkButton ID="btnViewDetails" runat="server" CssClass="btn btn-outline-primary"
                                CommandName="ViewDetails" CommandArgument='<%# Eval("EngineSerialNo") %>'>
                                View Details
                            </asp:LinkButton>
                        </div>
                    </article>
                </ItemTemplate>
                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>
        </asp:Panel>

        <%-- ==================== DETAILS VIEW (read-only) ==================== --%>
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <asp:HiddenField ID="hfSelectedSerialNo" runat="server" />
            <asp:Label ID="lblEngineUpdateMessage" runat="server" CssClass="maintenance-message" Visible="false" />
            <div class="customer-form-card card">
                <div class="card-header">Engine details</div>
                <div class="card-body">
                    <div class="text-center mb-4">
                        <asp:Image ID="imgEngineDetail" runat="server" CssClass="img-fluid rounded"
                            style="max-height: 220px; object-fit: cover;" />
                        <i id="iconEngineDetail" runat="server" class="bi bi-gear-wide-connected"
                            style="font-size: 5rem; color: #5881A6;"></i>
                    </div>

                    <dl class="row mb-0 customer-detail-list">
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

                    <hr class="my-4" />

                    <h5 class="mb-3">Update engine details</h5>
                    <p class="text-muted mb-3">You can correct engine details here. The serial number cannot be changed.</p>

                    <div class="customer-form-grid">
                        <div class="customer-form-field">
                            <label for="<%= txtEditModel.ClientID %>">Engine model</label>
                            <asp:TextBox ID="txtEditModel" runat="server" CssClass="form-control" />
                        </div>

                        <div class="customer-form-field">
                            <label for="<%= txtEditYear.ClientID %>">Year manufactured</label>
                            <asp:TextBox ID="txtEditYear" runat="server" CssClass="form-control" TextMode="Number" min="1980" max="9999" step="1" MaxLength="4" oninput="if (this.value.length > 4) this.value = this.value.slice(0, 4);" />
                        </div>

                        <div class="customer-form-field">
                            <label for="<%= txtEditHorsepower.ClientID %>">Horsepower</label>
                            <asp:TextBox ID="txtEditHorsepower" runat="server" CssClass="form-control" TextMode="Number" min="0" step="1" oninput="if (this.value && Number(this.value) < 0) this.value = 0;" />
                        </div>

                        <div class="customer-form-field">
                            <label for="<%= ddlEditFuelType.ClientID %>">Fuel type</label>
                            <asp:DropDownList ID="ddlEditFuelType" runat="server" CssClass="form-select">
                                <asp:ListItem>Petrol</asp:ListItem>
                                <asp:ListItem>Diesel</asp:ListItem>
                                <asp:ListItem>Hybrid</asp:ListItem>
                                <asp:ListItem>Electric</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="customer-form-field">
                            <label for="<%= uploadEditEnginePicture.ClientID %>">Replace engine image</label>
                            <asp:FileUpload ID="uploadEditEnginePicture" runat="server" CssClass="form-control" />
                            <span class="customer-form-help">Optional. Leave empty to keep the current image.</span>
                        </div>

                        <div class="customer-form-field customer-form-field--full">
                            <label for="<%= txtEditNotes.ClientID %>">Notes</label>
                            <asp:TextBox ID="txtEditNotes" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" />
                        </div>
                    </div>
                </div>
                <div class="card-footer d-flex flex-wrap gap-2 justify-content-between customer-detail-actions">
                    <asp:Button ID="btnBackToList" runat="server" CssClass="btn btn-secondary"
                        Text="Back to List" OnClick="btnBackToList_Click" />

                    <%-- Hands off to A400 (View service status) for this engine --%>
                    <div class="d-flex flex-wrap gap-2">
                        <asp:Button ID="btnSaveEngineChanges" runat="server" CssClass="btn btn-primary"
                            Text="Save Changes" OnClick="btnSaveEngineChanges_Click" />
                        <asp:HyperLink ID="lnkViewServiceStatus" runat="server" CssClass="btn btn-outline-primary">
                            View Service Status
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
