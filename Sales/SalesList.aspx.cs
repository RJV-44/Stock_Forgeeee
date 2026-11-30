using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Sales
{
    public partial class SalesList : Page
    {
        private const int DefaultPageSize = 10;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;

        protected Literal litTotalSales;
        protected Literal litTodaySales;
        protected Literal litPendingOrders;
        protected Literal litCompleted30d;

        protected TextBox txtSearch;
        protected DropDownList ddlStatus;
        protected DropDownList ddlDateRange;
        protected DropDownList ddlPayment;
        protected Button btnApplyFilters;
        protected Button btnClearFilters;
        protected Button btnExportCsv;

        protected Repeater rptSales;
        protected Panel pnlNoSales;
        protected LinkButton btnPrevPage;
        protected LinkButton btnNextPage;
        protected Repeater rptPageNumbers;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected int FilteredCount { get; private set; }
        protected int StartRowIndex { get; private set; }
        protected int EndRowIndex { get; private set; }
        protected int TotalPages { get; private set; }

        protected int CurrentPage
        {
            get
            {
                object val = ViewState["CurrentPage"];
                return val is int ? (int)val : 1;
            }
            set { ViewState["CurrentPage"] = value < 1 ? 1 : value; }
        }

        protected int? FilterCustomerId
        {
            get { return ViewState["CustomerId"] as int?; }
            set { ViewState["CustomerId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                FilterCustomerId = WebFormHelpers.GetQueryInt(Request, "customerId");
                CurrentPage = 1;
                BindSales();
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindSales();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindSales();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = string.Empty;
            if (ddlStatus != null) ddlStatus.SelectedIndex = 0;
            if (ddlDateRange != null) ddlDateRange.SelectedIndex = 0;
            if (ddlPayment != null) ddlPayment.SelectedIndex = 0;
            FilterCustomerId = null;
            CurrentPage = 1;
            BindSales();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                BindSales();
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                BindSales();
            }
        }

        protected void PageNumber_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            int targetPage;
            if (btn != null && int.TryParse(btn.CommandArgument, out targetPage))
            {
                CurrentPage = targetPage;
                BindSales();
            }
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            SalesSearchResult allFiltered = new SaleRepository().GetPagedSummaries(
                txtSearch != null ? txtSearch.Text.Trim() : null,
                ddlStatus != null && !string.IsNullOrWhiteSpace(ddlStatus.SelectedValue) ? ddlStatus.SelectedValue : null,
                ddlPayment != null && !string.IsNullOrWhiteSpace(ddlPayment.SelectedValue) ? ddlPayment.SelectedValue : null,
                ddlDateRange != null ? ddlDateRange.SelectedValue : "30",
                FilterCustomerId,
                1,
                5000);

            var csvRows = new List<string[]>();
            foreach (Sale s in allFiltered.Items)
            {
                csvRows.Add(new[]
                {
                    s.InvoiceNumber ?? string.Empty,
                    s.CustomerName ?? string.Empty,
                    s.SaleDate.ToString("yyyy-MM-dd HH:mm"),
                    s.ItemCount.ToString(CultureInfo.InvariantCulture),
                    s.TotalAmount.ToString("F2", CultureInfo.InvariantCulture),
                    s.PaidAmount.ToString("F2", CultureInfo.InvariantCulture),
                    s.PaymentMethod ?? string.Empty,
                    s.PaymentStatus ?? string.Empty,
                    s.OrderStatus ?? string.Empty
                });
            }

            CsvExportHelper.WriteCsvDownload(
                Response,
                "sales-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "Invoice Number", "Customer", "Sale Date", "Items", "Total Amount", "Paid Amount", "Payment Method", "Payment Status", "Order Status" },
                csvRows);
        }

        private void BindSales()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                string query = txtSearch != null ? txtSearch.Text.Trim() : null;
                string orderStatus = ddlStatus != null && !string.IsNullOrWhiteSpace(ddlStatus.SelectedValue)
                    ? ddlStatus.SelectedValue
                    : null;
                string paymentStatus = ddlPayment != null && !string.IsNullOrWhiteSpace(ddlPayment.SelectedValue)
                    ? ddlPayment.SelectedValue
                    : null;
                string dateRange = ddlDateRange != null ? ddlDateRange.SelectedValue : "30";

                var repo = new SaleRepository();
                SalesSearchResult result = repo.GetPagedSummaries(
                    query, orderStatus, paymentStatus, dateRange, FilterCustomerId, CurrentPage, DefaultPageSize);

                FilteredCount = result.FilteredCount;
                TotalPages = FilteredCount == 0
                    ? 1
                    : (int)Math.Ceiling(FilteredCount / (double)DefaultPageSize);

                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages;
                    result = repo.GetPagedSummaries(query, orderStatus, paymentStatus, dateRange, FilterCustomerId, CurrentPage, DefaultPageSize);
                }

                StartRowIndex = FilteredCount == 0 ? 0 : ((CurrentPage - 1) * DefaultPageSize) + 1;
                EndRowIndex = Math.Min(CurrentPage * DefaultPageSize, FilteredCount);

                if (litTotalSales != null) litTotalSales.Text = FormatMoney(result.TotalSalesRevenue);
                if (litTodaySales != null) litTodaySales.Text = FormatMoney(result.TodaySalesRevenue);
                if (litPendingOrders != null) litPendingOrders.Text = result.PendingOrdersCount.ToString("N0");
                if (litCompleted30d != null) litCompleted30d.Text = result.Completed30dCount.ToString("N0");

                if (rptSales != null)
                {
                    rptSales.DataSource = result.Items;
                    rptSales.DataBind();
                }
                if (pnlNoSales != null) pnlNoSales.Visible = result.Items.Count == 0;

                if (btnPrevPage != null) btnPrevPage.Enabled = CurrentPage > 1;
                if (btnNextPage != null) btnNextPage.Enabled = CurrentPage < TotalPages;

                var pages = new List<int>();
                for (int i = 1; i <= TotalPages; i++) pages.Add(i);
                if (rptPageNumbers != null)
                {
                    rptPageNumbers.DataSource = pages;
                    rptPageNumbers.DataBind();
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected string FormatMoney(object val)
        {
            decimal amount = val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            return CurrencySymbol + amount.ToString("N2", new CultureInfo("en-IN"));
        }

        protected string FormatDate(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            DateTime dt = Convert.ToDateTime(val);
            return dt == DateTime.MinValue ? "-" : dt.ToString("dd MMM yyyy");
        }

        protected string GetPaymentBadgeStyle(string paymentStatus)
        {
            switch ((paymentStatus ?? string.Empty).ToLowerInvariant())
            {
                case "paid":
                    return "background:#EAF8EF;color:#15803D;";
                case "partial":
                case "partially paid":
                    return "background:#FEF3C7;color:#B45309;";
                case "unpaid":
                    return "background:#FEE2E2;color:#DC2626;";
                default:
                    return "background:#F3F4F6;color:#4B5563;";
            }
        }

        protected string GetOrderStatusBadgeStyle(string status)
        {
            switch ((status ?? string.Empty).ToLowerInvariant())
            {
                case "completed":
                    return "background:#EAF8EF;color:#15803D;";
                case "pending":
                case "processing":
                    return "background:#FEF3C7;color:#B45309;";
                case "cancelled":
                case "refunded":
                    return "background:#FEE2E2;color:#DC2626;";
                default:
                    return "background:#F3F4F6;color:#4B5563;";
            }
        }
    }
}
