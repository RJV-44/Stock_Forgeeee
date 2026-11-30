<%@ Page Title="Customers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerList.aspx.cs" Inherits="Stock_Forgeeee.Customers.CustomerList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        <!-- Breadcrumb -->
        <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 10px;">
            <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 500;">Customers</span>
        </div>

        <!-- Page Header -->
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h1 style="font-size: 26px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.02em;">Customers</h1>
                <div style="font-size: 13.5px; color: #6B7280;">Manage customer records, track purchase history, and monitor outstanding receivables.</div>
            </div>
            <div style="display: flex; gap: 10px; align-items: center;">
                <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CausesValidation="false"
                    style="padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; cursor: pointer;" />
                <a href="<%= ResolveUrl("~/Customers/AddCustomer.aspx") %>" style="display: inline-flex; align-items: center; gap: 7px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                    <i class="bi bi-plus-lg" style="font-size: 13px;"></i>
                    <span>Add Customer</span>
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- KPI Stat Cards -->
        <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 20px;">
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TOTAL CUSTOMERS</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2;">
                        <asp:Literal ID="litTotalCustomers" runat="server" Text="0" />
                    </div>
                </div>
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-people" style="font-size: 20px; color: #15803D;"></i>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">ACTIVE CUSTOMERS</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2;">
                        <asp:Literal ID="litActiveCustomers" runat="server" Text="0" />
                    </div>
                </div>
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-check-circle" style="font-size: 20px; color: #15803D;"></i>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">INACTIVE CUSTOMERS</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2;">
                        <asp:Literal ID="litInactiveCustomers" runat="server" Text="0" />
                    </div>
                </div>
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #FEE2E2; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-x-circle" style="font-size: 20px; color: #DC2626;"></i>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TOTAL SALES</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2; font-variant-numeric: tabular-nums;">
                        <asp:Literal ID="litTotalSales" runat="server" Text="₹0.00" />
                    </div>
                </div>
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #F3F4F6; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-wallet2" style="font-size: 20px; color: #4B5563;"></i>
                </div>
            </div>
        </div>

        <!-- Filter Toolbar -->
        <div style="display: flex; align-items: center; gap: 12px; margin-bottom: 16px; flex-wrap: wrap;">
            <div style="position: relative; flex: 1; min-width: 240px;">
                <i class="bi bi-search" style="position: absolute; left: 14px; top: 50%; transform: translateY(-50%); color: #9CA3AF; font-size: 13.5px;"></i>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search customer name, phone, email or city..."
                    style="width: 100%; height: 40px; padding: 6px 14px 6px 38px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #111827; background: #FFFFFF; outline: none; box-sizing: border-box;" />
            </div>

            <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 150px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="">All Status</asp:ListItem>
                <asp:ListItem Value="ACTIVE">Active</asp:ListItem>
                <asp:ListItem Value="INACTIVE">Inactive</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlCustomerType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 160px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="">All Types</asp:ListItem>
                <asp:ListItem Value="Retail">Retail</asp:ListItem>
                <asp:ListItem Value="Wholesale">Wholesale</asp:ListItem>
                <asp:ListItem Value="Corporate">Corporate</asp:ListItem>
                <asp:ListItem Value="Contractor">Contractor</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 180px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="recent">Sort: Recently Added</asp:ListItem>
                <asp:ListItem Value="name_asc">Sort: Name A-Z</asp:ListItem>
                <asp:ListItem Value="name_desc">Sort: Name Z-A</asp:ListItem>
                <asp:ListItem Value="spent_desc">Sort: Total Spent High-Low</asp:ListItem>
                <asp:ListItem Value="sales_desc">Sort: Sales Count High-Low</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnApplyFilters" runat="server" Text="Apply" OnClick="btnApplyFilters_Click"
                style="height: 40px; padding: 0 18px; background: #006C44; color: #FFFFFF; border: none; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer;" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Clear" OnClick="btnClearFilters_Click" CausesValidation="false"
                style="height: 40px; padding: 0 14px; background: #FFFFFF; color: #374151; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; cursor: pointer;" />
        </div>

        <!-- Customers Table -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 20px; box-shadow: 0 1px 3px rgba(0,0,0,0.02);">
            <div style="overflow-x: auto;">
                <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left;">
                    <thead>
                        <tr style="background: #F9FAFB; border-bottom: 1px solid #E5E7EB;">
                            <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151;">Customer</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151;">Phone / City</th>
                            <th style="padding: 13px 14px; font-size: 12px; font-weight: 600; color: #374151; text-align: center;">Sales</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151; text-align: right;">Total Spent</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151; text-align: right;">Outstanding</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151;">Last Purchase</th>
                            <th style="padding: 13px 14px; font-size: 12px; font-weight: 600; color: #374151; text-align: center;">Status</th>
                            <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; text-align: right;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptCustomers" runat="server" OnItemCommand="rptCustomers_ItemCommand">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6; transition: background 0.15s ease;">
                                    <td style="padding: 14px 20px;">
                                        <div>
                                            <a href='<%# ResolveUrl("~/Customers/CustomerDetails.aspx?id=" + Eval("CustomerId")) %>' style="font-weight: 600; color: #111827; text-decoration: none;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %>
                                            </a>
                                            <div style="font-size: 11.5px; color: #6B7280; margin-top: 1px;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("CustomerCode") ?? ("CUST-" + Eval("CustomerId")))) %>
                                                <%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Email"))) ? " • " + Server.HtmlEncode(Convert.ToString(Eval("Email"))) : "" %>
                                            </div>
                                        </div>
                                    </td>
                                    <td style="padding: 14px 16px; color: #4B5563;">
                                        <div><%# Server.HtmlEncode(Convert.ToString(Eval("ContactPhone") ?? "-")) %></div>
                                        <div style="font-size: 11.5px; color: #6B7280;"><%# Server.HtmlEncode(Convert.ToString(Eval("City") ?? "")) %></div>
                                    </td>
                                    <td style="padding: 14px 14px; text-align: center; font-weight: 600; color: #111827;">
                                        <%# Eval("TotalSalesCount") %>
                                    </td>
                                    <td style="padding: 14px 16px; text-align: right; font-weight: 600; color: #111827; font-variant-numeric: tabular-nums;">
                                        <%# FormatMoney(Eval("TotalSpent")) %>
                                    </td>
                                    <td style="padding: 14px 16px; text-align: right; font-weight: 600; color: #DC2626; font-variant-numeric: tabular-nums;">
                                        <%# FormatMoney(Eval("OutstandingBalance")) %>
                                    </td>
                                    <td style="padding: 14px 16px; color: #4B5563;">
                                        <%# FormatDate(Eval("LastPurchaseDate")) %>
                                    </td>
                                    <td style="padding: 14px 14px; text-align: center;">
                                        <span style='<%# Convert.ToBoolean(Eval("IsActive")) ? "display:inline-block;padding:2px 8px;background:#EAF8EF;border-radius:4px;font-size:11px;font-weight:600;color:#15803D;" : "display:inline-block;padding:2px 8px;background:#FEE2E2;border-radius:4px;font-size:11px;font-weight:600;color:#DC2626;" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "ACTIVE" : "INACTIVE" %>
                                        </span>
                                    </td>
                                    <td style="padding: 14px 20px; text-align: right; white-space: nowrap;">
                                        <div style="display: inline-flex; align-items: center; gap: 8px;">
                                            <a href='<%# ResolveUrl("~/Customers/CustomerDetails.aspx?id=" + Eval("CustomerId")) %>' title="View Details"
                                                style="color: #4B5563; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                                <i class="bi bi-eye"></i>
                                            </a>
                                            <a href='<%# ResolveUrl("~/Customers/EditCustomer.aspx?id=" + Eval("CustomerId")) %>' title="Edit Customer"
                                                style="color: #4B5563; padding: 4px 6px; border-radius: 4px; text-decoration: none;">
                                                <i class="bi bi-pencil"></i>
                                            </a>
                                            <asp:LinkButton ID="btnToggleStatus" runat="server"
                                                CommandName="ToggleActive"
                                                CommandArgument='<%# Eval("CustomerId") %>'
                                                CausesValidation="false"
                                                ToolTip='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                style='<%# Convert.ToBoolean(Eval("IsActive")) ? "color:#DC2626;padding:4px 6px;border-radius:4px;text-decoration:none;" : "color:#15803D;padding:4px 6px;border-radius:4px;text-decoration:none;" %>'>
                                                <i class='<%# Convert.ToBoolean(Eval("IsActive")) ? "bi bi-toggle-on" : "bi bi-toggle-off" %>' style="font-size: 16px;"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <!-- Empty State -->
            <asp:Panel ID="pnlNoCustomers" runat="server" Visible="false" style="padding: 48px 20px; text-align: center; color: #6B7280;">
                <i class="bi bi-people" style="font-size: 36px; color: #9CA3AF;"></i>
                <div style="font-size: 15px; font-weight: 600; color: #111827; margin-top: 8px;">No customers found</div>
                <div style="font-size: 13px; margin-top: 4px;">Try adjusting your search criteria or add a new customer.</div>
            </asp:Panel>

            <!-- Pagination Bar -->
            <asp:Panel ID="pnlPagination" runat="server" style="display: flex; justify-content: space-between; align-items: center; padding: 14px 20px; border-top: 1px solid #E5E7EB; background: #FFFFFF; font-size: 13px; color: #6B7280; flex-wrap: wrap; gap: 10px;">
                <div>
                    Showing <strong><%= StartRowIndex %></strong> to <strong><%= EndRowIndex %></strong> of <strong><%= FilteredCount %></strong> customers
                </div>
                <div style="display: flex; align-items: center; gap: 6px;">
                    <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false"
                        style="padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; background: #FFFFFF; text-decoration: none; font-size: 12px;">
                        <i class="bi bi-chevron-left"></i> Prev
                    </asp:LinkButton>

                    <asp:Repeater ID="rptPageNumbers" runat="server" OnItemCommand="rptPageNumbers_ItemCommand">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPage" runat="server" CommandName="Page" OnClick="PageNumber_Click" CausesValidation="false"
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
            </asp:Panel>
        </div>
    </div>
</asp:Content>
