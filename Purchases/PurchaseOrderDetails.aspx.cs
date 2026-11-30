using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class PurchaseOrderDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlDetailsBody;

        protected Literal litBreadcrumbPo;
        protected Literal litPoNumber;
        protected Literal litStatusPill;
        protected Literal litPaymentPill;
        protected Literal litSupplierSubtitle;

        protected Button btnApprovePo;
        protected Button btnCancelPo;

        protected Literal litOrderDate;
        protected Literal litExpectedDate;
        protected Literal litShippingMethod;
        protected Literal litCreatedBy;
        protected Literal litNotes;

        protected Literal litSupplierName;
        protected Literal litSupplierContact;
        protected Literal litSupplierPhone;
        protected Literal litSupplierEmail;

        protected Repeater rptOrderItems;
        protected Panel pnlNoItems;
        protected Repeater rptReceipts;
        protected Panel pnlNoReceipts;
        protected Repeater rptPayments;
        protected Panel pnlNoPayments;

        protected Literal litSubTotal;
        protected Literal litDiscount;
        protected Literal litTax;
        protected Literal litTotalAmount;
        protected Literal litPaidAmount;
        protected Literal litBalanceDue;

        protected Panel pnlRecordPayment;
        protected TextBox txtPaymentAmount;
        protected DropDownList ddlPaymentMethod;
        protected TextBox txtPaymentDate;
        protected TextBox txtPaymentRef;
        protected Button btnRecordPayment;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string EditUrl { get; private set; } = "#";
        protected string PrintUrl { get; private set; } = "#";
        protected string ReceiveUrl { get; private set; } = "#";
        protected string SupplierDetailsUrl { get; private set; } = "#";
        protected bool ShowEditLink { get; private set; }
        protected bool ShowReceiveLink { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                if (txtPaymentDate != null) txtPaymentDate.Text = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                LoadPurchaseOrder();
            }
        }

        private Purchase ResolvePurchase()
        {
            var repo = new PurchaseRepository();
            int? purchaseId = ViewState["PurchaseId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (purchaseId.HasValue)
                return repo.GetById(purchaseId.Value);

            string raw = Request.QueryString["id"];
            return !string.IsNullOrWhiteSpace(raw) ? repo.GetByPoNumber(raw) : null;
        }

        private void LoadPurchaseOrder()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                Purchase purchase = ResolvePurchase();
                if (purchase == null)
                {
                    pnlDetailsBody.Visible = false;
                    btnApprovePo.Visible = false;
                    btnCancelPo.Visible = false;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order was not found.");
                    return;
                }

                ViewState["PurchaseId"] = purchase.PurchaseId;
                pnlDetailsBody.Visible = true;

                EditUrl = ResolveUrl("~/Purchases/EditPurchaseOrder.aspx?id=" + purchase.PurchaseId);
                PrintUrl = ResolveUrl("~/Purchases/PrintPurchaseOrder.aspx?id=" + purchase.PurchaseId);
                ReceiveUrl = ResolveUrl("~/Purchases/ReceivePurchase.aspx?id=" + purchase.PurchaseId);
                SupplierDetailsUrl = ResolveUrl("~/Suppliers/SupplierDetails.aspx?id=" + purchase.SupplierId);

                litBreadcrumbPo.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litPoNumber.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litStatusPill.Text = Server.HtmlEncode(purchase.Status);
                litPaymentPill.Text = Server.HtmlEncode(purchase.PaymentStatus);
                litSupplierSubtitle.Text = Server.HtmlEncode(purchase.SupplierName);

                litOrderDate.Text = purchase.OrderDate.ToString("dd MMM yyyy");
                litExpectedDate.Text = purchase.ExpectedDeliveryDate.HasValue
                    ? purchase.ExpectedDeliveryDate.Value.ToString("dd MMM yyyy")
                    : "Not set";
                litShippingMethod.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(purchase.ShippingMethod) ? "Standard" : purchase.ShippingMethod);
                litCreatedBy.Text = Server.HtmlEncode(purchase.CreatedByName ?? "System");
                litNotes.Text = string.IsNullOrWhiteSpace(purchase.Notes) ? "None" : Server.HtmlEncode(purchase.Notes);

                Supplier supplier = new SupplierRepository().GetById(purchase.SupplierId);
                litSupplierName.Text = Server.HtmlEncode(supplier != null ? supplier.SupplierName : purchase.SupplierName);
                litSupplierContact.Text = supplier != null && !string.IsNullOrWhiteSpace(supplier.ContactPerson)
                    ? "Contact: " + Server.HtmlEncode(supplier.ContactPerson)
                    : string.Empty;
                litSupplierPhone.Text = supplier != null ? Server.HtmlEncode(supplier.Phone ?? string.Empty) : string.Empty;
                litSupplierEmail.Text = supplier != null ? Server.HtmlEncode(supplier.Email ?? string.Empty) : string.Empty;

                bool isFinal = string.Equals(purchase.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(purchase.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(purchase.Status, "Returned", StringComparison.OrdinalIgnoreCase);

                ShowEditLink = !isFinal;
                ShowReceiveLink = !isFinal;
                btnApprovePo.Visible = string.Equals(purchase.Status, "Pending", StringComparison.OrdinalIgnoreCase);
                btnCancelPo.Visible = !isFinal;

                IList<PurchaseItem> items = new PurchaseItemRepository().GetByPurchaseId(purchase.PurchaseId);
                rptOrderItems.DataSource = items;
                rptOrderItems.DataBind();
                pnlNoItems.Visible = items.Count == 0;

                IList<PurchaseReceipt> receipts = new PurchaseReceiptRepository().GetByPurchaseId(purchase.PurchaseId);
                rptReceipts.DataSource = receipts;
                rptReceipts.DataBind();
                pnlNoReceipts.Visible = receipts.Count == 0;

                IList<PurchasePayment> payments = new PurchasePaymentRepository().GetByPurchaseId(purchase.PurchaseId);
                rptPayments.DataSource = payments;
                rptPayments.DataBind();
                pnlNoPayments.Visible = payments.Count == 0;

                litSubTotal.Text = FormatMoney(purchase.SubTotal);
                litDiscount.Text = "-" + FormatMoney(purchase.DiscountAmount);
                litTax.Text = FormatMoney(purchase.TaxAmount);
                litTotalAmount.Text = FormatMoney(purchase.TotalAmount);
                litPaidAmount.Text = FormatMoney(purchase.PaidAmount);
                litBalanceDue.Text = FormatMoney(purchase.BalanceDue);

                pnlRecordPayment.Visible = !string.Equals(purchase.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                           !string.Equals(purchase.Status, "Returned", StringComparison.OrdinalIgnoreCase) &&
                                           purchase.BalanceDue > 0m;
                if (pnlRecordPayment.Visible && string.IsNullOrWhiteSpace(txtPaymentAmount.Text))
                    txtPaymentAmount.Text = purchase.BalanceDue.ToString("0.00", CultureInfo.InvariantCulture);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnApprovePo_Click(object sender, EventArgs e)
        {
            Purchase purchase = ResolvePurchase();
            if (purchase == null) return;

            try
            {
                new PurchaseRepository().UpdateStatus(purchase.PurchaseId, "Approved", WebFormHelpers.GetCurrentUserId(Session));
                LoadPurchaseOrder();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order approved.", true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnCancelPo_Click(object sender, EventArgs e)
        {
            Purchase purchase = ResolvePurchase();
            if (purchase == null) return;

            try
            {
                new PurchaseRepository().UpdateStatus(purchase.PurchaseId, "Cancelled", WebFormHelpers.GetCurrentUserId(Session));
                LoadPurchaseOrder();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order cancelled.", true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnRecordPayment_Click(object sender, EventArgs e)
        {
            Purchase purchase = ResolvePurchase();
            if (purchase == null) return;

            decimal amount;
            if (!WebFormHelpers.TryParseDecimal(txtPaymentAmount.Text, out amount) || amount <= 0m)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Payment amount must be greater than zero.");
                return;
            }

            DateTime paymentDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(txtPaymentDate.Text) &&
                !DateTime.TryParse(txtPaymentDate.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out paymentDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid payment date.");
                return;
            }

            try
            {
                var payment = new PurchasePayment
                {
                    PurchaseId = purchase.PurchaseId,
                    SupplierId = purchase.SupplierId,
                    AmountPaid = amount,
                    PaymentMethod = ddlPaymentMethod.SelectedValue,
                    TransactionReference = txtPaymentRef.Text.Trim(),
                    PaymentDate = paymentDate,
                    CreatedBy = WebFormHelpers.GetCurrentUserId(Session)
                };

                new PurchasePaymentRepository().RecordPayment(payment);
                txtPaymentAmount.Text = string.Empty;
                txtPaymentRef.Text = string.Empty;
                LoadPurchaseOrder();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier payment recorded successfully.", true);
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
