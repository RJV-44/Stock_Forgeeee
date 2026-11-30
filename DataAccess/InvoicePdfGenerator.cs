using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    public static class InvoicePdfGenerator
    {
        static InvoicePdfGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static byte[] GenerateInvoicePdf(Sale sale, Customer customer, IList<SaleItem> items, StoreSettings settings)
        {
            if (sale == null) throw new ArgumentNullException("sale");
            if (items == null) items = new List<SaleItem>();

            string currency = settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol) ? settings.CurrencySymbol : "Rs. ";
            string storeName = settings != null && !string.IsNullOrWhiteSpace(settings.BusinessName) ? settings.BusinessName : "StockForge Hardware";
            string storeAddress = settings != null ? ((settings.Address ?? "") + ", " + (settings.City ?? "") + " " + (settings.State ?? "") + " " + (settings.PostalCode ?? "")).Trim(',', ' ') : "Warehouse";
            string storeGst = settings != null && !string.IsNullOrWhiteSpace(settings.Gstin) ? settings.Gstin : "N/A";
            string storeContact = settings != null ? ((settings.BusinessEmail ?? "") + " | " + (settings.BusinessPhone ?? "")).Trim(' ', '|') : "";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    // Header
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text(storeName).FontSize(18).Bold().FontColor("#006C44");
                            col.Item().Text(storeAddress).FontSize(9).FontColor(Colors.Grey.Darken1);
                            col.Item().Text("GSTIN: " + storeGst).FontSize(9).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(storeContact))
                                col.Item().Text(storeContact).FontSize(9).FontColor(Colors.Grey.Darken1);
                        });

                        row.ConstantItem(200).Column(col =>
                        {
                            col.Item().AlignRight().Text("TAX INVOICE").FontSize(20).Bold().FontColor("#111827");
                            col.Item().AlignRight().Text("Invoice: " + sale.InvoiceNumber).FontSize(10).Bold();
                            col.Item().AlignRight().Text("Date: " + sale.SaleDate.ToString("dd MMM yyyy")).FontSize(9).FontColor(Colors.Grey.Darken2);
                            col.Item().AlignRight().Text("Status: " + sale.OrderStatus).FontSize(9).FontColor(Colors.Grey.Darken2);
                            col.Item().AlignRight().Text("Payment: " + sale.PaymentStatus).FontSize(9).Bold().FontColor(sale.PaymentStatus == "Paid" ? "#15803D" : "#B45309");
                        });
                    });

                    // Content
                    page.Content().PaddingVertical(16).Column(col =>
                    {
                        // Customer info
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().PaddingVertical(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("BILLED TO:").FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                                c.Item().Text(customer != null ? customer.CustomerName : sale.CustomerName).Bold().FontSize(11);
                                if (customer != null && !string.IsNullOrWhiteSpace(customer.CompanyName))
                                    c.Item().Text(customer.CompanyName).FontSize(9).FontColor(Colors.Grey.Darken2);
                                string custAddr = customer != null ? ((customer.Address ?? "") + ", " + (customer.City ?? "") + " " + (customer.State ?? "") + " " + (customer.PostalCode ?? "")).Trim(',', ' ') : "";
                                if (!string.IsNullOrWhiteSpace(custAddr))
                                    c.Item().Text(custAddr).FontSize(9).FontColor(Colors.Grey.Darken2);
                                if (customer != null && !string.IsNullOrWhiteSpace(customer.ContactPhone))
                                    c.Item().Text("Phone: " + customer.ContactPhone).FontSize(9).FontColor(Colors.Grey.Darken2);
                                if (customer != null && !string.IsNullOrWhiteSpace(customer.Gstin))
                                    c.Item().Text("GSTIN: " + customer.Gstin).FontSize(9).FontColor(Colors.Grey.Darken2);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("DELIVERY & PAYMENT:").FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                                c.Item().Text("Payment Method: " + sale.PaymentMethod).FontSize(9);
                                if (!string.IsNullOrWhiteSpace(sale.DeliveryAddress))
                                    c.Item().Text("Deliver to: " + sale.DeliveryAddress).FontSize(9).FontColor(Colors.Grey.Darken2);
                            });
                        });

                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().PaddingTop(12);

                        // Items Table
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(24);
                                columns.RelativeColumn(4);
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(45);
                                columns.ConstantColumn(75);
                                columns.ConstantColumn(50);
                                columns.ConstantColumn(75);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("#").Bold().FontSize(9);
                                header.Cell().Text("Item Description").Bold().FontSize(9);
                                header.Cell().Text("HSN/SAC").Bold().FontSize(9);
                                header.Cell().AlignCenter().Text("Qty").Bold().FontSize(9);
                                header.Cell().AlignRight().Text("Rate").Bold().FontSize(9);
                                header.Cell().AlignRight().Text("Tax %").Bold().FontSize(9);
                                header.Cell().AlignRight().Text("Total").Bold().FontSize(9);

                                header.Cell().ColumnSpan(7).PaddingVertical(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            });

                            for (int i = 0; i < items.Count; i++)
                            {
                                SaleItem item = items[i];
                                table.Cell().Text((i + 1).ToString()).FontSize(9).FontColor(Colors.Grey.Darken1);
                                table.Cell().Column(c =>
                                {
                                    c.Item().Text(item.ProductName ?? "Product #" + item.ProductId).Bold().FontSize(9);
                                    if (!string.IsNullOrWhiteSpace(item.Sku))
                                        c.Item().Text("SKU: " + item.Sku).FontSize(8).FontColor(Colors.Grey.Darken1);
                                });
                                table.Cell().Text(item.HsnSacCode ?? "-").FontSize(8).FontColor(Colors.Grey.Darken1);
                                table.Cell().AlignCenter().Text(item.Quantity.ToString()).FontSize(9);
                                table.Cell().AlignRight().Text(item.UnitPrice.ToString("N2", CultureInfo.InvariantCulture)).FontSize(9);
                                table.Cell().AlignRight().Text(item.TaxRate.ToString("0.#") + "%").FontSize(9);
                                table.Cell().AlignRight().Text(item.TotalAmount.ToString("N2", CultureInfo.InvariantCulture)).Bold().FontSize(9);
                            }
                        });

                        col.Item().PaddingTop(16).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Totals Summary
                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem(2).Column(c =>
                            {
                                c.Item().Text("TERMS & CONDITIONS:").FontSize(8).Bold().FontColor(Colors.Grey.Darken2);
                                c.Item().Text(!string.IsNullOrWhiteSpace(sale.Notes) ? sale.Notes : "1. Goods once sold are accepted for return within 7 days with invoice.\n2. Warranty handled by manufacturer.").FontSize(8).FontColor(Colors.Grey.Darken1);
                            });

                            row.RelativeItem(1).Column(c =>
                            {
                                c.Item().Row(r => { r.RelativeItem().Text("Subtotal:").FontSize(9); r.RelativeItem().AlignRight().Text(currency + sale.SubTotal.ToString("N2", CultureInfo.InvariantCulture)).FontSize(9); });
                                if (sale.DiscountAmount > 0)
                                    c.Item().Row(r => { r.RelativeItem().Text("Discount:").FontSize(9); r.RelativeItem().AlignRight().Text("-" + currency + sale.DiscountAmount.ToString("N2", CultureInfo.InvariantCulture)).FontSize(9).FontColor(Colors.Red.Medium); });
                                c.Item().Row(r => { r.RelativeItem().Text("Tax (GST):").FontSize(9); r.RelativeItem().AlignRight().Text(currency + sale.TaxAmount.ToString("N2", CultureInfo.InvariantCulture)).FontSize(9); });
                                c.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                                c.Item().Row(r => { r.RelativeItem().Text("Total Amount:").Bold().FontSize(11); r.RelativeItem().AlignRight().Text(currency + sale.TotalAmount.ToString("N2", CultureInfo.InvariantCulture)).Bold().FontSize(12).FontColor("#006C44"); });
                            });
                        });
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated by StockForge - Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            using (var stream = new MemoryStream())
            {
                document.GeneratePdf(stream);
                return stream.ToArray();
            }
        }
    }
}
