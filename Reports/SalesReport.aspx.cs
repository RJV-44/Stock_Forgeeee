using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Reports
{
    public partial class SalesReport : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected DropDownList ddlCustomer;
        protected DropDownList ddlProduct;
        protected DropDownList ddlPaymentStatus;
        protected DropDownList ddlOrderStatus;
        protected TextBox txtDateFrom;
        protected TextBox txtDateTo;
        protected Button btnExportCsv;
        protected Button btnClear;
        protected Button btnApply;
        protected Repeater rptSalesRows;
        protected Panel pnlNoData;
        protected SalesReportResult ReportData { get; private set; } = new SalesReportResult();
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
                ddlCustomer.Items.Clear();
                ddlCustomer.Items.Add(new ListItem("Customer: All", string.Empty));
                foreach (Customer c in new CustomerRepository().GetAllActive())
                {
                    ddlCustomer.Items.Add(new ListItem(c.CustomerName, c.CustomerId.ToString()));
                }

                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("Product: All", string.Empty));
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
            ddlCustomer.SelectedIndex = 0;
            ddlProduct.SelectedIndex = 0;
            ddlPaymentStatus.SelectedIndex = 0;
            ddlOrderStatus.SelectedIndex = 0;
            txtDateFrom.Text = string.Empty;
            txtDateTo.Text = string.Empty;
            BindReport();
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (!ReportAccessGuard.EnsureReportsAccess(this))
                return;

            SalesReportResult data = QueryReport();
            if (data == null) return;

            var csvRows = new List<string[]>();
            foreach (SalesReportRow row in data.Rows)
            {
                csvRows.Add(new[]
                {
                    row.InvoiceNumber,
                    row.CustomerName,
                    row.SaleDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    row.ItemCount.ToString(CultureInfo.InvariantCulture),
                    row.TotalAmount.ToString("F2", CultureInfo.InvariantCulture),
                    row.PaidAmount.ToString("F2", CultureInfo.InvariantCulture),
                    row.BalanceDue.ToString("F2", CultureInfo.InvariantCulture),
                    row.PaymentStatus,
                    row.OrderStatus
                });
            }

            csvRows.Add(new[]
            {
                "TOTAL",
                "",
                "",
                data.TotalOrders.ToString(CultureInfo.InvariantCulture) + " active orders",
                data.TotalSales.ToString("F2", CultureInfo.InvariantCulture),
                "",
                data.OutstandingBalance.ToString("F2", CultureInfo.InvariantCulture),
                "",
                ""
            });

            CsvExportHelper.WriteCsvDownload(
                Response,
                "sales-report-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "Invoice No", "Customer", "Date", "Items", "Total", "Paid", "Balance Due", "Payment Status", "Order Status" },
                csvRows);
        }

        private void BindReport()
        {
            SalesReportResult data = QueryReport();
            if (data == null) return;

            ReportData = data;
            rptSalesRows.DataSource = data.Rows;
            rptSalesRows.DataBind();
            pnlNoData.Visible = data.Rows.Count == 0;
        }

        private SalesReportResult QueryReport()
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

                int custId;
                int? customerId = int.TryParse(ddlCustomer.SelectedValue, out custId) ? custId : (int?)null;

                int prodId;
                int? productId = int.TryParse(ddlProduct.SelectedValue, out prodId) ? prodId : (int?)null;

                string payStatus = string.IsNullOrEmpty(ddlPaymentStatus.SelectedValue) ? null : ddlPaymentStatus.SelectedValue;
                string orderStatus = string.IsNullOrEmpty(ddlOrderStatus.SelectedValue) ? null : ddlOrderStatus.SelectedValue;

                if (pnlAlert != null) pnlAlert.Visible = false;
                return new AnalyticsRepository().GetSalesReport(customerId, productId, payStatus, orderStatus, dateFrom, dateTo);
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
