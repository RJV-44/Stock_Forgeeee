<%@ Page Title="Purchase Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PurchaseReport.aspx.cs" Inherits="Stock_Forgeeee.Reports.PurchaseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Reports/ReportsDashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Reports</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 600;">Purchase Report</span>
    </div>

    <!-- Page Header -->
    <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Purchase Report</h1>
            <div class="sf-page-subtitle" style="font-size: 13.5px; color: #6B7280;">Analyze purchasing activity, supplier spending, and pending or overdue orders.</div>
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
            <asp:DropDownList ID="ddlSupplier" runat="server" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #FFFFFF;"></asp:DropDownList>
            <asp:DropDownList ID="ddlProduct" runat="server" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #FFFFFF;"></asp:DropDownList>
            <asp:DropDownList ID="ddlStatus" runat="server" style="height: 36px; padding: 6px 26px 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="" Selected="True">Status (All)</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Approved">Approved</asp:ListItem>
                <asp:ListItem Value="Partially Received">Partially Received</asp:ListItem>
                <asp:ListItem Value="Received">Received</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" title="Order Date From" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>
            <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" title="Order Date To" style="height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;"></asp:TextBox>

            <div style="margin-left: auto; display: flex; align-items: center; gap: 10px;">
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" style="background: transparent; border: none; font-size: 13px; color: #6B7280; cursor: pointer; padding: 6px 8px;" />
                <asp:Button ID="btnApply" runat="server" Text="Apply Filters" OnClick="btnApply_Click" style="padding: 8px 18px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; cursor: pointer;" />
            </div>
        </div>
    </div>

    <!-- 4 Metric Cards -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px;">
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Total Purchases</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 8px;"><%: FormatCurrency(ReportData.TotalPurchases) %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Active Orders</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 8px;"><%= ReportData.TotalOrders.ToString("N0") %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Average Order</div>
            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 8px;"><%: FormatCurrency(ReportData.AverageOrder) %></div>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px;">
            <div style="text-transform: uppercase; font-size: 11px; font-weight: 700; color: #6B7280;">Pending / Overdue</div>
            <div style="font-size: 22px; font-weight: 700; color: <%= ReportData.OverdueOrders > 0 ? "#DC2626" : "#111827" %>; margin-top: 8px;"><%= ReportData.PendingOrders %> <span style="font-size: 13px; font-weight: 500; color: #DC2626;">(<%= ReportData.OverdueOrders %> overdue)</span></div>
        </div>
    </div>

    <!-- Trend & Supplier Breakdown -->
    <div style="display: grid; grid-template-columns: 1.5fr 1fr; gap: 20px; margin-bottom: 24px;">
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Purchase Trend</div>
            <% if (ReportData.Trend.Count > 0) { %>
            <div style="height: 120px; display: flex; align-items: flex-end; justify-content: space-between; gap: 10px; padding: 10px 10px 0 10px; border-bottom: 1px solid #E5E7EB;">
                <% foreach (var pt in ReportData.Trend) { %>
                <div style="flex: 1; display: flex; flex-direction: column; align-items: center; height: 100%; justify-content: flex-end;">
                    <div title="<%: pt.Label %>: <%: FormatCurrency(pt.Value) %>" style="width: 100%; max-width: 36px; height: <%= pt.HeightPercent %>%; background: #006C44; border-radius: 2px 2px 0 0;"></div>
                </div>
                <% } %>
            </div>
            <div style="display: flex; justify-content: space-between; padding: 6px 10px 0; font-size: 11px; color: #6B7280;">
                <% foreach (var pt in ReportData.Trend) { %>
                <span style="flex: 1; text-align: center;"><%: pt.Label %></span>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 36px; text-align: center; color: #6B7280; font-size: 13px; background: #F9FAFB; border-radius: 6px;">No purchase trend data for selected filters.</div>
            <% } %>
        </div>

        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
            <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Top Suppliers</div>
            <% if (ReportData.Breakdown.Count > 0) { %>
            <div style="display: flex; flex-direction: column; gap: 14px;">
                <% foreach (var b in ReportData.Breakdown) { %>
                <div>
                    <div style="display: flex; justify-content: space-between; font-size: 13px; margin-bottom: 5px;">
                        <span style="color: #111827; font-weight: 500;"><%: b.Name %></span>
                        <strong><%: FormatCurrency(b.Value) %></strong>
                    </div>
                    <div style="height: 6px; background: #E5E7EB; border-radius: 3px; overflow: hidden;">
                        <div style="width: <%= b.Percent %>%; height: 100%; background: #006C44;"></div>
                    </div>
                </div>
                <% } %>
            </div>
            <% } else { %>
            <div style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px; background: #F9FAFB; border-radius: 6px;">No supplier spend data.</div>
            <% } %>
        </div>
    </div>

    <!-- Purchase Orders Table -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; margin-bottom: 24px; overflow: hidden;">
        <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB;">
            <div style="font-size: 15px; font-weight: 700; color: #111827;">Purchase Orders</div>
        </div>
        <div style="overflow-x: auto;">
            <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; color: #6B7280; font-size: 11px; font-weight: 600; text-transform: uppercase;">
                        <th style="padding: 12px 20px;">PO NUMBER</th>
                        <th style="padding: 12px 20px;">SUPPLIER</th>
                        <th style="padding: 12px 20px;">DATE</th>
                        <th style="padding: 12px 20px; text-align: center;">ITEMS</th>
                        <th style="padding: 12px 20px; text-align: right;">TOTAL</th>
                        <th style="padding: 12px 20px;">STATUS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptPurchaseRows" runat="server">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6;">
                                <td style="padding: 14px 20px;">
                                    <a href='<%# ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + Eval("PurchaseId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseOrderNumber"))) %>
                                    </a>
                                </td>
                                <td style="padding: 14px 20px; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("SupplierName"))) %></td>
                                <td style="padding: 14px 20px; color: #4B5563;"><%# ((DateTime)Eval("OrderDate")).ToString("dd MMM yyyy") %></td>
                                <td style="padding: 14px 20px; text-align: center; font-weight: 500;"><%# Eval("ItemCount") %></td>
                                <td style="padding: 14px 20px; text-align: right; font-weight: 600;"><%# FormatCurrency((decimal)Eval("TotalAmount")) %></td>
                                <td style="padding: 14px 20px;">
                                    <span style='display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 700; background: <%# Convert.ToString(Eval("Status")) == "Received" ? "#EAF8EF" : (Convert.ToBoolean(Eval("IsOverdue")) ? "#FEE2E2" : "#F3F4F6") %>; color: <%# Convert.ToString(Eval("Status")) == "Received" ? "#15803D" : (Convert.ToBoolean(Eval("IsOverdue")) ? "#DC2626" : "#4B5563") %>;'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %><%# Convert.ToBoolean(Eval("IsOverdue")) ? " (OVERDUE)" : "" %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoData" runat="server" Visible="false" style="padding: 28px; text-align: center; color: #6B7280; font-size: 13px;">
                No purchase orders match the selected filters.
            </asp:Panel>
        </div>
    </div>
</asp:Content>
