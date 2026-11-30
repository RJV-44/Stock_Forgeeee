<%@ Page Title="Edit Product" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditProduct.aspx.cs" Inherits="Stock_Forgeeee.Products.EditProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="font-size: 12px; color: #6B7280; margin-bottom: 12px; display: flex; align-items: center; gap: 6px;">
        <a href="<%= ResolveUrl("~/Products/ProductList.aspx") %>" style="color: #6B7280; text-decoration: none;">Products</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">Edit Product</span>
    </div>

    <!-- Header with Actions -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px;">
        <div>
            <h1 style="font-size: 20px; font-weight: 700; color: #111827; margin: 0 0 4px 0; display: inline-block;">Edit Product</h1>
            <span style="font-size: 13px; color: #6B7280; margin-left: 12px;">Update product information, pricing, and active status.</span>
        </div>
        <div style="display: flex; align-items: center; gap: 14px;">
            <a href="<%= ResolveUrl("~/Products/ProductList.aspx") %>" style="font-size: 13px; font-weight: 500; color: #374151; text-decoration: none; padding: 6px 10px;">Cancel</a>
            <asp:LinkButton ID="btnSaveTop" runat="server" OnClick="btnSaveTop_Click" style="display: inline-flex; align-items: center; gap: 6px; font-size: 13px; font-weight: 600; color: #FFFFFF; background: #006C44; border: 1px solid #006C44; border-radius: 6px; padding: 7px 16px; text-decoration: none; cursor: pointer;">
                <i class="bi bi-floppy"></i>
                <span>Save Changes</span>
            </asp:LinkButton>
        </div>
    </div>

    <!-- Alert Feedback -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 10px 14px; border-radius: 6px; margin-bottom: 18px; font-size: 13px; display: flex; align-items: center; gap: 8px;">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Hidden Fields for Compatibility -->
    <asp:TextBox ID="txtStockQty" runat="server" Text="0" style="display: none;"></asp:TextBox>
    <asp:TextBox ID="txtReorderLevel" runat="server" Text="0" style="display: none;"></asp:TextBox>

    <div style="display: grid; grid-template-columns: 240px 1fr 280px; gap: 24px; align-items: start;">
        
        <!-- Column 1: Image, Supplier, Status -->
        <div style="display: flex; flex-direction: column; gap: 20px;">
            <div>
                <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 8px;">
                    <i class="bi bi-image" style="color: #6B7280;"></i>
                    <span>Product Image</span>
                </div>
                <div style="border: 1.5px dashed #CBD5E1; border-radius: 8px; background: #FFFFFF; padding: 16px; display: flex; flex-direction: column; align-items: center; justify-content: center; min-height: 180px; gap: 10px;">
                    <% if (!string.IsNullOrWhiteSpace(CurrentImageUrl)) { %>
                    <img src="<%= ResolveUrl("~/Products/ProductImage.ashx?id=" + EditingProductId) %>" alt="Product Image" style="max-width: 100%; max-height: 150px; border-radius: 6px; object-fit: contain;" />
                    <% } else { %>
                    <div style="color: #9CA3AF; font-size: 44px;"><i class="bi bi-box-seam"></i></div>
                    <% } %>
                    <asp:FileUpload ID="fuProductImage" runat="server" accept=".jpg,.jpeg,.png,.gif,.webp" style="width: 100%; font-size: 11.5px;" />
                    <asp:CheckBox ID="chkRemoveImage" runat="server" Text=" Remove current image" style="font-size: 11.5px; color: #DC2626;" />
                </div>
            </div>

            <div>
                <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 8px;">
                    <i class="bi bi-truck" style="color: #6B7280;"></i>
                    <span>Supplier</span>
                </div>
                <asp:DropDownList ID="ddlSupplier" runat="server" style="width: 100%; height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; outline: none;"></asp:DropDownList>
            </div>

            <div>
                <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 8px;">
                    <i class="bi bi-toggle-on" style="color: #6B7280;"></i>
                    <span>Catalog Status</span>
                </div>
                <asp:DropDownList ID="ddlStatus" runat="server" style="width: 100%; height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; outline: none;">
                    <asp:ListItem Value="Active">Active</asp:ListItem>
                    <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <!-- Column 2: Product Information -->
        <div style="display: flex; flex-direction: column; gap: 16px;">
            <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 2px;">
                <i class="bi bi-info-circle" style="color: #6B7280;"></i>
                <span>Product Information</span>
            </div>

            <div>
                <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">Product Name</label>
                <asp:TextBox ID="txtProductName" runat="server" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvProductName" runat="server" ControlToValidate="txtProductName" ErrorMessage="Product name is required." EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 11px; margin-top: 3px; display: block;"></asp:RequiredFieldValidator>
            </div>

            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
                <div>
                    <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">SKU</label>
                    <asp:TextBox ID="txtSKU" runat="server" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvSKU" runat="server" ControlToValidate="txtSKU" ErrorMessage="SKU is required." EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 11px; margin-top: 3px; display: block;"></asp:RequiredFieldValidator>
                </div>

                <div>
                    <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">Category</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" style="width: 100%; height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; outline: none;"></asp:DropDownList>
                </div>
            </div>

            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
                <div>
                    <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">Brand</label>
                    <asp:DropDownList ID="ddlBrand" runat="server" style="width: 100%; height: 36px; padding: 6px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; outline: none;"></asp:DropDownList>
                </div>
                <div>
                    <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">Or New Brand</label>
                    <asp:TextBox ID="txtBrand" runat="server" placeholder="Optional new brand" style="width: 100%; height: 36px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                </div>
            </div>

            <div>
                <label style="display: block; font-size: 11.5px; font-weight: 500; color: #374151; margin-bottom: 4px;">Description</label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="5" style="width: 100%; padding: 10px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12.5px; color: #111827; background: #FFFFFF; line-height: 1.6; outline: none;"></asp:TextBox>
            </div>
        </div>

        <!-- Column 3: Pricing & Inventory -->
        <div style="display: flex; flex-direction: column; gap: 24px;">
            <div>
                <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 8px;">
                    <i class="bi bi-tag" style="color: #6B7280;"></i>
                    <span>Pricing</span>
                </div>

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 12px;">
                    <div>
                        <label style="display: block; font-size: 11px; color: #6B7280; margin-bottom: 4px;">Cost Price</label>
                        <div style="position: relative; display: flex; align-items: center;">
                            <span style="position: absolute; left: 8px; font-size: 12px; color: #6B7280;"><%: CurrencySymbol %></span>
                            <asp:TextBox ID="txtPurchasePrice" runat="server" style="width: 100%; height: 34px; padding: 4px 6px 4px 20px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvPurchasePrice" runat="server" ControlToValidate="txtPurchasePrice" ErrorMessage="Cost price required." EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 11px; margin-top: 3px; display: block;"></asp:RequiredFieldValidator>
                    </div>

                    <div>
                        <label style="display: block; font-size: 11px; color: #6B7280; margin-bottom: 4px;">Selling Price</label>
                        <div style="position: relative; display: flex; align-items: center;">
                            <span style="position: absolute; left: 8px; font-size: 12px; color: #15803D; font-weight: 600;"><%: CurrencySymbol %></span>
                            <asp:TextBox ID="txtSellingPrice" runat="server" style="width: 100%; height: 34px; padding: 4px 6px 4px 20px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; color: #15803D; font-weight: 600; background: #FFFFFF; outline: none;"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvSellingPrice" runat="server" ControlToValidate="txtSellingPrice" ErrorMessage="Selling price required." EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 11px; margin-top: 3px; display: block;"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div style="display: flex; justify-content: space-between; align-items: center; padding: 8px 12px; background: #F8FAFC; border: 1px solid #E2E8F0; border-radius: 6px;">
                    <span style="font-size: 11.5px; color: #4B5563;">Calculated Margin</span>
                    <span style="font-size: 11px; font-weight: 700; color: #15803D; background: #DCFCE7; padding: 2px 8px; border-radius: 4px;"><%= MarginDisplay %></span>
                </div>
            </div>

            <div>
                <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; color: #374151; margin-bottom: 8px;">
                    <i class="bi bi-box-seam" style="color: #6B7280;"></i>
                    <span>Inventory</span>
                </div>

                <div style="background: #F8FAFC; border: 1px solid #E2E8F0; border-radius: 8px; padding: 12px; margin-bottom: 12px;">
                    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px;">
                        <span style="font-size: 11px; color: #6B7280;">Current Stock</span>
                        <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx?productId=" + EditingProductId) %>" style="display: inline-flex; align-items: center; gap: 4px; font-size: 11px; color: #006C44; text-decoration: none; font-weight: 600;">
                            <i class="bi bi-sliders"></i>
                            <span>Adjust</span>
                        </a>
                    </div>
                    <div style="font-size: 20px; font-weight: 700; color: #111827; margin-bottom: 6px;">
                        <%= CurrentStockQty %> <span style="font-size: 12px; font-weight: 400; color: #6B7280;"><%: CurrentUnitLabel %></span>
                    </div>
                    <div style="display: flex; align-items: center; gap: 4px; font-size: 10.5px; color: #6B7280;">
                        <i class="bi bi-info-circle"></i>
                        <span>Use Stock Adjustment to change quantity.</span>
                    </div>
                </div>

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 12px;">
                    <div>
                        <label style="display: block; font-size: 11px; color: #6B7280; margin-bottom: 4px;">Min. Stock</label>
                        <asp:TextBox ID="txtMinStock" runat="server" style="width: 100%; height: 34px; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                    </div>

                    <div>
                        <label style="display: block; font-size: 11px; color: #6B7280; margin-bottom: 4px;">Max. Stock</label>
                        <asp:TextBox ID="txtMaxStock" runat="server" style="width: 100%; height: 34px; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; color: #111827; background: #FFFFFF; outline: none;"></asp:TextBox>
                    </div>
                </div>

                <div>
                    <label style="display: block; font-size: 11px; color: #6B7280; margin-bottom: 4px;">Measurement Unit</label>
                    <asp:DropDownList ID="ddlUnit" runat="server" style="width: 100%; height: 34px; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; color: #111827; background: #FFFFFF; outline: none;">
                        <asp:ListItem Value="Piece">Piece</asp:ListItem>
                        <asp:ListItem Value="Box">Box</asp:ListItem>
                        <asp:ListItem Value="Set">Set</asp:ListItem>
                        <asp:ListItem Value="Kg">Kilogram (Kg)</asp:ListItem>
                        <asp:ListItem Value="Meter">Meter (m)</asp:ListItem>
                        <asp:ListItem Value="Roll">Roll</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <asp:Button ID="btnUpdateProduct" runat="server" Text="Save Product" OnClick="btnUpdateProduct_Click" style="display: none;" />
</asp:Content>
