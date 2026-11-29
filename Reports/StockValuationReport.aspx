<%@ Page Title="Stock Valuation" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockValuationReport.aspx.cs" Inherits="Stock_Forgeeee.Reports.StockValuationReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div class="sf-breadcrumb">
        <a href="<%= ResolveUrl("~/Reports/ReportsDashboard.aspx") %>">Reports</a>
        <i class="bi bi-chevron-right" style="font-size: 10px;"></i>
        <span class="active">Stock Valuation</span>
    </div>

    <!-- Page Header -->
    <div class="sf-page-header" style="flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 class="sf-page-title">Stock Valuation</h1>
        </div>
        <div class="sf-header-actions" style="display: flex; gap: 10px;">
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CssClass="btn-outline-action" />
            <button type="button" class="btn-outline-action" onclick="window.print()">
                <i class="bi bi-printer"></i> Export PDF / Print
            </button>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="val-alert val-alert-danger" style="margin-bottom: 18px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Filter Bar -->
    <div class="sf-card" style="padding: 12px 18px; margin-bottom: 20px;">
        <div style="display: flex; align-items: center; gap: 12px; flex-wrap: wrap;">
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="sf-select"></asp:DropDownList>
            <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="sf-select"></asp:DropDownList>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="sf-select">
                <asp:ListItem Value="" Selected="True">All Statuses</asp:ListItem>
                <asp:ListItem Value="In Stock">In Stock</asp:ListItem>
                <asp:ListItem Value="Low Stock">Low Stock</asp:ListItem>
                <asp:ListItem Value="Out of Stock">Out of Stock</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" CssClass="sf-input" style="width: auto; height: 36px;"></asp:TextBox>
            <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" CssClass="sf-input" style="width: auto; height: 36px;"></asp:TextBox>
            <div style="background: #F3F4F6; border: 1px solid #E5E7EB; border-radius: 6px; padding: 6px 12px; font-size: 12.5px; color: #4B5563; display: flex; align-items: center; gap: 6px;">
                <i class="bi bi-info-circle text-muted"></i>
                <span>Method: Current Unit Cost</span>
            </div>
            <div style="margin-left: auto; display: flex; align-items: center; gap: 10px;">
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" class="sf-text-btn" style="color: #006C44; background: transparent; border: none; cursor: pointer;" />
                <asp:Button ID="btnApply" runat="server" Text="Apply" OnClick="btnApply_Click" class="btn-success-dark" style="padding: 7px 18px;" />
            </div>
        </div>
    </div>

    <!-- 4 KPI Cards -->
    <div class="sf-kpi-grid">
        <div class="sf-kpi-card sf-card-curve-green">
            <div class="kpi-header">
                <i class="bi bi-credit-card text-success" style="font-size: 15px;"></i>
                <div class="kpi-title">Total Stock Value</div>
            </div>
            <div class="kpi-value"><%: FormatCurrency(ReportData.TotalStockValue) %></div>
        </div>

        <div class="sf-kpi-card sf-card-curve-grey">
            <div class="kpi-header">
                <i class="bi bi-box-seam text-secondary" style="font-size: 15px;"></i>
                <div class="kpi-title">Total Products</div>
            </div>
            <div class="kpi-value"><%= ReportData.TotalProducts.ToString("N0") %></div>
        </div>

        <div class="sf-kpi-card sf-card-curve-grey">
            <div class="kpi-header">
                <i class="bi bi-grid text-secondary" style="font-size: 15px;"></i>
                <div class="kpi-title">Total Units</div>
            </div>
            <div class="kpi-value"><%= ReportData.TotalUnits.ToString("N0") %></div>
        </div>

        <div class="sf-kpi-card sf-card-curve-red">
            <div class="kpi-header">
                <i class="bi bi-exclamation-triangle text-danger" style="font-size: 15px;"></i>
                <div class="kpi-title">Low / Out of Stock</div>
            </div>
            <div class="kpi-value" style="color: #DC2626;"><%= (ReportData.LowStockCount + ReportData.OutOfStockCount).ToString("N0") %></div>
        </div>
    </div>

    <!-- Value by Category & Top Products by Value -->
    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 24px;">
        <div class="sf-card" style="margin-bottom: 0; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 18px;">Value by Category</div>
            <% if (ReportData.CategoryBreakdown.Count > 0) { %>
            <div style="display: flex; flex-direction: column; gap: 14px;">
                <% foreach (var cat in ReportData.CategoryBreakdown) { %>
                <div style="display: flex; align-items: center; gap: 14px;">
                    <span style="width: 120px; font-size: 13px; color: #374151;"><%: cat.Name %></span>
                    <div style="flex: 1; height: 10px; background: #E5E7EB; border-radius: 5px; overflow: hidden;">
                        <div style="width: <%= cat.Percent %>%; height: 100%; background: #006C44;"></div>
                    </div>
                    <span style="min-width: 90px; text-align: right; font-size: 13px; font-weight: 600; color: #111827;"><%: FormatCurrency(cat.Value) %></span>
                </div>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 20px; text-align: center; color: #6B7280; font-size: 13px;">No category valuation data.</div>
            <% } %>
        </div>

        <div class="sf-card" style="margin-bottom: 0; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 18px;">Top Products by Value</div>
            <% if (ReportData.TopProductsByValue.Count > 0) { %>
            <div style="display: flex; flex-direction: column; gap: 14px;">
                <% foreach (var item in ReportData.TopProductsByValue) { %>
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <span style="font-size: 13px; color: #111827; font-weight: 500;"><%: item.ProductName %></span>
                    <strong style="font-size: 13px; color: #111827;"><%: FormatCurrency(item.StockValue) %></strong>
                </div>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 20px; text-align: center; color: #6B7280; font-size: 13px;">No product valuation data.</div>
            <% } %>
        </div>
    </div>

    <!-- Inventory Valuation Details Table -->
    <div class="sf-table-card">
        <div class="sf-table-header">
            <div class="sf-table-title">Inventory Valuation Details</div>
        </div>
        <div style="overflow-x: auto;">
            <table class="sf-table">
                <thead>
                    <tr>
                        <th>Product</th>
                        <th>Category</th>
                        <th style="text-align: center;">Quantity</th>
                        <th style="text-align: right;">Unit Cost (<%: CurrencySymbol %>)</th>
                        <th style="text-align: right;">Stock Value (<%: CurrencySymbol %>)</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptValuationRows" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></div>
                                    <div style="font-size: 11.5px; color: #6B7280;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                </td>
                                <td><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName"))) %></td>
                                <td style="text-align: center; font-weight: 600;"><%# Eval("QuantityInStock") %></td>
                                <td style="text-align: right;"><%# ((decimal)Eval("UnitCost")).ToString("#,##0.00", new System.Globalization.CultureInfo("en-IN")) %></td>
                                <td style="text-align: right; font-weight: 600; color: #111827;"><%# ((decimal)Eval("StockValue")).ToString("#,##0.00", new System.Globalization.CultureInfo("en-IN")) %></td>
                                <td><%# Server.HtmlEncode(Convert.ToString(Eval("StockStatus"))) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoData" runat="server" Visible="false" style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px;">
                No valuation records match the selected filters.
            </asp:Panel>
        </div>

        <div style="padding: 16px 24px; background: #F9FAFB; border-top: 1px solid #E5E7EB; display: flex; justify-content: flex-end; align-items: center; gap: 14px;">
            <span style="font-size: 14px; font-weight: 600; color: #4B5563;">Total Inventory Value:</span>
            <span style="font-size: 20px; font-weight: 800; color: #111827;"><%: FormatCurrency(ReportData.TotalStockValue) %></span>
        </div>
    </div>
</asp:Content>
