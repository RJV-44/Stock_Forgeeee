<%@ Page Title="Sales Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SalesReport.aspx.cs" Inherits="Stock_Forgeeee.Reports.SalesReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 8px;">
        <a href="<%= ResolveUrl("~/Reports/ReportsDashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Reports</a>
        <i class="bi bi-chevron-right" style="font-size: 10px;"></i>
        <span class="active" style="color: #111827; font-weight: 500;">Sales Report</span>
    </div>

    <!-- Page Header -->
    <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Sales Report</h1>
            <div class="sf-page-subtitle" style="font-size: 13px; color: #6B7280;">Analyze sales performance, customers, products, and outstanding receivables.</div>
        </div>
        <div class="sf-header-actions" style="display: flex; gap: 10px;">
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CssClass="btn-outline-action" style="background: #ffffff; color: #111827; border: 1px solid #D1D5DB; border-radius: 6px; padding: 7px 14px; font-size: 13px; font-weight: 500; cursor: pointer;" />
            <button type="button" onclick="window.print()" class="btn-outline-action" style="background: #ffffff; color: #111827; border: 1px solid #D1D5DB; border-radius: 6px; padding: 7px 14px; font-size: 13px; font-weight: 500; display: inline-flex; align-items: center; gap: 6px; cursor: pointer;">
                <i class="bi bi-printer"></i> Print / PDF
            </button>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="val-alert val-alert-danger" style="margin-bottom: 18px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Filter Bar -->
    <div class="sf-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 8px; padding: 12px 18px; margin-bottom: 20px;">
        <div style="display: flex; align-items: center; gap: 12px; flex-wrap: wrap;">
            <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="sf-select" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #ffffff;"></asp:DropDownList>
            <asp:DropDownList ID="ddlProduct" runat="server" CssClass="sf-select" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #ffffff;"></asp:DropDownList>
            <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="sf-select" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #ffffff;">
                <asp:ListItem Value="" Selected="True">Payment: All</asp:ListItem>
                <asp:ListItem Value="Paid">Paid</asp:ListItem>
                <asp:ListItem Value="Partial">Partial</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="ddlOrderStatus" runat="server" CssClass="sf-select" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #ffffff;">
                <asp:ListItem Value="" Selected="True">Status: All</asp:ListItem>
                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                <asp:ListItem Value="Confirmed">Confirmed</asp:ListItem>
                <asp:ListItem Value="Draft">Draft</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                <asp:ListItem Value="Refunded">Refunded</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" title="Sale Date From" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>
            <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" title="Sale Date To" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>
            <div style="margin-left: auto; display: flex; align-items: center; gap: 10px;">
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" style="background: transparent; border: none; color: #6B7280; font-size: 13px; cursor: pointer;" />
                <asp:Button ID="btnApply" runat="server" Text="Apply" OnClick="btnApply_Click" class="btn-primary-action" style="background: #006C44; color: #ffffff; border: none; border-radius: 6px; padding: 7px 18px; font-size: 13px; font-weight: 600; cursor: pointer;" />
            </div>
        </div>
    </div>

    <!-- 4 Metric Cards -->
    <div class="sf-kpi-grid" style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px;">
        <div class="sf-kpi-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12.5px; font-weight: 500; color: #4B5563;">Total Sales</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px;"><%: FormatCurrency(ReportData.TotalSales) %></div>
        </div>

        <div class="sf-kpi-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12.5px; font-weight: 500; color: #4B5563;">Active Orders</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px;"><%= ReportData.TotalOrders.ToString("N0") %></div>
        </div>

        <div class="sf-kpi-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12.5px; font-weight: 500; color: #4B5563;">Average Sale</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 10px;"><%: FormatCurrency(ReportData.AverageSale) %></div>
        </div>

        <div class="sf-kpi-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px;">
            <div style="font-size: 12.5px; font-weight: 500; color: #4B5563;">Outstanding Balance</div>
            <div style="font-size: 22px; font-weight: 700; color: <%= ReportData.OutstandingBalance > 0 ? "#DC2626" : "#111827" %>; margin-top: 10px;"><%: FormatCurrency(ReportData.OutstandingBalance) %></div>
        </div>
    </div>

    <!-- Charts Row -->
    <div style="display: grid; grid-template-columns: 1.4fr 1fr; gap: 20px; margin-bottom: 24px;">
        <div class="sf-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Sales Trend</div>
            <% if (ReportData.Trend.Count > 0) { %>
            <div style="height: 140px; display: flex; align-items: flex-end; justify-content: space-around; gap: 10px; padding: 0 12px; border-bottom: 1px solid #E5E7EB;">
                <% foreach (var pt in ReportData.Trend) { %>
                <div style="flex: 1; display: flex; flex-direction: column; align-items: center; height: 100%; justify-content: flex-end;">
                    <div title="<%: pt.Label %>: <%: FormatCurrency(pt.Value) %>" style="width: 100%; max-width: 36px; height: <%= pt.HeightPercent %>%; background: #006C44; border-radius: 2px 2px 0 0;"></div>
                </div>
                <% } %>
            </div>
            <div style="display: flex; justify-content: space-around; padding: 6px 12px 0; font-size: 11px; color: #6B7280;">
                <% foreach (var pt in ReportData.Trend) { %>
                <span style="flex: 1; text-align: center;"><%: pt.Label %></span>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 36px; text-align: center; color: #6B7280; font-size: 13px; background: #F9FAFB; border-radius: 6px;">No sales trend data for selected filters.</div>
            <% } %>
        </div>

        <div class="sf-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Top Customers</div>
            <% if (ReportData.Breakdown.Count > 0) { %>
            <div style="display: flex; flex-direction: column; gap: 14px;">
                <% foreach (var b in ReportData.Breakdown) { %>
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <span style="font-size: 13px; font-weight: 500; color: #111827;"><%: b.Name %></span>
                    <strong style="font-size: 13px; color: #111827;"><%: FormatCurrency(b.Value) %></strong>
                </div>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px; background: #F9FAFB; border-radius: 6px;">No customer sales data.</div>
            <% } %>
        </div>
    </div>

    <!-- Sales Transactions Table -->
    <div class="sf-table-card" style="background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 24px;">
        <div class="sf-table-header" style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB;">
            <div class="sf-table-title" style="font-size: 15px; font-weight: 700; color: #111827;">Sales Transactions</div>
        </div>
        <div style="overflow-x: auto;">
            <table class="sf-table" style="width: 100%; border-collapse: collapse; font-size: 13px;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB;">
                        <th style="padding: 12px 18px; text-align: left;">Invoice No.</th>
                        <th style="padding: 12px 18px; text-align: left;">Customer</th>
                        <th style="padding: 12px 18px; text-align: left;">Date</th>
                        <th style="padding: 12px 18px; text-align: center;">Items</th>
                        <th style="padding: 12px 18px; text-align: right;">Total</th>
                        <th style="padding: 12px 18px; text-align: right;">Balance</th>
                        <th style="padding: 12px 18px; text-align: center;">Payment</th>
                        <th style="padding: 12px 18px; text-align: center;">Status</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptSalesRows" runat="server">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                <td style="padding: 14px 18px;">
                                    <a href='<%# ResolveUrl("~/Sales/SaleDetails.aspx?id=" + Eval("SaleId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("InvoiceNumber"))) %>
                                    </a>
                                </td>
                                <td style="padding: 14px 18px; font-weight: 500; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %></td>
                                <td style="padding: 14px 18px; color: #4B5563;"><%# ((DateTime)Eval("SaleDate")).ToString("dd MMM yyyy") %></td>
                                <td style="padding: 14px 18px; text-align: center; font-weight: 600;"><%# Eval("ItemCount") %></td>
                                <td style="padding: 14px 18px; text-align: right; font-weight: 700;"><%# FormatCurrency((decimal)Eval("TotalAmount")) %></td>
                                <td style="padding: 14px 18px; text-align: right; color: <%# (decimal)Eval("BalanceDue") > 0 ? "#DC2626" : "#6B7280" %>;"><%# FormatCurrency((decimal)Eval("BalanceDue")) %></td>
                                <td style="padding: 14px 18px; text-align: center;"><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentStatus"))) %></td>
                                <td style="padding: 14px 18px; text-align: center;"><%# Server.HtmlEncode(Convert.ToString(Eval("OrderStatus"))) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoData" runat="server" Visible="false" style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px;">
                No sales transactions match the selected filters.
            </asp:Panel>
        </div>
    </div>
</asp:Content>
