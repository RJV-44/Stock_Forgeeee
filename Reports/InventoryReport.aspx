<%@ Page Title="Inventory Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InventoryReport.aspx.cs" Inherits="Stock_Forgeeee.Reports.InventoryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Reports/ReportsDashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Reports</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 600;">Inventory Report</span>
    </div>

    <!-- Page Header -->
    <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Inventory Report</h1>
            <div class="sf-page-subtitle" style="font-size: 13.5px; color: #6B7280;">Track inventory value, stock levels, and reorder risk.</div>
        </div>
        <div class="sf-header-actions" style="display: flex; gap: 10px;">
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CssClass="btn-outline-action" style="padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; cursor: pointer;" />
            <button type="button" onclick="window.print()" class="btn-outline-action" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; cursor: pointer;">
                <i class="bi bi-printer"></i> Print / PDF
            </button>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="val-alert val-alert-danger" style="margin-bottom: 18px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Filter Bar -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 12px 18px; margin-bottom: 20px;">
        <div style="display: flex; align-items: center; gap: 12px; flex-wrap: wrap;">
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="sf-select" style="padding: 7px 28px 7px 12px; font-size: 13px; border: 1px solid #D1D5DB; border-radius: 6px; background: #FFFFFF;"></asp:DropDownList>
            <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="sf-select" style="padding: 7px 28px 7px 12px; font-size: 13px; border: 1px solid #D1D5DB; border-radius: 6px; background: #FFFFFF;"></asp:DropDownList>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="sf-select" style="padding: 7px 28px 7px 12px; font-size: 13px; border: 1px solid #D1D5DB; border-radius: 6px; background: #FFFFFF;">
                <asp:ListItem Value="" Selected="True">Status (All)</asp:ListItem>
                <asp:ListItem Value="In Stock">In Stock</asp:ListItem>
                <asp:ListItem Value="Low Stock">Low Stock</asp:ListItem>
                <asp:ListItem Value="Out of Stock">Out of Stock</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" title="Updated From" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>
            <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" title="Updated To" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>

            <div style="margin-left: auto; display: flex; align-items: center; gap: 10px;">
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" style="background: transparent; border: none; font-size: 13px; color: #6B7280; cursor: pointer; padding: 6px 8px;" />
                <asp:Button ID="btnApply" runat="server" Text="Apply Filters" OnClick="btnApply_Click" style="padding: 8px 18px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; cursor: pointer;" />
            </div>
        </div>
    </div>

    <!-- 4 Metric Cards -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px;">
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Total Products</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 8px;"><%= ReportData.TotalProducts.ToString("N0") %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Total Stock Units</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 8px;"><%= ReportData.TotalUnits.ToString("N0") %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Stock Value</div>
            <div style="font-size: 22px; font-weight: 700; color: #006C44; margin-top: 8px;"><%: FormatCurrency(ReportData.TotalStockValue) %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-left: 4px solid #DC2626; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Low / Out Stock</div>
            <div style="font-size: 22px; font-weight: 700; color: #DC2626; margin-top: 8px;"><%= (ReportData.LowStockCount + ReportData.OutOfStockCount).ToString("N0") %></div>
        </div>
    </div>

    <!-- Stock Status Breakdown Card -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px; margin-bottom: 24px;">
        <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Stock Status Breakdown</div>
        <div style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 20px;">
            <div>
                <div style="display: flex; justify-content: space-between; font-size: 12.5px; color: #4B5563; margin-bottom: 4px;">
                    <span>In Stock (<%= ReportData.InStockCount %>)</span>
                    <strong style="color: #111827;"><%= GetStatusPercent(ReportData.InStockCount, ReportData.TotalProducts) %>%</strong>
                </div>
                <div style="height: 6px; background: #E5E7EB; border-radius: 3px; overflow: hidden;">
                    <div style="width: <%= GetStatusPercent(ReportData.InStockCount, ReportData.TotalProducts) %>%; height: 100%; background: #16A34A;"></div>
                </div>
            </div>
            <div>
                <div style="display: flex; justify-content: space-between; font-size: 12.5px; color: #4B5563; margin-bottom: 4px;">
                    <span>Low Stock (<%= ReportData.LowStockCount %>)</span>
                    <strong style="color: #B45309;"><%= GetStatusPercent(ReportData.LowStockCount, ReportData.TotalProducts) %>%</strong>
                </div>
                <div style="height: 6px; background: #E5E7EB; border-radius: 3px; overflow: hidden;">
                    <div style="width: <%= GetStatusPercent(ReportData.LowStockCount, ReportData.TotalProducts) %>%; height: 100%; background: #F59E0B;"></div>
                </div>
            </div>
            <div>
                <div style="display: flex; justify-content: space-between; font-size: 12.5px; color: #4B5563; margin-bottom: 4px;">
                    <span>Out of Stock (<%= ReportData.OutOfStockCount %>)</span>
                    <strong style="color: #DC2626;"><%= GetStatusPercent(ReportData.OutOfStockCount, ReportData.TotalProducts) %>%</strong>
                </div>
                <div style="height: 6px; background: #E5E7EB; border-radius: 3px; overflow: hidden;">
                    <div style="width: <%= GetStatusPercent(ReportData.OutOfStockCount, ReportData.TotalProducts) %>%; height: 100%; background: #DC2626;"></div>
                </div>
            </div>
        </div>
    </div>

    <!-- Inventory Table -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; margin-bottom: 24px; overflow: hidden;">
        <div style="overflow-x: auto;">
            <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; color: #6B7280; font-size: 11px; font-weight: 600; text-transform: uppercase;">
                        <th style="padding: 12px 20px;">PRODUCT</th>
                        <th style="padding: 12px 14px;">CATEGORY</th>
                        <th style="padding: 12px 14px;">SUPPLIER</th>
                        <th style="padding: 12px 14px; text-align: center;">STOCK</th>
                        <th style="padding: 12px 14px; text-align: center;">REORDER</th>
                        <th style="padding: 12px 16px; text-align: right;">VALUE (<%: CurrencySymbol %>)</th>
                        <th style="padding: 12px 16px;">STATUS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptInventoryRows" runat="server">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                <td style="padding: 14px 20px;">
                                    <div style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></div>
                                    <div style="font-size: 11.5px; color: #6B7280; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                </td>
                                <td style="padding: 14px 14px; color: #374151;"><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName"))) %></td>
                                <td style="padding: 14px 14px; color: #374151;"><%# Server.HtmlEncode(Convert.ToString(Eval("SupplierName"))) %></td>
                                <td style="padding: 14px 14px; text-align: center; font-weight: 600;"><%# Eval("QuantityInStock") %></td>
                                <td style="padding: 14px 14px; text-align: center; color: #6B7280;"><%# Eval("ReorderLevel") %></td>
                                <td style="padding: 14px 16px; text-align: right; font-weight: 600;"><%# ((decimal)Eval("StockValue")).ToString("#,##0.00", new System.Globalization.CultureInfo("en-IN")) %></td>
                                <td style="padding: 14px 16px;">
                                    <span style='display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600; background: <%# Convert.ToString(Eval("StockStatus")) == "In Stock" ? "#EAF8EF" : (Convert.ToString(Eval("StockStatus")) == "Low Stock" ? "#FEF3C7" : "#FEE2E2") %>; color: <%# Convert.ToString(Eval("StockStatus")) == "In Stock" ? "#15803D" : (Convert.ToString(Eval("StockStatus")) == "Low Stock" ? "#B45309" : "#DC2626") %>;'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("StockStatus"))) %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoData" runat="server" Visible="false" style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px;">
                No inventory items match the selected filters.
            </asp:Panel>
        </div>
    </div>
</asp:Content>
