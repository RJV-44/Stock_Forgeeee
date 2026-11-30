<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintPurchaseOrder.aspx.cs" Inherits="Stock_Forgeeee.Purchases.PrintPurchaseOrder" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%= PageTitle %></title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/site.css") %>" rel="stylesheet" type="text/css" />
    <style id="dynamicPageStyle">
        @page { size: A4 portrait; margin: 12mm; }
    </style>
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
        .doc-sheet.receipt-mode {
            max-width: 420px;
            padding: 24px;
        }
        .doc-sheet.landscape-mode {
            max-width: 1120px;
        }
        .format-pills {
            display: inline-flex;
            background: #F3F4F6;
            border-radius: 6px;
            padding: 2px;
        }
        .format-pill {
            padding: 4px 12px;
            font-size: 12px;
            font-weight: 500;
            border: none;
            background: none;
            color: #4B5563;
            cursor: pointer;
            border-radius: 4px;
        }
        .format-pill.active {
            background: #ffffff;
            color: #111827;
            box-shadow: 0 1px 2px rgba(0,0,0,0.05);
            font-weight: 600;
        }
        .orient-btn {
            width: 32px;
            height: 32px;
            border-radius: 4px;
            border: 1px solid #E5E7EB;
            background: #ffffff;
            color: #9CA3AF;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
        }
        .orient-btn.active {
            border-color: #006C44;
            color: #006C44;
        }
        .po-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
            margin-bottom: 24px;
        }
        .po-table th {
            padding: 10px 12px;
            font-size: 11px;
            font-weight: 700;
            color: #4B5563;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border-bottom: 1px solid #E5E7EB;
            background: #FAFAFA;
        }
        .po-table td {
            padding: 12px;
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
        <div class="doc-toolbar">
            <a href="<%= BackToDetailsUrl %>" style="color: #374151; font-size: 13.5px; font-weight: 600; text-decoration: none; display: flex; align-items: center; gap: 8px;">
                <i class="bi bi-arrow-left"></i> Purchase Order Details
            </a>

            <div style="display: flex; align-items: center; gap: 16px;">
                <div class="format-pills">
                    <button type="button" class="format-pill active" onclick="setPaperSize('A4', this)">A4</button>
                    <button type="button" class="format-pill" onclick="setPaperSize('Letter', this)">Letter</button>
                    <button type="button" class="format-pill" onclick="setPaperSize('80mm auto', this)">Receipt</button>
                </div>
                <div style="display: flex; gap: 4px;">
                    <button type="button" id="btnPortrait" class="orient-btn active" onclick="setOrientation('portrait')" title="Portrait">
                        <i class="bi bi-file-earmark"></i>
                    </button>
                    <button type="button" id="btnLandscape" class="orient-btn" onclick="setOrientation('landscape')" title="Landscape">
                        <i class="bi bi-file-earmark-landscape"></i>
                    </button>
                </div>
            </div>

            <div style="display: flex; align-items: center; gap: 10px;">
                <button type="button" onclick="triggerPdfSave()" style="background: #ffffff; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; padding: 7px 16px; font-size: 13px; font-weight: 500; cursor: pointer; display: inline-flex; align-items: center; gap: 6px;">
                    <i class="bi bi-file-earmark-pdf"></i> Save PDF
                </button>
                <button type="button" onclick="window.print()" style="background: #005C3B; color: #ffffff; border: none; border-radius: 6px; padding: 8px 18px; font-size: 13px; font-weight: 600; cursor: pointer; display: inline-flex; align-items: center; gap: 6px;">
                    <i class="bi bi-printer"></i> Print
                </button>
            </div>
        </div>

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" style="max-width:600px;margin:40px auto;padding:20px;background:#FEE2E2;border:1px solid #FCA5A5;border-radius:8px;color:#991B1B;text-align:center;">
            Purchase order could not be found.
        </asp:Panel>

        <asp:Panel ID="pnlSheet" runat="server" CssClass="doc-sheet">
            <!-- Header Section -->
            <div style="display: flex; justify-content: space-between; align-items: flex-start; padding-bottom: 24px; border-bottom: 1px solid #E5E7EB; margin-bottom: 24px;">
                <div style="display: flex; align-items: flex-start; gap: 14px;">
                    <div style="width: 44px; height: 44px; border-radius: 8px; background: #EAF8EF; color: #006C44; display: flex; align-items: center; justify-content: center; font-size: 20px; font-weight: 800;">SF</div>
                    <div>
                        <div style="font-size: 18px; font-weight: 700; color: #006C44;"><asp:Literal ID="litStoreName" runat="server" /></div>
                        <div style="font-size: 12.5px; color: #4B5563; margin-top: 3px;"><asp:Literal ID="litStoreAddress" runat="server" /></div>
                        <div style="font-size: 12.5px; color: #4B5563;">GSTIN: <asp:Literal ID="litStoreGstin" runat="server" /></div>
                        <div style="font-size: 12.5px; color: #4B5563;"><asp:Literal ID="litStoreContact" runat="server" /></div>
                    </div>
                </div>

                <div style="text-align: right;">
                    <div style="font-size: 16px; font-weight: 700; color: #111827; letter-spacing: 0.5px;">PURCHASE ORDER</div>
                    <div style="font-size: 13px; color: #4B5563; margin-top: 4px;"><strong>PO NUMBER:</strong> <asp:Literal ID="litPoNumber" runat="server" /></div>
                    <div style="font-size: 13px; color: #4B5563;"><strong>ORDER DATE:</strong> <asp:Literal ID="litOrderDate" runat="server" /></div>
                    <div style="margin-top: 6px; font-size: 12.5px; color: #4B5563;">
                        <strong>STATUS:</strong>
                        <span style="font-size: 11px; font-weight: 600; padding: 3px 10px; background: #E5E7EB; color: #374151; border-radius: 4px; display: inline-block; text-transform: uppercase;">
                            <asp:Literal ID="litStatus" runat="server" />
                        </span>
                    </div>
                </div>
            </div>

            <!-- 3 Columns Info Strip -->
            <div style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 24px; margin-bottom: 28px;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">SUPPLIER</div>
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827;"><asp:Literal ID="litSupplierName" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-top: 2px;"><asp:Literal ID="litSupplierAddress" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563;">GSTIN: <asp:Literal ID="litSupplierGstin" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563;"><asp:Literal ID="litSupplierContact" runat="server" /></div>
                </div>

                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">DELIVER TO</div>
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827;"><asp:Literal ID="litDeliverToName" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-top: 2px;"><asp:Literal ID="litDeliveryAddress" runat="server" /></div>
                </div>

                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">ORDER DETAILS</div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 4px;"><strong>Expected:</strong> <asp:Literal ID="litExpectedDelivery" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 4px;"><strong>Shipping:</strong> <asp:Literal ID="litShippingMethod" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 4px;"><strong>Payment Terms:</strong> <asp:Literal ID="litPaymentTerms" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563;"><strong>Payment Status:</strong> <asp:Literal ID="litPaymentStatus" runat="server" /></div>
                </div>
            </div>

            <!-- Items Table -->
            <table class="po-table">
                <thead>
                    <tr>
                        <th style="width: 5%;">#</th>
                        <th style="width: 34%;">PRODUCT</th>
                        <th style="width: 18%;">SKU</th>
                        <th style="width: 10%; text-align: center;">QTY</th>
                        <th style="width: 10%; text-align: center;">RCVD / REJ</th>
                        <th style="width: 11%; text-align: right;">UNIT COST</th>
                        <th style="width: 12%; text-align: right;">TOTAL</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptItems" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td style="color: #6B7280;"><%# Container.ItemIndex + 1 %></td>
                                <td style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></td>
                                <td style="color: #6B7280; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></td>
                                <td style="text-align: center; font-weight: 600;"><%# Eval("Quantity") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %></td>
                                <td style="text-align: center; color: #4B5563;"><%# Eval("ReceivedQuantity") %> / <%# Eval("RejectedQuantity") %></td>
                                <td style="text-align: right;"><%# FormatMoney(Eval("UnitCost")) %></td>
                                <td style="text-align: right; font-weight: 700; color: #111827;"><%# FormatMoney(Eval("TotalCost")) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <!-- Financial Summary -->
            <div style="display: flex; justify-content: flex-end; margin-bottom: 32px;">
                <div style="width: 340px;">
                    <div style="display: flex; justify-content: space-between; padding: 5px 0; font-size: 13.5px; color: #4B5563;"><span>Subtotal</span><strong><asp:Literal ID="litSubTotal" runat="server" /></strong></div>
                    <div style="display: flex; justify-content: space-between; padding: 5px 0; font-size: 13.5px; color: #DC2626;"><span>Discount</span><strong><asp:Literal ID="litDiscount" runat="server" /></strong></div>
                    <div style="display: flex; justify-content: space-between; padding: 5px 0; font-size: 13.5px; color: #4B5563;"><span>Tax</span><strong><asp:Literal ID="litTax" runat="server" /></strong></div>
                    <div style="display: flex; justify-content: space-between; align-items: center; padding: 12px 16px; margin-top: 8px; background: #EAF8EF; border-radius: 6px; color: #15803D;">
                        <span style="font-size: 13.5px; font-weight: 700; text-transform: uppercase;">GRAND TOTAL</span>
                        <span style="font-size: 19px; font-weight: 800;"><asp:Literal ID="litGrandTotal" runat="server" /></span>
                    </div>
                    <div style="display: flex; justify-content: space-between; padding: 8px 4px 0; font-size: 12.5px; color: #4B5563;">
                        <span>Paid: <strong><asp:Literal ID="litPaidAmount" runat="server" /></strong></span>
                        <span>Balance Due: <strong style="color:#B45309"><asp:Literal ID="litBalanceDue" runat="server" /></strong></span>
                    </div>
                </div>
            </div>

            <!-- Terms & Signatures -->
            <div style="border-top: 1px solid #E5E7EB; padding-top: 28px; margin-top: 24px; display: grid; grid-template-columns: 1.2fr 1fr; gap: 48px; align-items: flex-end;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 8px;">TERMS &amp; NOTES</div>
                    <div style="font-size: 12.5px; color: #4B5563; line-height: 1.7;"><asp:Literal ID="litNotes" runat="server" /></div>
                </div>

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 28px; text-align: center;">
                    <div>
                        <div style="border-top: 1px solid #D1D5DB; width: 100%; margin: 0 auto 8px;"></div>
                        <div style="font-size: 11px; color: #6B7280; margin-bottom: 4px;">Prepared By</div>
                        <div style="font-size: 13.5px; font-weight: 600; color: #111827;"><asp:Literal ID="litPreparedBy" runat="server" /></div>
                    </div>
                    <div>
                        <div style="border-top: 1px solid #D1D5DB; width: 100%; margin: 0 auto 8px;"></div>
                        <div style="font-size: 11px; color: #6B7280; margin-bottom: 4px;">Approved By</div>
                        <div style="font-size: 13.5px; font-weight: 600; color: #111827;"><asp:Literal ID="litApprovedBy" runat="server" /></div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </form>

    <script>
        var currentPaperSize = 'A4';
        var currentOrientation = 'portrait';

        function applyPrintLayout() {
            var styleTag = document.getElementById('dynamicPageStyle');
            var sheet = document.getElementById('<%= pnlSheet.ClientID %>');
            if (styleTag) {
                styleTag.textContent = currentPaperSize === '80mm auto'
                    ? '@page { size: 80mm auto; margin: 4mm; }'
                    : '@page { size: ' + currentPaperSize + ' ' + currentOrientation + '; margin: 12mm; }';
            }
            if (sheet) {
                sheet.classList.remove('receipt-mode', 'landscape-mode');
                if (currentPaperSize === '80mm auto') {
                    sheet.classList.add('receipt-mode');
                } else if (currentOrientation === 'landscape') {
                    sheet.classList.add('landscape-mode');
                }
            }
        }

        function setPaperSize(size, btn) {
            currentPaperSize = size;
            document.querySelectorAll('.format-pill').forEach(function (b) { b.classList.remove('active'); });
            if (btn) btn.classList.add('active');
            applyPrintLayout();
        }

        function setOrientation(orient) {
            currentOrientation = orient;
            document.getElementById('btnPortrait').classList.toggle('active', orient === 'portrait');
            document.getElementById('btnLandscape').classList.toggle('active', orient === 'landscape');
            applyPrintLayout();
        }

        function triggerPdfSave() {
            applyPrintLayout();
            window.print();
        }
    </script>
</body>
</html>
