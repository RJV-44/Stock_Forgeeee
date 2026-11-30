using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class EditPurchaseOrder : Page
    {
        [Serializable]
        private sealed class DraftPoLine
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string Sku { get; set; }
            public string UnitOfMeasure { get; set; }
            public int Quantity { get; set; }
            public int ReceivedQuantity { get; set; }
            public decimal UnitCost { get; set; }
            public decimal LineTotal { get { return Quantity * UnitCost; } }
        }

        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litBreadcrumbTitle;
        protected Literal litPageTitle;
        protected Literal litPoStatus;

        protected TextBox txtPoNumber;
        protected DropDownList ddlSupplier;
        protected TextBox txtExpectedDelivery;
        protected TextBox txtShippingMethod;
        protected TextBox txtDeliveryAddress;
        protected TextBox txtNotes;

        protected Panel pnlAddLineItem;
        protected DropDownList ddlProduct;
        protected TextBox txtLineQty;
        protected TextBox txtLineUnitCost;
        protected Button btnAddItem;

        protected Repeater rptOrderItems;
        protected Panel pnlNoItems;
        protected Literal litSubTotal;
        protected TextBox txtDiscountAmount;
        protected TextBox txtTaxRate;
        protected Literal litTaxAmount;
        protected Literal litGrandTotal;
        protected Button btnSaveOrder;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string CancelUrl { get; private set; } = "~/Purchases/MyPurchase.aspx";
        protected bool CanModifyItems
        {
            get
            {
                object v = ViewState["CanModifyItems"];
                return !(v is bool) || (bool)v;
            }
            set { ViewState["CanModifyItems"] = value; }
        }

        private List<DraftPoLine> DraftLines
        {
            get
            {
                var lines = ViewState["DraftPoLines"] as List<DraftPoLine>;
                if (lines == null)
                {
                    lines = new List<DraftPoLine>();
                    ViewState["DraftPoLines"] = lines;
                }
                return lines;
            }
            set { ViewState["DraftPoLines"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            StoreSettings settings = new SettingsRepository().GetCurrentSettings();
            if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                CurrencySymbol = settings.CurrencySymbol;

            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSuppliers();
                LoadProducts(settings);
                LoadPurchaseOrder(settings);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                IList<Supplier> suppliers = new SupplierRepository().GetAllActive();
                ddlSupplier.Items.Clear();
                ddlSupplier.Items.Add(new ListItem("Select supplier", string.Empty));
                foreach (Supplier sup in suppliers)
                {
                    ddlSupplier.Items.Add(new ListItem(sup.SupplierName, sup.SupplierId.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadProducts(StoreSettings settings)
        {
            try
            {
                IList<Product> products = new ProductRepository().GetAllActive();
                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("Select active product", string.Empty));
                foreach (Product p in products)
                {
                    ddlProduct.Items.Add(new ListItem(
                        p.ProductName + " (" + p.Sku + ")",
                        p.ProductId.ToString(CultureInfo.InvariantCulture)));
                }

                if (settings != null)
                {
                    txtTaxRate.Text = settings.DefaultTaxRate.ToString("0.##", CultureInfo.InvariantCulture);
                    if (string.IsNullOrWhiteSpace(txtDeliveryAddress.Text) && !string.IsNullOrWhiteSpace(settings.Address))
                    {
                        txtDeliveryAddress.Text = settings.Address +
                            (string.IsNullOrWhiteSpace(settings.City) ? string.Empty : ", " + settings.City);
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadPurchaseOrder(StoreSettings settings)
        {
            try
            {
                var repo = new PurchaseRepository();
                int? purchaseId = WebFormHelpers.GetQueryInt(Request, "id");
                Purchase purchase = purchaseId.HasValue
                    ? repo.GetById(purchaseId.Value)
                    : (!string.IsNullOrWhiteSpace(Request.QueryString["id"])
                        ? repo.GetByPoNumber(Request.QueryString["id"])
                        : null);

                if (purchase == null)
                {
                    CancelUrl = ResolveUrl("~/Purchases/MyPurchase.aspx");
                    txtPoNumber.Text = repo.GenerateNextPoNumber();
                    txtExpectedDelivery.Text = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    txtShippingMethod.Text = "Road Transport";
                    int? supplierId = WebFormHelpers.GetQueryInt(Request, "supplierId");
                    if (supplierId.HasValue)
                        WebFormHelpers.SelectDropDownByValue(ddlSupplier, supplierId.Value.ToString(CultureInfo.InvariantCulture));
                    CanModifyItems = true;
                    BindDraftLines();
                    return;
                }

                ViewState["EditingPurchaseId"] = purchase.PurchaseId;
                CancelUrl = ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + purchase.PurchaseId);
                litBreadcrumbTitle.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litPageTitle.Text = "Edit Purchase Order " + Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litPoStatus.Text = Server.HtmlEncode(purchase.Status);

                txtPoNumber.Text = purchase.PurchaseOrderNumber;
                WebFormHelpers.SelectDropDownByValue(ddlSupplier, purchase.SupplierId.ToString(CultureInfo.InvariantCulture));
                if (purchase.ExpectedDeliveryDate.HasValue)
                    txtExpectedDelivery.Text = purchase.ExpectedDeliveryDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtShippingMethod.Text = purchase.ShippingMethod ?? string.Empty;
                txtDeliveryAddress.Text = purchase.DeliveryAddress ?? string.Empty;
                txtNotes.Text = purchase.Notes ?? string.Empty;
                txtDiscountAmount.Text = purchase.DiscountAmount.ToString("0.##", CultureInfo.InvariantCulture);

                if (purchase.SubTotal > 0m)
                {
                    decimal netBase = Math.Max(0.01m, purchase.SubTotal - purchase.DiscountAmount);
                    decimal effectiveRate = Math.Round((purchase.TaxAmount / netBase) * 100m, 2);
                    txtTaxRate.Text = effectiveRate.ToString("0.##", CultureInfo.InvariantCulture);
                }

                IList<PurchaseItem> existingItems = new PurchaseItemRepository().GetByPurchaseId(purchase.PurchaseId);
                bool hasReceiptProgress = false;
                var lines = new List<DraftPoLine>();
                foreach (PurchaseItem item in existingItems)
                {
                    if (item.ReceivedQuantity > 0 || item.RejectedQuantity > 0)
                        hasReceiptProgress = true;
                    lines.Add(new DraftPoLine
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Sku = item.Sku,
                        UnitOfMeasure = item.UnitOfMeasure,
                        Quantity = item.Quantity,
                        ReceivedQuantity = item.ReceivedQuantity,
                        UnitCost = item.UnitCost
                    });
                }

                CanModifyItems = !hasReceiptProgress &&
                                 !string.Equals(purchase.Status, "Received", StringComparison.OrdinalIgnoreCase) &&
                                 !string.Equals(purchase.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                 !string.Equals(purchase.Status, "Returned", StringComparison.OrdinalIgnoreCase);
                pnlAddLineItem.Visible = CanModifyItems;

                DraftLines = lines;
                BindDraftLines();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            int productId;
            if (int.TryParse(ddlProduct.SelectedValue, out productId) && productId > 0)
            {
                Product p = new ProductRepository().GetById(productId);
                if (p != null)
                    txtLineUnitCost.Text = p.CostPrice.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId) || productId <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select an active product to add.");
                return;
            }

            int qty;
            if (!int.TryParse(txtLineQty.Text.Trim(), out qty) || qty <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Order quantity must be greater than zero.");
                return;
            }

            decimal unitCost;
            if (!WebFormHelpers.TryParseDecimal(txtLineUnitCost.Text, out unitCost) || unitCost < 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Unit cost must be a non-negative amount.");
                return;
            }

            Product product = new ProductRepository().GetById(productId);
            if (product == null || !product.IsActive)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Only active products can be added to a purchase order.");
                return;
            }

            List<DraftPoLine> lines = DraftLines;
            DraftPoLine existing = null;
            foreach (DraftPoLine line in lines)
            {
                if (line.ProductId == productId)
                {
                    existing = line;
                    break;
                }
            }

            if (existing != null)
            {
                existing.Quantity += qty;
                existing.UnitCost = unitCost;
            }
            else
            {
                lines.Add(new DraftPoLine
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Sku = product.Sku,
                    UnitOfMeasure = product.UnitOfMeasure,
                    Quantity = qty,
                    ReceivedQuantity = 0,
                    UnitCost = unitCost
                });
            }

            DraftLines = lines;
            BindDraftLines();
        }

        protected void rptOrderItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!CanModifyItems || !string.Equals(e.CommandName, "RemoveLine", StringComparison.OrdinalIgnoreCase))
                return;

            int index;
            List<DraftPoLine> lines = DraftLines;
            if (int.TryParse(Convert.ToString(e.CommandArgument), out index) && index >= 0 && index < lines.Count)
            {
                lines.RemoveAt(index);
                DraftLines = lines;
                BindDraftLines();
            }
        }

        protected void TotalsFieldChanged(object sender, EventArgs e)
        {
            BindDraftLines();
        }

        private void BindDraftLines()
        {
            List<DraftPoLine> lines = DraftLines;
            rptOrderItems.DataSource = lines;
            rptOrderItems.DataBind();
            pnlNoItems.Visible = lines.Count == 0;

            decimal subTotal = 0m;
            foreach (DraftPoLine line in lines)
                subTotal += line.LineTotal;

            decimal discount = 0m;
            if (!string.IsNullOrWhiteSpace(txtDiscountAmount.Text))
                WebFormHelpers.TryParseDecimal(txtDiscountAmount.Text, out discount);
            if (discount < 0m) discount = 0m;
            if (discount > subTotal) discount = subTotal;

            decimal taxRate = 0m;
            if (!string.IsNullOrWhiteSpace(txtTaxRate.Text))
                WebFormHelpers.TryParseDecimal(txtTaxRate.Text, out taxRate);
            if (taxRate < 0m) taxRate = 0m;

            decimal taxable = Math.Max(0m, subTotal - discount);
            decimal taxAmount = Math.Round(taxable * (taxRate / 100m), 2);
            decimal grandTotal = taxable + taxAmount;

            litSubTotal.Text = FormatMoney(subTotal);
            litTaxAmount.Text = FormatMoney(taxAmount);
            litGrandTotal.Text = FormatMoney(grandTotal);
        }

        protected void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please correct errors in the purchase order.");
                return;
            }

            int supplierId;
            if (string.IsNullOrEmpty(ddlSupplier.SelectedValue) || !int.TryParse(ddlSupplier.SelectedValue, out supplierId))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a supplier for this order.");
                return;
            }

            DateTime deliveryDate;
            if (!DateTime.TryParse(txtExpectedDelivery.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryDate) &&
                !DateTime.TryParse(txtExpectedDelivery.Text.Trim(), out deliveryDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid expected delivery date format.");
                return;
            }

            List<DraftPoLine> lines = DraftLines;
            if (lines.Count == 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please add at least one product line item before saving the purchase order.");
                return;
            }

            decimal subTotal = 0m;
            var itemEntities = new List<PurchaseItem>();
            foreach (DraftPoLine line in lines)
            {
                subTotal += line.LineTotal;
                itemEntities.Add(new PurchaseItem
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity,
                    UnitCost = line.UnitCost,
                    ReceivedQuantity = line.ReceivedQuantity
                });
            }

            decimal discount = 0m;
            if (!string.IsNullOrWhiteSpace(txtDiscountAmount.Text) &&
                (!WebFormHelpers.TryParseDecimal(txtDiscountAmount.Text, out discount) || discount < 0m || discount > subTotal))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Discount must be between 0 and the order subtotal.");
                return;
            }

            decimal taxRate = 0m;
            if (!string.IsNullOrWhiteSpace(txtTaxRate.Text) &&
                (!WebFormHelpers.TryParseDecimal(txtTaxRate.Text, out taxRate) || taxRate < 0m))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Tax rate must be non-negative.");
                return;
            }

            decimal taxable = Math.Max(0m, subTotal - discount);
            decimal taxAmount = Math.Round(taxable * (taxRate / 100m), 2);
            decimal totalAmount = taxable + taxAmount;

            try
            {
                var repo = new PurchaseRepository();
                int? purchaseId = ViewState["EditingPurchaseId"] as int?;

                if (purchaseId.HasValue)
                {
                    Purchase existing = repo.GetById(purchaseId.Value);
                    if (existing == null)
                    {
                        WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order no longer exists.");
                        return;
                    }
                    if (string.Equals(existing.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existing.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existing.Status, "Returned", StringComparison.OrdinalIgnoreCase))
                    {
                        WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A final purchase order cannot be edited.");
                        return;
                    }

                    existing.SupplierId = supplierId;
                    existing.ExpectedDeliveryDate = deliveryDate;
                    existing.ShippingMethod = txtShippingMethod.Text.Trim();
                    existing.DeliveryAddress = txtDeliveryAddress.Text.Trim();
                    existing.Notes = txtNotes.Text.Trim();

                    if (CanModifyItems)
                    {
                        existing.SubTotal = subTotal;
                        existing.DiscountAmount = discount;
                        existing.TaxAmount = taxAmount;
                        existing.TotalAmount = totalAmount;
                        repo.UpdatePurchaseWithItems(existing, itemEntities);
                    }
                    else
                    {
                        repo.Update(existing);
                    }

                    Response.Redirect("PurchaseOrderDetails.aspx?id=" + existing.PurchaseId, false);
                }
                else
                {
                    var purchase = new Purchase
                    {
                        PurchaseOrderNumber = string.IsNullOrWhiteSpace(txtPoNumber.Text)
                            ? repo.GenerateNextPoNumber()
                            : txtPoNumber.Text.Trim(),
                        SupplierId = supplierId,
                        OrderDate = DateTime.Now,
                        ExpectedDeliveryDate = deliveryDate,
                        Status = "Pending",
                        PaymentStatus = "Unpaid",
                        SubTotal = subTotal,
                        DiscountAmount = discount,
                        TaxAmount = taxAmount,
                        TotalAmount = totalAmount,
                        ShippingMethod = txtShippingMethod.Text.Trim(),
                        DeliveryAddress = txtDeliveryAddress.Text.Trim(),
                        Notes = txtNotes.Text.Trim(),
                        CreatedBy = WebFormHelpers.GetCurrentUserId(Session)
                    };

                    int newId = repo.CreatePurchaseWithItems(purchase, itemEntities);
                    Response.Redirect("PurchaseOrderDetails.aspx?id=" + newId, false);
                }

                Context.ApplicationInstance.CompleteRequest();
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
