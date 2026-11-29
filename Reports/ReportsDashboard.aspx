<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReportsDashboard.aspx.cs" Inherits="Stock_Forgeeee.Reports.ReportsDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
        <span style="color: #6B7280; font-weight: 500; letter-spacing: 0.5px;">STOCKFORGE</span>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #006C44; font-weight: 700; letter-spacing: 0.5px;">REPORTS</span>
    </div>

    <!-- Page Header -->
    <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px;">
        <div>
            <h1 class="sf-page-title" style="font-size: 26px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Reports</h1>
            <div class="sf-page-subtitle" style="font-size: 13.5px; color: #6B7280;">View live inventory, purchasing, valuation, and sales performance reports.</div>
        </div>
        <div class="sf-header-actions">
            <asp:DropDownList ID="ddlPeriod" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" CssClass="sf-select" style="padding: 7px 28px 7px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="month" Selected="True">This Month</asp:ListItem>
                <asp:ListItem Value="today">Today</asp:ListItem>
                <asp:ListItem Value="last_month">Last Month</asp:ListItem>
                <asp:ListItem Value="year">This Year</asp:ListItem>
                <asp:ListItem Value="all">All Time</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="val-alert val-alert-danger" style="margin-bottom: 20px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Top 4 Metric Stat Cards -->
    <div class="sf-kpi-grid" style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px;">
        <div class="sf-kpi-card" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 13px; font-weight: 500; color: #6B7280;">Sales</div>
                <i class="bi bi-graph-up-arrow" style="color: #16A34A; font-size: 14px;"></i>
            </div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(PeriodSalesTotal) %></div>
        </div>

        <div class="sf-kpi-card" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 13px; font-weight: 500; color: #6B7280;">Purchases</div>
                <i class="bi bi-bag" style="color: #6B7280; font-size: 14px;"></i>
            </div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(PeriodPurchasesTotal) %></div>
        </div>

        <div class="sf-kpi-card" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 13px; font-weight: 500; color: #6B7280;">Stock Value</div>
                <i class="bi bi-credit-card-2-front" style="color: #6B7280; font-size: 14px;"></i>
            </div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px; font-variant-numeric: tabular-nums;"><%: FormatCurrency(StockValueTotal) %></div>
        </div>

        <div class="sf-kpi-card" style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                <div style="font-size: 13px; font-weight: 500; color: #6B7280;">Low / Out Stock Items</div>
                <i class="bi bi-exclamation-triangle" style="color: #DC2626; font-size: 14px;"></i>
            </div>
            <div style="font-size: 22px; font-weight: 700; color: #DC2626; margin-top: 10px; font-variant-numeric: tabular-nums;"><%= LowStockCount %></div>
        </div>
    </div>

    <!-- 2x2 Report Cards Grid -->
    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 28px;">
        <!-- Sales Report Card -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div>
                <div style="display: flex; align-items: center; gap: 8px; font-size: 15px; font-weight: 700; color: #111827;">
                    <i class="bi bi-graph-up" style="color: #16A34A; font-size: 16px;"></i> Sales Report
                </div>
                <div style="font-size: 12.5px; color: #6B7280; margin-top: 4px; margin-bottom: 18px;">
                    Sales performance by date, customer, product, and payment status.
                </div>
            </div>
            <div>
                <a href="<%= ResolveUrl("~/Reports/SalesReport.aspx") %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none; display: inline-flex; align-items: center; gap: 6px;">
                    View Report <i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>

        <!-- Purchase Report Card -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div>
                <div style="display: flex; align-items: center; gap: 8px; font-size: 15px; font-weight: 700; color: #111827;">
                    <i class="bi bi-file-earmark-text" style="color: #4B5563; font-size: 16px;"></i> Purchase Report
                </div>
                <div style="font-size: 12.5px; color: #6B7280; margin-top: 4px; margin-bottom: 18px;">
                    Purchase spending, supplier activity, and pending/overdue orders.
                </div>
            </div>
            <div>
                <a href="<%= ResolveUrl("~/Reports/PurchaseReport.aspx") %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none; display: inline-flex; align-items: center; gap: 6px;">
                    View Report <i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>

        <!-- Inventory Report Card -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div>
                <div style="display: flex; align-items: center; gap: 8px; font-size: 15px; font-weight: 700; color: #111827;">
                    <i class="bi bi-box-seam" style="color: #4B5563; font-size: 16px;"></i> Inventory Report
                </div>
                <div style="font-size: 12.5px; color: #6B7280; margin-top: 4px; margin-bottom: 18px;">
                    Stock levels, reorder thresholds, and category/supplier filters.
                </div>
            </div>
            <div>
                <a href="<%= ResolveUrl("~/Reports/InventoryReport.aspx") %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none; display: inline-flex; align-items: center; gap: 6px;">
                    View Report <i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>

        <!-- Stock Valuation Report Card -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px; display: flex; flex-direction: column; justify-content: space-between;">
            <div>
                <div style="display: flex; align-items: center; gap: 8px; font-size: 15px; font-weight: 700; color: #111827;">
                    <i class="bi bi-cash-coin" style="color: #4B5563; font-size: 16px;"></i> Stock Valuation Report
                </div>
                <div style="font-size: 12.5px; color: #6B7280; margin-top: 4px; margin-bottom: 18px;">
                    Current cost-based inventory valuation by category and product.
                </div>
            </div>
            <div>
                <a href="<%= ResolveUrl("~/Reports/StockValuationReport.aspx") %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none; display: inline-flex; align-items: center; gap: 6px;">
                    View Report <i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>
    </div>

    <!-- Quick Reports Section -->
    <div style="border-top: 1px solid #E5E7EB; padding-top: 24px;">
        <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 14px;">
            QUICK REPORTS
        </div>
        <div style="display: flex; gap: 12px; flex-wrap: wrap;">
            <a href="<%= ResolveUrl("~/Reports/SalesReport.aspx") %>" style="display: inline-flex; align-items: center; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">Sales by Customer</a>
            <a href="<%= ResolveUrl("~/Reports/SalesReport.aspx") %>" style="display: inline-flex; align-items: center; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">Sales by Product</a>
            <a href="<%= ResolveUrl("~/Reports/PurchaseReport.aspx") %>" style="display: inline-flex; align-items: center; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">Purchase by Supplier</a>
            <a href="<%= ResolveUrl("~/Reports/StockValuationReport.aspx") %>" style="display: inline-flex; align-items: center; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">Stock Valuation</a>
        </div>
    </div>
</asp:Content>
