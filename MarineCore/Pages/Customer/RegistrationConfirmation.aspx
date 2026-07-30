<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Customer.Master" AutoEventWireup="true" CodeBehind="RegistrationConfirmation.aspx.cs" Inherits="MarineCore.Pages.Customer.RegistrationConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="mainPlaceHolder" runat="server">
    <div class="container mt-5 d-flex justify-content-center">
        <div class="card shadow-sm text-center" style="max-width: 450px;">
            <div class="card-body p-4">

                <div class="mb-3">
                    <i class="bi bi-check-circle-fill text-success" style="font-size: 4rem;"></i>
                </div>

                <h3 class="mb-3">Registration Completed</h3>

                <p class="mb-4">
                    <asp:Literal ID="litMessage" runat="server" />
                </p>

                <div class="mb-3">
                    <i class="bi bi-envelope-fill" style="font-size: 2rem; color: #5881A6;"></i>
                </div>

                <a href="Login.aspx" class="btn btn-primary mt-2">Go to Login</a>
            </div>
        </div>
    </div>
</asp:Content>
