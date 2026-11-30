using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Notifications
{
    public partial class Notifications : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;

        protected Literal litNotificationSummary;
        protected Button btnMarkAllRead;

        protected LinkButton btnFilterAll;
        protected LinkButton btnFilterUnread;
        protected LinkButton btnFilterRead;

        protected DropDownList ddlTypeFilter;
        protected Button btnClearFilters;

        protected Repeater rptNotifications;
        protected Panel pnlNoNotifications;

        protected string CurrentFilter
        {
            get
            {
                object val = ViewState["CurrentFilter"];
                return val is string ? (string)val : "all";
            }
            set { ViewState["CurrentFilter"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                CurrentFilter = "all";
                BindNotifications();
            }
        }

        protected void FilterStatus_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            if (btn != null && !string.IsNullOrWhiteSpace(btn.CommandArgument))
            {
                CurrentFilter = btn.CommandArgument.ToLowerInvariant();
                BindNotifications();
            }
        }

        protected void ddlTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindNotifications();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            CurrentFilter = "all";
            if (ddlTypeFilter != null) ddlTypeFilter.SelectedIndex = 0;
            BindNotifications();
        }

        protected void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            try
            {
                int? currentUserId = Session["UserId"] as int?;
                int count = new NotificationRepository().MarkAllAsRead(currentUserId);
                BindNotifications();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Marked " + count + " notification(s) as read.", isSuccess: true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "MarkAsRead", StringComparison.OrdinalIgnoreCase))
                return;

            if (int.TryParse(Convert.ToString(e.CommandArgument), out int notificationId) && notificationId > 0)
            {
                try
                {
                    int? currentUserId = Session["UserId"] as int?;
                    new NotificationRepository().MarkAsRead(notificationId, currentUserId);
                    BindNotifications();
                }
                catch (DataAccessException ex)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
                }
            }
        }

        private void BindNotifications()
        {
            try
            {
                int? currentUserId = Session["UserId"] as int?;
                var repo = new NotificationRepository();

                int unreadCount = repo.GetUnreadCount(currentUserId);
                var allNotifications = repo.GetForUser(currentUserId, false, 100);

                if (litNotificationSummary != null)
                {
                    litNotificationSummary.Text = allNotifications.Count + " Notifications, <strong style=\"color:#111827;\">" + unreadCount + " Unread</strong>";
                }

                // Filter by read / unread status
                var filtered = new List<Notification>();
                string typeFilter = ddlTypeFilter != null && !string.IsNullOrWhiteSpace(ddlTypeFilter.SelectedValue)
                    ? ddlTypeFilter.SelectedValue
                    : "";

                foreach (var n in allNotifications)
                {
                    if (CurrentFilter == "unread" && n.IsRead) continue;
                    if (CurrentFilter == "read" && !n.IsRead) continue;

                    if (!string.IsNullOrWhiteSpace(typeFilter) &&
                        !string.Equals(n.Type, typeFilter, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    filtered.Add(n);
                }

                // Update filter buttons appearance
                UpdateFilterButtons();

                if (rptNotifications != null)
                {
                    rptNotifications.DataSource = filtered;
                    rptNotifications.DataBind();
                }
                if (pnlNoNotifications != null) pnlNoNotifications.Visible = filtered.Count == 0;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void UpdateFilterButtons()
        {
            SetBtnStyle(btnFilterAll, CurrentFilter == "all");
            SetBtnStyle(btnFilterUnread, CurrentFilter == "unread");
            SetBtnStyle(btnFilterRead, CurrentFilter == "read");
        }

        private void SetBtnStyle(LinkButton btn, bool isActive)
        {
            if (btn == null) return;
            btn.Style["background"] = isActive ? "#006C44" : "#FFFFFF";
            btn.Style["color"] = isActive ? "#FFFFFF" : "#4B5563";
            btn.Style["font-weight"] = isActive ? "600" : "500";
        }

        protected string GetTypeIcon(string type)
        {
            switch ((type ?? string.Empty).ToLowerInvariant())
            {
                case "low stock":
                case "out of stock":
                    return "bi bi-exclamation-triangle-fill";
                case "purchase":
                    return "bi bi-box-arrow-in-down";
                case "sales":
                    return "bi bi-cart-check-fill";
                default:
                    return "bi bi-bell-fill";
            }
        }

        protected string GetTypeIconBg(string type)
        {
            switch ((type ?? string.Empty).ToLowerInvariant())
            {
                case "low stock":
                case "out of stock":
                    return "background:#FEE2E2;color:#DC2626;";
                case "purchase":
                    return "background:#EFF6FF;color:#2563EB;";
                case "sales":
                    return "background:#EAF8EF;color:#15803D;";
                default:
                    return "background:#F3F4F6;color:#6B7280;";
            }
        }

        protected string FormatTimeAgo(DateTime dt)
        {
            TimeSpan span = DateTime.Now - dt;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return (int)span.TotalMinutes + " minutes ago";
            if (span.TotalHours < 24) return (int)span.TotalHours + " hours ago";
            if (span.TotalDays < 7) return (int)span.TotalDays + " days ago";
            return dt.ToString("dd MMM yyyy");
        }
    }
}
