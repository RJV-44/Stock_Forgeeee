using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Suppliers
{
    public partial class SupplierList : Page
    {
        private const int DefaultPageSize = 10;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litTotalSuppliers;
        protected Literal litActiveSuppliers;
        protected Literal litInactiveSuppliers;
        protected Literal litTotalPayable;

        protected TextBox txtSearch;
        protected DropDownList ddlStatusFilter;
        protected DropDownList ddlTypeFilter;
        protected DropDownList ddlSort;
        protected Button btnApplyFilters;
        protected Button btnClearFilters;
        protected Button btnExportCsv;

        protected Repeater rptSuppliers;
        protected Panel pnlNoSuppliers;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                CurrentPage = 1;
                BindSuppliers();
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindSuppliers();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindSuppliers();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            ddlTypeFilter.SelectedIndex = 0;
            ddlSort.SelectedIndex = 0;
            CurrentPage = 1;
            BindSuppliers();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1) CurrentPage--;
            BindSuppliers();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            BindSuppliers();
        }

        protected void rptPageNumbers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int targetPage;
            if (e.CommandName == "Page" && int.TryParse(Convert.ToString(e.CommandArgument), out targetPage))
            {
                CurrentPage = targetPage;
                BindSuppliers();
            }
        }

        protected void rptSuppliers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "ToggleActive", StringComparison.OrdinalIgnoreCase))
                return;

            int supplierId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out supplierId) || supplierId <= 0)
                return;

            try
            {
                var repo = new SupplierRepository();
                Supplier supplier = repo.GetById(supplierId);
                if (supplier == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier record was not found.");
                    return;
                }

                bool nextStatus = !supplier.IsActive;
                repo.SetActiveStatus(supplierId, nextStatus);
                BindSuppliers();
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    supplier.SupplierName + " is now " + (nextStatus ? "Active" : "Inactive") + ".",
                    true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            SupplierSearchResult allFiltered = new SupplierRepository().GetPagedSummaries(
                txtSearch.Text.Trim(),
                string.IsNullOrWhiteSpace(ddlStatusFilter.SelectedValue) ? null : ddlStatusFilter.SelectedValue,
                string.IsNullOrWhiteSpace(ddlTypeFilter.SelectedValue) ? null : ddlTypeFilter.SelectedValue,
                ddlSort.SelectedValue,
                1,
                5000);

            var csvRows = new List<string[]>();
            foreach (Supplier s in allFiltered.Items)
            {
                csvRows.Add(new[]
                {
                    s.SupplierCode ?? string.Empty,
                    s.SupplierName ?? string.Empty,
                    s.ContactPerson ?? string.Empty,
                    s.Phone ?? string.Empty,
                    s.Email ?? string.Empty,
                    s.SupplierType ?? string.Empty,
                    s.PaymentTerms ?? string.Empty,
                    s.ProductsSuppliedCount.ToString(CultureInfo.InvariantCulture),
                    s.PurchaseOrderCount.ToString(CultureInfo.InvariantCulture),
                    s.OutstandingPayable.ToString("F2", CultureInfo.InvariantCulture),
                    s.IsActive ? "Active" : "Inactive"
                });
            }

            CsvExportHelper.WriteCsvDownload(
                Response,
                "suppliers-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "Code", "Supplier", "Contact", "Phone", "Email", "Type", "Terms", "Products", "Orders", "Payable", "Status" },
                csvRows);
        }

        private void BindSuppliers()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                string query = txtSearch != null ? txtSearch.Text.Trim() : null;
                string status = ddlStatusFilter != null && !string.IsNullOrWhiteSpace(ddlStatusFilter.SelectedValue)
                    ? ddlStatusFilter.SelectedValue
                    : null;
                string type = ddlTypeFilter != null && !string.IsNullOrWhiteSpace(ddlTypeFilter.SelectedValue)
                    ? ddlTypeFilter.SelectedValue
                    : null;
                string sort = ddlSort != null ? ddlSort.SelectedValue : "name_asc";

                var repo = new SupplierRepository();
                SupplierSearchResult result = repo.GetPagedSummaries(
                    query, status, type, sort, CurrentPage, DefaultPageSize);

                FilteredCount = result.FilteredCount;
                TotalPages = FilteredCount == 0
                    ? 1
                    : (int)Math.Ceiling(FilteredCount / (double)DefaultPageSize);

                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages;
                    result = repo.GetPagedSummaries(query, status, type, sort, CurrentPage, DefaultPageSize);
                }

                StartRowIndex = FilteredCount == 0 ? 0 : ((CurrentPage - 1) * DefaultPageSize) + 1;
                EndRowIndex = Math.Min(CurrentPage * DefaultPageSize, FilteredCount);

                litTotalSuppliers.Text = result.TotalSuppliers.ToString("N0");
                litActiveSuppliers.Text = result.ActiveSuppliers.ToString("N0");
                litInactiveSuppliers.Text = result.InactiveSuppliers.ToString("N0");
                litTotalPayable.Text = FormatMoney(result.TotalOutstandingPayable);

                rptSuppliers.DataSource = result.Items;
                rptSuppliers.DataBind();
                pnlNoSuppliers.Visible = result.Items.Count == 0;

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

        protected string FormatMoney(object val)
        {
            decimal amount = val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            return CurrencySymbol + amount.ToString("N2", new CultureInfo("en-IN"));
        }

        protected static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "SP";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpperInvariant();
            return parts[0].Length >= 2 ? parts[0].Substring(0, 2).ToUpperInvariant() : parts[0].ToUpperInvariant();
        }
    }
}
