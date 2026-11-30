using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockAdjustment : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlCorrectionBanner;
        protected Literal litCorrectionInfo;
        protected Literal litPageTitle;
        protected Literal litPageSubtitle;
        protected Literal litNotesRequiredHint;

        protected HiddenField hfCorrectTxId;
        protected HiddenField hfBaseStock;
        protected HiddenField hfReservedStock;
        protected HiddenField hfUnitName;

        protected TextBox txtProductSearch;
        protected Button btnSearchProduct;
        protected DropDownList ddlProduct;

        protected Literal litSelectedProductName;
        protected Literal litSelectedSku;
        protected Literal litCurrentStock;
        protected Literal litUnit;
        protected Literal litReservedStock;
        protected Literal litAvailableStock;
        protected Literal litReorderLevel;
        protected Literal litStockStatus;

        protected Literal litSummaryProductName;
        protected Literal litSummarySku;
        protected Literal litSummaryCurrentStock;
        protected Literal litSummaryReserved;

        protected DropDownList ddlAdjustmentType;
        protected TextBox txtQuantity;
        protected TextBox txtNewStock;
        protected DropDownList ddlReason;
        protected TextBox txtNotes;
        protected Button btnSaveAdjustment;

        protected string StockBadgeStyle { get; private set; } = "background:#EAF8EF;color:#15803D;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                if (pnlCorrectionBanner != null) pnlCorrectionBanner.Visible = false;
                InitializePage();
            }
        }

        private void InitializePage()
        {
            int? correctTxId = WebFormHelpers.GetQueryInt(Request, "correctTxId");
            if (correctTxId.HasValue)
            {
                LoadCorrectionMode(correctTxId.Value);
                return;
            }

            BindProductDropdown(null);
            int? requestedProductId = WebFormHelpers.GetQueryInt(Request, "productId") ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (requestedProductId.HasValue)
                WebFormHelpers.SelectDropDownByValue(ddlProduct, requestedProductId.Value.ToString(CultureInfo.InvariantCulture));

            BindSelectedProductSummary();
        }

        private void LoadCorrectionMode(int txId)
        {
            try
            {
                InventoryTransaction tx = new InventoryTransactionRepository().GetById(txId);
                if (tx == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Adjustment transaction #" + txId + " was not found.");
                    BindProductDropdown(null);
                    BindSelectedProductSummary();
                    return;
                }

                if (!tx.IsAdjustableMovement)
                {
                    WebFormHelpers.ShowAlert(
                        pnlAlert,
                        lblAlertMessage,
                        tx.IsVoided
                            ? "Adjustment #" + txId + " has already been voided or corrected."
                            : "Transaction #" + txId + " (" + tx.TransactionType + ") cannot be corrected here.");
                    BindProductDropdown(null);
                    BindSelectedProductSummary();
                    return;
                }

                hfCorrectTxId.Value = txId.ToString(CultureInfo.InvariantCulture);
                litPageTitle.Text = "Correct Stock Adjustment #" + txId;
                litPageSubtitle.Text = "Atomically reverse the previous adjustment and post the corrected quantity with a mandatory audit note.";
                pnlCorrectionBanner.Visible = true;
                litCorrectionInfo.Text = Server.HtmlEncode(
                    "Original TX #" + txId + ": " + tx.ProductName + " (" +
                    (tx.Quantity >= 0 ? "+" : string.Empty) + tx.Quantity +
                    " via " + tx.TransactionType + ").");

                btnSaveAdjustment.Text = "Apply Correction";
                BindProductDropdown(null);
                WebFormHelpers.SelectDropDownByValue(ddlProduct, tx.ProductId.ToString(CultureInfo.InvariantCulture));
                ddlProduct.Enabled = false;
                txtProductSearch.Enabled = false;
                btnSearchProduct.Enabled = false;

                WebFormHelpers.SelectDropDownByValue(ddlAdjustmentType, tx.Quantity < 0 ? "Decrease" : "Increase");
                txtQuantity.Text = Math.Abs(tx.Quantity).ToString(CultureInfo.InvariantCulture);

                InventoryItem item = new InventoryRepository().GetByProductId(tx.ProductId);
                int currentOnHand = item != null ? item.QuantityInStock : 0;
                int baseWithoutOriginal = Math.Max(0, currentOnHand - tx.Quantity);
                BindSelectedProductSummary(baseOverride: baseWithoutOriginal);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSearchProduct_Click(object sender, EventArgs e)
        {
            string query = txtProductSearch != null ? txtProductSearch.Text.Trim() : null;
            BindProductDropdown(query);
            BindSelectedProductSummary();
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSelectedProductSummary();
        }

        private void BindProductDropdown(string search)
        {
            try
            {
                IList<Product> products = string.IsNullOrWhiteSpace(search)
                    ? new ProductRepository().GetAllActive()
                    : new ProductRepository().Search(search, includeInactive: false);

                ddlProduct.Items.Clear();
                if (products.Count == 0)
                {
                    ddlProduct.Items.Add(new ListItem("No matching active products", string.Empty));
                    return;
                }

                foreach (Product p in products)
                {
                    ddlProduct.Items.Add(new ListItem(
                        p.ProductName + " (" + p.Sku + ")",
                        p.ProductId.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void BindSelectedProductSummary(int? baseOverride = null)
        {
            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId) || productId <= 0)
            {
                litSelectedProductName.Text = "No product selected";
                litSelectedSku.Text = "-";
                litCurrentStock.Text = "0";
                litUnit.Text = "Units";
                litReservedStock.Text = "0";
                litAvailableStock.Text = "0";
                litReorderLevel.Text = "0";
                litStockStatus.Text = "Unavailable";
                StockBadgeStyle = "background:#F3F4F6;color:#6B7280;";
                litSummaryProductName.Text = "-";
                litSummarySku.Text = "-";
                litSummaryCurrentStock.Text = "0";
                litSummaryReserved.Text = "0";
                hfBaseStock.Value = "0";
                hfReservedStock.Value = "0";
                hfUnitName.Value = "Units";
                return;
            }

            try
            {
                Product product = new ProductRepository().GetById(productId);
                InventoryItem inv = new InventoryRepository().GetByProductId(productId);
                if (product == null) return;

                int onHand = inv != null ? inv.QuantityInStock : product.QuantityInStock;
                int reserved = inv != null ? inv.ReservedQuantity : product.ReservedQuantity;
                int available = onHand - reserved;
                int displayBase = baseOverride.HasValue ? baseOverride.Value : onHand;
                string unit = string.IsNullOrWhiteSpace(product.UnitOfMeasure) ? "Units" : product.UnitOfMeasure;

                ViewState["SelectedProductId"] = product.ProductId;
                litSelectedProductName.Text = Server.HtmlEncode(product.ProductName);
                litSelectedSku.Text = Server.HtmlEncode(product.Sku);
                litCurrentStock.Text = onHand.ToString("N0");
                litUnit.Text = Server.HtmlEncode(unit);
                litReservedStock.Text = reserved.ToString("N0");
                litAvailableStock.Text = available.ToString("N0");
                litReorderLevel.Text = product.ReorderLevel.ToString("N0");

                if (available <= 0)
                {
                    litStockStatus.Text = "Out of Stock";
                    StockBadgeStyle = "background:#FEE2E2;color:#DC2626;";
                }
                else if (available <= product.ReorderLevel)
                {
                    litStockStatus.Text = "Low Stock";
                    StockBadgeStyle = "background:#FEF3C7;color:#B45309;";
                }
                else
                {
                    litStockStatus.Text = "In Stock";
                    StockBadgeStyle = "background:#EAF8EF;color:#15803D;";
                }

                litSummaryProductName.Text = Server.HtmlEncode(product.ProductName);
                litSummarySku.Text = Server.HtmlEncode(product.Sku);
                litSummaryCurrentStock.Text = displayBase.ToString("N0") + " " + Server.HtmlEncode(unit);
                litSummaryReserved.Text = reserved.ToString("N0") + " " + Server.HtmlEncode(unit);

                hfBaseStock.Value = displayBase.ToString(CultureInfo.InvariantCulture);
                hfReservedStock.Value = reserved.ToString(CultureInfo.InvariantCulture);
                hfUnitName.Value = unit;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveAdjustment_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please resolve all validation errors before saving adjustment.");
                return;
            }

            int qty;
            if (txtQuantity == null || !int.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Adjustment quantity must be a positive integer greater than zero.");
                return;
            }

            bool isDecrease = ddlAdjustmentType != null &&
                              string.Equals(ddlAdjustmentType.SelectedValue, "Decrease", StringComparison.OrdinalIgnoreCase);
            int delta = isDecrease ? -qty : qty;

            int correctTxId;
            if (!string.IsNullOrWhiteSpace(hfCorrectTxId.Value) &&
                int.TryParse(hfCorrectTxId.Value, out correctTxId) &&
                correctTxId > 0)
            {
                string reasonNote = txtNotes != null ? txtNotes.Text.Trim() : string.Empty;
                if (string.IsNullOrWhiteSpace(reasonNote))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please enter a mandatory correction reason in Notes.");
                    return;
                }

                try
                {
                    string reasonPrefix = ddlReason != null ? ddlReason.SelectedValue + " - " : string.Empty;
                    new InventoryRepository().CorrectAdjustment(
                        correctTxId,
                        delta,
                        reasonPrefix + reasonNote,
                        WebFormHelpers.GetCurrentUserId(Session));

                    Response.Redirect("StockMovementHistory.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                catch (DataAccessException ex)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
                }
                return;
            }

            try
            {
                int productId;
                if (!int.TryParse(ddlProduct.SelectedValue, out productId) || productId <= 0)
                {
                    int? fallbackId = ViewState["SelectedProductId"] as int?;
                    if (!fallbackId.HasValue)
                    {
                        WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a valid product to adjust stock.");
                        return;
                    }
                    productId = fallbackId.Value;
                }

                string reason = ddlReason != null ? ddlReason.SelectedValue : "ADJUSTMENT";
                string txType = ResolveTransactionType(reason);
                string notes = txtNotes != null && !string.IsNullOrWhiteSpace(txtNotes.Text)
                    ? reason + ": " + txtNotes.Text.Trim()
                    : reason;

                new InventoryRepository().AdjustStock(
                    productId,
                    delta,
                    txType,
                    null,
                    notes,
                    WebFormHelpers.GetCurrentUserId(Session),
                    string.Equals(reason, "Inventory Count Sync", StringComparison.OrdinalIgnoreCase));

                Response.Redirect("StockMovementHistory.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private static string ResolveTransactionType(string reason)
        {
            if (string.Equals(reason, "Purchase Received", StringComparison.OrdinalIgnoreCase)) return "PURCHASE RECV";
            if (string.Equals(reason, "Customer Return", StringComparison.OrdinalIgnoreCase)) return "RETURN";
            if (string.Equals(reason, "Damaged Item", StringComparison.OrdinalIgnoreCase)) return "DAMAGED";
            return "ADJUSTMENT";
        }
    }
}
