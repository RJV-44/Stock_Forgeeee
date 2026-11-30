using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Suppliers
{
    public partial class SupplierDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlSupplierBody;
        protected Literal litBreadcrumbName;
        protected Literal litSupplierName;
        protected Literal litSupplierCode;
        protected Button btnToggleStatus;
        protected Literal litStatusText;
        protected Literal litCardName;
        protected Literal litContactPerson;
        protected Literal litPhone;
        protected Literal litEmail;
        protected Literal litSupplierType;
        protected Literal litGstin;
        protected Literal litPaymentTerms;
        protected Literal litCreditLimit;
        protected Literal litTotalPaid;
        protected Literal litFullAddress;

        protected Literal litProductsCount;
        protected Literal litOrdersCount;
        protected Literal litTotalPurchased;
        protected Literal litOutstandingPayable;

        protected Repeater rptPurchaseOrders;
        protected Panel pnlNoOrders;
        protected Repeater rptPayments;
        protected Panel pnlNoPayments;
        protected Repeater rptProducts;
        protected Panel pnlNoProducts;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string EditSupplierUrl { get; private set; } = "#";
        protected string NewPurchaseOrderUrl { get; private set; } = "#";
        protected string ViewAllOrdersUrl { get; private set; } = "#";
        protected string StatusBadgeStyle { get; private set; } = "background:#EAF8EF;border:1px solid #BBF7D0;color:#15803D;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSupplierDetails();
            }
        }

        private void LoadSupplierDetails()
        {
            int? supplierId = ViewState["SupplierId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!supplierId.HasValue)
            {
                pnlSupplierBody.Visible = false;
                btnToggleStatus.Visible = false;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing supplier identifier.");
                return;
            }

            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                var supplierRepo = new SupplierRepository();
                Supplier supplier = supplierRepo.GetById(supplierId.Value);
                if (supplier == null)
                {
                    pnlSupplierBody.Visible = false;
                    btnToggleStatus.Visible = false;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier record was not found.");
                    return;
                }

                ViewState["SupplierId"] = supplier.SupplierId;
                pnlSupplierBody.Visible = true;
                btnToggleStatus.Visible = true;

                EditSupplierUrl = ResolveUrl("~/Suppliers/EditSupplier.aspx?id=" + supplier.SupplierId);
                NewPurchaseOrderUrl = ResolveUrl("~/Purchases/EditPurchaseOrder.aspx?supplierId=" + supplier.SupplierId);
                ViewAllOrdersUrl = ResolveUrl("~/Purchases/MyPurchase.aspx?supplierId=" + supplier.SupplierId);

                litBreadcrumbName.Text = Server.HtmlEncode(supplier.SupplierName);
                litSupplierName.Text = Server.HtmlEncode(supplier.SupplierName);
                litSupplierCode.Text = Server.HtmlEncode(supplier.SupplierCode ?? ("SUP-" + supplier.SupplierId));
                litCardName.Text = Server.HtmlEncode(supplier.SupplierName);
                litContactPerson.Text = Server.HtmlEncode(supplier.ContactPerson ?? "-");
                litPhone.Text = Server.HtmlEncode(supplier.Phone ?? "-");
                litEmail.Text = Server.HtmlEncode(supplier.Email ?? "-");
                litSupplierType.Text = Server.HtmlEncode(supplier.SupplierType ?? "Distributor");
                litGstin.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(supplier.Gstin) ? "Not provided" : supplier.Gstin);
                litPaymentTerms.Text = Server.HtmlEncode(supplier.PaymentTerms ?? "Net 30");
                litCreditLimit.Text = supplier.CreditLimit.HasValue && supplier.CreditLimit.Value > 0m
                    ? FormatMoney(supplier.CreditLimit.Value)
                    : "No Limit";

                var addrParts = new List<string>();
                if (!string.IsNullOrWhiteSpace(supplier.Address)) addrParts.Add(Server.HtmlEncode(supplier.Address));
                string cityState = ((supplier.City ?? string.Empty) + ", " + (supplier.State ?? string.Empty)).Trim(',', ' ');
                if (!string.IsNullOrWhiteSpace(cityState)) addrParts.Add(Server.HtmlEncode(cityState));
                if (!string.IsNullOrWhiteSpace(supplier.PostalCode)) addrParts.Add("PIN: " + Server.HtmlEncode(supplier.PostalCode));
                litFullAddress.Text = addrParts.Count > 0 ? string.Join("<br />", addrParts) : "Address not provided.";

                litStatusText.Text = supplier.IsActive ? "Active" : "Inactive";
                StatusBadgeStyle = supplier.IsActive
                    ? "background:#EAF8EF;border:1px solid #BBF7D0;color:#15803D;"
                    : "background:#FEE2E2;border:1px solid #FCA5A5;color:#DC2626;";
                btnToggleStatus.Text = supplier.IsActive ? "Deactivate" : "Activate";

                SupplierPayableSummary payable = supplierRepo.GetPayableSummary(supplier.SupplierId) ?? new SupplierPayableSummary();
                litProductsCount.Text = payable.ProductsSuppliedCount.ToString("N0");
                litOrdersCount.Text = payable.PurchaseOrderCount.ToString("N0");
                litTotalPurchased.Text = FormatMoney(payable.TotalBilled);
                litTotalPaid.Text = FormatMoney(payable.TotalPaid);
                litOutstandingPayable.Text = FormatMoney(payable.OutstandingBalance);

                IList<Purchase> orders = new PurchaseRepository().GetBySupplierId(supplier.SupplierId);
                rptPurchaseOrders.DataSource = orders;
                rptPurchaseOrders.DataBind();
                pnlNoOrders.Visible = orders.Count == 0;

                IList<PurchasePayment> payments = new PurchasePaymentRepository().GetBySupplierId(supplier.SupplierId);
                rptPayments.DataSource = payments;
                rptPayments.DataBind();
                pnlNoPayments.Visible = payments.Count == 0;

                IList<Product> products = new ProductRepository().GetFiltered(supplierId: supplier.SupplierId);
                rptProducts.DataSource = products;
                rptProducts.DataBind();
                pnlNoProducts.Visible = products.Count == 0;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnToggleStatus_Click(object sender, EventArgs e)
        {
            int? supplierId = ViewState["SupplierId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!supplierId.HasValue) return;

            try
            {
                var repo = new SupplierRepository();
                Supplier supplier = repo.GetById(supplierId.Value);
                if (supplier == null) return;

                bool nextStatus = !supplier.IsActive;
                repo.SetActiveStatus(supplier.SupplierId, nextStatus);
                LoadSupplierDetails();
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    "Supplier status updated to " + (nextStatus ? "Active" : "Inactive") + ".",
                    true);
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
    }
}
