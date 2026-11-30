<%@ Page Title="Sale Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SaleDetails.aspx.cs" Inherits="Stock_Forgeeee.Sales.SaleDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
            <a href="<%= ResolveUrl("~/Sales/SalesList.aspx") %>" style="color: #6B7280; text-decoration: none;">Sales</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 500;"><asp:Literal ID="litBreadcrumbInvoice" runat="server" /></span>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; flex-wrap: wrap; gap: 12px;">
            <div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0;">Sale #<asp:Literal ID="litInvoiceTitle" runat="server" /></h1>
                    <span style='display: inline-flex; align-items: center; gap: 4px; padding: 3px 10px; border-radius: 9999px; font-size: 11px; font-weight: 600; <%= OrderStatusBadgeStyle %>'>
                        <asp:Literal ID="litOrderStatus" runat="server" />
                    </span>
                </div>
                <div style="font-size: 13px; color: #6B7280; margin-top: 4px;">Customer sale, stock reservation, and transaction details</div>
            </div>
            <div style="display: flex; align-items: center; gap: 8px; flex-wrap: wrap;">
                <asp:Button ID="btnMarkPending" runat="server" Text="Reserve (Pending)" OnClick="btnMarkPending_Click" CausesValidation="false"
                    style="padding: 7px 14px; background: #FEF3C7; border: 1px solid #F59E0B; border-radius: 6px; font-size: 12.5px; font-weight: 600; color: #92400E; cursor: pointer;" />
                <asp:Button ID="btnCompleteSale" runat="server" Text="Complete Sale" OnClick="btnCompleteSale_Click" CausesValidation="false"
                    style="padding: 7px 14px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 12.5px; font-weight: 600; color: #FFFFFF; cursor: pointer;" />
                <asp:Button ID="btnCancelSale" runat="server" Text="Cancel Sale" OnClick="btnCancelSale_Click" CausesValidation="false"
                    OnClientClick="return confirm('Cancel this sale and release/restore stock?');"
                    style="padding: 7px 14px; background: #FFFFFF; border: 1px solid #FCA5A5; border-radius: 6px; font-size: 12.5px; font-weight: 600; color: #DC2626; cursor: pointer;" />
                <a href="<%= EditSaleUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    <i class="bi bi-pencil"></i> Edit
                </a>
                <a href="<%= InvoiceUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    <i class="bi bi-printer"></i> Invoice
                </a>
            </div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 24px; margin-bottom: 24px;">
            <div style="display: grid; grid-template-columns: repeat(5, 1fr); gap: 20px;">
                <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Customer</div><div style="font-size: 14.5px; font-weight: 700; color: #111827; margin-top: 4px;"><asp:Literal ID="litCustomerName" runat="server" /></div></div>
                <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Sale Date</div><div style="font-size: 14.5px; font-weight: 600; color: #111827; margin-top: 4px;"><asp:Literal ID="litSaleDate" runat="server" /></div></div>
                <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Payment</div><div style="font-size: 14.5px; font-weight: 700; color: #15803D; margin-top: 4px;"><asp:Literal ID="litPaymentStatus" runat="server" /></div></div>
                <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Method</div><div style="font-size: 14.5px; font-weight: 600; color: #111827; margin-top: 4px;"><asp:Literal ID="litPaymentMethod" runat="server" /></div></div>
                <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Created By</div><div style="font-size: 14.5px; font-weight: 600; color: #111827; margin-top: 4px;"><asp:Literal ID="litCreatedBy" runat="server" /></div></div>
            </div>
        </div>

        <div style="display: grid; grid-template-columns: 1fr 380px; gap: 24px; align-items: start;">
            <!-- Left Column: Sale Items & Add Item -->
            <div style="display: flex; flex-direction: column; gap: 16px;">
                <asp:Panel ID="pnlAddSaleItem" runat="server" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px;">
                    <div style="font-size: 13px; font-weight: 700; color: #111827; margin-bottom: 10px;">Add Product Line (Respects Available Stock)</div>
                    <div style="display: grid; grid-template-columns: 2fr 90px 110px auto; gap: 10px; align-items: end;">
                        <div>
                            <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Product (Available Stock)</label>
                            <asp:DropDownList ID="ddlProduct" runat="server" style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff" />
                        </div>
                        <div>
                            <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Qty</label>
                            <asp:TextBox ID="txtItemQty" runat="server" Text="1" style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                        </div>
                        <div>
                            <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Tax Rate (%)</label>
                            <asp:TextBox ID="txtItemTaxRate" runat="server" Text="18" style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                        </div>
                        <asp:Button ID="btnAddItem" runat="server" Text="Add Item" OnClick="btnAddItem_Click"
                            style="height:36px;padding:0 16px;background:#006C44;color:#fff;border:none;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer" />
                    </div>
                </asp:Panel>

                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden;">
                    <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; display: flex; justify-content: space-between; align-items: center;">
                        <div style="font-size: 15px; font-weight: 700; color: #111827;">Sale Items</div>
                        <span style="display: inline-block; padding: 2px 10px; background: #F3F4F6; border-radius: 4px; font-size: 12px; font-weight: 500; color: #4B5563;">
                            <asp:Literal ID="litItemCount" runat="server" />
                        </span>
                    </div>
                    <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left;">
                        <thead>
                            <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">
                                <th style="padding: 12px 20px;">Product</th>
                                <th style="padding: 12px 14px; text-align: center;">Qty</th>
                                <th style="padding: 12px 14px; text-align: right;">Unit Price</th>
                                <th style="padding: 12px 14px; text-align: right;">Tax %</th>
                                <th style="padding: 12px 14px; text-align: right;">Line Total</th>
                                <th style="padding: 12px 16px; text-align: right;">Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptSaleItems" runat="server" OnItemCommand="rptSaleItems_ItemCommand">
                                <ItemTemplate>
                                    <tr style="border-bottom: 1px solid #F3F4F6;">
                                        <td style="padding: 14px 20px;">
                                            <div style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></div>
                                            <div style="font-size: 11px; color: #6B7280; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                        </td>
                                        <td style="padding: 14px; text-align: center; font-weight: 600;"><%# Eval("Quantity") %></td>
                                        <td style="padding: 14px; text-align: right;"><%# FormatMoney(Eval("UnitPrice")) %></td>
                                        <td style="padding: 14px; text-align: right;"><%# Convert.ToDecimal(Eval("TaxRate")).ToString("N2") %>%</td>
                                        <td style="padding: 14px; text-align: right; font-weight: 700;"><%# FormatMoney(Eval("TotalAmount")) %></td>
                                        <td style="padding: 14px 16px; text-align: right;">
                                            <asp:LinkButton ID="btnRemoveItem" runat="server" CommandName="RemoveItem" CommandArgument='<%# Eval("SaleItemId") %>'
                                                Visible='<%# CanModifyItems %>' CausesValidation="false"
                                                style="color:#DC2626;font-size:12px;font-weight:600;text-decoration:none">Remove</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:Panel ID="pnlNoItems" runat="server" Visible="false" style="padding:24px;text-align:center;color:#6B7280;font-size:13px">
                        No items added to this sale yet.
                    </asp:Panel>
                </div>
            </div>

            <!-- Right Column: Inventory Reservation Status, Notes & Totals -->
            <div style="display: flex; flex-direction: column; gap: 16px;">
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px;">
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 10px;">INVENTORY &amp; RESERVATION STATUS</div>
                    <div style='border-radius: 6px; padding: 12px 14px; <%= InventoryBoxStyle %>'>
                        <div style="font-size: 13px; font-weight: 700;"><asp:Literal ID="litInventoryStatusTitle" runat="server" /></div>
                        <div style="font-size: 12px; margin-top: 3px;"><asp:Literal ID="litInventoryStatusDetail" runat="server" /></div>
                    </div>
                </div>

                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px;">
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; margin-bottom: 8px;">NOTES</div>
                    <div style="font-size: 12.5px; color: #4B5563; line-height: 1.5;"><asp:Literal ID="litNotes" runat="server" /></div>
                </div>

                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                    <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 13px;"><span style="color: #6B7280;">Subtotal</span><strong><asp:Literal ID="litSubTotal" runat="server" /></strong></div>
                    <div style="display: flex; justify-content: space-between; margin-bottom: 8px; font-size: 13px; color: #DC2626;"><span>Discount</span><strong><asp:Literal ID="litDiscount" runat="server" /></strong></div>
                    <div style="display: flex; justify-content: space-between; margin-bottom: 12px; font-size: 13px;"><span style="color: #6B7280;">Tax</span><strong><asp:Literal ID="litTax" runat="server" /></strong></div>
                    <div style="border-top: 1px solid #E5E7EB; padding-top: 12px; display: flex; justify-content: space-between; align-items: center;">
                        <span style="font-size: 14px; font-weight: 700;">Grand Total</span>
                        <span style="font-size: 18px; font-weight: 800; color: #15803D;"><asp:Literal ID="litGrandTotal" runat="server" /></span>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
