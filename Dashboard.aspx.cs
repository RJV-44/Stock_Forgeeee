using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee
{
    public partial class Dashboard : Page
    {
        protected Panel pnlDashboardAlert;
        protected Label lblDashboardAlert;
        protected Repeater rptLowStock;
        protected Panel pnlNoLowStock;
        protected Repeater rptRecentActivity;
        protected Panel pnlNoActivity;
        protected DashboardSummary Summary { get; private set; } = new DashboardSummary();
        protected string CurrencySymbol { get; private set; } = "₹";
        protected string UserGreeting { get; private set; } = "Welcome";
        protected bool CanViewPurchases { get; private set; }
        protected bool CanViewReports { get; private set; }
        protected bool ShowAccessDeniedBanner { get; private set; }
        protected IList<TrendPoint> ActivityTrend { get; private set; } = new List<TrendPoint>();

        protected void Page_Load(object sender, EventArgs e)
        {
            CanViewPurchases = ReportAccessGuard.HasPurchasesAccess(Session);
            CanViewReports = ReportAccessGuard.HasReportsAccess(Session);
            ShowAccessDeniedBanner = Request.QueryString["denied"] == "1";

            string userName = Session["UserName"] as string;
            UserGreeting = BuildGreeting(userName);

            if (!IsPostBack)
            {
                LoadDashboardData();
            }
            else
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                {
                    CurrencySymbol = settings.CurrencySymbol;
                }

                int? userId = WebFormHelpers.GetCurrentUserId(Session);
                var repo = new AnalyticsRepository();
                Summary = repo.GetDashboardSummary(userId);

                IList<DashboardLowStockItem> lowStock = repo.GetLowStockItems(6);
                if (rptLowStock != null)
                {
                    rptLowStock.DataSource = lowStock;
                    rptLowStock.DataBind();
                }
                if (pnlNoLowStock != null)
                {
                    pnlNoLowStock.Visible = lowStock.Count == 0;
                }

                IList<DashboardActivityItem> activities = repo.GetRecentActivity(CanViewPurchases, 6);
                if (rptRecentActivity != null)
                {
                    rptRecentActivity.DataSource = activities;
                    rptRecentActivity.DataBind();
                }
                if (pnlNoActivity != null)
                {
                    pnlNoActivity.Visible = activities.Count == 0;
                }

                // Load recent trend (purchases for managers/admins, sales for staff)
                if (CanViewPurchases)
                {
                    PurchaseReportResult purchaseStats = repo.GetPurchaseReport(
                        dateFrom: DateTime.Today.AddDays(-30),
                        dateTo: DateTime.Today);
                    ActivityTrend = purchaseStats.Trend;
                }
                else
                {
                    SalesReportResult salesStats = repo.GetSalesReport(
                        dateFrom: DateTime.Today.AddDays(-30),
                        dateTo: DateTime.Today);
                    ActivityTrend = salesStats.Trend;
                }
            }
            catch (DataAccessException ex)
            {
                AppLogger.LogError("Dashboard.LoadDashboardData", ex);
                WebFormHelpers.ShowAlert(pnlDashboardAlert, lblDashboardAlert, ex.UserMessage);
            }
        }

        protected string FormatCurrency(decimal amount)
        {
            return CurrencySymbol + amount.ToString("#,##0.00", new CultureInfo("en-IN"));
        }

        protected static string GetActivityIcon(string activityType)
        {
            if (string.Equals(activityType, "Sale", StringComparison.OrdinalIgnoreCase))
                return "bi-check-circle-fill";
            if (string.Equals(activityType, "Purchase", StringComparison.OrdinalIgnoreCase))
                return "bi-box-seam-fill";
            if (string.Equals(activityType, "Alert", StringComparison.OrdinalIgnoreCase))
                return "bi-exclamation-triangle-fill";
            return "bi-pencil-fill";
        }

        protected static string GetActivityColor(string activityType)
        {
            if (string.Equals(activityType, "Sale", StringComparison.OrdinalIgnoreCase))
                return "#10B981";
            if (string.Equals(activityType, "Purchase", StringComparison.OrdinalIgnoreCase))
                return "#3B82F6";
            if (string.Equals(activityType, "Alert", StringComparison.OrdinalIgnoreCase))
                return "#EF4444";
            return "#4B5563";
        }

        private static string BuildGreeting(string userName)
        {
            int hour = DateTime.Now.Hour;
            string prefix = hour < 12 ? "Good morning" : (hour < 17 ? "Good afternoon" : "Good evening");
            string name = string.IsNullOrWhiteSpace(userName) ? "User" : userName.Trim();
            return prefix + ", " + name;
        }
    }
}
