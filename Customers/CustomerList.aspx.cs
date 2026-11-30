using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Customers
{
    public partial class CustomerList : Page
    {
        private const int DefaultPageSize = 10;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litTotalCustomers;
        protected Literal litActiveCustomers;
        protected Literal litInactiveCustomers;
        protected Literal litTotalSales;

        protected TextBox txtSearch;
        protected DropDownList ddlStatusFilter;
        protected DropDownList ddlCustomerType;
        protected DropDownList ddlSort;
        protected Button btnApplyFilters;
        protected Button btnClearFilters;
        protected Button btnExportCsv;

        protected Repeater rptCustomers;
        protected Panel pnlNoCustomers;
        protected Panel pnlPagination;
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
                BindCustomers();
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindCustomers();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindCustomers();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = string.Empty;
            if (ddlStatusFilter != null) ddlStatusFilter.SelectedIndex = 0;
            if (ddlCustomerType != null) ddlCustomerType.SelectedIndex = 0;
            if (ddlSort != null) ddlSort.SelectedIndex = 0;
            CurrentPage = 1;
            BindCustomers();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                BindCustomers();
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                BindCustomers();
            }
        }

        protected void rptPageNumbers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int targetPage;
            if (e.CommandName == "Page" && int.TryParse(Convert.ToString(e.CommandArgument), out targetPage))
            {
                CurrentPage = targetPage;
                BindCustomers();
            }
        }

        protected void PageNumber_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            int targetPage;
            if (btn != null && int.TryParse(btn.CommandArgument, out targetPage))
            {
                CurrentPage = targetPage;
                BindCustomers();
            }
        }

        protected void rptCustomers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "ToggleActive", StringComparison.OrdinalIgnoreCase))
                return;

            int customerId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out customerId) || customerId <= 0)
                return;

            try
            {
                var repo = new CustomerRepository();
                Customer customer = repo.GetById(customerId);
                if (customer == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Customer record was not found.");
                    return;
                }

                bool nextStatus = !customer.IsActive;
                repo.SetActiveStatus(customerId, nextStatus);
                BindCustomers();
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    customer.CustomerName + " is now " + (nextStatus ? "Active" : "Inactive") + ".",
                    true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            CustomerSearchResult allFiltered = new CustomerRepository().GetPagedSummaries(
                txtSearch != null ? txtSearch.Text.Trim() : null,
                ddlStatusFilter != null && !string.IsNullOrWhiteSpace(ddlStatusFilter.SelectedValue) ? ddlStatusFilter.SelectedValue : null,
                ddlCustomerType != null && !string.IsNullOrWhiteSpace(ddlCustomerType.SelectedValue) ? ddlCustomerType.SelectedValue : null,
                ddlSort != null ? ddlSort.SelectedValue : "recent",
                1,
                5000);

            var csvRows = new List<string[]>();
            foreach (Customer c in allFiltered.Items)
            {
                csvRows.Add(new[]
                {
                    c.CustomerCode ?? string.Empty,
                    c.CustomerName ?? string.Empty,
                    c.CompanyName ?? string.Empty,
                    c.CustomerType ?? string.Empty,
                    c.ContactPhone ?? string.Empty,
                    c.Email ?? string.Empty,
                    c.City ?? string.Empty,
                    c.TotalSalesCount.ToString(CultureInfo.InvariantCulture),
                    c.TotalSpent.ToString("F2", CultureInfo.InvariantCulture),
                    c.OutstandingBalance.ToString("F2", CultureInfo.InvariantCulture),
                    c.LastPurchaseDate.HasValue ? c.LastPurchaseDate.Value.ToString("dd MMM yyyy") : "-",
                    c.IsActive ? "Active" : "Inactive"
                });
            }

            CsvExportHelper.WriteCsvDownload(
                Response,
                "customers-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "Code", "Name", "Company", "Type", "Phone", "Email", "City", "Sales", "Total Spent", "Outstanding", "Last Purchase", "Status" },
                csvRows);
        }

        private void BindCustomers()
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
                string type = ddlCustomerType != null && !string.IsNullOrWhiteSpace(ddlCustomerType.SelectedValue)
                    ? ddlCustomerType.SelectedValue
                    : null;
                string sort = ddlSort != null ? ddlSort.SelectedValue : "recent";

                var repo = new CustomerRepository();
                CustomerSearchResult result = repo.GetPagedSummaries(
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

                if (litTotalCustomers != null) litTotalCustomers.Text = result.TotalCustomers.ToString("N0");
                if (litActiveCustomers != null) litActiveCustomers.Text = result.ActiveCustomers.ToString("N0");
                if (litInactiveCustomers != null) litInactiveCustomers.Text = result.InactiveCustomers.ToString("N0");
                if (litTotalSales != null) litTotalSales.Text = FormatMoney(result.TotalSalesRevenue);

                if (rptCustomers != null)
                {
                    rptCustomers.DataSource = result.Items;
                    rptCustomers.DataBind();
                }
                if (pnlNoCustomers != null) pnlNoCustomers.Visible = result.Items.Count == 0;
                if (pnlPagination != null) pnlPagination.Visible = FilteredCount > 0;

                if (btnPrevPage != null)
                {
                    btnPrevPage.Enabled = CurrentPage > 1;
                    btnPrevPage.Style["opacity"] = CurrentPage > 1 ? "1" : "0.45";
                    btnPrevPage.Style["cursor"] = CurrentPage > 1 ? "pointer" : "default";
                    btnPrevPage.Style["pointer-events"] = CurrentPage > 1 ? "auto" : "none";
                }
                if (btnNextPage != null)
                {
                    btnNextPage.Enabled = CurrentPage < TotalPages;
                    btnNextPage.Style["opacity"] = CurrentPage < TotalPages ? "1" : "0.45";
                    btnNextPage.Style["cursor"] = CurrentPage < TotalPages ? "pointer" : "default";
                    btnNextPage.Style["pointer-events"] = CurrentPage < TotalPages ? "auto" : "none";
                }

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
    }
}
