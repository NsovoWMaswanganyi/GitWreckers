<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="RegisterEngine.aspx.cs" Inherits="MarineCore.Pages.Customer.RegisterEngine" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Register Engine
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Register Engine
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="customer-usecase-page">
        <section class="customer-usecase-hero">
            <div class="customer-usecase-hero__actions">
                <button type="button" class="customer-back" aria-label="Go back" onclick="if (history.length > 1) { history.back(); } else { window.location.href='<%= ResolveUrl("~/Pages/Customer/CustomerDashboard.aspx") %>'; }"><i class="bi bi-arrow-left"></i></button>
            </div>
            <div class="customer-usecase-hero__copy">
                <span class="customer-usecase-kicker"><i class="bi bi-gear-wide-connected"></i> Engine setup</span>
                <h2>Add your engine.</h2>
                <p>Register the engine you want MarineCore to service and track.</p>
            </div>
            <div class="customer-usecase-pill">
                <i class="bi bi-info-circle"></i>
                <div><strong>Tip</strong><span>Use the serial number on the engine plate.</span></div>
            </div>
        </section>

        <asp:Label ID="lblMessage" runat="server" CssClass="maintenance-message" Visible="false" />

        <section class="card customer-form-card">
            <div class="card-header">Engine details</div>
            <div class="card-body">
                <p class="customer-required-note"><span class="required-asterisk">*</span> Required fields</p>

                <div class="customer-form-grid">
                    <div class="customer-form-field">
                        <label for="<%= txtSerialNo.ClientID %>">Serial number <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtSerialNo" runat="server" CssClass="form-control" placeholder="e.g. 6G4-X-1005452" />
                        <asp:RequiredFieldValidator ID="rfvSerialNo" runat="server" ControlToValidate="txtSerialNo" ErrorMessage="Serial number is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= txtModel.ClientID %>">Engine model <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtModel" runat="server" CssClass="form-control" placeholder="e.g. Yamaha F115" />
                        <asp:RequiredFieldValidator ID="rfvModel" runat="server" ControlToValidate="txtModel" ErrorMessage="Engine model is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= txtYear.ClientID %>">Year manufactured <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" placeholder="e.g. 2020" TextMode="Number" min="1980" max="2025" step="1" MaxLength="4" oninput="if (this.value.length > 4) this.value = this.value.slice(0, 4);" />
                        <asp:RequiredFieldValidator ID="rfvYear" runat="server" ControlToValidate="txtYear" ErrorMessage="Year is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= ddlFuelType.ClientID %>">Fuel type <span class="required-asterisk">*</span></label>
                        <asp:DropDownList ID="ddlFuelType" runat="server" CssClass="form-select">
                            <asp:ListItem Value="">Select fuel type</asp:ListItem>
                            <asp:ListItem>Petrol</asp:ListItem>
                            <asp:ListItem>Diesel</asp:ListItem>
                            <asp:ListItem>Hybrid</asp:ListItem>
                            <asp:ListItem>Electric</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvFuelType" runat="server" ControlToValidate="ddlFuelType" InitialValue="" ErrorMessage="Fuel type is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= txtHorsepower.ClientID %>">Horsepower <span class="required-asterisk">*</span></label>
                        <asp:TextBox ID="txtHorsepower" runat="server" CssClass="form-control" placeholder="e.g. 150" TextMode="Number" min="0" step="1" oninput="if (this.value && Number(this.value) < 0) this.value = 0;" />
                        <asp:RequiredFieldValidator ID="rfvHorsepower" runat="server" ControlToValidate="txtHorsepower" ErrorMessage="Horsepower is required." Display="Dynamic" CssClass="text-danger" />
                    </div>

                    <div class="customer-form-field">
                        <label for="<%= enginePicture.ClientID %>">Engine image</label>
                        <asp:FileUpload ID="enginePicture" runat="server" CssClass="form-control" />
                        <span class="customer-form-help">Optional. (PNG, JPG, JPEG, GIF, WEBP, BMP) photos work best.</span>
                    </div>

                    <div class="customer-form-field customer-form-field--full">
                        <label for="<%= txtNotes.ClientID %>">Notes</label>
                        <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" placeholder="Anything our technicians should know?" />
                    </div>
                </div>

                <div class="customer-form-actions mt-4">
                    <asp:Button ID="btnRegister" runat="server" Text="Register engine" CssClass="btn btn-primary" OnClick="btnRegister_Click" />
                </div>
            </div>
        </section>
    </div>
</asp:Content>
