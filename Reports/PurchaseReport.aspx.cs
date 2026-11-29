using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Reports
{
    public partial class PurchaseReport : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected DropDownList ddlSupplier;
        protected DropDownList ddlProduct;
        protected DropDownList ddlStatus;
        protected TextBox txtDateFrom;
        protected TextBox txtDateTo;
        protected Button btnExportCsv;
        protected Button btnClear;
        protected Button btnApply;
        protected Repeater rptPurchaseRows;
        protected Panel pnlNoData;
        protected PurchaseReportResult ReportData { get; private set; } = new PurchaseReportResult();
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
                ddlSupplier.Items.Clear();
                ddlSupplier.Items.Add(new ListItem("Supplier (All)", string.Empty));
                foreach (Supplier s in new SupplierRepository().GetAllActive())
                {
                    ddlSupplier.Items.Add(new ListItem(s.SupplierName, s.SupplierId.ToString()));
                }

                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("Product (All)", string.Empty));
                foreach (Product p in new ProductRepository().GetAllActive())
                {
                    ddlProduct.Items.Add(new ListItem(p.ProductName, p.ProductId.ToString()));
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
            ddlSupplier.SelectedIndex = 0;
            ddlProduct.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtDateFrom.Text = string.Empty;
            txtDateTo.Text = string.Empty;
            BindReport();
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (!ReportAccessGuard.EnsureReportsAccess(this))
                return;

            PurchaseReportResult data = QueryReport();
            if (data == null) return;

            var csvRows = new List<string[]>();
            foreach (PurchaseReportRow row in data.Rows)
            {
                csvRows.Add(new[]
                {
                    row.PurchaseOrderNumber,
                    row.SupplierName,
                    row.OrderDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    row.ExpectedDeliveryDate.HasValue ? row.ExpectedDeliveryDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "",
                    row.ItemCount.ToString(CultureInfo.InvariantCulture),
                    row.TotalAmount.ToString("F2", CultureInfo.InvariantCulture),
                    row.Status,
                    row.PaymentStatus,
                    row.IsOverdue ? "Yes" : "No"
                });
            }

            csvRows.Add(new[]
            {
                "TOTAL",
                "",
                "",
                "",
                data.TotalOrders.ToString(CultureInfo.InvariantCulture) + " active orders",
                data.TotalPurchases.ToString("F2", CultureInfo.InvariantCulture),
                "",
                "",
                ""
            });

            CsvExportHelper.WriteCsvDownload(
                Response,
                "purchase-report-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "PO Number", "Supplier", "Order Date", "Expected Delivery", "Items", "Total", "Status", "Payment Status", "Overdue" },
                csvRows);
        }

        private void BindReport()
        {
            PurchaseReportResult data = QueryReport();
            if (data == null) return;

            ReportData = data;
            rptPurchaseRows.DataSource = data.Rows;
            rptPurchaseRows.DataBind();
            pnlNoData.Visible = data.Rows.Count == 0;
        }

        private PurchaseReportResult QueryReport()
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

                int supId;
                int? supplierId = int.TryParse(ddlSupplier.SelectedValue, out supId) ? supId : (int?)null;

                int prodId;
                int? productId = int.TryParse(ddlProduct.SelectedValue, out prodId) ? prodId : (int?)null;

                string status = string.IsNullOrEmpty(ddlStatus.SelectedValue) ? null : ddlStatus.SelectedValue;

                if (pnlAlert != null) pnlAlert.Visible = false;
                return new AnalyticsRepository().GetPurchaseReport(supplierId, productId, status, dateFrom, dateTo);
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

        private static DateTime? ParseOptionalDate(string text)
        {
            DateTime dt;
            if (!string.IsNullOrWhiteSpace(text) && DateTime.TryParse(text.Trim(), out dt))
                return dt.Date;
            return null;
        }
    }
}
