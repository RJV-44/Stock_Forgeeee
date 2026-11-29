using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Controls
{
    public partial class NotificationPanel : UserControl
    {
        protected Repeater rptNotifications;
        protected Panel pnlEmptyNotifications;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNotifications();
            }
        }

        private void BindNotifications()
        {
            try
            {
                int? userId = WebFormHelpers.GetCurrentUserId(Session);
                IList<Notification> items = new NotificationRepository().GetForUser(userId, unreadOnly: false, top: 6);
                if (rptNotifications != null)
                {
                    rptNotifications.DataSource = items;
                    rptNotifications.DataBind();
                }
                if (pnlEmptyNotifications != null)
                {
                    pnlEmptyNotifications.Visible = items.Count == 0;
                }
            }
            catch (DataAccessException)
            {
                if (pnlEmptyNotifications != null)
                {
                    pnlEmptyNotifications.Visible = true;
                }
            }
        }

        protected static string GetIconClass(string type)
        {
            if (string.Equals(type, "Low Stock", StringComparison.OrdinalIgnoreCase))
                return "bi-exclamation-triangle";
            if (string.Equals(type, "Purchase", StringComparison.OrdinalIgnoreCase))
                return "bi-cart-check";
            if (string.Equals(type, "Sales", StringComparison.OrdinalIgnoreCase))
                return "bi-receipt";
            return "bi-bell";
        }

        protected static string GetBadgeClass(string type)
        {
            if (string.Equals(type, "Low Stock", StringComparison.OrdinalIgnoreCase))
                return "bg-warning-light text-warning";
            if (string.Equals(type, "Purchase", StringComparison.OrdinalIgnoreCase))
                return "bg-success-light text-success";
            return "bg-info-light text-info";
        }
    }
}
