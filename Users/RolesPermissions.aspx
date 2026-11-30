<%@ Page Title="Roles & Permissions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RolesPermissions.aspx.cs" Inherits="Stock_Forgeeee.Users.RolesPermissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1200px; margin: 0 auto;">
        <!-- Breadcrumb -->
        <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 10px;">
            <a href="<%= ResolveUrl("~/Users/UserManagement.aspx") %>" style="color: #6B7280; text-decoration: none;">Users</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 500;">Roles &amp; Permissions</span>
        </div>

        <!-- Page Header -->
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.02em;">Roles &amp; Permissions</h1>
                <div style="font-size: 13.5px; color: #6B7280;">Manage module-level access and operations for StockForge user roles.</div>
            </div>
            <div>
                <asp:Button ID="btnSaveChanges" runat="server" Text="Save Changes" OnClick="btnSaveChanges_Click"
                    style="padding: 8px 22px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; border: none; cursor: pointer;" />
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- Role Select & Notice Bar -->
        <div style="background: #FAFAFA; border: 1px solid #E5E7EB; border-radius: 8px; padding: 14px 20px; margin-bottom: 16px; display: flex; align-items: center; justify-content: space-between; gap: 20px; flex-wrap: wrap;">
            <!-- Left: Select Role -->
            <div style="display: flex; align-items: center; gap: 14px;">
                <span style="font-size: 13.5px; font-weight: 600; color: #111827; white-space: nowrap;">Select Role:</span>
                <asp:DropDownList ID="ddlRoles" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged"
                    style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF;">
                </asp:DropDownList>
            </div>

            <!-- Right: Role Description Banner -->
            <div style="background: #EFF9F3; border: 1px solid #D1F0DE; border-radius: 6px; padding: 8px 16px; font-size: 12.5px; color: #15803D; display: flex; align-items: center; gap: 8px; flex: 1; max-width: 620px;">
                <i class="bi bi-info-circle-fill" style="font-size: 14px; color: #15803D; flex-shrink: 0;"></i>
                <span><asp:Literal ID="litRoleDescription" runat="server" /></span>
            </div>
        </div>

        <!-- Permissions Table Container -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden; margin-bottom: 16px;">
            <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB;">
                        <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; width: 25%;">Module</th>
                        <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; width: 25%;">Action</th>
                        <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; width: 35%;">Permission Key / Description</th>
                        <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; text-align: center; width: 15%;">Granted</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptPermissionsMatrix" runat="server">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                <td style="padding: 14px 20px; font-weight: 600; color: #111827;">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("ModuleName"))) %>
                                </td>
                                <td style="padding: 14px 20px; color: #374151;">
                                    <span style="display: inline-block; padding: 2px 8px; background: #F3F4F6; border-radius: 4px; font-size: 11.5px; font-weight: 500;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ActionName"))) %>
                                    </span>
                                </td>
                                <td style="padding: 14px 20px; color: #6B7280; font-size: 12.5px;">
                                    <code><%# Server.HtmlEncode(Convert.ToString(Eval("PermissionKey"))) %></code>
                                    <%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Description"))) ? "<div style=\"font-size:11px;color:#9CA3AF;margin-top:2px;\">" + Server.HtmlEncode(Convert.ToString(Eval("Description"))) + "</div>" : "" %>
                                </td>
                                <td style="padding: 14px 20px; text-align: center;">
                                    <asp:HiddenField ID="hdnPermissionId" runat="server" Value='<%# Eval("PermissionId") %>' />
                                    <asp:CheckBox ID="chkGranted" runat="server" Checked='<%# Convert.ToBoolean(Eval("IsGranted")) %>' />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
