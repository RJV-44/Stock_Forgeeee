using System;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Enforces role and permission scope for Analytics, Reports, and Dashboard financial sections.
    /// </summary>
    public static class ReportAccessGuard
    {
        public static bool IsAdmin(string role)
        {
            return string.Equals(role, "System Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsManagerOrAdmin(string role)
        {
            return IsAdmin(role) ||
                   string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Store Manager", StringComparison.OrdinalIgnoreCase);
        }

        public static bool HasReportsAccess(HttpSessionState session)
        {
            if (session == null || session["IsAuthenticated"] as bool? != true)
                return false;

            string role = session["UserRole"] as string;
            if (string.IsNullOrWhiteSpace(role))
                return false;

            if (IsAdmin(role))
                return true;

            try
            {
                if (new RolePermissionRepository().HasPermission(role, "Reports.View"))
                    return true;
            }
            catch (DataAccessException)
            {
                // Fall back to role-tier policy if permissions table is unavailable.
            }

            return IsManagerOrAdmin(role);
        }

        public static bool HasPurchasesAccess(HttpSessionState session)
        {
            if (session == null || session["IsAuthenticated"] as bool? != true)
                return false;

            string role = session["UserRole"] as string;
            if (string.IsNullOrWhiteSpace(role))
                return false;

            if (IsManagerOrAdmin(role))
                return true;

            try
            {
                var repo = new RolePermissionRepository();
                return repo.HasPermission(role, "Purchases.Create") ||
                       repo.HasPermission(role, "Purchases.Receive");
            }
            catch (DataAccessException)
            {
                return false;
            }
        }

        public static bool EnsureReportsAccess(Page page)
        {
            if (page == null) return false;
            if (HasReportsAccess(page.Session)) return true;

            page.Response.Redirect("~/Dashboard.aspx?denied=1", false);
            if (HttpContext.Current != null && HttpContext.Current.ApplicationInstance != null)
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            return false;
        }
    }
}
