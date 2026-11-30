<%@ Page Title="User Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="Stock_Forgeeee.Users.UserDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Users/UserManagement.aspx") %>" style="color: #6B7280; text-decoration: none;">Users</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">
            <asp:Literal ID="litBreadcrumbName" runat="server" Text="User Details" />
        </span>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlUserBody" runat="server">
        <!-- Page Header -->
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0; display: flex; align-items: center; gap: 10px;">
                    <asp:Literal ID="litHeaderName" runat="server" />
                    <asp:Literal ID="litStatusBadge" runat="server" />
                </h1>
                <div style="font-size: 13px; color: #6B7280;">User account profile and activity tracking.</div>
            </div>
            <div style="display: flex; gap: 10px; align-items: center;">
                <a href="<%= EditUserUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                    <i class="bi bi-pencil"></i>
                    <span>Edit User</span>
                </a>
            </div>
        </div>

        <!-- 2 Column Layout -->
        <div style="display: grid; grid-template-columns: 320px 1fr; gap: 24px; align-items: start;">
            <!-- Left Column -->
            <div style="display: flex; flex-direction: column; gap: 20px;">
                <!-- Summary Box -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                    <div style="display: flex; align-items: center; gap: 14px;">
                        <div style="width: 48px; height: 48px; border-radius: 50%; font-size: 18px; font-weight: 700; background: #006C44; color: #FFFFFF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                            <asp:Literal ID="litAvatarInitials" runat="server" />
                        </div>
                        <div>
                            <div style="font-size: 15px; font-weight: 700; color: #111827;">
                                <asp:Literal ID="litCardFullName" runat="server" />
                            </div>
                            <div style="font-size: 12.5px; color: #6B7280;">
                                <asp:Literal ID="litCardEmail" runat="server" />
                            </div>
                            <div style="font-size: 12.5px; color: #6B7280;">
                                <asp:Literal ID="litCardPhone" runat="server" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Personal Information -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                    <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">
                        Profile Information
                    </div>

                    <div style="margin-bottom: 14px;">
                        <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Full Name</div>
                        <div style="font-size: 13.5px; color: #111827; font-weight: 500; margin-top: 2px;">
                            <asp:Literal ID="litInfoFullName" runat="server" />
                        </div>
                    </div>

                    <div style="margin-bottom: 14px;">
                        <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Email</div>
                        <div style="font-size: 13.5px; color: #111827; font-weight: 500; margin-top: 2px;">
                            <asp:Literal ID="litInfoEmail" runat="server" />
                        </div>
                    </div>

                    <div style="margin-bottom: 14px;">
                        <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Phone</div>
                        <div style="font-size: 13.5px; color: #111827; font-weight: 500; margin-top: 2px;">
                            <asp:Literal ID="litInfoPhone" runat="server" />
                        </div>
                    </div>

                    <div>
                        <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Notes</div>
                        <div style="font-size: 13px; color: #4B5563; margin-top: 2px; line-height: 1.5;">
                            <asp:Literal ID="litInfoNotes" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Right Column -->
            <div style="display: flex; flex-direction: column; gap: 20px;">
                <!-- Account Info & Assigned Permissions -->
                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px;">
                    <!-- Account Details -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">
                            Account Information
                        </div>
                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 14px;">
                            <div>
                                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Assigned Role</div>
                                <div style="font-size: 14px; font-weight: 600; color: #111827; margin-top: 2px;">
                                    <asp:Literal ID="litAccountRole" runat="server" />
                                </div>
                            </div>
                            <div>
                                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Status</div>
                                <div style="font-size: 14px; font-weight: 600; color: #111827; margin-top: 2px;">
                                    <asp:Literal ID="litAccountStatus" runat="server" />
                                </div>
                            </div>
                            <div>
                                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Joined Date</div>
                                <div style="font-size: 13px; color: #4B5563; margin-top: 2px;">
                                    <asp:Literal ID="litAccountCreated" runat="server" />
                                </div>
                            </div>
                            <div>
                                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Last Login</div>
                                <div style="font-size: 13px; color: #4B5563; margin-top: 2px;">
                                    <asp:Literal ID="litAccountLastLogin" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Role Permissions Summary -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;">
                            <div style="font-size: 14px; font-weight: 700; color: #111827;">Granted Permissions</div>
                            <a href="<%= ResolveUrl("~/Users/RolesPermissions.aspx") %>" style="font-size: 12.5px; color: #006C44; font-weight: 600; text-decoration: none;">Manage Matrix <i class="bi bi-arrow-right"></i></a>
                        </div>
                        <div style="display: flex; flex-wrap: wrap; gap: 6px; max-height: 120px; overflow-y: auto;">
                            <asp:Repeater ID="rptPermissions" runat="server">
                                <ItemTemplate>
                                    <span style="display: inline-block; padding: 3px 8px; background: #EAF8EF; border: 1px solid #BBF7D0; border-radius: 4px; font-size: 11px; font-weight: 600; color: #15803D;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ModuleName"))) %> : <%# Server.HtmlEncode(Convert.ToString(Eval("ActionName"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>

                <!-- Recent Login History -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden;">
                    <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; font-size: 14px; font-weight: 700; color: #111827;">
                        Recent Login History
                    </div>
                    <div style="overflow-x: auto;">
                        <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left;">
                            <thead>
                                <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB;">
                                    <th style="padding: 10px 16px; font-size: 11px; font-weight: 600; color: #4B5563;">Login Time</th>
                                    <th style="padding: 10px 16px; font-size: 11px; font-weight: 600; color: #4B5563;">IP Address</th>
                                    <th style="padding: 10px 16px; font-size: 11px; font-weight: 600; color: #4B5563; text-align: right;">Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptLoginHistory" runat="server">
                                    <ItemTemplate>
                                        <tr style="border-bottom: 1px solid #F3F4F6;">
                                            <td style="padding: 12px 16px; color: #111827;">
                                                <%# Convert.ToDateTime(Eval("LoginAt")).ToString("dd MMM yyyy, hh:mm tt") %>
                                            </td>
                                            <td style="padding: 12px 16px; color: #4B5563;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("IpAddress") ?? "127.0.0.1")) %>
                                            </td>
                                            <td style="padding: 12px 16px; text-align: right;">
                                                <span style='<%# string.Equals(Convert.ToString(Eval("Status")), "Success", StringComparison.OrdinalIgnoreCase) ? "color:#15803D;font-weight:600;" : "color:#DC2626;font-weight:600;" %>'>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                                </span>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                    <asp:Panel ID="pnlNoHistory" runat="server" Visible="false" style="padding: 24px; text-align: center; color: #6B7280; font-size: 13px;">
                        No recent login records found for this user account.
                    </asp:Panel>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
