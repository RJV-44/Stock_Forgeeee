<%@ Page Title="Supplier Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SupplierDetails.aspx.cs" Inherits="Stock_Forgeeee.Suppliers.SupplierDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1280px; margin: 0 auto;">
        <!-- Breadcrumb -->
        <div style="font-size: 12px; color: #6B7280; margin-bottom: 12px; display: flex; align-items: center; gap: 6px;">
            <a href="<%= ResolveUrl("~/Suppliers/SupplierList.aspx") %>" style="color: #6B7280; text-decoration: none;">Suppliers</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 500;"><asp:Literal ID="litBreadcrumbName" runat="server" Text="Supplier Details" /></span>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- Header & Action Buttons -->
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; flex-wrap: wrap; gap: 12px;">
            <div>
                <div style="display:flex;align-items:center;gap:10px">
                    <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0;"><asp:Literal ID="litSupplierName" runat="server" /></h1>
                    <span style="font-family:monospace;font-size:12px;color:#6B7280;background:#F3F4F6;padding:2px 8px;border-radius:4px"><asp:Literal ID="litSupplierCode" runat="server" /></span>
                </div>
                <p style="font-size: 13px; color: #6B7280; margin: 4px 0 0;">Supplier profile, payable balance, purchase order history, and supplied products.</p>
            </div>
            <div style="display: flex; align-items: center; gap: 10px; flex-wrap: wrap;">
                <asp:Button ID="btnToggleStatus" runat="server" Text="Deactivate" OnClick="btnToggleStatus_Click" CausesValidation="false"
                    style="padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 600; color: #374151; cursor: pointer;" />
                <a href="<%= EditSupplierUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 600; color: #374151; text-decoration: none;">
                    <i class="bi bi-pencil"></i> Edit Supplier
                </a>
                <a href="<%= NewPurchaseOrderUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 16px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; text-decoration: none;">
                    <i class="bi bi-plus-lg"></i> New Purchase Order
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlSupplierBody" runat="server">
            <div style="display: grid; grid-template-columns: 320px 1fr; gap: 24px; align-items: start;">
                <!-- Left Column: Profile Cards -->
                <div style="display: flex; flex-direction: column; gap: 16px;">
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
                        <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 12px;">
                            <span style='display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600; <%= StatusBadgeStyle %>'>
                                <asp:Literal ID="litStatusText" runat="server" />
                            </span>
                            <strong style="font-size: 14px; color: #111827;"><asp:Literal ID="litCardName" runat="server" /></strong>
                        </div>
                        <div style="display: flex; flex-direction: column; gap: 10px; font-size: 12.5px; color: #4B5563;">
                            <div style="display: flex; align-items: center; gap: 8px;"><i class="bi bi-person" style="color: #6B7280;"></i><span><asp:Literal ID="litContactPerson" runat="server" /></span></div>
                            <div style="display: flex; align-items: center; gap: 8px;"><i class="bi bi-telephone" style="color: #6B7280;"></i><span><asp:Literal ID="litPhone" runat="server" /></span></div>
                            <div style="display: flex; align-items: center; gap: 8px;"><i class="bi bi-envelope" style="color: #6B7280;"></i><span><asp:Literal ID="litEmail" runat="server" /></span></div>
                        </div>
                    </div>

                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
                        <div style="font-size: 13px; font-weight: 700; color: #111827; margin-bottom: 14px;">Business &amp; Credit Terms</div>
                        <div style="display: flex; flex-direction: column; gap: 10px; font-size: 12.5px;">
                            <div style="display: flex; justify-content: space-between;"><span style="color: #6B7280;">Type</span><strong style="color: #111827;"><asp:Literal ID="litSupplierType" runat="server" /></strong></div>
                            <div style="display: flex; justify-content: space-between;"><span style="color: #6B7280;">GSTIN</span><strong style="color: #111827; font-family: monospace;"><asp:Literal ID="litGstin" runat="server" /></strong></div>
                            <div style="display: flex; justify-content: space-between;"><span style="color: #6B7280;">Payment Terms</span><strong style="color: #111827;"><asp:Literal ID="litPaymentTerms" runat="server" /></strong></div>
                            <div style="display: flex; justify-content: space-between;"><span style="color: #6B7280;">Credit Limit</span><strong style="color: #111827;"><asp:Literal ID="litCreditLimit" runat="server" /></strong></div>
                            <div style="display: flex; justify-content: space-between;"><span style="color: #6B7280;">Total Paid</span><strong style="color: #15803D;"><asp:Literal ID="litTotalPaid" runat="server" /></strong></div>
                        </div>
                    </div>

                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
                        <div style="font-size: 13px; font-weight: 700; color: #111827; margin-bottom: 10px;">Registered Address</div>
                        <div style="display: flex; align-items: flex-start; gap: 8px; font-size: 12.5px; color: #374151; line-height: 1.6;">
                            <i class="bi bi-geo-alt" style="color: #15803D; font-size: 15px; margin-top: 2px;"></i>
                            <div><asp:Literal ID="litFullAddress" runat="server" /></div>
                        </div>
                    </div>
                </div>

                <!-- Right Column: KPIs, Purchase Orders, Payments & Products -->
                <div style="display: flex; flex-direction: column; gap: 20px;">
                    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 14px;">
                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 18px;">
                            <div style="font-size: 11.5px; color: #6B7280; font-weight: 500;">Products Supplied</div>
                            <div style="font-size: 24px; font-weight: 800; color: #111827; margin-top: 4px;"><asp:Literal ID="litProductsCount" runat="server" /></div>
                        </div>
                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 18px;">
                            <div style="font-size: 11.5px; color: #6B7280; font-weight: 500;">Purchase Orders</div>
                            <div style="font-size: 24px; font-weight: 800; color: #111827; margin-top: 4px;"><asp:Literal ID="litOrdersCount" runat="server" /></div>
                        </div>
                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 18px;">
                            <div style="font-size: 11.5px; color: #6B7280; font-weight: 500;">Total Billed</div>
                            <div style="font-size: 20px; font-weight: 800; color: #15803D; margin-top: 6px;"><asp:Literal ID="litTotalPurchased" runat="server" /></div>
                        </div>
                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 18px;">
                            <div style="font-size: 11.5px; color: #6B7280; font-weight: 500;">Outstanding Payable</div>
                            <div style="font-size: 20px; font-weight: 800; color: #B45309; margin-top: 6px;"><asp:Literal ID="litOutstandingPayable" runat="server" /></div>
                        </div>
                    </div>

                    <!-- Purchase Orders Table -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px;">
                            <h3 style="font-size: 14px; font-weight: 700; color: #111827; margin: 0;">Purchase Orders History</h3>
                            <a href="<%= ViewAllOrdersUrl %>" style="font-size: 12px; font-weight: 600; color: #006C44; text-decoration: none;">View All in Purchases <i class="bi bi-arrow-right"></i></a>
                        </div>
                        <div style="overflow-x: auto;">
                            <table style="width: 100%; border-collapse: collapse; font-size: 12.5px;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #E5E7EB; color: #6B7280; text-align: left;">
                                        <th style="padding: 10px 12px; font-size: 11.5px;">PO Number</th>
                                        <th style="padding: 10px 12px; font-size: 11.5px;">Date</th>
                                        <th style="padding: 10px 12px; font-size: 11.5px; text-align: right;">Total</th>
                                        <th style="padding: 10px 12px; font-size: 11.5px; text-align: right;">Paid</th>
                                        <th style="padding: 10px 12px; font-size: 11.5px; text-align: right;">Balance</th>
                                        <th style="padding: 10px 12px; font-size: 11.5px;">Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptPurchaseOrders" runat="server">
                                        <ItemTemplate>
                                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                                <td style="padding: 11px 12px;">
                                                    <a href='<%# ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + Eval("PurchaseId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                                        <%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseOrderNumber"))) %>
                                                    </a>
                                                </td>
                                                <td style="padding: 11px 12px; color: #374151;"><%# ((DateTime)Eval("OrderDate")).ToString("dd MMM yyyy") %></td>
                                                <td style="padding: 11px 12px; text-align: right; font-weight: 600;"><%# FormatMoney(Eval("TotalAmount")) %></td>
                                                <td style="padding: 11px 12px; text-align: right; color: #15803D;"><%# FormatMoney(Eval("PaidAmount")) %></td>
                                                <td style="padding: 11px 12px; text-align: right; font-weight: 600; color: #B45309;"><%# FormatMoney(Eval("BalanceDue")) %></td>
                                                <td style="padding: 11px 12px;">
                                                    <span style="display:inline-block;padding:2px 8px;background:#F3F4F6;border-radius:4px;font-size:11px;font-weight:600;color:#374151">
                                                        <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                                    </span>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:Panel ID="pnlNoOrders" runat="server" Visible="false" style="padding:18px;text-align:center;color:#6B7280;font-size:12.5px">No purchase orders recorded for this supplier yet.</asp:Panel>
                        </div>
                    </div>

                    <!-- Supplier Payments & Supplied Products -->
                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px;">
                            <h3 style="font-size: 14px; font-weight: 700; color: #111827; margin: 0 0 12px;">Recent Supplier Payments</h3>
                            <table style="width: 100%; border-collapse: collapse; font-size: 12px;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #E5E7EB; color: #6B7280; text-align: left;">
                                        <th style="padding: 8px 6px;">Date</th>
                                        <th style="padding: 8px 6px;">PO #</th>
                                        <th style="padding: 8px 6px;">Method</th>
                                        <th style="padding: 8px 6px; text-align: right;">Amount</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptPayments" runat="server">
                                        <ItemTemplate>
                                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                                <td style="padding: 9px 6px; color: #4B5563;"><%# ((DateTime)Eval("PaymentDate")).ToString("dd MMM yyyy") %></td>
                                                <td style="padding: 9px 6px;"><a href='<%# ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + Eval("PurchaseId")) %>' style="color:#006C44;font-weight:600;text-decoration:none"><%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseOrderNumber"))) %></a></td>
                                                <td style="padding: 9px 6px;"><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
                                                <td style="padding: 9px 6px; text-align: right; font-weight: 700; color: #15803D;"><%# FormatMoney(Eval("AmountPaid")) %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:Panel ID="pnlNoPayments" runat="server" Visible="false" style="padding:16px;text-align:center;color:#6B7280;font-size:12px">No supplier payments recorded yet.</asp:Panel>
                        </div>

                        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px;">
                            <h3 style="font-size: 14px; font-weight: 700; color: #111827; margin: 0 0 12px;">Supplied Products</h3>
                            <table style="width: 100%; border-collapse: collapse; font-size: 12px;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #E5E7EB; color: #6B7280; text-align: left;">
                                        <th style="padding: 8px 6px;">Product</th>
                                        <th style="padding: 8px 6px; text-align: right;">Cost</th>
                                        <th style="padding: 8px 6px; text-align: right;">Stock</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptProducts" runat="server">
                                        <ItemTemplate>
                                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                                <td style="padding: 9px 6px;">
                                                    <a href='<%# ResolveUrl("~/Products/ProductDetails.aspx?id=" + Eval("ProductId")) %>' style="color:#111827;font-weight:600;text-decoration:none"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></a>
                                                    <div style="font-size:10.5px;color:#6B7280;font-family:monospace"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                                </td>
                                                <td style="padding: 9px 6px; text-align: right;"><%# FormatMoney(Eval("CostPrice")) %></td>
                                                <td style="padding: 9px 6px; text-align: right; font-weight: 600;"><%# Eval("QuantityInStock") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:Panel ID="pnlNoProducts" runat="server" Visible="false" style="padding:16px;text-align:center;color:#6B7280;font-size:12px">No products currently linked to this supplier.</asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
