using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Sales
{
    public partial class Invoice : Page
    {
        protected Panel pnlNotFound;
        protected Panel pnlInvoiceSheet;

        protected Literal litPageTitle;
        protected Literal litStoreName;
        protected Literal litStoreAddress;
        protected Literal litStoreGstin;
        protected Literal litStoreContact;

        protected Literal litInvoiceNumber;
        protected Literal litSaleDate;
        protected Literal litOrderStatus;
        protected Literal litPaymentStatus;
        protected Literal litPaymentMethod;

        protected Literal litCustomerName;
        protected Literal litCustomerCompany;
        protected Literal litCustomerAddress;
        protected Literal litCustomerPhone;
        protected Literal litCustomerEmail;
        protected Literal litCustomerGstin;

        protected Literal litDeliveryAddress;

        protected Repeater rptInvoiceItems;

        protected Literal litSubTotal;
        protected Literal litDiscount;
        protected Literal litTax;
        protected Literal litGrandTotal;
        protected Literal litPaidAmount;
        protected Literal litBalanceDue;

        protected Literal litNotes;
        protected Literal litCashierName;

        protected string CurrencySymbol { get; private set; } = "₹";
        protected string BackToSaleUrl { get; private set; } = "~/Sales/SalesList.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadInvoice();
        }

        private void LoadInvoice()
        {
            try
            {
                var repo = new SaleRepository();
                int? saleId = WebFormHelpers.GetQueryInt(Request, "id");
                Sale sale = saleId.HasValue
                    ? repo.GetById(saleId.Value)
                    : (!string.IsNullOrWhiteSpace(Request.QueryString["id"])
                        ? repo.GetByInvoiceNumber(Request.QueryString["id"])
                        : null);

                if (sale == null)
                {
                    if (pnlNotFound != null) pnlNotFound.Visible = true;
                    if (pnlInvoiceSheet != null) pnlInvoiceSheet.Visible = false;
                    BackToSaleUrl = ResolveUrl("~/Sales/SalesList.aspx");
                    return;
                }

                Customer customer = new CustomerRepository().GetById(sale.CustomerId);
                IList<SaleItem> items = new SaleItemRepository().GetBySaleId(sale.SaleId);
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();

                // Direct PDF Download request handler
                if (string.Equals(Request.QueryString["download"], "pdf", StringComparison.OrdinalIgnoreCase))
                {
                    byte[] pdfBytes = InvoicePdfGenerator.GenerateInvoicePdf(sale, customer, items, settings);
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=Invoice-" + sale.InvoiceNumber + ".pdf");
                    Response.BinaryWrite(pdfBytes);
                    Response.Flush();
                    Response.End();
                    return;
                }

                if (pnlNotFound != null) pnlNotFound.Visible = false;
                if (pnlInvoiceSheet != null) pnlInvoiceSheet.Visible = true;
                BackToSaleUrl = ResolveUrl("~/Sales/SaleDetails.aspx?id=" + sale.SaleId);

                string title = "Invoice " + sale.InvoiceNumber + " - StockForge";
                if (litPageTitle != null) litPageTitle.Text = Server.HtmlEncode(title);

                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                string storeName = settings != null && !string.IsNullOrWhiteSpace(settings.BusinessName) ? settings.BusinessName : "StockForge Hardware";
                if (litStoreName != null) litStoreName.Text = Server.HtmlEncode(storeName);

                string storeAddr = settings != null
                    ? ((settings.Address ?? "") + " " + (settings.City ?? "") + " " + (settings.State ?? "") + " " + (settings.PostalCode ?? "")).Trim()
                    : "Ahmedabad, Gujarat";
                if (litStoreAddress != null) litStoreAddress.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(storeAddr) ? "Store Address" : storeAddr);
                if (litStoreGstin != null) litStoreGstin.Text = Server.HtmlEncode(settings != null && !string.IsNullOrWhiteSpace(settings.Gstin) ? settings.Gstin : "N/A");
                if (litStoreContact != null)
                {
                    litStoreContact.Text = Server.HtmlEncode(
                        ((settings != null ? settings.BusinessEmail : string.Empty) + " | " +
                         (settings != null ? settings.BusinessPhone : string.Empty)).Trim(' ', '|'));
                }

                if (litInvoiceNumber != null) litInvoiceNumber.Text = Server.HtmlEncode(sale.InvoiceNumber);
                if (litSaleDate != null) litSaleDate.Text = sale.SaleDate.ToString("dd MMM yyyy, hh:mm tt");
                if (litOrderStatus != null) litOrderStatus.Text = Server.HtmlEncode(sale.OrderStatus);
                if (litPaymentStatus != null) litPaymentStatus.Text = Server.HtmlEncode(sale.PaymentStatus);
                if (litPaymentMethod != null) litPaymentMethod.Text = Server.HtmlEncode(sale.PaymentMethod);

                if (litCustomerName != null) litCustomerName.Text = Server.HtmlEncode(customer != null ? customer.CustomerName : sale.CustomerName);
                if (litCustomerCompany != null) litCustomerCompany.Text = Server.HtmlEncode(customer != null && !string.IsNullOrWhiteSpace(customer.CompanyName) ? customer.CompanyName : "-");
                
                string custAddr = customer != null
                    ? ((customer.Address ?? "") + ", " + (customer.City ?? "") + ", " + (customer.State ?? "") + " " + (customer.PostalCode ?? "")).Trim(',', ' ')
                    : string.Empty;
                if (litCustomerAddress != null) litCustomerAddress.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(custAddr) ? "-" : custAddr);
                if (litCustomerPhone != null) litCustomerPhone.Text = Server.HtmlEncode(customer != null && !string.IsNullOrWhiteSpace(customer.ContactPhone) ? customer.ContactPhone : "-");
                if (litCustomerEmail != null) litCustomerEmail.Text = Server.HtmlEncode(customer != null && !string.IsNullOrWhiteSpace(customer.Email) ? customer.Email : "-");
                if (litCustomerGstin != null) litCustomerGstin.Text = Server.HtmlEncode(customer != null && !string.IsNullOrWhiteSpace(customer.Gstin) ? customer.Gstin : "N/A");

                if (litDeliveryAddress != null)
                {
                    litDeliveryAddress.Text = Server.HtmlEncode(!string.IsNullOrWhiteSpace(sale.DeliveryAddress) ? sale.DeliveryAddress : custAddr);
                }

                if (rptInvoiceItems != null)
                {
                    rptInvoiceItems.DataSource = items;
                    rptInvoiceItems.DataBind();
                }

                decimal paid = new InvoicePaymentRepository().GetTotalPaidForSale(sale.SaleId);
                decimal balanceDue = sale.TotalAmount > paid ? sale.TotalAmount - paid : 0m;

                if (litSubTotal != null) litSubTotal.Text = FormatMoney(sale.SubTotal);
                if (litDiscount != null) litDiscount.Text = "-" + FormatMoney(sale.DiscountAmount);
                if (litTax != null) litTax.Text = FormatMoney(sale.TaxAmount);
                if (litGrandTotal != null) litGrandTotal.Text = FormatMoney(sale.TotalAmount);
                if (litPaidAmount != null) litPaidAmount.Text = FormatMoney(paid);
                if (litBalanceDue != null) litBalanceDue.Text = FormatMoney(balanceDue);

                if (litNotes != null)
                {
                    litNotes.Text = string.IsNullOrWhiteSpace(sale.Notes)
                        ? "Thank you for your business! Goods once sold will be accepted for return within 7 days with original invoice."
                        : Server.HtmlEncode(sale.Notes);
                }
                if (litCashierName != null) litCashierName.Text = Server.HtmlEncode(sale.CreatedByName ?? "Sales Representative");
            }
            catch (DataAccessException)
            {
                if (pnlNotFound != null) pnlNotFound.Visible = true;
                if (pnlInvoiceSheet != null) pnlInvoiceSheet.Visible = false;
            }
        }

        protected string FormatMoney(object val)
        {
            decimal amount = val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
            return CurrencySymbol + amount.ToString("N2", new CultureInfo("en-IN"));
        }
    }
}
