<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Stock_Forgeeee.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header Section -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.3px;"><%: UserGreeting %></h1>
            <div style="font-size: 13px; color: #6B7280;">Live inventory, sales, and operational summary from your database.</div>
        </div>
        <div style="display: flex; align-items: center; gap: 12px; flex-wrap: wrap;">
            <a href="<%= ResolveUrl("~/Notifications/Notifications.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; background: #ffffff; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; padding: 8px 14px; font-size: 13px; font-weight: 500; text-decoration: none;">
                <i class="bi bi-bell"></i> Alerts
                <span style="background: <%= Summary.UnreadNotificationsCount > 0 ? "#FEE2E2" : "#F3F4F6" %>; color: <%= Summary.UnreadNotificationsCount > 0 ? "#B91C1C" : "#374151" %>; font-size: 11px; font-weight: 700; padding: 1px 7px; border-radius: 999px;"><%= Summary.UnreadNotificationsCount %></span>
            </a>
            <% if (CanViewPurchases) { %>
            <a href="<%= ResolveUrl("~/Purchases/EditPurchaseOrder.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; background: #ffffff; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; padding: 8px 16px; font-size: 13px; font-weight: 500; text-decoration: none;">
                <i class="bi bi-file-earmark-text" style="font-size: 14px;"></i> New Purchase Order
            </a>
            <% } %>
            <a href="<%= ResolveUrl("~/Products/AddProduct.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; background: #006C44; color: #ffffff; border: none; border-radius: 6px; padding: 9px 18px; font-size: 13px; font-weight: 600; text-decoration: none;">
                <i class="bi bi-plus-lg"></i> Add Product
            </a>
        </div>
    </div>

    <% if (ShowAccessDeniedBanner) { %>
    <div style="background: #FEF3C7; border: 1px solid #FDE68A; color: #92400E; padding: 12px 16px; border-radius: 8px; margin-bottom: 18px; font-size: 13px; display: flex; align-items: center; gap: 8px;">
        <i class="bi bi-shield-exclamation"></i>
        <span>You do not have permission to view that restricted module.</span>
    </div>
    <% } %>

    <asp:Panel ID="pnlDashboardAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 8px; margin-bottom: 18px; font-size: 13px; display: flex; align-items: center; gap: 8px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblDashboardAlert" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Row 1: Inventory & Catalog KPI Cards -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 16px;">
        <!-- Total & Active Products -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 12.5px; font-weight: 500; color: #6B7280;">Products (Active / Total)</div>
                <div style="width: 32px; height: 32px; border-radius: 6px; background: #ECFDF5; display: flex; align-items: center; justify-content: center; color: #10B981;">
                    <i class="bi bi-archive" style="font-size: 15px;"></i>
                </div>
            </div>
            <div style="margin-top: 10px;">
                <div style="font-size: 26px; font-weight: 700; color: #111827; line-height: 1.1;"><%= Summary.ActiveProducts.ToString("N0") %> <span style="font-size: 14px; font-weight: 500; color: #6B7280;">/ <%= Summary.TotalProducts.ToString("N0") %></span></div>
                <div style="font-size: 11.5px; color: #16A34A; margin-top: 4px;"><%= Summary.NewProductsThisWeek %> added in last 7 days</div>
            </div>
        </div>

        <!-- Total Inventory Value & Units -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 12.5px; font-weight: 500; color: #6B7280;">Inventory Value</div>
                <div style="width: 32px; height: 32px; border-radius: 6px; background: #ECFDF5; display: flex; align-items: center; justify-content: center; color: #10B981;">
                    <i class="bi bi-layers" style="font-size: 15px;"></i>
                </div>
            </div>
            <div style="margin-top: 10px;">
                <div style="font-size: 24px; font-weight: 700; color: #111827; line-height: 1.1; font-variant-numeric: tabular-nums;"><%: FormatCurrency(Summary.TotalInventoryValue) %></div>
                <div style="font-size: 11.5px; color: #6B7280; margin-top: 4px;"><%= Summary.TotalStockUnits.ToString("N0") %> total units on hand</div>
            </div>
        </div>

        <!-- Low Stock -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 12.5px; font-weight: 500; color: #6B7280;">Low Stock</div>
                <div style="width: 32px; height: 32px; border-radius: 6px; background: #FEF2F2; display: flex; align-items: center; justify-content: center; color: #EF4444;">
                    <i class="bi bi-exclamation-triangle" style="font-size: 15px;"></i>
                </div>
            </div>
            <div style="margin-top: 10px;">
                <div style="font-size: 26px; font-weight: 700; color: #EF4444; line-height: 1.1;"><%= Summary.LowStockCount.ToString("N0") %></div>
                <div style="font-size: 11.5px; color: #6B7280; margin-top: 4px;">Items at or below reorder level</div>
            </div>
        </div>

        <!-- Out of Stock -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 12.5px; font-weight: 500; color: #6B7280;">Out of Stock</div>
                <div style="width: 32px; height: 32px; border-radius: 6px; background: #F3F4F6; display: flex; align-items: center; justify-content: center; color: #4B5563;">
                    <i class="bi bi-slash-circle" style="font-size: 15px;"></i>
                </div>
            </div>
            <div style="margin-top: 10px;">
                <div style="font-size: 26px; font-weight: 700; color: #111827; line-height: 1.1;"><%= Summary.OutOfStockCount.ToString("N0") %></div>
                <div style="font-size: 11.5px; color: <%= Summary.OutOfStockCount > 0 ? "#DC2626" : "#16A34A" %>; margin-top: 4px;">
                    <%= Summary.OutOfStockCount > 0 ? "Requires restock attention" : "All active SKUs available" %>
                </div>
            </div>
        </div>
    </div>

    <!-- Row 2: Sales, Receivables & Purchasing KPI Cards -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px;">
        <!-- Daily / Monthly / Yearly Sales -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12px; font-weight: 600; color: #6B7280;">Sales (Today / Month)</div>
            <div style="font-size: 20px; font-weight: 700; color: #111827; margin-top: 8px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(Summary.DailySalesTotal) %></div>
            <div style="font-size: 11.5px; color: #16A34A; margin-top: 4px;">Month: <%: FormatCurrency(Summary.MonthlySalesTotal) %></div>
        </div>

        <!-- Yearly Sales -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12px; font-weight: 600; color: #6B7280;">Annual Sales Total</div>
            <div style="font-size: 20px; font-weight: 700; color: #111827; margin-top: 8px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(Summary.YearlySalesTotal) %></div>
            <div style="font-size: 11.5px; color: #6B7280; margin-top: 4px;">Current calendar year</div>
        </div>

        <!-- Outstanding Customer Balances -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12px; font-weight: 600; color: #6B7280;">Outstanding Customer Balances</div>
            <div style="font-size: 20px; font-weight: 700; color: <%= Summary.OutstandingCustomerBalances > 0 ? "#DC2626" : "#111827" %>; margin-top: 8px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(Summary.OutstandingCustomerBalances) %></div>
            <div style="font-size: 11.5px; color: #6B7280; margin-top: 4px;">Unpaid invoice balance</div>
        </div>

        <% if (CanViewPurchases) { %>
        <!-- Purchase Totals & Pending/Overdue -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12px; font-weight: 600; color: #6B7280;">Purchases (Month / Total)</div>
            <div style="font-size: 20px; font-weight: 700; color: #111827; margin-top: 8px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(Summary.MonthlyPurchasesTotal) %></div>
            <div style="font-size: 11.5px; color: <%= Summary.OverduePurchasesCount > 0 ? "#DC2626" : "#6B7280" %>; margin-top: 4px;">
                Pending: <%= Summary.PendingPurchasesCount %> • Overdue: <%= Summary.OverduePurchasesCount %>
            </div>
        </div>
        <% } else { %>
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12px; font-weight: 600; color: #6B7280;">Unread Notifications</div>
            <div style="font-size: 20px; font-weight: 700; color: #111827; margin-top: 8px;"><%= Summary.UnreadNotificationsCount %></div>
            <div style="font-size: 11.5px; color: #006C44; margin-top: 4px;"><a href="<%= ResolveUrl("~/Notifications/Notifications.aspx") %>">View notifications</a></div>
        </div>
        <% } %>
    </div>

    <!-- Middle Charts Row -->
    <div style="display: grid; grid-template-columns: 340px 1fr; gap: 24px; margin-bottom: 24px;">
        <!-- Stock Status Donut Card -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 22px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Stock Status</div>
            <div style="display: flex; flex-direction: column; align-items: center; justify-content: center; padding: 12px 0;">
                <div style="position: relative; width: 170px; height: 170px;">
                    <svg viewBox="0 0 36 36" style="width: 100%; height: 100%; transform: rotate(-90deg);">
                        <path d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" fill="none" stroke="#E5E7EB" stroke-width="3.5" />
                        <path d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" fill="none" stroke="#10B981" stroke-dasharray="<%= Summary.HealthyPercentage %>, 100" stroke-width="3.5" stroke-linecap="round" />
                    </svg>
                    <div style="position: absolute; inset: 0; display: flex; flex-direction: column; align-items: center; justify-content: center; text-align: center;">
                        <span style="font-size: 24px; font-weight: 800; color: #111827; line-height: 1;"><%= Summary.HealthyPercentage %>%</span>
                        <span style="font-size: 11.5px; color: #6B7280; margin-top: 4px;">Healthy</span>
                    </div>
                </div>

                <div style="display: flex; justify-content: center; gap: 16px; margin-top: 24px; font-size: 12px;">
                    <div style="display: flex; align-items: center; gap: 6px; color: #4B5563;">
                        <span style="width: 8px; height: 8px; border-radius: 50%; background: #10B981;"></span> In Stock (<%= Summary.HealthyStockCount %>)
                    </div>
                    <div style="display: flex; align-items: center; gap: 6px; color: #4B5563;">
                        <span style="width: 8px; height: 8px; border-radius: 50%; background: #EF4444;"></span> Low (<%= Summary.LowStockCount %>)
                    </div>
                    <div style="display: flex; align-items: center; gap: 6px; color: #4B5563;">
                        <span style="width: 8px; height: 8px; border-radius: 50%; background: #111827;"></span> Out (<%= Summary.OutOfStockCount %>)
                    </div>
                </div>
            </div>
        </div>

        <!-- 30-Day Trend Card -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 22px; display: flex; flex-direction: column; justify-content: space-between;">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;">
                <div style="font-size: 14px; font-weight: 700; color: #111827;"><%= CanViewPurchases ? "Purchase Trend (Last 30 Days)" : "Sales Trend (Last 30 Days)" %></div>
                <% if (CanViewReports) { %>
                <a href="<%= ResolveUrl("~/Reports/ReportsDashboard.aspx") %>" style="font-size: 12px; color: #006C44; font-weight: 600; text-decoration: none;">Open Reports <i class="bi bi-arrow-right"></i></a>
                <% } %>
            </div>

            <% if (ActivityTrend.Count > 0) { %>
            <div style="height: 170px; display: flex; align-items: flex-end; justify-content: space-around; gap: 12px; padding: 12px 16px 0; border-bottom: 1px solid #E5E7EB;">
                <% foreach (var pt in ActivityTrend) { %>
                <div style="flex: 1; display: flex; flex-direction: column; align-items: center; height: 100%; justify-content: flex-end;">
                    <div title="<%: pt.Label %>: <%: FormatCurrency(pt.Value) %>" style="width: 100%; max-width: 44px; height: <%= pt.HeightPercent %>%; background: #10B981; border-radius: 4px 4px 0 0;"></div>
                </div>
                <% } %>
            </div>
            <div style="display: flex; justify-content: space-around; padding: 8px 16px 0; font-size: 11px; color: #6B7280;">
                <% foreach (var pt in ActivityTrend) { %>
                <span style="flex: 1; text-align: center;"><%: pt.Label %></span>
                <% } %>
            </div>
            <% } else { %>
            <div style="height: 180px; display: flex; align-items: center; justify-content: center; color: #6B7280; font-size: 13px; background: #F9FAFB; border-radius: 8px;">
                No <%= CanViewPurchases ? "purchase" : "sales" %> activity recorded in the last 30 days.
            </div>
            <% } %>
        </div>
    </div>

    <!-- Bottom Row: Low Stock Products & Recent Activity -->
    <div style="display: grid; grid-template-columns: 1fr 340px; gap: 24px; align-items: start;">
        <!-- Low Stock Products Table -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden;">
            <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; display: flex; justify-content: space-between; align-items: center;">
                <div style="font-size: 14px; font-weight: 700; color: #111827;">Low Stock Products</div>
                <a href="<%= ResolveUrl("~/Inventory/StockOverview.aspx") %>" style="font-size: 12.5px; color: #006C44; font-weight: 600; text-decoration: none; display: inline-flex; align-items: center; gap: 4px;">View All <i class="bi bi-arrow-right"></i></a>
            </div>

            <div style="overflow-x: auto;">
                <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                    <thead>
                        <tr style="border-bottom: 1px solid #E5E7EB; background: #FAFAFA;">
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">PRODUCT</th>
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">SKU</th>
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">CURRENT</th>
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">MIN</th>
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">STATUS</th>
                            <th style="padding: 12px 18px; font-size: 10.5px; font-weight: 600; color: #4B5563; text-transform: uppercase;">ACTION</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptLowStock" runat="server">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6;">
                                    <td style="padding: 12px 18px; font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></td>
                                    <td style="padding: 12px 18px; color: #6B7280; font-family: monospace; font-size: 12px;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></td>
                                    <td style="padding: 12px 18px; font-weight: 700; color: <%# Convert.ToInt32(Eval("CurrentStock")) <= 0 ? "#DC2626" : "#111827" %>;"><%# Eval("CurrentStock") %></td>
                                    <td style="padding: 12px 18px; color: #6B7280;"><%# Eval("ReorderLevel") %></td>
                                    <td style="padding: 12px 18px;">
                                        <span style='background: <%# Convert.ToString(Eval("StockStatus")) == "Out of Stock" ? "#E5E7EB" : "#FEE2E2" %>; color: <%# Convert.ToString(Eval("StockStatus")) == "Out of Stock" ? "#374151" : "#B91C1C" %>; font-size: 11px; font-weight: 600; padding: 3px 8px; border-radius: 999px;'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("StockStatus"))) %>
                                        </span>
                                    </td>
                                    <td style="padding: 12px 18px;">
                                        <a href='<%# ResolveUrl("~/Inventory/StockAdjustment.aspx?productId=" + Eval("ProductId")) %>' style="color: #006C44; font-weight: 600; font-size: 12px; text-decoration: none;">Adjust</a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoLowStock" runat="server" Visible="false" style="padding: 24px; text-align: center; color: #6B7280; font-size: 13px;">
                    All active products are currently above their reorder levels.
                </asp:Panel>
            </div>
        </div>

        <!-- Recent Sales, Purchase & Stock Activity Timeline -->
        <div style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 18px;">Recent Activity</div>

            <div style="display: flex; flex-direction: column; gap: 16px; margin-bottom: 20px;">
                <asp:Repeater ID="rptRecentActivity" runat="server">
                    <ItemTemplate>
                        <div style="display: flex; gap: 12px;">
                            <div style='color: <%# GetActivityColor(Convert.ToString(Eval("ActivityType"))) %>; font-size: 16px; margin-top: 1px;'>
                                <i class='bi <%# GetActivityIcon(Convert.ToString(Eval("ActivityType"))) %>'></i>
                            </div>
                            <div>
                                <div style="font-size: 13px; font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></div>
                                <div style="font-size: 11.5px; color: #6B7280;"><%# Server.HtmlEncode(Convert.ToString(Eval("Subtitle"))) %></div>
                                <div style="font-size: 11px; color: #9CA3AF;"><%# ((DateTime)Eval("OccurredAt")).ToString("dd MMM yyyy, hh:mm tt") %> • <%# Server.HtmlEncode(Convert.ToString(Eval("Actor"))) %></div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlNoActivity" runat="server" Visible="false" style="padding: 16px 0; text-align: center; color: #6B7280; font-size: 13px;">
                    No recent transactions recorded yet.
                </asp:Panel>
            </div>

            <a href="<%= ResolveUrl("~/Inventory/StockMovementHistory.aspx") %>" style="display: block; text-align: center; width: 100%; padding: 8px; border: 1px solid #D1D5DB; border-radius: 6px; background: #ffffff; color: #374151; font-size: 12.5px; font-weight: 500; text-decoration: none; box-sizing: border-box;">
                View All Activity
            </a>
        </div>
    </div>
</asp:Content>
