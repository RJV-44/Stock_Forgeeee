using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Reports
{
    public partial class ReportsDashboard : Page
    {
        protected DropDownList ddlPeriod;
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected string CurrencySymbol { get; private set; } = "₹";
        protected decimal PeriodSalesTotal { get; private set; }
        protected decimal PeriodPurchasesTotal { get; private set; }
        protected decimal StockValueTotal { get; private set; }
        protected int LowStockCount { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!ReportAccessGuard.EnsureReportsAccess(this))
                return;

            if (!IsPostBack)
            {
                LoadSummary();
            }
        }

        protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSummary();
        }

        private void LoadSummary()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                DateTime? dateFrom;
                DateTime? dateTo;
                ResolvePeriodRange(ddlPeriod != null ? ddlPeriod.SelectedValue : "month", out dateFrom, out dateTo);

                var repo = new AnalyticsRepository();
                SalesReportResult sales = repo.GetSalesReport(dateFrom: dateFrom, dateTo: dateTo);
                PurchaseReportResult purchases = repo.GetPurchaseReport(dateFrom: dateFrom, dateTo: dateTo);
                InventoryReportResult inventory = repo.GetInventoryReport();

                PeriodSalesTotal = sales.TotalSales;
                PeriodPurchasesTotal = purchases.TotalPurchases;
                StockValueTotal = inventory.TotalStockValue;
                LowStockCount = inventory.LowStockCount + inventory.OutOfStockCount;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected string FormatCurrency(decimal amount)
        {
            return CurrencySymbol + amount.ToString("#,##0.00", new CultureInfo("en-IN"));
        }

        private static void ResolvePeriodRange(string period, out DateTime? from, out DateTime? to)
        {
            DateTime today = DateTime.Today;
            switch ((period ?? "month").ToLowerInvariant())
            {
                case "today":
                    from = today;
                    to = today;
                    break;
                case "last_month":
                    DateTime firstThisMonth = new DateTime(today.Year, today.Month, 1);
                    from = firstThisMonth.AddMonths(-1);
                    to = firstThisMonth.AddDays(-1);
                    break;
                case "year":
                    from = new DateTime(today.Year, 1, 1);
                    to = today;
                    break;
                case "all":
                    from = null;
                    to = null;
                    break;
                default:
                    from = new DateTime(today.Year, today.Month, 1);
                    to = today;
                    break;
            }
        }
    }
}
