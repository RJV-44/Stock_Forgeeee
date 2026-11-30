<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="Stock_Forgeeee.Notifications.Notifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">Notifications</span>
    </div>

    <!-- Page Header -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Notifications</h1>
            <div style="font-size: 13px; color: #6B7280;">Stay updated with inventory reorders, sales activities, and purchase shipments.</div>
        </div>
        <div style="display: flex; align-items: center; gap: 14px;">
            <span style="font-size: 13px; color: #6B7280;">
                <asp:Literal ID="litNotificationSummary" runat="server" Text="0 Notifications" />
            </span>
            <asp:Button ID="btnMarkAllRead" runat="server" Text="Mark All as Read" OnClick="btnMarkAllRead_Click" CausesValidation="false"
                style="padding: 7px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; cursor: pointer;" />
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <!-- Filter Bar -->
    <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 16px; flex-wrap: wrap; gap: 12px;">
        <div style="display: flex; align-items: center; gap: 16px; flex-wrap: wrap;">
            <!-- Status Buttons (All / Unread / Read) -->
            <div style="display: inline-flex; border: 1px solid #D1D5DB; border-radius: 6px; overflow: hidden; background: #FFFFFF;">
                <asp:LinkButton ID="btnFilterAll" runat="server" CommandArgument="all" OnClick="FilterStatus_Click" CausesValidation="false"
                    style="border: none; padding: 6px 16px; font-size: 13px; cursor: pointer; text-decoration: none;">All</asp:LinkButton>
                <asp:LinkButton ID="btnFilterUnread" runat="server" CommandArgument="unread" OnClick="FilterStatus_Click" CausesValidation="false"
                    style="border: none; border-left: 1px solid #E5E7EB; padding: 6px 16px; font-size: 13px; cursor: pointer; text-decoration: none;">Unread</asp:LinkButton>
                <asp:LinkButton ID="btnFilterRead" runat="server" CommandArgument="read" OnClick="FilterStatus_Click" CausesValidation="false"
                    style="border: none; border-left: 1px solid #E5E7EB; padding: 6px 16px; font-size: 13px; cursor: pointer; text-decoration: none;">Read</asp:LinkButton>
            </div>

            <!-- Type Filter Dropdown -->
            <div style="display: flex; align-items: center; gap: 8px;">
                <span style="font-size: 12px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Type:</span>
                <asp:DropDownList ID="ddlTypeFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTypeFilter_SelectedIndexChanged"
                    style="height: 34px; padding: 4px 12px; font-size: 12.5px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151;">
                    <asp:ListItem Value="">All Types</asp:ListItem>
                    <asp:ListItem Value="Low Stock">Low Stock</asp:ListItem>
                    <asp:ListItem Value="Purchase">Purchase</asp:ListItem>
                    <asp:ListItem Value="Sales">Sales</asp:ListItem>
                    <asp:ListItem Value="System">System</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" OnClick="btnClearFilters_Click" CausesValidation="false"
            style="border: none; background: transparent; color: #6B7280; font-size: 13px; cursor: pointer;" />
    </div>

    <!-- Notifications List Card -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 24px;">
        <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
            <ItemTemplate>
                <div style='<%# "padding: 16px 20px; border-bottom: 1px solid #E5E7EB; display: flex; align-items: flex-start; gap: 16px; transition: background 0.15s ease;" + (Convert.ToBoolean(Eval("IsRead")) ? "background:#FFFFFF;" : "background:#F9FBFA;border-left:4px solid #006C44;") %>'>
                    <!-- Icon -->
                    <div style='<%# "width: 40px; height: 40px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 18px; flex-shrink: 0;" + GetTypeIconBg(Convert.ToString(Eval("Type"))) %>'>
                        <i class='<%# GetTypeIcon(Convert.ToString(Eval("Type"))) %>'></i>
                    </div>

                    <!-- Content -->
                    <div style="flex: 1;">
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 4px;">
                            <div style="font-size: 14.5px; font-weight: 700; color: #111827;">
                                <%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %>
                                <%# !Convert.ToBoolean(Eval("IsRead")) ? "<span style=\"display:inline-block;width:7px;height:7px;border-radius:50%;background:#006C44;margin-left:6px;\"></span>" : "" %>
                            </div>
                            <div style="font-size: 12px; color: #6B7280;">
                                <%# FormatTimeAgo(Convert.ToDateTime(Eval("CreatedAt"))) %>
                            </div>
                        </div>

                        <div style="font-size: 13px; color: #4B5563; margin-bottom: 8px; line-height: 1.5;">
                            <%# Server.HtmlEncode(Convert.ToString(Eval("Message"))) %>
                        </div>

                        <div style="display: flex; align-items: center; gap: 16px;">
                            <%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("ActionUrl"))) ? "<a href=\"" + ResolveUrl(Convert.ToString(Eval("ActionUrl"))) + "\" style=\"color:#006C44;font-size:12.5px;font-weight:600;text-decoration:none;\">View Details <i class=\"bi bi-arrow-right\"></i></a>" : "" %>

                            <asp:LinkButton ID="btnMarkSingleRead" runat="server"
                                Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>'
                                CommandName="MarkAsRead"
                                CommandArgument='<%# Eval("NotificationId") %>'
                                CausesValidation="false"
                                style="color: #6B7280; font-size: 12px; text-decoration: underline; border: none; background: transparent; cursor: pointer;">
                                Mark as read
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- Empty State -->
        <asp:Panel ID="pnlNoNotifications" runat="server" Visible="false" style="padding: 48px 20px; text-align: center; color: #6B7280;">
            <i class="bi bi-bell" style="font-size: 36px; color: #9CA3AF;"></i>
            <div style="font-size: 15px; font-weight: 600; color: #111827; margin-top: 8px;">No notifications found</div>
            <div style="font-size: 13px; margin-top: 4px;">You are completely caught up! New alerts will appear here as they occur.</div>
        </asp:Panel>
    </div>
</asp:Content>
