<%@ Page Title="Edit Purchase Order" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditPurchaseOrder.aspx.cs" Inherits="Stock_Forgeeee.Purchases.EditPurchaseOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1280px; margin: 0 auto;">
        <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
            <a href="<%= ResolveUrl("~/Purchases/MyPurchase.aspx") %>" style="color: #6B7280; text-decoration: none;">Purchases</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 600;"><asp:Literal ID="litBreadcrumbTitle" runat="server" Text="New Purchase Order" /></span>
        </div>

        <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px;">
            <div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0;">
                        <asp:Literal ID="litPageTitle" runat="server" Text="New Purchase Order" />
                    </h1>
                    <span style="display: inline-block; padding: 2px 10px; background: #F3F4F6; border: 1px solid #E5E7EB; border-radius: 9999px; font-size: 11px; font-weight: 600; color: #4B5563; text-transform: uppercase;">
                        STATUS: <asp:Literal ID="litPoStatus" runat="server" Text="PENDING" />
                    </span>
                </div>
                <div class="sf-page-subtitle" style="font-size: 13.5px; color: #6B7280; margin-top: 4px;">
                    Create or update purchase order supplier, expected delivery date, and line items.
                </div>
            </div>
            <div class="sf-header-actions" style="display: flex; align-items: center; gap: 10px;">
                <a href="<%= CancelUrl %>" style="display: inline-flex; align-items: center; justify-content: center; padding: 7px 18px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">Cancel</a>
                <asp:Button ID="btnSaveOrder" runat="server" Text="Save Purchase Order" OnClick="btnSaveOrder_Click"
                    style="padding: 8px 20px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; cursor: pointer;" />
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 20px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- Header Card -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px; margin-bottom: 20px;">
            <div style="display: grid; grid-template-columns: 1fr 1.3fr 1fr 1.5fr; gap: 16px; margin-bottom: 14px;">
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">PO NUMBER</label>
                    <asp:TextBox ID="txtPoNumber" runat="server" ReadOnly="true" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 6px; font-size: 13px; color: #111827; background: #F9FAFB; box-sizing: border-box; font-family: monospace;" />
                </div>
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">SUPPLIER</label>
                    <asp:DropDownList ID="ddlSupplier" runat="server" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                </div>
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">EXPECTED DELIVERY</label>
                    <asp:TextBox ID="txtExpectedDelivery" runat="server" TextMode="Date" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                </div>
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">SHIPPING METHOD</label>
                    <asp:TextBox ID="txtShippingMethod" runat="server" placeholder="e.g. Road Transport" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                </div>
            </div>
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">DELIVERY ADDRESS</label>
                    <asp:TextBox ID="txtDeliveryAddress" runat="server" placeholder="Warehouse delivery address..." style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                </div>
                <div>
                    <label style="display: block; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 6px;">NOTES</label>
                    <asp:TextBox ID="txtNotes" runat="server" placeholder="Delivery instructions or order notes..." style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                </div>
            </div>
        </div>

        <!-- Add Line Item Bar -->
        <asp:Panel ID="pnlAddLineItem" runat="server" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px; margin-bottom: 16px;">
            <div style="font-size: 13px; font-weight: 700; color: #111827; margin-bottom: 10px;">Add Order Line Item</div>
            <div style="display: grid; grid-template-columns: 2fr 100px 140px auto; gap: 10px; align-items: end;">
                <div>
                    <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Product</label>
                    <asp:DropDownList ID="ddlProduct" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                        style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff" />
                </div>
                <div>
                    <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Quantity</label>
                    <asp:TextBox ID="txtLineQty" runat="server" Text="10" style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                </div>
                <div>
                    <label style="display:block;font-size:11px;color:#6B7280;margin-bottom:4px">Unit Cost (<%= CurrencySymbol %>)</label>
                    <asp:TextBox ID="txtLineUnitCost" runat="server" style="width:100%;height:36px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;box-sizing:border-box" />
                </div>
                <asp:Button ID="btnAddItem" runat="server" Text="+ Add Product" OnClick="btnAddItem_Click" CausesValidation="false"
                    style="height:36px;padding:0 16px;background:#006C44;color:#fff;border:none;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer" />
            </div>
        </asp:Panel>

        <!-- Line Items Grid -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden; margin-bottom: 20px;">
            <div style="overflow-x: auto;">
                <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                    <thead>
                        <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; color: #6B7280; font-size: 11px; font-weight: 600; text-transform: uppercase;">
                            <th style="padding: 12px 20px;">PRODUCT</th>
                            <th style="padding: 12px 14px;">SKU</th>
                            <th style="padding: 12px 14px; text-align: center;">QTY</th>
                            <th style="padding: 12px 14px; text-align: center;">RCVD</th>
                            <th style="padding: 12px 14px; text-align: right;">UNIT COST</th>
                            <th style="padding: 12px 14px; text-align: right;">LINE TOTAL</th>
                            <th style="padding: 12px 20px; text-align: right;">ACTION</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptOrderItems" runat="server" OnItemCommand="rptOrderItems_ItemCommand">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6;">
                                    <td style="padding: 14px 20px; font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></td>
                                    <td style="padding: 14px; color: #4B5563; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></td>
                                    <td style="padding: 14px; text-align: center; font-weight: 600;"><%# Eval("Quantity") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %></td>
                                    <td style="padding: 14px; text-align: center; color: #6B7280;"><%# Eval("ReceivedQuantity") %></td>
                                    <td style="padding: 14px; text-align: right;"><%# FormatMoney(Eval("UnitCost")) %></td>
                                    <td style="padding: 14px; text-align: right; font-weight: 700;"><%# FormatMoney(Eval("LineTotal")) %></td>
                                    <td style="padding: 14px 20px; text-align: right;">
                                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveLine" CommandArgument='<%# Container.ItemIndex %>'
                                            Visible='<%# CanModifyItems %>' CausesValidation="false"
                                            style="color:#DC2626;font-size:12px;font-weight:600;text-decoration:none">Remove</asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoItems" runat="server" Visible="false" style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px;">
                    No line items added yet. Select a product above and click "+ Add Product".
                </asp:Panel>
            </div>
        </div>

        <!-- Totals Box -->
        <div style="display: flex; justify-content: flex-end; margin-bottom: 30px;">
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; width: 360px; padding: 20px;">
                <div style="display: flex; justify-content: space-between; margin-bottom: 10px; font-size: 13px; color: #4B5563;">
                    <span>Subtotal</span>
                    <strong style="color: #111827;"><asp:Literal ID="litSubTotal" runat="server" /></strong>
                </div>
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; font-size: 13px; color: #4B5563;">
                    <span>Discount (<%= CurrencySymbol %>)</span>
                    <asp:TextBox ID="txtDiscountAmount" runat="server" Text="0" AutoPostBack="true" OnTextChanged="TotalsFieldChanged"
                        style="width: 110px; height: 30px; text-align: right; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 5px; font-size: 13px;" />
                </div>
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; font-size: 13px; color: #4B5563; border-bottom: 1px solid #E5E7EB; padding-bottom: 12px;">
                    <span>Tax Rate (%)</span>
                    <div style="display:flex;align-items:center;gap:8px">
                        <asp:TextBox ID="txtTaxRate" runat="server" Text="18" AutoPostBack="true" OnTextChanged="TotalsFieldChanged"
                            style="width: 70px; height: 30px; text-align: right; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 5px; font-size: 13px;" />
                        <strong style="color: #111827;"><asp:Literal ID="litTaxAmount" runat="server" /></strong>
                    </div>
                </div>
                <div style="display: flex; justify-content: space-between; align-items: center; padding-top: 6px;">
                    <span style="font-size: 15px; font-weight: 700; color: #111827;">Total</span>
                    <span style="font-size: 20px; font-weight: 800; color: #006C44;"><asp:Literal ID="litGrandTotal" runat="server" /></span>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
