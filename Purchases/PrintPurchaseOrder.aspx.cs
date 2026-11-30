using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class PrintPurchaseOrder : Page
    {
        protected Panel pnlNotFound;
        protected Panel pnlSheet;

        protected Literal litStoreName;
        protected Literal litStoreAddress;
        protected Literal litStoreGstin;
        protected Literal litStoreContact;

        protected Literal litPoNumber;
        protected Literal litOrderDate;
        protected Literal litStatus;

        protected Literal litSupplierName;
        protected Literal litSupplierAddress;
        protected Literal litSupplierGstin;
        protected Literal litSupplierContact;

        protected Literal litDeliverToName;
        protected Literal litDeliveryAddress;

        protected Literal litExpectedDelivery;
        protected Literal litShippingMethod;
        protected Literal litPaymentTerms;
        protected Literal litPaymentStatus;

        protected Repeater rptItems;

        protected Literal litSubTotal;
        protected Literal litDiscount;
        protected Literal litTax;
        protected Literal litGrandTotal;
        protected Literal litPaidAmount;
        protected Literal litBalanceDue;

        protected Literal litNotes;
        protected Literal litPreparedBy;
        protected Literal litApprovedBy;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string PageTitle { get; private set; } = "Purchase Order - StockForge";
        protected string BackToDetailsUrl { get; private set; } = "~/Purchases/MyPurchase.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadPrintableOrder();
        }

        private void LoadPrintableOrder()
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
                    pnlNotFound.Visible = true;
                    pnlSheet.Visible = false;
                    BackToDetailsUrl = ResolveUrl("~/Purchases/MyPurchase.aspx");
                    return;
                }

                pnlNotFound.Visible = false;
                pnlSheet.Visible = true;
                BackToDetailsUrl = ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + purchase.PurchaseId);
                PageTitle = Server.HtmlEncode(purchase.PurchaseOrderNumber + " - StockForge");

                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                litStoreName.Text = Server.HtmlEncode(settings != null && !string.IsNullOrWhiteSpace(settings.BusinessName) ? settings.BusinessName : "StockForge");
                string storeAddr = settings != null
                    ? ((settings.Address ?? "") + " " + (settings.City ?? "") + " " + (settings.State ?? "") + " " + (settings.PostalCode ?? "")).Trim()
                    : "Warehouse";
                litStoreAddress.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(storeAddr) ? "Warehouse" : storeAddr);
                litStoreGstin.Text = Server.HtmlEncode(settings != null && !string.IsNullOrWhiteSpace(settings.Gstin) ? settings.Gstin : "N/A");
                litStoreContact.Text = Server.HtmlEncode(
                    ((settings != null ? settings.BusinessEmail : string.Empty) + " | " +
                     (settings != null ? settings.BusinessPhone : string.Empty)).Trim(' ', '|'));

                litDeliverToName.Text = litStoreName.Text + " Receiving";
                litDeliveryAddress.Text = Server.HtmlEncode(
                    !string.IsNullOrWhiteSpace(purchase.DeliveryAddress) ? purchase.DeliveryAddress : storeAddr);

                litPoNumber.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litOrderDate.Text = purchase.OrderDate.ToString("dd/MM/yyyy");
                litStatus.Text = Server.HtmlEncode(purchase.Status);

                Supplier supplier = new SupplierRepository().GetById(purchase.SupplierId);
                litSupplierName.Text = Server.HtmlEncode(supplier != null ? supplier.SupplierName : purchase.SupplierName);
                string supAddr = supplier != null
                    ? ((supplier.Address ?? "") + ", " + (supplier.City ?? "") + ", " + (supplier.State ?? "") + " " + (supplier.PostalCode ?? "")).Trim(',', ' ')
                    : string.Empty;
                litSupplierAddress.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(supAddr) ? "-" : supAddr);
                litSupplierGstin.Text = Server.HtmlEncode(supplier != null && !string.IsNullOrWhiteSpace(supplier.Gstin) ? supplier.Gstin : "N/A");
                litSupplierContact.Text = supplier != null
                    ? Server.HtmlEncode((supplier.ContactPerson ?? "") + (string.IsNullOrWhiteSpace(supplier.Phone) ? "" : " • " + supplier.Phone))
                    : string.Empty;

                litExpectedDelivery.Text = purchase.ExpectedDeliveryDate.HasValue
                    ? purchase.ExpectedDeliveryDate.Value.ToString("dd/MM/yyyy")
                    : "N/A";
                litShippingMethod.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(purchase.ShippingMethod) ? "Standard" : purchase.ShippingMethod);
                litPaymentTerms.Text = Server.HtmlEncode(supplier != null && !string.IsNullOrWhiteSpace(supplier.PaymentTerms) ? supplier.PaymentTerms : "Net 30");
                litPaymentStatus.Text = Server.HtmlEncode(purchase.PaymentStatus);

                IList<PurchaseItem> items = new PurchaseItemRepository().GetByPurchaseId(purchase.PurchaseId);
                rptItems.DataSource = items;
                rptItems.DataBind();

                litSubTotal.Text = FormatMoney(purchase.SubTotal);
                litDiscount.Text = "-" + FormatMoney(purchase.DiscountAmount);
                litTax.Text = FormatMoney(purchase.TaxAmount);
                litGrandTotal.Text = FormatMoney(purchase.TotalAmount);
                litPaidAmount.Text = FormatMoney(purchase.PaidAmount);
                litBalanceDue.Text = FormatMoney(purchase.BalanceDue);

                litNotes.Text = string.IsNullOrWhiteSpace(purchase.Notes)
                    ? "Invoices must reference " + Server.HtmlEncode(purchase.PurchaseOrderNumber) + "."
                    : Server.HtmlEncode(purchase.Notes) + "<br />Invoices must reference " + Server.HtmlEncode(purchase.PurchaseOrderNumber) + ".";

                litPreparedBy.Text = Server.HtmlEncode(purchase.CreatedByName ?? "Staff");
                litApprovedBy.Text = Server.HtmlEncode(purchase.ApprovedByName ?? "Pending Approval");
            }
            catch (DataAccessException)
            {
                pnlNotFound.Visible = true;
                pnlSheet.Visible = false;
            }
        }

        protected string FormatMoney(object val)
        {
            decimal amount = val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            return CurrencySymbol + amount.ToString("N2", new CultureInfo("en-IN"));
        }
    }
}
