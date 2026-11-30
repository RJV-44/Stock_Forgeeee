<%@ Page Title="Purchase Order Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PurchaseOrderDetails.aspx.cs" Inherits="Stock_Forgeeee.Purchases.PurchaseOrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1280px; margin: 0 auto;">
        <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
            <a href="<%= ResolveUrl("~/Purchases/MyPurchase.aspx") %>" style="color: #6B7280; text-decoration: none;">Purchases</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 600;"><asp:Literal ID="litBreadcrumbPo" runat="server" /></span>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; flex-wrap: wrap; gap: 12px;">
            <div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0;">
                        Purchase Order #<asp:Literal ID="litPoNumber" runat="server" />
                    </h1>
                    <span style="display: inline-block; padding: 3px 10px; background: #F3F4F6; border: 1px solid #E5E7EB; border-radius: 9999px; font-size: 12px; font-weight: 600; color: #374151;">
                        <asp:Literal ID="litStatusPill" runat="server" />
                    </span>
                    <span style="display: inline-block; padding: 3px 10px; background: #FEF3C7; border: 1px solid #FCD34D; border-radius: 9999px; font-size: 12px; font-weight: 600; color: #92400E;">
                        <asp:Literal ID="litPaymentPill" runat="server" />
                    </span>
                </div>
                <div class="sf-page-subtitle" style="font-size: 13.5px; color: #4B5563; margin-top: 4px;">
                    Supplier: <asp:Literal ID="litSupplierSubtitle" runat="server" />
                </div>
            </div>
            <div class="sf-header-actions" style="display: flex; align-items: center; gap: 8px; flex-wrap: wrap;">
                <asp:Button ID="btnApprovePo" runat="server" Text="Approve PO" OnClick="btnApprovePo_Click" CausesValidation="false"
                    style="padding: 7px 14px; background: #EFF6FF; border: 1px solid #BFDBFE; border-radius: 6px; font-size: 13px; font-weight: 600; color: #1D4ED8; cursor: pointer;" />
                <a href="<%= EditUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none; <%= ShowEditLink ? "" : "display:none;" %>">
                    <i class="bi bi-pencil" style="font-size: 12px;"></i> Edit
                </a>
                <a href="<%= PrintUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    <i class="bi bi-printer" style="font-size: 12px;"></i> Print / PDF
                </a>
                <a href="<%= ReceiveUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 16px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; text-decoration: none; <%= ShowReceiveLink ? "" : "display:none;" %>">
                    Receive Purchase
                </a>
                <asp:Button ID="btnCancelPo" runat="server" Text="Cancel PO" OnClick="btnCancelPo_Click" CausesValidation="false"
                    OnClientClick="return confirm('Cancel this purchase order?');"
                    style="padding: 7px 14px; background: #FFFFFF; border: 1px solid #FCA5A5; border-radius: 6px; font-size: 13px; font-weight: 600; color: #DC2626; cursor: pointer;" />
            </div>
        </div>

        <asp:Panel ID="pnlDetailsBody" runat="server">
            <!-- Info Strip -->
            <div style="display: grid; grid-template-columns: 2.3fr 1fr; gap: 20px; margin-bottom: 24px;">
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 22px;">
                    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px;">
                        <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">Order Date</div><div style="font-size: 14.5px; font-weight: 600;"><asp:Literal ID="litOrderDate" runat="server" /></div></div>
                        <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">Expected Delivery</div><div style="font-size: 14.5px; font-weight: 600;"><asp:Literal ID="litExpectedDate" runat="server" /></div></div>
                        <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">Shipping Method</div><div style="font-size: 14.5px; font-weight: 600;"><asp:Literal ID="litShippingMethod" runat="server" /></div></div>
                        <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">Created By</div><div style="font-size: 14.5px; font-weight: 600;"><asp:Literal ID="litCreatedBy" runat="server" /></div></div>
                    </div>
                    <div style="margin-top: 14px; padding-top: 14px; border-top: 1px solid #F3F4F6; font-size: 12.5px; color: #4B5563;">
                        <strong>Notes:</strong> <asp:Literal ID="litNotes" runat="server" />
                    </div>
                </div>

                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                    <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 8px;">Supplier Details</div>
                    <div style="font-size: 15px; font-weight: 700; color: #111827; margin-bottom: 4px;"><asp:Literal ID="litSupplierName" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 2px;"><asp:Literal ID="litSupplierContact" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 2px;"><asp:Literal ID="litSupplierPhone" runat="server" /></div>
                    <div style="font-size: 12.5px; color: #4B5563; margin-bottom: 12px;"><asp:Literal ID="litSupplierEmail" runat="server" /></div>
                    <a href="<%= SupplierDetailsUrl %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none;">
                        View Supplier Details <i class="bi bi-arrow-right"></i>
                    </a>
                </div>
            </div>

            <!-- Order Items -->
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; margin-bottom: 24px; overflow: hidden;">
                <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; font-size: 15px; font-weight: 700; color: #111827;">Order Items</div>
                <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                    <thead>
                        <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; color: #6B7280; font-size: 11px; font-weight: 600; text-transform: uppercase;">
                            <th style="padding: 12px 20px;">Product</th>
                            <th style="padding: 12px 14px; text-align: right;">Ordered</th>
                            <th style="padding: 12px 14px; text-align: right;">Received</th>
                            <th style="padding: 12px 14px; text-align: right;">Rejected</th>
                            <th style="padding: 12px 14px; text-align: right;">Open Qty</th>
                            <th style="padding: 12px 14px; text-align: right;">Unit Cost</th>
                            <th style="padding: 12px 20px; text-align: right;">Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptOrderItems" runat="server">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6;">
                                    <td style="padding: 14px 20px;">
                                        <div style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></div>
                                        <div style="font-size: 11.5px; color: #6B7280; font-family: monospace;">SKU: <%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                    </td>
                                    <td style="padding: 14px; text-align: right; font-weight: 600;"><%# Eval("Quantity") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %></td>
                                    <td style="padding: 14px; text-align: right; color: #15803D; font-weight: 600;"><%# Eval("ReceivedQuantity") %></td>
                                    <td style="padding: 14px; text-align: right; color: #DC2626; font-weight: 600;"><%# Eval("RejectedQuantity") %></td>
                                    <td style="padding: 14px; text-align: right; color: #4B5563;"><%# Eval("RemainingQuantity") %></td>
                                    <td style="padding: 14px; text-align: right;"><%# FormatMoney(Eval("UnitCost")) %></td>
                                    <td style="padding: 14px 20px; text-align: right; font-weight: 700;"><%# FormatMoney(Eval("TotalCost")) %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoItems" runat="server" Visible="false" style="padding: 20px; text-align: center; color: #6B7280;">No line items found for this purchase order.</asp:Panel>
            </div>

            <!-- Bottom Grid: GRN History, Payments & Financials -->
            <div style="display: grid; grid-template-columns: 1.4fr 1fr; gap: 20px; align-items: start;">
                <div style="display: flex; flex-direction: column; gap: 20px;">
                    <!-- Goods Receipts History -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 12px;">Goods Receipt History (GRNs)</div>
                        <table style="width: 100%; border-collapse: collapse; font-size: 12.5px;">
                            <thead>
                                <tr style="border-bottom: 1px solid #E5E7EB; color: #6B7280; text-align: left;">
                                    <th style="padding: 8px 6px;">GRN #</th>
                                    <th style="padding: 8px 6px;">Date</th>
                                    <th style="padding: 8px 6px; text-align: center;">Good</th>
                                    <th style="padding: 8px 6px; text-align: center;">Damaged</th>
                                    <th style="padding: 8px 6px; text-align: center;">Rejected</th>
                                    <th style="padding: 8px 6px;">Notes</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptReceipts" runat="server">
                                    <ItemTemplate>
                                        <tr style="border-bottom: 1px solid #F3F4F6;">
                                            <td style="padding: 10px 6px; font-weight: 600; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("ReceiptNumber"))) %></td>
                                            <td style="padding: 10px 6px;"><%# ((DateTime)Eval("ReceiptDate")).ToString("dd MMM yyyy") %></td>
                                            <td style="padding: 10px 6px; text-align: center; color: #15803D; font-weight: 700;"><%# Eval("GoodQuantity") %></td>
                                            <td style="padding: 10px 6px; text-align: center; color: #B45309; font-weight: 700;"><%# Eval("DamagedQuantity") %></td>
                                            <td style="padding: 10px 6px; text-align: center; color: #DC2626; font-weight: 700;"><%# Eval("RejectedQuantity") %></td>
                                            <td style="padding: 10px 6px; color: #4B5563;"><%# Server.HtmlEncode(Convert.ToString(Eval("Notes")) ?? "-") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:Panel ID="pnlNoReceipts" runat="server" Visible="false" style="padding: 16px; text-align: center; color: #6B7280; font-size: 12.5px;">No goods receipts recorded yet.</asp:Panel>
                    </div>

                    <!-- Supplier Payment History -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 12px;">Supplier Payment History</div>
                        <table style="width: 100%; border-collapse: collapse; font-size: 12.5px;">
                            <thead>
                                <tr style="border-bottom: 1px solid #E5E7EB; color: #6B7280; text-align: left;">
                                    <th style="padding: 8px 6px;">Date</th>
                                    <th style="padding: 8px 6px;">Method</th>
                                    <th style="padding: 8px 6px;">Reference</th>
                                    <th style="padding: 8px 6px; text-align: right;">Amount Paid</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptPayments" runat="server">
                                    <ItemTemplate>
                                        <tr style="border-bottom: 1px solid #F3F4F6;">
                                            <td style="padding: 10px 6px;"><%# ((DateTime)Eval("PaymentDate")).ToString("dd MMM yyyy") %></td>
                                            <td style="padding: 10px 6px;"><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
                                            <td style="padding: 10px 6px; font-family: monospace; color: #4B5563;"><%# Server.HtmlEncode(Convert.ToString(Eval("TransactionReference")) ?? "-") %></td>
                                            <td style="padding: 10px 6px; text-align: right; font-weight: 700; color: #15803D;"><%# FormatMoney(Eval("AmountPaid")) %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:Panel ID="pnlNoPayments" runat="server" Visible="false" style="padding: 16px; text-align: center; color: #6B7280; font-size: 12.5px;">No supplier payments recorded for this PO.</asp:Panel>
                    </div>
                </div>

                <!-- Right Column: Financial Totals & Record Payment -->
                <div style="display: flex; flex-direction: column; gap: 16px;">
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 14px;">Financial &amp; Payable Summary</div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 13px; color: #4B5563;"><span>Subtotal</span><strong><asp:Literal ID="litSubTotal" runat="server" /></strong></div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 13px; color: #DC2626;"><span>Discount</span><strong><asp:Literal ID="litDiscount" runat="server" /></strong></div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 10px; font-size: 13px; color: #4B5563; border-bottom: 1px solid #E5E7EB; padding-bottom: 10px;"><span>Tax</span><strong><asp:Literal ID="litTax" runat="server" /></strong></div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 15px; font-weight: 700;"><span>Grand Total</span><span><asp:Literal ID="litTotalAmount" runat="server" /></span></div>
                        <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 13.5px; color: #15803D;"><span>Paid Amount</span><strong><asp:Literal ID="litPaidAmount" runat="server" /></strong></div>
                        <div style="display: flex; justify-content: space-between; padding: 10px 12px; background: #FFFBEB; border: 1px solid #FDE68A; border-radius: 6px; font-size: 14px; font-weight: 700; color: #B45309; margin-top: 8px;">
                            <span>Outstanding Balance</span>
                            <span><asp:Literal ID="litBalanceDue" runat="server" /></span>
                        </div>
                    </div>

                    <asp:Panel ID="pnlRecordPayment" runat="server" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 12px;">Record Supplier Payment</div>
                        <div style="display: flex; flex-direction: column; gap: 10px;">
                            <div>
                                <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Amount (<%= CurrencySymbol %>)</label>
                                <asp:TextBox ID="txtPaymentAmount" runat="server" style="width:100%;height:34px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                            </div>
                            <div style="display:grid;grid-template-columns:1fr 1fr;gap:8px">
                                <div>
                                    <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Method</label>
                                    <asp:DropDownList ID="ddlPaymentMethod" runat="server" style="width:100%;height:34px;padding:4px 8px;border:1px solid #D1D5DB;border-radius:6px;font-size:12.5px;background:#fff">
                                        <asp:ListItem Value="Bank Transfer">Bank Transfer</asp:ListItem>
                                        <asp:ListItem Value="UPI">UPI</asp:ListItem>
                                        <asp:ListItem Value="Cheque">Cheque</asp:ListItem>
                                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Payment Date</label>
                                    <asp:TextBox ID="txtPaymentDate" runat="server" TextMode="Date" style="width:100%;height:34px;padding:4px 8px;border:1px solid #D1D5DB;border-radius:6px;font-size:12.5px;box-sizing:border-box" />
                                </div>
                            </div>
                            <div>
                                <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Reference / UTR #</label>
                                <asp:TextBox ID="txtPaymentRef" runat="server" placeholder="e.g. NEFT-88421" style="width:100%;height:34px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                            </div>
                            <asp:Button ID="btnRecordPayment" runat="server" Text="Record Payment" OnClick="btnRecordPayment_Click"
                                style="height:36px;background:#006C44;color:#fff;border:none;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer;margin-top:4px" />
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
