<%@ Page Title="Sales" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SalesList.aspx.cs" Inherits="Stock_Forgeeee.Sales.SalesList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">Sales</span>
    </div>

    <!-- Page Header -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Sales</h1>
            <div style="font-size: 13px; color: #6B7280;">Manage customer sales, track invoices, payments, and completed orders.</div>
        </div>
        <div style="display: flex; gap: 10px; align-items: center;">
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CausesValidation="false"
                style="padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; cursor: pointer;" />
            <a href="<%= ResolveUrl("~/Sales/NewSale.aspx") %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                <i class="bi bi-plus-lg"></i>
                <span>New Sale</span>
            </a>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <!-- 4 Top Metric KPI Cards -->
    <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 20px;">
        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TOTAL SALES</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litTotalSales" runat="server" Text="₹0.00" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-wallet2" style="font-size: 20px; color: #15803D;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TODAY'S SALES</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litTodaySales" runat="server" Text="₹0.00" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-graph-up-arrow" style="font-size: 20px; color: #15803D;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">PENDING ORDERS</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litPendingOrders" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #FEF3C7; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-clock-history" style="font-size: 20px; color: #B45309;"></i>
            </div>
        </div>

        <div style="padding: 18px 20px; background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; display: flex; justify-content: space-between; align-items: center;">
            <div>
                <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">COMPLETED (30D)</div>
                <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.2;">
                    <asp:Literal ID="litCompleted30d" runat="server" Text="0" />
                </div>
            </div>
            <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                <i class="bi bi-check2-circle" style="font-size: 20px; color: #15803D;"></i>
            </div>
        </div>
    </div>

    <!-- Sales Table Card Container -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 24px;">
        <!-- Filter Toolbar -->
        <div style="padding: 14px 20px; border-bottom: 1px solid #E5E7EB; display: flex; align-items: center; gap: 12px; flex-wrap: wrap; background: #FFFFFF;">
            <div style="position: relative; flex: 1; min-width: 260px;">
                <i class="bi bi-search" style="position: absolute; left: 12px; top: 50%; transform: translateY(-50%); color: #9CA3AF; font-size: 13.5px;"></i>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search sale invoice, customer, or product..."
                    style="width: 100%; height: 38px; padding: 6px 12px 6px 36px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; outline: none; box-sizing: border-box;" />
            </div>

            <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
                <asp:ListItem Value="">Status: All</asp:ListItem>
                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Draft">Draft</asp:ListItem>
                <asp:ListItem Value="Processing">Processing</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlPayment" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
                <asp:ListItem Value="">Payment: All</asp:ListItem>
                <asp:ListItem Value="Paid">Paid</asp:ListItem>
                <asp:ListItem Value="Partial">Partial</asp:ListItem>
                <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlDateRange" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #374151;">
                <asp:ListItem Value="30">Last 30 Days</asp:ListItem>
                <asp:ListItem Value="7">Last 7 Days</asp:ListItem>
                <asp:ListItem Value="90">Last 90 Days</asp:ListItem>
                <asp:ListItem Value="365">Last 365 Days</asp:ListItem>
                <asp:ListItem Value="all">All Time</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnApplyFilters" runat="server" Text="Apply" OnClick="btnApplyFilters_Click"
                style="height: 38px; padding: 0 16px; background: #006C44; color: #FFFFFF; border: none; border-radius: 6px; font-size: 13px; font-weight: 600; cursor: pointer;" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Clear" OnClick="btnClearFilters_Click" CausesValidation="false"
                style="height: 38px; padding: 0 14px; background: #FFFFFF; color: #374151; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; cursor: pointer;" />
        </div>

        <!-- Sales Data Table -->
        <div style="overflow-x: auto;">
            <table style="width: 100%; border-collapse: collapse; font-size: 13px;">
                <thead>
                    <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB;">
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left;">Sale Number</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left;">Customer</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: left;">Sale Date</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: center;">Items</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: right;">Total</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: center;">Payment</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: center;">Status</th>
                        <th style="padding: 12px 18px; font-size: 11.5px; font-weight: 600; color: #4B5563; text-align: right;">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptSales" runat="server">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #F3F4F6; transition: background 0.15s ease;">
                                <td style="padding: 14px 18px;">
                                    <a href='<%# ResolveUrl("~/Sales/SaleDetails.aspx?id=" + Eval("SaleId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("InvoiceNumber"))) %>
                                    </a>
                                </td>
                                <td style="padding: 14px 18px;">
                                    <a href='<%# ResolveUrl("~/Customers/CustomerDetails.aspx?id=" + Eval("CustomerId")) %>' style="color: #111827; font-weight: 500; text-decoration: none;">
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %>
                                    </a>
                                </td>
                                <td style="padding: 14px 18px; color: #4B5563;">
                                    <%# FormatDate(Eval("SaleDate")) %>
                                </td>
                                <td style="padding: 14px 18px; text-align: center; color: #4B5563; font-weight: 600;">
                                    <%# Eval("ItemCount") %>
                                </td>
                                <td style="padding: 14px 18px; text-align: right; font-weight: 600; color: #111827; font-variant-numeric: tabular-nums;">
                                    <%# FormatMoney(Eval("TotalAmount")) %>
                                </td>
                                <td style="padding: 14px 18px; text-align: center;">
                                    <span style='<%# "display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600;" + GetPaymentBadgeStyle(Convert.ToString(Eval("PaymentStatus"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("PaymentStatus"))) %>
                                    </span>
                                </td>
                                <td style="padding: 14px 18px; text-align: center;">
                                    <span style='<%# "display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600;" + GetOrderStatusBadgeStyle(Convert.ToString(Eval("OrderStatus"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("OrderStatus"))) %>
                                    </span>
                                </td>
                                <td style="padding: 14px 18px; text-align: right; white-space: nowrap;">
                                    <div style="display: inline-flex; align-items: center; gap: 8px;">
                                        <a href='<%# ResolveUrl("~/Sales/SaleDetails.aspx?id=" + Eval("SaleId")) %>' title="View Details"
                                            style="color: #4B5563; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                            <i class="bi bi-eye"></i>
                                        </a>
                                        <a href='<%# ResolveUrl("~/Sales/Invoice.aspx?id=" + Eval("SaleId")) %>' title="Print Invoice"
                                            style="color: #006C44; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                            <i class="bi bi-printer"></i>
                                        </a>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <!-- Empty State -->
        <asp:Panel ID="pnlNoSales" runat="server" Visible="false" style="padding: 48px 20px; text-align: center; color: #6B7280;">
            <i class="bi bi-receipt" style="font-size: 36px; color: #9CA3AF;"></i>
            <div style="font-size: 15px; font-weight: 600; color: #111827; margin-top: 8px;">No sales found</div>
            <div style="font-size: 13px; margin-top: 4px;">Try adjusting your search criteria or create a new sale order.</div>
        </asp:Panel>

        <!-- Pagination Bar -->
        <div style="display: flex; justify-content: space-between; align-items: center; padding: 14px 20px; border-top: 1px solid #E5E7EB; background: #FFFFFF; font-size: 13px; color: #6B7280; flex-wrap: wrap; gap: 10px;">
            <div>
                Showing <strong><%= StartRowIndex %></strong> to <strong><%= EndRowIndex %></strong> of <strong><%= FilteredCount %></strong> sales
            </div>
            <div style="display: flex; align-items: center; gap: 6px;">
                <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;">
                    <i class="bi bi-chevron-left"></i> Prev
                </asp:LinkButton>

                <asp:Repeater ID="rptPageNumbers" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnPage" runat="server" OnClick="PageNumber_Click" CausesValidation="false"
                            CommandArgument='<%# Container.DataItem %>'
                            Text='<%# Container.DataItem %>'
                            style='<%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "padding: 6px 12px; border: 1px solid #006C44; border-radius: 6px; color: #FFFFFF; background: #006C44; font-weight: 600; text-decoration: none; font-size: 12px;" : "padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;" %>' />
                    </ItemTemplate>
                </asp:Repeater>

                <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;">
                    Next <i class="bi bi-chevron-right"></i>
                </asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
