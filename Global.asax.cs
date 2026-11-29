using System;
using System.Data.SqlClient;
using System.Web;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee
{
    public class Global : HttpApplication
    {
        private static readonly string[] PublicPaths =
        {
            "/landing.aspx", "/login.aspx", "/register.aspx", "/help.aspx",
            "/about.aspx", "/features.aspx", "/terms.aspx", "/privacy.aspx",
            "/default.aspx", "/account/login.aspx", "/account/register.aspx",
            "/account/forgotpassword.aspx", "/account/resetpassword.aspx",
            "/error/404.aspx", "/error/500.aspx"
        };

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            if (context == null)
                return;

            string path = context.Request.AppRelativeCurrentExecutionFilePath;
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
                return;

            path = path.Replace("~/", "/").ToLowerInvariant();

            bool publicPage = false;
            for (int i = 0; i < PublicPaths.Length; i++)
            {
                if (string.Equals(path, PublicPaths[i], StringComparison.OrdinalIgnoreCase))
                {
                    publicPage = true;
                    break;
                }
            }
            if (publicPage)
                return;

            bool authenticated = context.Session != null &&
                                 context.Session["IsAuthenticated"] as bool? == true &&
                                 context.Session["UserRole"] != null;

            if (!authenticated)
            {
                context.Response.Redirect(
                    context.Response.ApplyAppPathModifier("~/Account/Login.aspx") +
                    "?ReturnUrl=" + context.Server.UrlEncode(context.Request.RawUrl),
                    true);
                return;
            }

            string role = context.Session["UserRole"].ToString();
            if (IsAdmin(role))
                return;

            if (path.IndexOf("/users/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                context.Response.Redirect("~/Dashboard.aspx?denied=1", true);
                return;
            }

            if (path.IndexOf("/settings/", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !IsManager(role))
            {
                context.Response.Redirect("~/Dashboard.aspx?denied=1", true);
                return;
            }

            if (path.IndexOf("/purchases/", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !ReportAccessGuard.HasPurchasesAccess(context.Session))
            {
                context.Response.Redirect("~/Dashboard.aspx?denied=1", true);
                return;
            }

            if (path.IndexOf("/reports/", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !ReportAccessGuard.HasReportsAccess(context.Session))
            {
                context.Response.Redirect("~/Dashboard.aspx?denied=1", true);
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            if (context == null)
                return;

            Exception ex = context.Server.GetLastError();
            if (ex == null)
                return;

            Exception root = ex.GetBaseException();
            string url = context.Request != null ? context.Request.RawUrl : string.Empty;
            string errorId = AppLogger.LogError("Global.Application_Error", root, "Url=" + url);

            // Prevent unhandled database or server exceptions from leaking stack details to the browser.
            bool isDatabaseFailure = root is SqlException || root is DataAccessException;
            bool isAlreadyErrorPage = url.IndexOf("/Error/", StringComparison.OrdinalIgnoreCase) >= 0;

            if (!isAlreadyErrorPage && (isDatabaseFailure || !context.IsDebuggingEnabled))
            {
                context.Server.ClearError();
                context.Response.Redirect(
                    context.Response.ApplyAppPathModifier("~/Error/500.aspx") + "?ref=" + context.Server.UrlEncode(errorId),
                    false);
                context.ApplicationInstance.CompleteRequest();
            }
        }

        private static bool IsAdmin(string role)
        {
            return string.Equals(role, "System Admin", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsManager(string role)
        {
            return IsAdmin(role) ||
                   string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Store Manager", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsStaff(string role)
        {
            return string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase);
        }
    }
}
