<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="Stock_Forgeeee.Sales.Invoice" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><asp:Literal ID="litPageTitle" runat="server" Text="Invoice - StockForge" /></title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/site.css") %>" rel="stylesheet" type="text/css" />
    <style>
        body {
            background: #EFF2F5;
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
            margin: 0;
            padding: 0;
            color: #1F2937;
        }
        .doc-toolbar {
            background: #ffffff;
            border-bottom: 1px solid #E5E7EB;
            padding: 12px 32px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            position: sticky;
            top: 0;
            z-index: 1000;
        }
        .doc-sheet {
            background: #ffffff;
            max-width: 860px;
            margin: 32px auto 60px;
            padding: 44px 48px;
            border: 1px solid #E5E7EB;
            box-shadow: 0 4px 20px rgba(0,0,0,0.05);
            border-radius: 6px;
        }
        .invoice-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
            margin-bottom: 24px;
        }
        .invoice-table th {
            padding: 10px 14px;
            font-size: 11px;
            font-weight: 700;
            color: #4B5563;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border-bottom: 1px solid #E5E7EB;
            background: #FAFAFA;
        }
        .invoice-table td {
            padding: 14px;
            border-bottom: 1px solid #F3F4F6;
            vertical-align: middle;
        }
        @media print {
            .doc-toolbar { display: none !important; }
            body { background: #ffffff !important; }
            .doc-sheet {
                border: none !important;
                box-shadow: none !important;
                margin: 0 !important;
                padding: 0 !important;
                max-width: 100% !important;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Top Toolbar -->
        <div class="doc-toolbar">
            <a href="<%= BackToSaleUrl %>" style="color: #374151; font-size: 13.5px; font-weight: 600; text-decoration: none; display: flex; align-items: center; gap: 8px;">
                <i class="bi bi-arrow-left"></i> Back to Sale Details
            </a>

            <div style="display: flex; align-items: center; gap: 10px;">
                <a href="<%= ResolveUrl("~/Sales/Invoice.aspx?id=" + Request.QueryString["id"] + "&download=pdf") %>" style="background: #ffffff; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; padding: 7px 16px; font-size: 13px; font-weight: 500; text-decoration: none; display: inline-flex; align-items: center; gap: 6px;">
                    <i class="bi bi-download"></i> Download PDF
                </a>
                <button type="button" onclick="window.print()" style="background: #005C3B; color: #ffffff; border: none; border-radius: 6px; padding: 8px 18px; font-size: 13px; font-weight: 600; cursor: pointer; display: inline-flex; align-items: center; gap: 6px;">
                    <i class="bi bi-printer"></i> Print Invoice
                </button>
            </div>
        </div>

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" style="max-width: 600px; margin: 60px auto; padding: 30px; background: #ffffff; border: 1px solid #E5E7EB; border-radius: 8px; text-align: center;">
            <i class="bi bi-exclamation-circle" style="font-size: 40px; color: #DC2626;"></i>
            <h2 style="margin: 12px 0 6px 0; font-size: 20px; color: #111827;">Invoice Not Found</h2>
            <p style="color: #6B7280; font-size: 14px; margin-bottom: 20px;">The requested invoice or sale order could not be located in the database.</p>
            <a href="<%= ResolveUrl("~/Sales/SalesList.aspx") %>" style="padding: 8px 18px; background: #006C44; color: #ffffff; text-decoration: none; border-radius: 6px; font-size: 13px; font-weight: 600;">Return to Sales List</a>
        </asp:Panel>

        <!-- Centered Invoice Sheet Container -->
        <asp:Panel ID="pnlInvoiceSheet" runat="server" CssClass="doc-sheet">
            <!-- Header Section -->
            <div style="display: flex; justify-content: space-between; align-items: flex-start; padding-bottom: 24px; border-bottom: 1px solid #E5E7EB; margin-bottom: 24px; flex-wrap: wrap; gap: 16px;">
                <!-- Left: Logo & Company Address -->
                <div style="display: flex; align-items: flex-start; gap: 14px;">
                    <div style="width: 44px; height: 44px; border-radius: 8px; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                        <svg width="42" height="42" viewBox="0 0 40 40" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <rect width="40" height="40" rx="8" fill="#EAF8EF"/>
                            <rect x="8" y="10" width="10" height="8" rx="2" fill="#006C44"/>
                            <rect x="20" y="10" width="12" height="8" rx="2" fill="#86EFAC"/>
                            <rect x="8" y="20" width="12" height="8" rx="2" fill="#86EFAC"/>
                            <rect x="22" y="20" width="10" height="8" rx="2" fill="#006C44"/>
                            <circle cx="13" cy="14" r="1.5" fill="#FFFFFF"/>
                            <circle cx="27" cy="24" r="1.5" fill="#FFFFFF"/>
                        </svg>
                    </div>
                    <div>
                        <div style="font-size: 20px; font-weight: 700; color: #111827; letter-spacing: -0.3px;">
                            <asp:Literal ID="litStoreName" runat="server" Text="StockForge Hardware" />
                        </div>
                        <div style="font-size: 12.5px; color: #4B5563; margin-top: 3px;">
                            <asp:Literal ID="litStoreAddress" runat="server" />
                        </div>
                        <div style="font-size: 12.5px; color: #4B5563;">
                            GSTIN: <asp:Literal ID="litStoreGstin" runat="server" />
                        </div>
                        <div style="font-size: 12px; color: #6B7280; margin-top: 2px;">
                            <asp:Literal ID="litStoreContact" runat="server" />
                        </div>
                    </div>
                </div>

                <!-- Right: Invoice Title, Badge & Meta -->
                <div style="text-align: right;">
                    <div style="font-size: 26px; font-weight: 800; color: #111827; letter-spacing: 0.5px; line-height: 1;">TAX INVOICE</div>
                    <div style="margin: 6px 0 8px;">
                        <span style="font-size: 11px; font-weight: 700; padding: 2px 10px; background: #EAF8EF; color: #15803D; border-radius: 4px; display: inline-block;">
                            <asp:Literal ID="litPaymentStatus" runat="server" Text="PAID" />
                        </span>
                    </div>
                    <div style="font-size: 13px; color: #4B5563; margin-top: 2px;">
                        <strong>INVOICE:</strong> <asp:Literal ID="litInvoiceNumber" runat="server" />
                    </div>
                    <div style="font-size: 13px; color: #4B5563;">
                        <strong>DATE:</strong> <asp:Literal ID="litSaleDate" runat="server" />
                    </div>
                    <div style="font-size: 13px; color: #4B5563;">
                        <strong>STATUS:</strong> <asp:Literal ID="litOrderStatus" runat="server" />
                    </div>
                </div>
            </div>

            <!-- Customer & Delivery Section -->
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 24px; margin-bottom: 24px;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px; letter-spacing: 0.5px;">BILLED TO</div>
                    <div style="font-size: 14.5px; font-weight: 700; color: #111827;">
                        <asp:Literal ID="litCustomerName" runat="server" />
                    </div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-top: 2px;">
                        <asp:Literal ID="litCustomerCompany" runat="server" />
                    </div>
                    <div style="font-size: 12.5px; color: #4B5563;">
                        <asp:Literal ID="litCustomerAddress" runat="server" />
                    </div>
                    <div style="font-size: 12.5px; color: #4B5563;">
                        Phone: <asp:Literal ID="litCustomerPhone" runat="server" /> &bull; Email: <asp:Literal ID="litCustomerEmail" runat="server" />
                    </div>
                    <div style="font-size: 12.5px; color: #4B5563;">
                        GSTIN: <asp:Literal ID="litCustomerGstin" runat="server" />
                    </div>
                </div>

                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px; letter-spacing: 0.5px;">DELIVERY ADDRESS</div>
                    <div style="font-size: 13px; color: #374151; line-height: 1.5;">
                        <asp:Literal ID="litDeliveryAddress" runat="server" />
                    </div>
                    <div style="margin-top: 10px; font-size: 12.5px; color: #4B5563;">
                        <strong>Payment Method:</strong> <asp:Literal ID="litPaymentMethod" runat="server" />
                    </div>
                </div>
            </div>

            <!-- Line Items Table -->
            <table class="invoice-table">
                <thead>
                    <tr>
                        <th style="width: 5%;">#</th>
                        <th style="width: 42%;">PRODUCT &amp; DESCRIPTION</th>
                        <th style="width: 12%;">HSN/SAC</th>
                        <th style="width: 8%; text-align: center;">QTY</th>
                        <th style="width: 12%; text-align: right;">RATE</th>
                        <th style="width: 9%; text-align: right;">TAX</th>
                        <th style="width: 12%; text-align: right;">TOTAL</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptInvoiceItems" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td style="color: #6B7280;"><%# Container.ItemIndex + 1 %></td>
                                <td>
                                    <div style="font-weight: 600; color: #111827;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %>
                                    </div>
                                    <div style="font-size: 11.5px; color: #6B7280; margin-top: 2px;">
                                        SKU: <%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %>
                                    </div>
                                </td>
                                <td style="color: #6B7280;">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("HsnSacCode") ?? "-")) %>
                                </td>
                                <td style="text-align: center; font-weight: 600; color: #111827;">
                                    <%# Eval("Quantity") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure") ?? "")) %>
                                </td>
                                <td style="text-align: right;">
                                    <%# FormatMoney(Eval("UnitPrice")) %>
                                </td>
                                <td style="text-align: right; color: #6B7280;">
                                    <%# Convert.ToDecimal(Eval("TaxRate")).ToString("0.##") %>%
                                </td>
                                <td style="text-align: right; font-weight: 600; color: #111827;">
                                    <%# FormatMoney(Eval("TotalAmount")) %>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <!-- Bottom Summary Grid -->
            <div style="display: grid; grid-template-columns: 1.25fr 1fr; gap: 32px; margin-bottom: 28px;">
                <!-- Left: Terms & Notes -->
                <div>
                    <div style="border: 1px solid #E5E7EB; border-radius: 6px; padding: 16px; margin-bottom: 16px;">
                        <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">TERMS &amp; NOTES</div>
                        <div style="font-size: 12px; color: #4B5563; line-height: 1.6;">
                            <asp:Literal ID="litNotes" runat="server" />
                        </div>
                    </div>
                    <div style="font-size: 12px; color: #6B7280;">
                        Issued by: <strong><asp:Literal ID="litCashierName" runat="server" /></strong>
                    </div>
                </div>

                <!-- Right: Financial Breakdown Card -->
                <div>
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 6px; padding: 16px;">
                        <div style="display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: #4B5563;">
                            <span>Subtotal</span>
                            <strong style="color: #111827;"><asp:Literal ID="litSubTotal" runat="server" /></strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: #DC2626;">
                            <span>Discount</span>
                            <strong><asp:Literal ID="litDiscount" runat="server" /></strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: #4B5563;">
                            <span>GST (Tax)</span>
                            <strong style="color: #111827;"><asp:Literal ID="litTax" runat="server" /></strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; align-items: center; padding: 12px 0 10px; border-top: 1px solid #E5E7EB; margin-top: 8px;">
                            <span style="font-size: 14.5px; font-weight: 700; color: #111827;">Grand Total</span>
                            <span style="font-size: 20px; font-weight: 800; color: #006C44;"><asp:Literal ID="litGrandTotal" runat="server" /></span>
                        </div>
                        <div style="display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: #15803D;">
                            <span>Paid Amount</span>
                            <strong><asp:Literal ID="litPaidAmount" runat="server" /></strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: #DC2626;">
                            <span>Balance Due</span>
                            <strong><asp:Literal ID="litBalanceDue" runat="server" /></strong>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Footer Section -->
            <div style="display: flex; justify-content: space-between; align-items: center; border-top: 1px solid #E5E7EB; padding-top: 16px; font-size: 11.5px; color: #9CA3AF;">
                <div>Generated on <%= DateTime.Now.ToString("dd/MM/yyyy HH:mm") %></div>
                <div style="display: flex; align-items: center; gap: 6px;">
                    <i class="bi bi-file-earmark-text"></i> Powered by StockForge
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
