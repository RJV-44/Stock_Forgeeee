using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class MyPurchase : Page
    {
        private const int DefaultPageSize = 10;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litTotalPurchases;
        protected Literal litTotalValue;
        protected Literal litPendingPurchases;
        protected Literal litOutstandingPayable;

        protected TextBox txtSearch;
        protected DropDownList ddlSupplier;
        protected DropDownList ddlStatus;
        protected DropDownList ddlPaymentStatus;
        protected TextBox txtDateFrom;
        protected TextBox txtDateTo;
        protected Button btnApplyFilters;
        protected Button btnResetFilters;
        protected Button btnExportCsv;

        protected Repeater rptPurchases;
        protected Panel pnlNoPurchases;
        protected LinkButton btnPrevPage;
        protected LinkButton btnNextPage;
        protected Repeater rptPageNumbers;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected int TotalPurchasesCount { get; private set; }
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSuppliersDropdown();
                int? querySupplier = WebFormHelpers.GetQueryInt(Request, "supplierId");
                if (querySupplier.HasValue)
                    WebFormHelpers.SelectDropDownByValue(ddlSupplier, querySupplier.Value.ToString(CultureInfo.InvariantCulture));
                CurrentPage = 1;
                BindPurchases();
            }
        }

        private void LoadSuppliersDropdown()
        {
            try
            {
                ddlSupplier.Items.Clear();
                ddlSupplier.Items.Add(new ListItem("All Suppliers", string.Empty));
                foreach (Supplier s in new SupplierRepository().GetAll())
                {
                    ddlSupplier.Items.Add(new ListItem(s.SupplierName, s.SupplierId.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindPurchases();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindPurchases();
        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlSupplier.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlPaymentStatus.SelectedIndex = 0;
            txtDateFrom.Text = string.Empty;
            txtDateTo.Text = string.Empty;
            CurrentPage = 1;
            BindPurchases();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1) CurrentPage--;
            BindPurchases();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            BindPurchases();
        }

        protected void rptPageNumbers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int targetPage;
            if (e.CommandName == "Page" && int.TryParse(Convert.ToString(e.CommandArgument), out targetPage))
            {
                CurrentPage = targetPage;
                BindPurchases();
            }
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            string query, status, paymentStatus;
            int? supplierId;
            DateTime? fromDate, toDate;
            if (!TryReadFilters(out query, out supplierId, out status, out paymentStatus, out fromDate, out toDate))
                return;

            IList<Purchase> rows = new PurchaseRepository().GetFiltered(
                query, supplierId, status, paymentStatus, fromDate, toDate);

            var csvRows = new List<string[]>();
            foreach (Purchase p in rows)
            {
                csvRows.Add(new[]
                {
                    p.PurchaseOrderNumber,
                    p.SupplierName ?? string.Empty,
                    p.OrderDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    p.ItemCount.ToString(CultureInfo.InvariantCulture),
                    p.TotalAmount.ToString("F2", CultureInfo.InvariantCulture),
                    p.PaidAmount.ToString("F2", CultureInfo.InvariantCulture),
                    p.BalanceDue.ToString("F2", CultureInfo.InvariantCulture),
                    p.PaymentStatus ?? string.Empty,
                    p.Status ?? string.Empty
                });
            }

            CsvExportHelper.WriteCsvDownload(
                Response,
                "purchases-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "PO Number", "Supplier", "Order Date", "Line Items", "Total", "Paid", "Balance Due", "Payment Status", "PO Status" },
                csvRows);
        }

        private void BindPurchases()
        {
            string query, status, paymentStatus;
            int? supplierId;
            DateTime? fromDate, toDate;
            if (!TryReadFilters(out query, out supplierId, out status, out paymentStatus, out fromDate, out toDate))
                return;

            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                var repo = new PurchaseRepository();
                PurchaseSearchResult result = repo.GetFilteredPaged(
                    query, supplierId, status, paymentStatus, fromDate, toDate, CurrentPage, DefaultPageSize);

                TotalPurchasesCount = result.TotalCount;
                TotalPages = TotalPurchasesCount == 0
                    ? 1
                    : (int)Math.Ceiling(TotalPurchasesCount / (double)DefaultPageSize);

                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages;
                    result = repo.GetFilteredPaged(
                        query, supplierId, status, paymentStatus, fromDate, toDate, CurrentPage, DefaultPageSize);
                }

                StartRowIndex = TotalPurchasesCount == 0 ? 0 : ((CurrentPage - 1) * DefaultPageSize) + 1;
                EndRowIndex = Math.Min(CurrentPage * DefaultPageSize, TotalPurchasesCount);

                litTotalPurchases.Text = result.TotalCount.ToString("N0");
                litTotalValue.Text = FormatMoney(result.TotalValue);
                litPendingPurchases.Text = result.PendingCount.ToString("N0");
                litOutstandingPayable.Text = FormatMoney(result.TotalOutstandingPayable);

                rptPurchases.DataSource = result.Items;
                rptPurchases.DataBind();
                pnlNoPurchases.Visible = result.Items.Count == 0;

                btnPrevPage.Enabled = CurrentPage > 1;
                btnNextPage.Enabled = CurrentPage < TotalPages;

                var pages = new List<int>();
                for (int i = 1; i <= TotalPages; i++) pages.Add(i);
                rptPageNumbers.DataSource = pages;
                rptPageNumbers.DataBind();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private bool TryReadFilters(
            out string query,
            out int? supplierId,
            out string status,
            out string paymentStatus,
            out DateTime? fromDate,
            out DateTime? toDate)
        {
            query = txtSearch != null ? txtSearch.Text.Trim() : null;

            int parsedSupplier;
            supplierId = ddlSupplier != null && int.TryParse(ddlSupplier.SelectedValue, out parsedSupplier)
                ? parsedSupplier
                : (int?)null;

            status = ddlStatus != null && !string.IsNullOrWhiteSpace(ddlStatus.SelectedValue)
                ? ddlStatus.SelectedValue
                : null;

            paymentStatus = ddlPaymentStatus != null && !string.IsNullOrWhiteSpace(ddlPaymentStatus.SelectedValue)
                ? ddlPaymentStatus.SelectedValue
                : null;

            fromDate = null;
            if (txtDateFrom != null && !string.IsNullOrWhiteSpace(txtDateFrom.Text))
            {
                DateTime parsedFrom;
                if (!DateTime.TryParse(txtDateFrom.Text.Trim(), out parsedFrom))
                {
                    toDate = null;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid From Date filter.");
                    return false;
                }
                fromDate = parsedFrom;
            }

            toDate = null;
            if (txtDateTo != null && !string.IsNullOrWhiteSpace(txtDateTo.Text))
            {
                DateTime parsedTo;
                if (!DateTime.TryParse(txtDateTo.Text.Trim(), out parsedTo))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid To Date filter.");
                    return false;
                }
                toDate = parsedTo;
            }

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "From Date cannot be later than To Date.");
                return false;
            }

            return true;
        }

        protected string FormatMoney(object val)
        {
            decimal amount = val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            return CurrencySymbol + amount.ToString("N2", new CultureInfo("en-IN"));
        }

        protected bool CanReceive(string status)
        {
            return !string.Equals(status, "Received", StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(status, "Returned", StringComparison.OrdinalIgnoreCase);
        }

        protected static string GetPaymentPillClass(string status)
        {
            if (string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase)) return "sf-pill sf-pill-success";
            if (string.Equals(status, "Partially Paid", StringComparison.OrdinalIgnoreCase)) return "sf-pill sf-pill-warning";
            return "sf-pill sf-pill-danger";
        }

        protected static string GetOrderStatusPillClass(string status)
        {
            if (string.Equals(status, "Received", StringComparison.OrdinalIgnoreCase)) return "sf-pill sf-pill-success";
            if (string.Equals(status, "Partially Received", StringComparison.OrdinalIgnoreCase)) return "sf-pill sf-pill-warning";
            if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Returned", StringComparison.OrdinalIgnoreCase)) return "sf-pill sf-pill-danger";
            return "sf-pill sf-pill-info";
        }
    }
}
