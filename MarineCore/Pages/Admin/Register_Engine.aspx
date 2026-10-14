<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Register_Engine.aspx.cs" Inherits="MarineCore.Pages.Admin.Register_Customer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
    Register Engine
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="admin-form-page">
        <section class="admin-form-hero admin-form-hero--compact">
            <div>
                <span class="admin-form-kicker"><i class="bi bi-gear-wide-connected"></i> Engine setup</span>
                <h2>Register a customer engine.</h2>
                <p>Add the engine details that will be used for services, dockets, and invoices.</p>
            </div>
        </section>

        <section class="admin-form-card">
            <asp:Label ID="lblMessage" runat="server" CssClass="admin-message" ForeColor="Green"></asp:Label>
            <p class="admin-required-note"><span class="admin-required-asterisk">*</span> Required fields</p>

            <div class="admin-form-grid">
                <div class="admin-form-field">
                    <label for="<%= txtSerialNo.ClientID %>">Serial number <span class="admin-required-asterisk">*</span></label>
                    <asp:TextBox ID="txtSerialNo" runat="server" CssClass="all_input_textbox" placeholder="e.g. 6G4-X-1005452"></asp:TextBox>
                </div>

                <div class="admin-form-field">
                    <label for="<%= txtModel.ClientID %>">Engine model</label>
                    <asp:TextBox ID="txtModel" runat="server" CssClass="all_input_textbox" placeholder="e.g. Yamaha F115"></asp:TextBox>
                </div>

                <div class="admin-form-field">
                    <label for="<%= txtYear.ClientID %>">Year manufactured</label>
                    <asp:TextBox ID="txtYear" runat="server" CssClass="all_input_textbox" placeholder="e.g. 2020" TextMode="Number"></asp:TextBox>
                </div>

                <div class="admin-form-field">
                    <label for="<%= ddlFuelType.ClientID %>">Fuel type</label>
                    <asp:DropDownList ID="ddlFuelType" runat="server" CssClass="all_input_textbox">
                        <asp:ListItem>Petrol</asp:ListItem>
                        <asp:ListItem>Diesel</asp:ListItem>
                        <asp:ListItem>Hybrid</asp:ListItem>
                        <asp:ListItem>Electric</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="admin-form-field">
                    <label for="<%= txtHorsepower.ClientID %>">Horsepower rating</label>
                    <asp:TextBox ID="txtHorsepower" runat="server" CssClass="all_input_textbox" placeholder="e.g. 150" TextMode="Number"></asp:TextBox>
                </div>

                <div class="admin-form-field">
                    <label for="<%= enginePicture.ClientID %>">Engine image</label>
                    <asp:FileUpload ID="enginePicture" runat="server" CssClass="form-control" />
                    <span class="admin-form-help">Optional image for the engine record.</span>
                </div>

                <div class="admin-form-field admin-form-field--full">
                    <label for="<%= txtNotes.ClientID %>">Notes</label>
                    <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="5" CssClass="all_input_textbox" placeholder="Add any useful technical notes."></asp:TextBox>
                </div>
            </div>

            <div class="similar_background_div_buttons">
                <asp:Button ID="btnRegiter" runat="server" Text="Register engine" CssClass="functioning_button_purple" OnClick="btnRegister_Click" />
            </div>

            
        </section>
    </div>

</asp:Content>
