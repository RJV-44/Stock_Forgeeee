using System;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Controls
{
    public partial class Topbar : UserControl
    {
        protected int UnreadNotificationCount { get; private set; }
        protected string DisplayName
        {
            get { return Session["UserName"] as string ?? "Authenticated User"; }
        }

        protected string DisplayEmail
        {
            get { return Session["UserEmail"] as string ?? string.Empty; }
        }

        protected string DisplayInitials
        {
            get
            {
                string name = DisplayName.Trim();
                if (name.Length == 0)
                    return "SF";

                string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1)
                    return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
                return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
            }
        }

        protected bool CanManageUsers
        {
            get
            {
                return string.Equals(Session["UserRole"] as string, "System Admin",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int? userId = WebFormHelpers.GetCurrentUserId(Session);
                UnreadNotificationCount = new NotificationRepository().GetUnreadCount(userId);
            }
            catch (DataAccessException)
            {
                UnreadNotificationCount = 0;
            }
        }
    }
}
