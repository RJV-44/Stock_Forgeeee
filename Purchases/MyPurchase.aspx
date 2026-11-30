<%@ Page Title="My Purchases" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyPurchase.aspx.cs" Inherits="Stock_Forgeeee.Purchases.MyPurchase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        <div class="sf-breadcrumb">
            <span>Purchases</span>
            <i class="bi bi-chevron-right" style="font-size: 10px;"></i>
            <span class="active">My Purchases</span>
        </div>

        <div class="sf-page-header">
            <div>
                <h1 class="sf-page-title">My Purchases</h1>
                <div class="sf-page-subtitle">Search, filter by date and supplier, track payables, and review purchase order history.</div>
            </div>
            <div class="sf-header-actions">
                <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CausesValidation="false" class="btn-outline-action" style="cursor:pointer" />
                <a href="<%= ResolveUrl("~/Purchases/EditPurchaseOrder.aspx") %>" class="btn-primary-action">
                    <i class="bi bi-plus-lg"></i> New Purchase
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- KPI Metric Cards -->
        <div class="sf-kpi-grid">
            <div class="sf-kpi-card">
                <div class="kpi-header">
                    <div class="kpi-icon-box" style="background: #E8F5E9; color: #2E7D32;"><i class="bi bi-cart3"></i></div>
                    <div class="kpi-title">Matching Orders</div>
                </div>
                <div class="kpi-value"><asp:Literal ID="litTotalPurchases" runat="server" /></div>
                <div class="kpi-sub">Filtered results</div>
            </div>

            <div class="sf-kpi-card">
                <div class="kpi-header">
                    <div class="kpi-icon-box" style="background: #E8F5E9; color: #2E7D32;"><i class="bi bi-bank"></i></div>
                    <div class="kpi-title">Purchase Value</div>
                </div>
                <div class="kpi-value"><asp:Literal ID="litTotalValue" runat="server" /></div>
                <div class="kpi-sub">Excluding cancelled/returned</div>
            </div>

            <div class="sf-kpi-card">
                <div class="kpi-header">
                    <div class="kpi-icon-box" style="background: #FEF3C7; color: #B45309;"><i class="bi bi-clock-history"></i></div>
                    <div class="kpi-title">Open / Pending</div>
                </div>
                <div class="kpi-value"><asp:Literal ID="litPendingPurchases" runat="server" /></div>
                <div class="kpi-sub">Awaiting receipt</div>
            </div>

            <div class="sf-kpi-card">
                <div class="kpi-header">
                    <div class="kpi-icon-box" style="background: #FEE2E2; color: #DC2626;"><i class="bi bi-wallet2"></i></div>
                    <div class="kpi-title">Outstanding Payable</div>
                </div>
                <div class="kpi-value" style="color:#B45309"><asp:Literal ID="litOutstandingPayable" runat="server" /></div>
                <div class="kpi-sub">Balance due to suppliers</div>
            </div>
        </div>

        <!-- Purchase Transactions Table Card -->
        <div class="sf-table-card">
            <div class="sf-table-header">
                <div class="sf-table-title">Purchase Orders &amp; History</div>
                <div class="sf-table-subtitle">Search by PO number or supplier, filter by status, payment state, and order dates.</div>
            </div>

            <!-- Filter Row -->
            <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; display: flex; flex-direction: column; gap: 10px;">
                <div style="display: grid; grid-template-columns: 1.5fr 1fr 1fr 1fr; gap: 10px;">
                    <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by PO number or supplier name..."
                        style="height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px;" />
                    <asp:DropDownList ID="ddlSupplier" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" class="sf-select" style="height: 36px;" />
                    <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" class="sf-select" style="height: 36px;">
                        <asp:ListItem Value="">All Statuses</asp:ListItem>
                        <asp:ListItem Value="Pending">Pending</asp:ListItem>
                        <asp:ListItem Value="Approved">Approved</asp:ListItem>
                        <asp:ListItem Value="Partially Received">Partially Received</asp:ListItem>
                        <asp:ListItem Value="Received">Received</asp:ListItem>
                        <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                        <asp:ListItem Value="Returned">Returned</asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlPaymentStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" class="sf-select" style="height: 36px;">
                        <asp:ListItem Value="">All Payments</asp:ListItem>
                        <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
                        <asp:ListItem Value="Partially Paid">Partially Paid</asp:ListItem>
                        <asp:ListItem Value="Paid">Paid</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div style="display: flex; align-items: center; gap: 10px; flex-wrap: wrap;">
                    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #4B5563;">
                        <span>From:</span>
                        <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" style="height: 34px; padding: 4px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px;" />
                    </div>
                    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #4B5563;">
                        <span>To:</span>
                        <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" style="height: 34px; padding: 4px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px;" />
                    </div>
                    <asp:Button ID="btnApplyFilters" runat="server" Text="Apply Filters" OnClick="btnApplyFilters_Click"
                        style="height: 34px; padding: 0 16px; background: #006C44; color: #FFFFFF; border: none; border-radius: 6px; font-size: 12.5px; font-weight: 600; cursor: pointer;" />
                    <asp:Button ID="btnResetFilters" runat="server" Text="Reset Filters" OnClick="btnResetFilters_Click" CausesValidation="false"
                        style="height: 34px; padding: 0 14px; background: #FFFFFF; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; cursor: pointer;" />
                </div>
            </div>

            <!-- Table -->
            <div style="overflow-x: auto;">
                <table class="sf-table">
                    <thead>
                        <tr>
                            <th>Purchase No.</th>
                            <th>Supplier</th>
                            <th>Order Date</th>
                            <th>Items</th>
                            <th style="text-align:right">Total</th>
                            <th style="text-align:right">Paid</th>
                            <th style="text-align:right">Balance</th>
                            <th>Payment Status</th>
                            <th>PO Status</th>
                            <th style="text-align: right;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptPurchases" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <a href='<%# ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + Eval("PurchaseId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseOrderNumber"))) %>
                                        </a>
                                    </td>
                                    <td>
                                        <a href='<%# ResolveUrl("~/Suppliers/SupplierDetails.aspx?id=" + Eval("SupplierId")) %>' style="color: #111827; text-decoration: none; font-weight: 500;">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("SupplierName"))) %>
                                        </a>
                                    </td>
                                    <td><%# ((DateTime)Eval("OrderDate")).ToString("dd MMM yyyy") %></td>
                                    <td><%# Eval("ItemCount") %> (<%# Eval("TotalUnitsOrdered") %> units)</td>
                                    <td style="text-align:right"><strong><%# FormatMoney(Eval("TotalAmount")) %></strong></td>
                                    <td style="text-align:right;color:#15803D"><%# FormatMoney(Eval("PaidAmount")) %></td>
                                    <td style='text-align:right;font-weight:700;color:<%# Convert.ToDecimal(Eval("BalanceDue")) > 0m ? "#B45309" : "#15803D" %>'><%# FormatMoney(Eval("BalanceDue")) %></td>
                                    <td><span class='<%# GetPaymentPillClass(Convert.ToString(Eval("PaymentStatus"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentStatus"))) %></span></td>
                                    <td><span class='<%# GetOrderStatusPillClass(Convert.ToString(Eval("Status"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %></span></td>
                                    <td style="text-align: right; white-space: nowrap;">
                                        <a href='<%# ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + Eval("PurchaseId")) %>' style="color:#111827;font-size:12px;font-weight:600;text-decoration:none;margin-right:8px">Details</a>
                                        <a href='<%# ResolveUrl("~/Purchases/PrintPurchaseOrder.aspx?id=" + Eval("PurchaseId")) %>' style="color:#374151;font-size:12px;text-decoration:none;margin-right:8px" title="Print / PDF"><i class="bi bi-printer"></i></a>
                                        <a href='<%# ResolveUrl("~/Purchases/ReceivePurchase.aspx?id=" + Eval("PurchaseId")) %>' style="color:#006C44;font-size:12px;font-weight:600;text-decoration:none;<%# CanReceive(Convert.ToString(Eval("Status"))) ? "" : "display:none;" %>">Receive</a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoPurchases" runat="server" Visible="false" style="padding: 32px; text-align: center; color: #6B7280; font-size: 13px;">
                    No purchase orders match your search or date filters.
                </asp:Panel>
            </div>

            <!-- Pagination Footer -->
            <div class="sf-table-footer">
                <div>Showing <%= StartRowIndex %>-<%= EndRowIndex %> of <%= TotalPurchasesCount %> purchases</div>
                <div class="sf-pagination">
                    <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false" class="sf-page-btn" style="text-decoration:none">Previous</asp:LinkButton>
                    <asp:Repeater ID="rptPageNumbers" runat="server" OnItemCommand="rptPageNumbers_ItemCommand">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPage" runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>' CausesValidation="false"
                                class='<%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "sf-page-btn active" : "sf-page-btn" %>' style="text-decoration:none">
                                <%# Container.DataItem %>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" CausesValidation="false" class="sf-page-btn" style="text-decoration:none">Next</asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
