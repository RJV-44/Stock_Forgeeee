using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Reports
{
    public partial class InventoryReport : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected DropDownList ddlCategory;
        protected DropDownList ddlSupplier;
        protected DropDownList ddlStatus;
        protected TextBox txtDateFrom;
        protected TextBox txtDateTo;
        protected Button btnExportCsv;
        protected Button btnClear;
        protected Button btnApply;
        protected Repeater rptInventoryRows;
        protected Panel pnlNoData;
        protected InventoryReportResult ReportData { get; private set; } = new InventoryReportResult();
        protected string CurrencySymbol { get; private set; } = "₹";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!ReportAccessGuard.EnsureReportsAccess(this))
                return;

            if (!IsPostBack)
            {
                LoadFilters();
                BindReport();
            }
        }

        private void LoadFilters()
        {
            try
            {
                ddlCategory.Items.Clear();
                ddlCategory.Items.Add(new ListItem("Category (All)", string.Empty));
                foreach (Category c in new CategoryRepository().GetAllActive())
                {
                    ddlCategory.Items.Add(new ListItem(c.CategoryName, c.CategoryId.ToString()));
                }

                ddlSupplier.Items.Clear();
                ddlSupplier.Items.Add(new ListItem("Supplier (All)", string.Empty));
                foreach (Supplier s in new SupplierRepository().GetAllActive())
                {
                    ddlSupplier.Items.Add(new ListItem(s.SupplierName, s.SupplierId.ToString()));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            BindReport();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCategory.SelectedIndex = 0;
            ddlSupplier.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtDateFrom.Text = string.Empty;
            txtDateTo.Text = string.Empty;
            BindReport();
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (!ReportAccessGuard.EnsureReportsAccess(this))
                return;

            InventoryReportResult data = QueryReport();
            if (data == null) return;

            var csvRows = new List<string[]>();
            foreach (InventoryReportRow row in data.Rows)
            {
                csvRows.Add(new[]
                {
                    row.ProductName,
                    row.Sku,
                    row.CategoryName,
                    row.SupplierName,
                    row.QuantityInStock.ToString(CultureInfo.InvariantCulture),
                    row.ReorderLevel.ToString(CultureInfo.InvariantCulture),
                    row.UnitCost.ToString("F2", CultureInfo.InvariantCulture),
                    row.StockValue.ToString("F2", CultureInfo.InvariantCulture),
                    row.StockStatus
                });
            }

            csvRows.Add(new[]
            {
                "TOTAL",
                "",
                "",
                "",
                data.TotalUnits.ToString(CultureInfo.InvariantCulture),
                "",
                "",
                data.TotalStockValue.ToString("F2", CultureInfo.InvariantCulture),
                ""
            });

            CsvExportHelper.WriteCsvDownload(
                Response,
                "inventory-report-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "Product", "SKU", "Category", "Supplier", "Stock", "Reorder Level", "Unit Cost", "Stock Value", "Status" },
                csvRows);
        }

        private void BindReport()
        {
            InventoryReportResult data = QueryReport();
            if (data == null) return;

            ReportData = data;
            rptInventoryRows.DataSource = data.Rows;
            rptInventoryRows.DataBind();
            pnlNoData.Visible = data.Rows.Count == 0;
        }

        private InventoryReportResult QueryReport()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                DateTime? dateFrom = ParseOptionalDate(txtDateFrom.Text);
                DateTime? dateTo = ParseOptionalDate(txtDateTo.Text);
                if (dateFrom.HasValue && dateTo.HasValue && dateFrom.Value > dateTo.Value)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Date From cannot be after Date To.");
                    return null;
                }

                int catId;
                int? categoryId = int.TryParse(ddlCategory.SelectedValue, out catId) ? catId : (int?)null;

                int supId;
                int? supplierId = int.TryParse(ddlSupplier.SelectedValue, out supId) ? supId : (int?)null;

                string status = string.IsNullOrEmpty(ddlStatus.SelectedValue) ? null : ddlStatus.SelectedValue;

                if (pnlAlert != null) pnlAlert.Visible = false;
                return new AnalyticsRepository().GetInventoryReport(categoryId, supplierId, status, dateFrom, dateTo);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
                return null;
            }
        }

        protected string FormatCurrency(decimal amount)
        {
            return CurrencySymbol + amount.ToString("#,##0.00", new CultureInfo("en-IN"));
        }

        protected static int GetStatusPercent(int count, int total)
        {
            if (total <= 0) return 0;
            return (int)Math.Round((decimal)count * 100m / total);
        }

        private static DateTime? ParseOptionalDate(string text)
        {
            DateTime dt;
            if (!string.IsNullOrWhiteSpace(text) && DateTime.TryParse(text.Trim(), out dt))
                return dt.Date;
            return null;
        }
    }
}
