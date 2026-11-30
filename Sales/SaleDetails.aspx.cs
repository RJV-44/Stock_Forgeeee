using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Sales
{
    public partial class SaleDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litBreadcrumbInvoice;
        protected Literal litInvoiceTitle;
        protected Literal litOrderStatus;
        protected Button btnMarkPending;
        protected Button btnCompleteSale;
        protected Button btnCancelSale;

        protected Literal litCustomerName;
        protected Literal litSaleDate;
        protected Literal litPaymentStatus;
        protected Literal litPaymentMethod;
        protected Literal litCreatedBy;

        protected Panel pnlAddSaleItem;
        protected DropDownList ddlProduct;
        protected TextBox txtItemQty;
        protected TextBox txtItemTaxRate;
        protected Button btnAddItem;

        protected Literal litItemCount;
        protected Repeater rptSaleItems;
        protected Panel pnlNoItems;

        protected Literal litInventoryStatusTitle;
        protected Literal litInventoryStatusDetail;
        protected Literal litNotes;
        protected Literal litSubTotal;
        protected Literal litDiscount;
        protected Literal litTax;
        protected Literal litGrandTotal;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string EditSaleUrl { get; private set; } = "#";
        protected string InvoiceUrl { get; private set; } = "#";
        protected string OrderStatusBadgeStyle { get; private set; } = "background:#F3F4F6;color:#374151;";
        protected string InventoryBoxStyle { get; private set; } = "background:#F3F4F6;border:1px solid #E5E7EB;color:#374151;";
        protected bool CanModifyItems { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadProducts();
                LoadSale();
            }
        }

        private Sale ResolveSale()
        {
            var repo = new SaleRepository();
            int? saleId = ViewState["CurrentSaleId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (saleId.HasValue)
                return repo.GetById(saleId.Value);

            string raw = Request.QueryString["id"];
            return !string.IsNullOrWhiteSpace(raw) ? repo.GetByInvoiceNumber(raw) : null;
        }

        private void LoadProducts()
        {
            try
            {
                ddlProduct.Items.Clear();
                foreach (Product p in new ProductRepository().GetAllActive())
                {
                    ddlProduct.Items.Add(new ListItem(
                        p.ProductName + " (Avail: " + p.AvailableQuantity + " | " + p.Sku + ")",
                        p.ProductId.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadSale()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                Sale sale = ResolveSale();
                if (sale == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Sale record was not found.");
                    pnlAddSaleItem.Visible = false;
                    return;
                }

                ViewState["CurrentSaleId"] = sale.SaleId;
                EditSaleUrl = ResolveUrl("~/Sales/EditSale.aspx?id=" + sale.SaleId);
                InvoiceUrl = ResolveUrl("~/Sales/Invoice.aspx?id=" + sale.SaleId);

                litBreadcrumbInvoice.Text = Server.HtmlEncode(sale.InvoiceNumber);
                litInvoiceTitle.Text = Server.HtmlEncode(sale.InvoiceNumber);
                litOrderStatus.Text = Server.HtmlEncode(sale.OrderStatus);
                litCustomerName.Text = Server.HtmlEncode(sale.CustomerName);
                litSaleDate.Text = sale.SaleDate.ToString("dd MMM yyyy");
                litPaymentStatus.Text = Server.HtmlEncode(sale.PaymentStatus);
                litPaymentMethod.Text = Server.HtmlEncode(sale.PaymentMethod);
                litCreatedBy.Text = Server.HtmlEncode(sale.CreatedByName ?? "System");
                litNotes.Text = string.IsNullOrWhiteSpace(sale.Notes) ? "No notes recorded." : Server.HtmlEncode(sale.Notes);

                bool isClosed = string.Equals(sale.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(sale.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase);
                bool isPending = SaleRepository.IsPendingReservationStatus(sale.OrderStatus);
                bool isFulfilled = SaleRepository.IsFulfilledSaleStatus(sale.OrderStatus);

                CanModifyItems = !isClosed;
                pnlAddSaleItem.Visible = !isClosed;
                btnMarkPending.Visible = !isClosed && !isPending && !isFulfilled;
                btnCompleteSale.Visible = !isClosed && !isFulfilled;
                btnCancelSale.Visible = !isClosed;

                if (isPending)
                {
                    OrderStatusBadgeStyle = "background:#FEF3C7;border:1px solid #FCD34D;color:#92400E;";
                    InventoryBoxStyle = "background:#FFFBEB;border:1px solid #FDE68A;color:#92400E;";
                    litInventoryStatusTitle.Text = "Stock Reserved (Pending Sale)";
                    litInventoryStatusDetail.Text = "Line quantities are reserved in dbo.Inventory and excluded from available stock until completed or cancelled.";
                }
                else if (isFulfilled)
                {
                    OrderStatusBadgeStyle = "background:#EAF8EF;border:1px solid #BBF7D0;color:#15803D;";
                    InventoryBoxStyle = "background:#F0FDF4;border:1px solid #DCFCE7;color:#15803D;";
                    litInventoryStatusTitle.Text = "Stock Deducted (Completed)";
                    litInventoryStatusDetail.Text = "On-hand stock has been deducted and any pending reservations were released.";
                }
                else if (isClosed)
                {
                    OrderStatusBadgeStyle = "background:#FEE2E2;border:1px solid #FCA5A5;color:#DC2626;";
                    InventoryBoxStyle = "background:#FEF2F2;border:1px solid #FECACA;color:#991B1B;";
                    litInventoryStatusTitle.Text = "Stock Released / Restored";
                    litInventoryStatusDetail.Text = "Order is " + Server.HtmlEncode(sale.OrderStatus) + "; reserved or sold quantities have been released/restored.";
                }
                else
                {
                    OrderStatusBadgeStyle = "background:#F3F4F6;border:1px solid #D1D5DB;color:#374151;";
                    InventoryBoxStyle = "background:#F9FAFB;border:1px solid #E5E7EB;color:#4B5563;";
                    litInventoryStatusTitle.Text = "Draft (Not Reserved)";
                    litInventoryStatusDetail.Text = "Click 'Reserve (Pending)' to hold inventory or 'Complete Sale' to deduct stock.";
                }

                IList<SaleItem> items = new SaleItemRepository().GetBySaleId(sale.SaleId);
                litItemCount.Text = items.Count + (items.Count == 1 ? " Item" : " Items");
                rptSaleItems.DataSource = items;
                rptSaleItems.DataBind();
                pnlNoItems.Visible = items.Count == 0;

                litSubTotal.Text = FormatMoney(sale.SubTotal);
                litDiscount.Text = "-" + FormatMoney(sale.DiscountAmount);
                litTax.Text = FormatMoney(sale.TaxAmount);
                litGrandTotal.Text = FormatMoney(sale.TotalAmount);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            Sale sale = ResolveSale();
            if (sale == null) return;

            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId) || productId <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a product.");
                return;
            }

            int qty;
            if (!int.TryParse(txtItemQty.Text.Trim(), out qty) || qty <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Quantity must be greater than zero.");
                return;
            }

            decimal taxRate = 0m;
            if (!string.IsNullOrWhiteSpace(txtItemTaxRate.Text) &&
                (!WebFormHelpers.TryParseDecimal(txtItemTaxRate.Text, out taxRate) || taxRate < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Tax rate must be non-negative.");
                return;
            }

            try
            {
                Product product = new ProductRepository().GetById(productId);
                if (product == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Selected product was not found.");
                    return;
                }

                var item = new SaleItem
                {
                    SaleId = sale.SaleId,
                    ProductId = productId,
                    Quantity = qty,
                    UnitPrice = product.UnitPrice,
                    TaxRate = taxRate,
                    DiscountAmount = 0m
                };

                new SaleRepository().AddSaleItemWithStockSync(sale.SaleId, item, WebFormHelpers.GetCurrentUserId(Session));
                LoadProducts();
                LoadSale();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product line added and stock synced.", true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void rptSaleItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "RemoveItem", StringComparison.OrdinalIgnoreCase))
                return;

            int saleItemId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out saleItemId))
                return;

            try
            {
                new SaleRepository().RemoveSaleItemWithStockSync(saleItemId, WebFormHelpers.GetCurrentUserId(Session));
                LoadProducts();
                LoadSale();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnMarkPending_Click(object sender, EventArgs e)
        {
            ChangeStatus("Pending", "Stock reserved for pending sale.");
        }

        protected void btnCompleteSale_Click(object sender, EventArgs e)
        {
            ChangeStatus("Completed", "Sale completed and inventory deducted.");
        }

        protected void btnCancelSale_Click(object sender, EventArgs e)
        {
            ChangeStatus("Cancelled", "Sale cancelled and stock released/restored.");
        }

        private void ChangeStatus(string newStatus, string successMessage)
        {
            Sale sale = ResolveSale();
            if (sale == null) return;

            try
            {
                new SaleRepository().UpdateOrderStatusWithStockSync(sale.SaleId, newStatus, WebFormHelpers.GetCurrentUserId(Session));
                LoadProducts();
                LoadSale();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, successMessage, true);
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
