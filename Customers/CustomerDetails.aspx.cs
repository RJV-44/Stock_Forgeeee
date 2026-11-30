using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Customers
{
    public partial class CustomerDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlCustomerBody;

        protected Literal litBreadcrumbName;
        protected Literal litCustomerName;
        protected Literal litCustomerCode;
        protected Literal litStatusBadge;
        protected LinkButton btnToggleStatus;

        protected Literal litSubCustomer;
        protected Literal litSubType;
        protected Literal litSubPhone;
        protected Literal litSubEmail;

        protected Literal litTotalSalesCount;
        protected Literal litTotalSpent;
        protected Literal litOutstanding;

        protected Literal litInfoPhone;
        protected Literal litInfoEmail;
        protected Literal litInfoCompany;
        protected Literal litInfoGstin;
        protected Literal litInfoPaymentTerms;
        protected Literal litInfoAddress;

        protected Repeater rptRecentSales;
        protected Panel pnlNoSales;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string EditCustomerUrl { get; private set; } = "#";
        protected string NewSaleUrl { get; private set; } = "#";
        protected string ViewAllSalesUrl { get; private set; } = "#";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadCustomerDetails();
            }
        }

        private void LoadCustomerDetails()
        {
            int? customerId = ViewState["CustomerId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!customerId.HasValue)
            {
                if (pnlCustomerBody != null) pnlCustomerBody.Visible = false;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing customer identifier.");
                return;
            }

            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                var customerRepo = new CustomerRepository();
                Customer customer = customerRepo.GetById(customerId.Value);
                if (customer == null)
                {
                    if (pnlCustomerBody != null) pnlCustomerBody.Visible = false;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Customer record was not found.");
                    return;
                }

                ViewState["CustomerId"] = customer.CustomerId;
                if (pnlCustomerBody != null) pnlCustomerBody.Visible = true;

                EditCustomerUrl = ResolveUrl("~/Customers/EditCustomer.aspx?id=" + customer.CustomerId);
                NewSaleUrl = ResolveUrl("~/Sales/NewSale.aspx?customerId=" + customer.CustomerId);
                ViewAllSalesUrl = ResolveUrl("~/Sales/SalesList.aspx?customerId=" + customer.CustomerId);

                if (litBreadcrumbName != null) litBreadcrumbName.Text = Server.HtmlEncode(customer.CustomerName);
                if (litCustomerName != null) litCustomerName.Text = Server.HtmlEncode(customer.CustomerName);
                if (litCustomerCode != null) litCustomerCode.Text = Server.HtmlEncode(customer.CustomerCode ?? ("CUST-" + customer.CustomerId));

                if (litStatusBadge != null)
                {
                    litStatusBadge.Text = customer.IsActive
                        ? "<span style=\"display:inline-flex;align-items:center;gap:5px;padding:2px 10px;background:#EAF8EF;border:1px solid #BBF7D0;border-radius:9999px;font-size:11.5px;font-weight:600;color:#15803D;\"><span style=\"width:5px;height:5px;border-radius:50%;background:#15803D;\"></span>Active</span>"
                        : "<span style=\"display:inline-flex;align-items:center;gap:5px;padding:2px 10px;background:#FEE2E2;border:1px solid #FCA5A5;border-radius:9999px;font-size:11.5px;font-weight:600;color:#DC2626;\"><span style=\"width:5px;height:5px;border-radius:50%;background:#DC2626;\"></span>Inactive</span>";
                }

                if (btnToggleStatus != null)
                {
                    btnToggleStatus.Text = customer.IsActive ? "Deactivate Customer" : "Activate Customer";
                    btnToggleStatus.CssClass = customer.IsActive ? "btn-status-inactive" : "btn-status-active";
                }

                if (litSubCustomer != null) litSubCustomer.Text = Server.HtmlEncode(customer.CustomerName);
                if (litSubType != null) litSubType.Text = Server.HtmlEncode(customer.CustomerType ?? "Retail");
                if (litSubPhone != null) litSubPhone.Text = Server.HtmlEncode(customer.ContactPhone ?? "-");
                if (litSubEmail != null) litSubEmail.Text = Server.HtmlEncode(customer.Email ?? "-");

                CustomerFinancialSummary summary = customerRepo.GetCustomerFinancialSummary(customer.CustomerId);
                if (litTotalSalesCount != null) litTotalSalesCount.Text = summary.TotalSalesCount.ToString("N0");
                if (litTotalSpent != null) litTotalSpent.Text = FormatMoney(summary.TotalSpent);
                if (litOutstanding != null) litOutstanding.Text = FormatMoney(summary.OutstandingBalance);

                if (litInfoPhone != null) litInfoPhone.Text = Server.HtmlEncode(customer.ContactPhone ?? "-");
                if (litInfoEmail != null) litInfoEmail.Text = Server.HtmlEncode(customer.Email ?? "-");
                if (litInfoCompany != null) litInfoCompany.Text = Server.HtmlEncode(customer.CompanyName ?? "-");
                if (litInfoGstin != null) litInfoGstin.Text = Server.HtmlEncode(customer.Gstin ?? "-");
                if (litInfoPaymentTerms != null) litInfoPaymentTerms.Text = Server.HtmlEncode(customer.PaymentTerms ?? "30 Days");

                string fullAddress = string.Join(", ", new[] { customer.Address, customer.City, customer.State, customer.PostalCode, customer.Country });
                if (litInfoAddress != null) litInfoAddress.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(fullAddress) ? "-" : fullAddress);

                // Load recent sales
                var sales = new SaleRepository().GetByCustomerId(customer.CustomerId);
                if (rptRecentSales != null)
                {
                    rptRecentSales.DataSource = sales;
                    rptRecentSales.DataBind();
                }
                if (pnlNoSales != null) pnlNoSales.Visible = sales == null || sales.Count == 0;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnToggleStatus_Click(object sender, EventArgs e)
        {
            int? customerId = ViewState["CustomerId"] as int?;
            if (!customerId.HasValue) return;

            try
            {
                var repo = new CustomerRepository();
                Customer customer = repo.GetById(customerId.Value);
                if (customer != null)
                {
                    bool nextStatus = !customer.IsActive;
                    repo.SetActiveStatus(customer.CustomerId, nextStatus);
                    LoadCustomerDetails();
                    WebFormHelpers.ShowAlert(
                        pnlAlert,
                        lblAlertMessage,
                        customer.CustomerName + " is now " + (nextStatus ? "Active" : "Inactive") + ".",
                        true);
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
    }
}
