<%@ Page Title="Manage Parts" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Parts.aspx.cs" Inherits="MarineCore.Pages.Admin.Parts" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Manage Parts
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CustomCSS" runat="server">
    <link rel="Stylesheet" type="text/css" href="/Assets/CSS/ManageParts.css"/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="PageTitle" runat="server">
    Manage Parts
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="menuLinks" runat="server">
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="mainPlaceHolder" runat="server">

    <div class="white-background">
        <div class="p-3">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h5 class="mb-0">Manage Parts</h5>
                <asp:LinkButton ID="btnAddNew" runat="server" CssClass="btn btn-outline-primary btn-sm" OnClick="btnAddNew_Click">
                    <i class="bi bi-plus-circle"></i> Add new part
                </asp:LinkButton>
            </div>

            <div class="search-bar-wrapper mb-3">
                <div class="input-group shadow-sm rounded-pill overflow-hidden search-bar">
                    <input type="search" class="form-control border-0" placeholder="Search by part name" id="txtSearch" runat="server" onkeypress="if(event.key==='Enter'){event.preventDefault();document.getElementById('btnSearch').click();}" />
                    <button class="btn btn-light py-0 search-btn" type="button" id="btnSearch" runat="server" onserverclick="btnSearch_Click" ClientIDMode="Static">
                        <i class="bi bi-search animated-icon"></i>
                    </button>
                </div>
            </div>

            <div class="parts-wrapper">

                <div class="part-details-container">
                    <div class="border rounded p-3">
                        <div id="lblMessage" runat="server" class="part-alert" style="display: none;"></div>
                        <div class="form-group" id="divPartID" runat="server">
                            <label class="form-label">Part ID</label>
                            <input type="text" id="txtPartID" runat="server" class="form-control" readonly="readonly" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Part Name</label>
                            <input type="text" id="txtPartName" runat="server" class="form-control" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Unit Cost (ZAR)</label>
                            <input type="number" id="txtUnitCost" runat="server" class="form-control" placeholder="e.g. 295.00" min="0" step="20" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Markup Percentage</label>
                            <asp:DropDownList ID="ddlMarkup" runat="server" CssClass="form-control">
                                <asp:ListItem Text="-- Select markup --" Value="" />
                                <asp:ListItem Text="5%"  Value="5" />
                                <asp:ListItem Text="10%" Value="10" />
                                <asp:ListItem Text="15%" Value="15" />
                                <asp:ListItem Text="20%" Value="20" />
                                <asp:ListItem Text="25%" Value="25" />
                                <asp:ListItem Text="30%" Value="30" />
                                <asp:ListItem Text="50%" Value="50" />
                                <asp:ListItem Text="55%" Value="55" />
                            </asp:DropDownList>
                        </div>

                        <div class="form-group">
                            <label class="form-label">Quantity</label>
                            <input type="number" id="txtQuantity" runat="server" class="form-control" min="0" step="1" />
                        </div>

                        <!-- File Upload -->
                        <div class="form-group">
                            <label class="form-label">Part Image</label>
                            <asp:FileUpload ID="fuPartImage" runat="server" CssClass="form-control-file" />
                            <small class="text-muted">Upload a picture of the part (PNG, JPG, JPEG, GIF, WEBP, BMP)</small>
                            <br />
                            <asp:Image ID="imgPreview" runat="server" CssClass="mt-2" style="max-width: 100px; max-height: 100px; display: none;" />
                        </div>

                        <div class="d-flex gap-2 mt-3">
                            <button type="button" id="btnSave" runat="server" class="btn btn-primary btn-sm" onserverclick="btnSave_Click">Save</button>
                            <button type="button" id="btnCancel" runat="server" class="btn btn-secondary btn-sm" onserverclick="btnCancel_Click">Cancel</button>
                        </div>

                    </div>
                </div>

                <div class="parts-grid-container">
                    <div class="part-grid">
                        <asp:Repeater ID="rptParts" runat="server" OnItemCommand="rptParts_ItemCommand">
                            <ItemTemplate>
                                <div class='<%# GetPartItemCss(Eval("PartID")) %>'>
                                    <asp:LinkButton ID="lbtnPart" runat="server" CommandName="SelectPart" CommandArgument='<%# Eval("PartID") %>' style="text-decoration: none; color: inherit; display: flex; flex-direction: column; align-items: center; background: none; border: none; padding: 0; width: 100%;">

                                        <asp:Image ID="imgPart" runat="server" ImageUrl='<%# GetPartImageUrl(Eval("partPictureFileName")) %>'  CssClass="part-image"  AlternateText='<%# Eval("PartName") %>'   OnError="this.onerror=null; this.src='/Assets/Images/Engine_Parts/Parts_Image_Placeholder.jpg';" />

                                        <span class="part-name"><%# Eval("PartName") %></span>
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>
