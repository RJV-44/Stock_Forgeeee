<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductList.aspx.cs" Inherits="Stock_Forgeeee.Products.ProductList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        
        <!-- Breadcrumb -->
        <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 10px;">
            <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 500;">Products</span>
        </div>

        <!-- Page Header -->
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h1 style="font-size: 26px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.02em;">Products</h1>
                <div style="font-size: 13.5px; color: #6B7280;">Manage hardware catalog, track stock levels, and control active/inactive availability.</div>
            </div>
            <div style="display: flex; align-items: center; gap: 10px;">
                <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx") %>" style="display: inline-flex; align-items: center; gap: 7px; padding: 8px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; color: #374151; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                    <i class="bi bi-sliders" style="font-size: 13px;"></i>
                    <span>Adjust Stock</span>
                </a>
                <a href="<%= ResolveUrl("~/Products/AddProduct.aspx") %>" style="display: inline-flex; align-items: center; gap: 7px; padding: 8px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none; border: none;">
                    <i class="bi bi-plus-lg" style="font-size: 13px; font-weight: 700;"></i>
                    <span>Add Product</span>
                </a>
            </div>
        </div>

        <!-- Alert Feedback -->
        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="val-alert val-alert-danger" style="margin-bottom: 18px;">
            <i class="bi bi-info-circle-fill"></i>
            <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
        </asp:Panel>

        <!-- 4 Stat Cards Row -->
        <div style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 20px;">
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: flex-start;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">ACTIVE / TOTAL PRODUCTS</div>
                    <div style="font-size: 26px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.1;"><%= ActiveProductsCount.ToString("N0") %> <span style="font-size: 14px; color: #6B7280; font-weight: 500;">/ <%= TotalProductsCount.ToString("N0") %></span></div>
                </div>
                <div style="color: #9CA3AF; font-size: 20px; margin-top: 2px;"><i class="bi bi-box"></i></div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: flex-start;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">TOTAL UNITS</div>
                    <div style="font-size: 26px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.1; font-variant-numeric: tabular-nums;"><%= TotalUnitsCount.ToString("N0") %></div>
                </div>
                <div style="color: #9CA3AF; font-size: 20px; margin-top: 2px;"><i class="bi bi-layers"></i></div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: flex-start;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">LOW STOCK</div>
                    <div style="font-size: 26px; font-weight: 700; color: #DC2626; margin-top: 6px; line-height: 1.1;"><%= LowStockCount.ToString("N0") %></div>
                </div>
                <div style="color: #DC2626; font-size: 20px; margin-top: 2px;"><i class="bi bi-exclamation-triangle"></i></div>
            </div>

            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 20px; display: flex; justify-content: space-between; align-items: flex-start;">
                <div>
                    <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px;">OUT OF STOCK</div>
                    <div style="font-size: 26px; font-weight: 700; color: #111827; margin-top: 6px; line-height: 1.1;"><%= OutOfStockCount.ToString("N0") %></div>
                </div>
                <div style="color: #9CA3AF; font-size: 20px; margin-top: 2px;"><i class="bi bi-cart3"></i></div>
            </div>
        </div>

        <!-- Filter Row -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px 8px 0 0; padding: 12px 16px; display: flex; align-items: center; justify-content: space-between; gap: 12px; flex-wrap: wrap; border-bottom: 1px solid #E5E7EB;">
            <div style="display: flex; align-items: center; gap: 10px; flex: 1; flex-wrap: wrap;">
                <div style="position: relative; width: 220px;">
                    <i class="bi bi-search" style="position: absolute; left: 10px; top: 50%; transform: translateY(-50%); color: #9CA3AF; font-size: 12.5px;"></i>
                    <asp:TextBox ID="txtSearch" runat="server" placeholder="Search product, SKU or brand..." style="width: 100%; height: 34px; padding: 4px 10px 4px 30px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; outline: none; box-sizing: border-box;"></asp:TextBox>
                </div>

                <asp:DropDownList ID="ddlCategoryFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" style="height: 34px; padding: 4px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #374151; background: #FFFFFF;"></asp:DropDownList>

                <asp:DropDownList ID="ddlBrandFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" style="height: 34px; padding: 4px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #374151; background: #FFFFFF;"></asp:DropDownList>

                <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" style="height: 34px; padding: 4px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #374151; background: #FFFFFF;">
                    <asp:ListItem Value="AllActive" Selected="True">Status: Active Products</asp:ListItem>
                    <asp:ListItem Value="In Stock">Stock: In Stock</asp:ListItem>
                    <asp:ListItem Value="Low Stock">Stock: Low Stock</asp:ListItem>
                    <asp:ListItem Value="Out of Stock">Stock: Out of Stock</asp:ListItem>
                    <asp:ListItem Value="Inactive">Status: Inactive</asp:ListItem>
                    <asp:ListItem Value="All">Status: All (Incl. Inactive)</asp:ListItem>
                </asp:DropDownList>

                <asp:DropDownList ID="ddlSupplierFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" style="height: 34px; padding: 4px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #374151; background: #FFFFFF;"></asp:DropDownList>

                <asp:Button ID="btnFilter" runat="server" Text="Search" OnClick="btnFilter_Click" style="height: 34px; padding: 0 14px; background: #006C44; color: #FFFFFF; border: none; border-radius: 6px; font-size: 12.5px; font-weight: 600; cursor: pointer;" />
                <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" OnClick="btnClearFilters_Click" style="background: none; border: none; color: #006C44; font-size: 12.5px; font-weight: 500; cursor: pointer; padding: 4px 6px;" />
            </div>

            <div style="display: inline-flex; align-items: center; gap: 6px; padding: 5px 12px; background: #FEF2F2; border: 1px solid #FEE2E2; border-radius: 9999px; font-size: 12px; font-weight: 500; color: #DC2626;">
                <i class="bi bi-exclamation-circle" style="font-size: 12px;"></i>
                <span><%= AttentionCount %> products need attention</span>
            </div>
        </div>

        <!-- Products Table -->
        <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-top: none; border-radius: 0 0 8px 8px; overflow: visible; margin-bottom: 20px;">
            <div style="overflow-x: auto; overflow-y: visible;">
                <table style="width: 100%; border-collapse: collapse; font-size: 12.5px; text-align: left;">
                    <thead>
                        <tr style="background: #F9FAFB; border-bottom: 1px solid #E5E7EB;">
                            <th style="padding: 12px 18px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase;">PRODUCT</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase;">CATEGORY</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase;">BRAND</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase; text-align: right;">STOCK</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase; text-align: right;">MIN</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase;">UNIT</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase; text-align: center;">STATUS</th>
                            <th style="padding: 12px 16px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase;">LAST UPDATED</th>
                            <th style="padding: 12px 18px; font-size: 11px; font-weight: 700; color: #374151; text-transform: uppercase; text-align: right;">ACTION</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
                            <ItemTemplate>
                                <tr style="border-bottom: 1px solid #F3F4F6;">
                                    <td style="padding: 12px 18px;">
                                        <div style="display: flex; align-items: center; gap: 10px;">
                                            <div style="width: 32px; height: 32px; border-radius: 4px; background: #F3F4F6; display: flex; align-items: center; justify-content: center; font-size: 15px; color: #4B5563; flex-shrink: 0; border: 1px solid #E5E7EB; overflow: hidden;">
                                                <i class="bi bi-box-seam"></i>
                                            </div>
                                            <div>
                                                <a href='<%# ResolveUrl("~/Products/ProductDetails.aspx?id=" + Eval("ProductId")) %>' style="font-weight: 600; color: #111827; text-decoration: none;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></a>
                                                <div style="font-size: 11px; color: #6B7280; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                            </div>
                                        </div>
                                    </td>
                                    <td style="padding: 12px 16px; color: #4B5563;"><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName")) ?? "-") %></td>
                                    <td style="padding: 12px 16px; color: #4B5563;"><%# Server.HtmlEncode(Convert.ToString(Eval("BrandName")) ?? "-") %></td>
                                    <td style="padding: 12px 16px; text-align: right; font-weight: 700; color: <%# Convert.ToInt32(Eval("QuantityInStock")) <= Convert.ToInt32(Eval("ReorderLevel")) ? "#DC2626" : "#111827" %>;"><%# Eval("QuantityInStock") %></td>
                                    <td style="padding: 12px 16px; text-align: right; color: #4B5563;"><%# Eval("ReorderLevel") %></td>
                                    <td style="padding: 12px 16px; color: #4B5563;"><%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %></td>
                                    <td style="padding: 12px 16px; text-align: center;">
                                        <span style='display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 500; <%# GetStatusPillStyle(Container.DataItem) %>'>
                                            <%# Server.HtmlEncode(GetStockStatusLabel(Container.DataItem)) %>
                                        </span>
                                    </td>
                                    <td style="padding: 12px 16px; color: #4B5563;"><%# FormatLastUpdated(Container.DataItem) %></td>
                                    <td style="padding: 12px 18px; text-align: right; white-space: nowrap;">
                                        <a href='<%# ResolveUrl("~/Products/ProductDetails.aspx?id=" + Eval("ProductId")) %>' style="color: #374151; font-size: 12px; font-weight: 500; margin-right: 10px;" title="View Details"><i class="bi bi-eye"></i></a>
                                        <a href='<%# ResolveUrl("~/Products/EditProduct.aspx?id=" + Eval("ProductId")) %>' style="color: #006C44; font-size: 12px; font-weight: 500; margin-right: 10px;" title="Edit"><i class="bi bi-pencil"></i></a>
                                        <a href='<%# ResolveUrl("~/Inventory/StockAdjustment.aspx?productId=" + Eval("ProductId")) %>' style="color: #374151; font-size: 12px; font-weight: 500; margin-right: 10px;" title="Adjust Stock"><i class="bi bi-sliders"></i></a>
                                        <asp:LinkButton ID="btnToggleActive" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("ProductId") %>'
                                            style='font-size: 12px; font-weight: 600; color: <%# Convert.ToBoolean(Eval("IsActive")) ? "#DC2626" : "#006C44" %>; text-decoration: none;'
                                            OnClientClick='<%# Convert.ToBoolean(Eval("IsActive")) ? "return confirm(\"Deactivate this product? Inactive products cannot be sold or purchased.\");" : "return true;" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                                        </asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Panel ID="pnlNoProducts" runat="server" Visible="false" style="padding: 32px; text-align: center; color: #6B7280; font-size: 13px;">
                    No products match your search or filter criteria.
                </asp:Panel>
            </div>
        </div>

        <!-- Pagination Bar -->
        <div style="display: flex; justify-content: space-between; align-items: center; padding: 6px 4px; font-size: 13px; color: #6B7280; margin-bottom: 24px;">
            <div>
                Showing <%= StartRowIndex %>-<%= EndRowIndex %> of <%= FilteredCount %> products
            </div>
            <div style="display: flex; align-items: center; gap: 4px;">
                <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" style="padding: 6px 12px; color: #374151; text-decoration: none; font-size: 13px; border: 1px solid #E5E7EB; border-radius: 4px; background: #FFFFFF;">Previous</asp:LinkButton>
                <asp:Repeater ID="rptPageNumbers" runat="server" OnItemCommand="rptPageNumbers_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnPage" runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>'
                            style='width: 32px; height: 32px; display: inline-flex; align-items: center; justify-content: center; border-radius: 4px; font-size: 13px; text-decoration: none; <%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "background: #006C44; color: #FFFFFF; font-weight: 600;" : "color: #374151; border: 1px solid #E5E7EB; background: #FFFFFF;" %>'>
                            <%# Container.DataItem %>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" style="padding: 6px 12px; color: #374151; text-decoration: none; font-size: 13px; border: 1px solid #E5E7EB; border-radius: 4px; background: #FFFFFF;">Next</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
