<%@ Page Title="Suppliers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SupplierList.aspx.cs" Inherits="Stock_Forgeeee.Suppliers.SupplierList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h1 style="font-size: 26px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.02em;">Suppliers</h1>
                <div style="font-size: 13.5px; color: #6B7280;">Manage your hardware suppliers, active status, purchase orders, and outstanding payables.</div>
            </div>
            <div style="display:flex;gap:10px;align-items:center">
                <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CausesValidation="false"
                    style="padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; cursor: pointer;" />
                <a href="<%= ResolveUrl("~/Suppliers/AddSupplier.aspx") %>" style="display: inline-flex; align-items: center; gap: 7px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                    <i class="bi bi-plus-lg" style="font-size: 13px;"></i>
                    <span>Add Supplier</span>
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <!-- KPI Stat Cards -->
        <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 20px;">
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; align-items: center; gap: 16px;">
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-people" style="font-size: 20px; color: #15803D;"></i>
                </div>
                <div>
                    <div style="font-size: 12px; color: #6B7280; font-weight: 500;">Total Suppliers</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; line-height: 1.2; margin-top: 2px;"><asp:Literal ID="litTotalSuppliers" runat="server" /></div>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; align-items: center; gap: 16px;">
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-check-circle" style="font-size: 20px; color: #15803D;"></i>
                </div>
                <div>
                    <div style="font-size: 12px; color: #6B7280; font-weight: 500;">Active</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; line-height: 1.2; margin-top: 2px;"><asp:Literal ID="litActiveSuppliers" runat="server" /></div>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; align-items: center; gap: 16px;">
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #FEE2E2; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-x-circle" style="font-size: 20px; color: #DC2626;"></i>
                </div>
                <div>
                    <div style="font-size: 12px; color: #6B7280; font-weight: 500;">Inactive</div>
                    <div style="font-size: 24px; font-weight: 700; color: #111827; line-height: 1.2; margin-top: 2px;"><asp:Literal ID="litInactiveSuppliers" runat="server" /></div>
                </div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; padding: 18px 20px; display: flex; align-items: center; gap: 16px;">
                <div style="width: 44px; height: 44px; border-radius: 50%; background: #FEF3C7; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <i class="bi bi-wallet2" style="font-size: 20px; color: #B45309;"></i>
                </div>
                <div>
                    <div style="font-size: 12px; color: #6B7280; font-weight: 500;">Total Payable</div>
                    <div style="font-size: 22px; font-weight: 700; color: #B45309; line-height: 1.2; margin-top: 2px;"><asp:Literal ID="litTotalPayable" runat="server" /></div>
                </div>
            </div>
        </div>

        <!-- Filters Row -->
        <div style="display: flex; align-items: center; gap: 10px; margin-bottom: 16px; flex-wrap: wrap;">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search supplier name, code, contact, email, phone, city..."
                style="flex: 1; min-width: 240px; height: 40px; padding: 6px 14px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />

            <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 150px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="">All Status</asp:ListItem>
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlTypeFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 165px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="">All Types</asp:ListItem>
                <asp:ListItem Value="Distributor">Distributor</asp:ListItem>
                <asp:ListItem Value="Manufacturer">Manufacturer</asp:ListItem>
                <asp:ListItem Value="Importer">Importer</asp:ListItem>
                <asp:ListItem Value="Wholesaler">Wholesaler</asp:ListItem>
            </asp:DropDownList>

            <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="width: 185px; height: 40px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; color: #374151; background: #FFFFFF;">
                <asp:ListItem Value="name_asc">Name A-Z</asp:ListItem>
                <asp:ListItem Value="name_desc">Name Z-A</asp:ListItem>
                <asp:ListItem Value="products_desc">Products: High to Low</asp:ListItem>
                <asp:ListItem Value="products_asc">Products: Low to High</asp:ListItem>
                <asp:ListItem Value="payable_desc">Payable: High to Low</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnApplyFilters" runat="server" Text="Apply" OnClick="btnApplyFilters_Click"
                style="height: 40px; padding: 0 18px; background: #006C44; color: #FFFFFF; border: none; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer;" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Clear" OnClick="btnClearFilters_Click" CausesValidation="false"
                style="height: 40px; padding: 0 14px; background: #FFFFFF; color: #374151; border: 1px solid #E5E7EB; border-radius: 8px; font-size: 13px; cursor: pointer;" />
        </div>

        <!-- Supplier Table -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 10px; overflow: hidden; margin-bottom: 16px;">
            <div style="overflow-x: auto;">
                <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left;">
                    <thead>
                        <tr style="background: #F9FAFB; border-bottom: 1px solid #E5E7EB;">
                            <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151;">Supplier</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151;">Contact &amp; Phone</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151;">Type / Terms</th>
                            <th style="padding: 13px 14px; font-size: 12px; font-weight: 600; color: #374151; text-align: center;">Products</th>
                            <th style="padding: 13px 14px; font-size: 12px; font-weight: 600; color: #374151; text-align: center;">POs</th>
                            <th style="padding: 13px 16px; font-size: 12px; font-weight: 600; color: #374151; text-align: right;">Payable Balance</th>
                            <th style="padding: 13px 14px; font-size: 12px; font-weight: 600; color: #374151; text-align: center;">Status</th>
                            <th style="padding: 13px 20px; font-size: 12px; font-weight: 600; color: #374151; text-align: right;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptSuppliers" runat="server" OnItemCommand="rptSuppliers_ItemCommand">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6;">
                                    <td style="padding: 14px 20px;">
                                        <div style="display: flex; align-items: center; gap: 12px;">
                                            <div style="width: 34px; height: 34px; border-radius: 6px; background: #EAF8EF; color: #006C44; font-size: 11px; font-weight: 700; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                                                <%# Server.HtmlEncode(GetInitials(Convert.ToString(Eval("SupplierName")))) %>
                                            </div>
                                            <div>
                                                <a href='<%# ResolveUrl("~/Suppliers/SupplierDetails.aspx?id=" + Eval("SupplierId")) %>' style="font-weight: 600; color: #111827; text-decoration: none;">
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("SupplierName"))) %>
                                                </a>
                                                <div style="font-size: 11.5px; color: #6B7280; margin-top: 1px;">
                                                    <span style="font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("SupplierCode"))) %></span>
                                                    <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("Email"))) ? "" : " • " + Server.HtmlEncode(Convert.ToString(Eval("Email"))) %>
                                                </div>
                                            </div>
                                        </div>
                                    </td>
                                    <td style="padding: 14px 16px;">
                                        <div style="color: #374151; font-weight: 500;"><%# Server.HtmlEncode(Convert.ToString(Eval("ContactPerson")) ?? "-") %></div>
                                        <div style="font-size: 11.5px; color: #6B7280;"><%# Server.HtmlEncode(Convert.ToString(Eval("Phone")) ?? "-") %></div>
                                    </td>
                                    <td style="padding: 14px 16px;">
                                        <div style="color: #374151;"><%# Server.HtmlEncode(Convert.ToString(Eval("SupplierType")) ?? "Distributor") %></div>
                                        <div style="font-size: 11.5px; color: #6B7280;"><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentTerms")) ?? "Net 30") %></div>
                                    </td>
                                    <td style="padding: 14px 14px; text-align: center; font-weight: 600; color: #111827;"><%# Eval("ProductsSuppliedCount") %></td>
                                    <td style="padding: 14px 14px; text-align: center; font-weight: 600; color: #111827;"><%# Eval("PurchaseOrderCount") %></td>
                                    <td style='padding: 14px 16px; text-align: right; font-weight: 700; color: <%# Convert.ToDecimal(Eval("OutstandingPayable")) > 0m ? "#B45309" : "#15803D" %>;'>
                                        <%# FormatMoney(Eval("OutstandingPayable")) %>
                                    </td>
                                    <td style="padding: 14px 14px; text-align: center;">
                                        <span style='display: inline-block; padding: 2px 10px; border-radius: 999px; font-size: 11px; font-weight: 600; <%# Convert.ToBoolean(Eval("IsActive")) ? "background:#EAF8EF;color:#15803D;" : "background:#FEE2E2;color:#DC2626;" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                        </span>
                                    </td>
                                    <td style="padding: 14px 20px; text-align: right; white-space: nowrap;">
                                        <a href='<%# ResolveUrl("~/Suppliers/SupplierDetails.aspx?id=" + Eval("SupplierId")) %>' style="color: #111827; font-size: 12px; font-weight: 600; text-decoration: none; margin-right: 10px;">View</a>
                                        <a href='<%# ResolveUrl("~/Suppliers/EditSupplier.aspx?id=" + Eval("SupplierId")) %>' style="color: #006C44; font-size: 12px; font-weight: 600; text-decoration: none; margin-right: 10px;">Edit</a>
                                        <a href='<%# ResolveUrl("~/Purchases/EditPurchaseOrder.aspx?supplierId=" + Eval("SupplierId")) %>' style="color: #2563EB; font-size: 12px; font-weight: 600; text-decoration: none; margin-right: 10px;">New PO</a>
                                        <asp:LinkButton ID="btnToggleActive" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("SupplierId") %>' CausesValidation="false"
                                            style='font-size: 12px; font-weight: 600; text-decoration: none; color: <%# Convert.ToBoolean(Eval("IsActive")) ? "#DC2626" : "#006C44" %>;'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                                        </asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoSuppliers" runat="server" Visible="false" style="padding: 32px; text-align: center; color: #6B7280; font-size: 13px;">
                    No suppliers match your search or status filter.
                </asp:Panel>
            </div>
        </div>

        <!-- Pagination Bar -->
        <div style="display: flex; justify-content: space-between; align-items: center; padding: 6px 4px; font-size: 13px; color: #6B7280;">
            <div>Showing <%= StartRowIndex %>-<%= EndRowIndex %> of <%= FilteredCount %> suppliers</div>
            <div style="display: flex; align-items: center; gap: 4px;">
                <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; color: #374151; text-decoration: none; font-size: 13px; border: 1px solid #E5E7EB; border-radius: 4px; background: #FFFFFF;">Previous</asp:LinkButton>
                <asp:Repeater ID="rptPageNumbers" runat="server" OnItemCommand="rptPageNumbers_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnPage" runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>' CausesValidation="false"
                            style='width: 32px; height: 32px; display: inline-flex; align-items: center; justify-content: center; border-radius: 4px; font-size: 13px; text-decoration: none; <%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "background: #006C44; color: #FFFFFF; font-weight: 600;" : "color: #374151; border: 1px solid #E5E7EB; background: #FFFFFF;" %>'>
                            <%# Container.DataItem %>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" CausesValidation="false"
                    style="padding: 6px 12px; color: #374151; text-decoration: none; font-size: 13px; border: 1px solid #E5E7EB; border-radius: 4px; background: #FFFFFF;">Next</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
