<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="NotificationPanel.ascx.cs" Inherits="Stock_Forgeeee.Controls.NotificationPanel" %>
<div class="notification-panel-overlay" id="notificationOverlay"></div>
<div class="notification-panel" id="notificationPanel">
    <div class="notification-header">
        <h5 class="m-0 font-weight-bold">Notifications</h5>
        <button type="button" class="btn-close-panel" id="btnCloseNotification"><i class="bi bi-x-lg"></i></button>
    </div>
    <div class="notification-body">
        <asp:Repeater ID="rptNotifications" runat="server">
            <ItemTemplate>
                <a href='<%# string.IsNullOrEmpty(Convert.ToString(Eval("ActionUrl"))) ? ResolveUrl("~/Notifications/Notifications.aspx") : ResolveUrl(Convert.ToString(Eval("ActionUrl"))) %>' class='notification-item <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "unread" %>' style="text-decoration: none; color: inherit;">
                    <div class='notif-icon <%# GetBadgeClass(Convert.ToString(Eval("Type"))) %>'>
                        <i class='bi <%# GetIconClass(Convert.ToString(Eval("Type"))) %>'></i>
                    </div>
                    <div class="notif-content">
                        <div class="notif-title"><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></div>
                        <div class="notif-desc"><%# Server.HtmlEncode(Convert.ToString(Eval("Message"))) %></div>
                        <div class="notif-time"><%# ((DateTime)Eval("CreatedAt")).ToString("dd MMM yyyy, hh:mm tt") %></div>
                    </div>
                </a>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel ID="pnlEmptyNotifications" runat="server" Visible="false" style="padding: 20px; text-align: center; color: #6B7280; font-size: 13px;">
            No notifications available.
        </asp:Panel>
    </div>
    <div class="notification-footer">
        <a href="<%= ResolveUrl("~/Notifications/Notifications.aspx") %>" class="btn-link">View All Notifications</a>
    </div>
</div>
