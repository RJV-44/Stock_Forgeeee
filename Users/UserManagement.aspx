<%@ Page Title="Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserManagement.aspx.cs" Inherits="Stock_Forgeeee.Users.UserManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">Users</span>
    </div>

    <!-- Page Header -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Users</h1>
            <div style="font-size: 13px; color: #6B7280;">Manage StockForge team members, role assignments, and account statuses.</div>
        </div>
        <div style="display: flex; gap: 10px; align-items: center;">
            <a href="<%= ResolveUrl("~/Users/RolesPermissions.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                <i class="bi bi-shield-check"></i>
                <span>Roles & Permissions</span>
            </a>
            <a href="<%= ResolveUrl("~/Users/AddUser.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                <i class="bi bi-plus-lg"></i>
                <span>Add User</span>
            </a>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <!-- 4 Metric Stat Cards Grid -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 20px;">
        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TOTAL USERS</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litTotalUsers" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-people" style="font-size: 20px; color: #15803D;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">ACTIVE USERS</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litActiveUsers" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-check2-circle" style="font-size: 20px; color: #15803D;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">INACTIVE USERS</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litInactiveUsers" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #FEE2E2; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-x-circle" style="font-size: 20px; color: #DC2626;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">ADMINISTRATORS</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litAdminUsers" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EFF6FF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-shield-lock" style="font-size: 20px; color: #2563EB;"></i>
            </div>
        </div>
    </div>

    <!-- Users Table Card -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 24px;">
        <!-- Filter Toolbar -->
        <div style="padding: 14px 20px; border-bottom: 1px solid #E5E7EB; display: flex; align-items: center; gap: 12px; flex-wrap: wrap; background: #FFFFFF;">
            <div style="position: relative; flex: 1; min-width: 260px;">
                <i class="bi bi-search" style="position: absolute; left: 12px; top: 50%; transform: translateY(-50%); color: #9CA3AF; font-size: 13.5px;"></i>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search name, email, phone or role..."
                    style="width: 100%; height: 38px; padding: 6px 12px 6px 36px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; outline: none; box-sizing: border-box;" />
            </div>

            <asp:DropDownList ID="ddlRoleFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
            </asp:DropDownList>

            <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
                <asp:ListItem Value="">All Status</asp:ListItem>
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
                <asp:ListItem Value="name_asc">Name A-Z</asp:ListItem>
                <asp:ListItem Value="name_desc">Name Z-A</asp:ListItem>
                <asp:ListItem Value="recent">Recently Added</asp:ListItem>
                <asp:ListItem Value="login_desc">Last Login</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnApplyFilters" runat="server" Text="Apply" OnClick="btnApplyFilters_Click"
                style="height: 38px; padding: 0 16px; background: #006C44; color: #FFFFFF; border: none; border-radius: 6px; font-size: 13px; font-weight: 600; cursor: pointer;" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Clear" OnClick="btnClearFilters_Click" CausesValidation="false"
                style="height: 38px; padding: 0 14px; background: #FFFFFF; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; cursor: pointer;" />
        </div>

        <!-- Table -->
        <div style="overflow-x: auto;">
            <table style="width: 100%; border-collapse: collapse; font-size: 13px;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB;">
                        <th style="padding: 12px 20px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left; width: 28%;">User</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left; width: 18%;">Role</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left; width: 18%;">Phone</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left; width: 16%;">Last Active</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: center; width: 10%;">Status</th>
                        <th style="padding: 12px 20px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: right; width: 10%;">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6; transition: background 0.15s ease;">
                                <td style="padding: 14px 20px;">
                                    <div style="display: flex; align-items: center; gap: 12px;">
                                        <div style="width: 36px; height: 36px; border-radius: 50%; background: #006C44; color: #FFFFFF; font-size: 12px; font-weight: 700; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                                            <%# GetInitials(Convert.ToString(Eval("FullName"))) %>
                                        </div>
                                        <div>
                                            <a href='<%# ResolveUrl("~/Users/UserDetails.aspx?id=" + Eval("UserId")) %>' style="font-weight: 600; color: #111827; text-decoration: none;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %>
                                            </a>
                                            <div style="font-size: 12px; color: #6B7280; margin-top: 1px;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %>
                                            </div>
                                        </div>
                                    </div>
                                </td>
                                <td style="padding: 14px 18px;">
                                    <span style="display: inline-block; padding: 2px 10px; background: #F3F4F6; border: 1px solid #E5E7EB; border-radius: 9999px; font-size: 11.5px; font-weight: 600; color: #374151;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("RoleName"))) %>
                                    </span>
                                </td>
                                <td style="padding: 14px 18px; font-weight: 500; color: #111827;">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("Phone") ?? "-")) %>
                                </td>
                                <td style="padding: 14px 18px; color: #4B5563;">
                                    <%# FormatLastLogin(Eval("LastLoginAt")) %>
                                </td>
                                <td style="padding: 14px 18px; text-align: center;">
                                    <span style='<%# Convert.ToBoolean(Eval("IsActive")) ? "display:inline-block;padding:2px 8px;background:#EAF8EF;border-radius:4px;font-size:11px;font-weight:600;color:#15803D;" : "display:inline-block;padding:2px 8px;background:#FEE2E2;border-radius:4px;font-size:11px;font-weight:600;color:#DC2626;" %>'>
                                        <%# Convert.ToBoolean(Eval("IsActive")) ? "ACTIVE" : "INACTIVE" %>
                                    </span>
                                </td>
                                <td style="padding: 14px 20px; text-align: right; white-space: nowrap;">
                                    <div style="display: inline-flex; align-items: center; gap: 8px;">
                                        <a href='<%# ResolveUrl("~/Users/UserDetails.aspx?id=" + Eval("UserId")) %>' title="View User"
                                            style="color: #4B5563; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                            <i class="bi bi-eye"></i>
                                        </a>
                                        <a href='<%# ResolveUrl("~/Users/EditUser.aspx?id=" + Eval("UserId")) %>' title="Edit User"
                                            style="color: #4B5563; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                            <i class="bi bi-pencil"></i>
                                        </a>
                                        <asp:LinkButton ID="btnToggleStatus" runat="server"
                                            CommandName="ToggleActive"
                                            CommandArgument='<%# Eval("UserId") %>'
                                            CausesValidation="false"
                                            ToolTip='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate User" : "Activate User" %>'
                                            style='<%# Convert.ToBoolean(Eval("IsActive")) ? "color:#DC2626;padding:4px 6px;border-radius:4px;text-decoration:none;" : "color:#15803D;padding:4px 6px;border-radius:4px;text-decoration:none;" %>'>
                                            <i class='<%# Convert.ToBoolean(Eval("IsActive")) ? "bi bi-toggle-on" : "bi bi-toggle-off" %>' style="font-size: 16px;"></i>
                                        </asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <!-- Empty State -->
        <asp:Panel ID="pnlNoUsers" runat="server" Visible="false" style="padding: 48px 20px; text-align: center; color: #6B7280;">
            <i class="bi bi-people" style="font-size: 36px; color: #9CA3AF;"></i>
            <div style="font-size: 15px; font-weight: 600; color: #111827; margin-top: 8px;">No users found</div>
            <div style="font-size: 13px; margin-top: 4px;">Try adjusting your filter search criteria or add a new user.</div>
        </asp:Panel>

        <!-- Pagination Bar -->
        <div style="display: flex; justify-content: space-between; align-items: center; padding: 14px 20px; border-top: 1px solid #E5E7EB; background: #FFFFFF; font-size: 13px; color: #6B7280; flex-wrap: wrap; gap: 10px;">
            <div>
                Showing <strong><%= StartRowIndex %></strong> to <strong><%= EndRowIndex %></strong> of <strong><%= FilteredCount %></strong> users
            </div>
            <div style="display: flex; align-items: center; gap: 6px;">
                <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;">
                    <i class="bi bi-chevron-left"></i> Prev
                </asp:LinkButton>

                <asp:Repeater ID="rptPageNumbers" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnPage" runat="server" OnClick="PageNumber_Click" CausesValidation="false"
                            CommandArgument='<%# Container.DataItem %>'
                            Text='<%# Container.DataItem %>'
                            style='<%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "padding: 6px 12px; border: 1px solid #006C44; border-radius: 6px; color: #FFFFFF; background: #006C44; font-weight: 600; text-decoration: none; font-size: 12px;" : "padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;" %>' />
                    </ItemTemplate>
                </asp:Repeater>

                <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;">
                    Next <i class="bi bi-chevron-right"></i>
                </asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
