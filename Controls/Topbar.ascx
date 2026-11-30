<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Topbar.ascx.cs" Inherits="Stock_Forgeeee.Controls.Topbar" %>
<header class="topbar" style="height: 60px; background: #ffffff; border-bottom: 1px solid #E5E7EB; display: flex; align-items: center; justify-content: space-between; padding: 0 28px; position: sticky; top: 0; z-index: 900;">
    <!-- Left: Hamburger Toggle & Search Box -->
    <div class="topbar-left" style="display: flex; align-items: center; gap: 12px; flex: 1; max-width: 520px;">
        <button type="button" class="sidebar-toggle-btn" id="btnSidebarToggle" aria-label="Toggle navigation menu" title="Open Menu">
            <i class="bi bi-list"></i>
        </button>
        <div class="topbar-search-wrap" id="topbarSearchContainer" style="position: relative; width: 100%; max-width: 380px;">
            <i class="bi bi-search" style="position: absolute; left: 14px; top: 50%; transform: translateY(-50%); color: #6B7280; font-size: 13.5px; pointer-events: none; z-index: 2;"></i>
            <input type="text" 
                   id="topbarGlobalSearchInput" 
                   placeholder="Search inventory, orders, contacts..." 
                   autocomplete="off" 
                   spellcheck="false"
                   style="width: 100%; height: 38px; padding: 6px 68px 6px 38px; border: 1px solid #D1D5DB; border-radius: 8px; font-size: 13px; color: #111827; background: #FFFFFF; outline: none; box-sizing: border-box; transition: all 0.15s ease;" 
                   onfocus="handleSearchFocus()" />
            
            <!-- Clear Button -->
            <button type="button" id="topbarSearchClearBtn" aria-label="Clear search" title="Clear search" style="display: none; position: absolute; right: 46px; top: 50%; transform: translateY(-50%); border: none; background: transparent; color: #9CA3AF; cursor: pointer; padding: 4px; font-size: 13px; line-height: 1; z-index: 3;" onclick="clearGlobalSearch(event)">
                <i class="bi bi-x-circle-fill"></i>
            </button>
            
            <!-- Shortcut Badge -->
            <kbd id="topbarSearchKbd" style="position: absolute; right: 10px; top: 50%; transform: translateY(-50%); background: #F3F4F6; border: 1px solid #E5E7EB; border-radius: 4px; padding: 2px 6px; font-size: 10.5px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color: #6B7280; pointer-events: none; font-weight: 500; z-index: 2;">Ctrl K</kbd>

            <!-- Live Search Results Dropdown -->
            <div id="topbarSearchResults" style="display: none; position: absolute; left: 0; top: calc(100% + 6px); width: 480px; max-width: calc(100vw - 32px); background: #ffffff; border: 1px solid #E5E7EB; border-radius: 10px; box-shadow: 0 16px 36px rgba(0,0,0,0.12), 0 3px 8px rgba(0,0,0,0.04); z-index: 1100; overflow: hidden; text-align: left;">
                <div id="topbarResultsList" style="max-height: 380px; overflow-y: auto; padding: 6px 0;">
                    <!-- Dynamically populated -->
                </div>
                <!-- Dropdown Footer -->
                <div id="topbarResultsFooter" style="background: #F9FAFB; border-top: 1px solid #E5E7EB; padding: 8px 14px; display: flex; align-items: center; justify-content: space-between; font-size: 11.5px; color: #6B7280;">
                    <div style="display: flex; align-items: center; gap: 6px;">
                        <span><kbd style="background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 3px; padding: 1px 4px; font-size: 10px; font-weight: 600;">↑</kbd> <kbd style="background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 3px; padding: 1px 4px; font-size: 10px; font-weight: 600;">↓</kbd> navigate</span>
                        <span>•</span>
                        <span><kbd style="background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 3px; padding: 1px 4px; font-size: 10px; font-weight: 600;">↵</kbd> select</span>
                        <span>•</span>
                        <span><kbd style="background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 3px; padding: 1px 4px; font-size: 10px; font-weight: 600;">esc</kbd> close</span>
                    </div>
                    <a href="javascript:void(0)" id="topbarSearchFullLink" onclick="goToCatalogSearch()" style="font-weight: 600; color: #006C44; text-decoration: none; display: inline-flex; align-items: center; gap: 4px;">
                        <span>Catalog Search</span>
                        <i class="bi bi-arrow-right"></i>
                    </a>
                </div>
            </div>
        </div>
    </div>

    <!-- Right: Actions (Mobile Search, Bell, Help, Support, Profile Avatar) -->
    <div class="topbar-actions" style="display: flex; align-items: center; gap: 14px;">
        <!-- Mobile Search Toggle Button -->
        <button type="button" class="topbar-icon-btn topbar-mobile-search-btn" id="btnMobileSearchToggle" onclick="toggleMobileSearch(event)" style="display: none; width: 34px; height: 34px; border: none; background: transparent; align-items: center; justify-content: center; color: #4B5563; font-size: 16px; border-radius: 50%; cursor: pointer;" title="Search">
            <i class="bi bi-search"></i>
        </button>

        <!-- Notification Bell -->
        <a href="<%= ResolveUrl("~/Notifications/Notifications.aspx") %>" class="topbar-icon-btn" style="position: relative; width: 34px; height: 34px; display: flex; align-items: center; justify-content: center; color: #4B5563; text-decoration: none; font-size: 17px; border-radius: 50%; transition: background 0.15s;" onmouseover="this.style.background='#F3F4F6'" onmouseout="this.style.background='transparent'" title="Notifications">
            <i class="bi bi-bell"></i>
            <% if (UnreadNotificationCount > 0) { %>
            <span style="position: absolute; top: 2px; right: 2px; min-width: 16px; height: 16px; padding: 0 4px; border-radius: 999px; background: #DC2626; color: #FFFFFF; font-size: 10px; font-weight: 700; line-height: 16px; text-align: center; box-sizing: border-box;"><%= UnreadNotificationCount > 99 ? "99+" : UnreadNotificationCount.ToString() %></span>
            <% } %>
        </a>

        <!-- Help / Support Icon -->
        <a href="<%= ResolveUrl("~/Help.aspx") %>" class="topbar-icon-btn topbar-help-icon" style="width: 34px; height: 34px; display: flex; align-items: center; justify-content: center; color: #4B5563; text-decoration: none; font-size: 17px; border-radius: 50%; transition: background 0.15s;" onmouseover="this.style.background='#F3F4F6'" onmouseout="this.style.background='transparent'" title="Help & Support">
            <i class="bi bi-question-circle"></i>
        </a>

        <!-- Support Link -->
        <a href="<%= ResolveUrl("~/Help.aspx") %>" class="topbar-support-link" style="font-size: 13px; font-weight: 500; color: #4B5563; text-decoration: none; padding: 4px 6px; transition: color 0.15s ease;" onmouseover="this.style.color='#111827'" onmouseout="this.style.color='#4B5563'">
            Support
        </a>

        <!-- User Profile Avatar with WM Warehouse Manager Dropdown (Matching Figma) -->
        <div style="position: relative;">
            <a href="javascript:void(0)" onclick="toggleUserDropdown(event)" class="topbar-user-btn" style="display: flex; align-items: center; gap: 8px; text-decoration: none; cursor: pointer; padding: 4px 6px; border-radius: 6px; transition: background 0.15s ease;" onmouseover="this.style.background='#F9FAFB'" onmouseout="this.style.background='transparent'" title="User Menu">
                <div style="width: 32px; height: 32px; border-radius: 50%; background: #006C44; color: #FFFFFF; font-weight: 600; font-size: 11.5px; display: flex; align-items: center; justify-content: center; letter-spacing: 0.3px; flex-shrink: 0;">
                    <%= DisplayInitials %>
                </div>
                <span class="topbar-user-name" style="font-size: 13px; font-weight: 500; color: #111827;"><%= DisplayName %></span>
                <i class="bi bi-chevron-down topbar-user-chevron" style="font-size: 11px; color: #6B7280;"></i>
            </a>

            <!-- Dropdown Menu -->
            <div id="topbarUserDropdown" style="display: none; position: absolute; right: 0; top: calc(100% + 8px); background: #ffffff; border: 1px solid #E5E7EB; border-radius: 8px; box-shadow: 0 4px 16px rgba(0,0,0,0.08); width: 220px; z-index: 1050; padding: 6px 0;">
                <div style="padding: 10px 16px; border-bottom: 1px solid #E5E7EB;">
                    <div style="font-weight: 600; font-size: 13px; color: #111827;"><%= DisplayName %></div>
                    <div style="color: #6B7280; font-size: 11.5px;"><%= DisplayEmail %></div>
                </div>
                <a href="<%= ResolveUrl("~/Account/MyProfile.aspx") %>" style="display: flex; align-items: center; gap: 10px; padding: 9px 16px; font-size: 13px; color: #374151; text-decoration: none;" onmouseover="this.style.background='#F9FAFB'" onmouseout="this.style.background='transparent'">
                    <i class="bi bi-person" style="color: #006C44;"></i> My Profile
                </a>
                <% if (CanManageUsers) { %>
                <a href="<%= ResolveUrl("~/Users/UserManagement.aspx") %>" style="display: flex; align-items: center; gap: 10px; padding: 9px 16px; font-size: 13px; color: #374151; text-decoration: none;" onmouseover="this.style.background='#F9FAFB'" onmouseout="this.style.background='transparent'">
                    <i class="bi bi-people" style="color: #006C44;"></i> User Management
                </a>
                <% } %>
                <a href="<%= ResolveUrl("~/Settings/Settings.aspx") %>" style="display: flex; align-items: center; gap: 10px; padding: 9px 16px; font-size: 13px; color: #374151; text-decoration: none;" onmouseover="this.style.background='#F9FAFB'" onmouseout="this.style.background='transparent'">
                    <i class="bi bi-gear" style="color: #006C44;"></i> Settings
                </a>
                <div style="border-top: 1px solid #E5E7EB; margin: 4px 0;"></div>
                <a href="<%= ResolveUrl("~/Default.aspx") %>" style="display: flex; align-items: center; gap: 10px; padding: 9px 16px; font-size: 13px; color: #DC2626; text-decoration: none;" onmouseover="this.style.background='#FEF2F2'" onmouseout="this.style.background='transparent'">
                    <i class="bi bi-box-arrow-right"></i> Logout
                </a>
            </div>
        </div>
    </div>
</header>

<style>
    .sf-search-cat-title {
        font-size: 10.5px;
        font-weight: 700;
        color: #6B7280;
        text-transform: uppercase;
        letter-spacing: 0.5px;
        padding: 8px 14px 4px 14px;
        display: flex;
        align-items: center;
        justify-content: space-between;
    }
    .sf-search-cat-title:not(:first-child) {
        margin-top: 6px;
        border-top: 1px solid #F3F4F6;
        padding-top: 10px;
    }
    .sf-search-item {
        display: flex;
        align-items: center;
        gap: 12px;
        padding: 8px 14px;
        text-decoration: none;
        color: #111827;
        transition: background 0.12s ease;
        border-left: 3px solid transparent;
        cursor: pointer;
    }
    .sf-search-item:hover,
    .sf-search-item.sf-active {
        background: #F3F4F6;
        border-left-color: #006C44;
    }
    .sf-search-icon-box {
        width: 32px;
        height: 32px;
        border-radius: 6px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 14px;
        flex-shrink: 0;
    }
    .sf-search-match {
        background: #FEF08A;
        color: #111827;
        padding: 0 2px;
        border-radius: 2px;
        font-weight: 600;
    }
    .sf-search-pill {
        display: inline-block;
        padding: 2px 7px;
        border-radius: 999px;
        font-size: 10.5px;
        font-weight: 600;
        letter-spacing: 0.2px;
    }
</style>

<script>
    // Search Database & URLs
    var sfAppBase = '<%= ResolveUrl("~/") %>';

    var sfSearchIndex = [
        // 1. Inventory & Products
        { type: 'product', title: 'Steel Ball Bearing', sub: 'SKU-BRG-001 • Mechanical • ₹240.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=1', icon: 'bi-disc', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Hex Bolt M12', sub: 'SKU-FAS-042 • Fasteners • ₹12.00', status: 'Low Stock', statusType: 'warning', url: sfAppBase + 'Products/ProductDetails.aspx?id=2', icon: 'bi-nut', iconBg: '#FEF3C7', iconColor: '#B45309' },
        { type: 'product', title: 'Pressure Valve 2"', sub: 'SKU-PLM-110 • Plumbing • ₹1,850.00', status: 'Out of Stock', statusType: 'danger', url: sfAppBase + 'Products/ProductDetails.aspx?id=3', icon: 'bi-funnel', iconBg: '#FEE2E2', iconColor: '#DC2626' },
        { type: 'product', title: 'Copper Wire 2.5mm', sub: 'SKU-ELC-088 • Electrical • ₹850.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=4', icon: 'bi-slash-circle', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'L-Bracket Aluminum', sub: 'SKU-STR-201 • Structural • ₹45.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=5', icon: 'bi-square-half', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Safety Goggles Heavy Duty', sub: 'SKU-PPE-004 • Safety • ₹180.00', status: 'Low Stock', statusType: 'warning', url: sfAppBase + 'Products/ProductDetails.aspx?id=6', icon: 'bi-eyeglasses', iconBg: '#FEF3C7', iconColor: '#B45309' },
        { type: 'product', title: 'Heavy Machine Lubricant 5L', sub: 'SKU-CHM-055 • Chemicals • ₹1,200.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=7', icon: 'bi-droplet', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Digital Multimeter Pro', sub: 'SKU-TOL-331 • Tools • ₹1,450.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=8', icon: 'bi-speedometer2', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Bosch GSB 500W Impact Drill', sub: 'SKU-POW-001 • Power Tools • ₹3,499.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductDetails.aspx?id=4', icon: 'bi-tools', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Makita Circular Saw 1400W', sub: 'SKU-POW-002 • Power Tools • ₹5,899.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductList.aspx?q=Makita', icon: 'bi-tools', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'DeWalt Angle Grinder 850W', sub: 'SKU-POW-003 • Power Tools • ₹2,950.00', status: 'Low Stock', statusType: 'warning', url: sfAppBase + 'Products/ProductList.aspx?q=DeWalt', icon: 'bi-tools', iconBg: '#FEF3C7', iconColor: '#B45309' },
        { type: 'product', title: 'Stanley Tape Measure 5m', sub: 'SKU-TOO-005 • Tools • ₹320.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductList.aspx?q=Stanley', icon: 'bi-rulers', iconBg: '#EAF8EF', iconColor: '#006C44' },
        { type: 'product', title: 'Anchor Fastener M10', sub: 'SKU-FAS-019 • Fasteners • ₹35.00', status: 'Low Stock', statusType: 'warning', url: sfAppBase + 'Products/ProductList.aspx?q=Anchor', icon: 'bi-nut', iconBg: '#FEF3C7', iconColor: '#B45309' },
        { type: 'product', title: 'PVC Conduit Pipe 25mm', sub: 'SKU-ELE-008 • Electrical • ₹110.00', status: 'Out of Stock', statusType: 'danger', url: sfAppBase + 'Products/ProductList.aspx?q=Conduit', icon: 'bi-dash-lg', iconBg: '#FEE2E2', iconColor: '#DC2626' },
        { type: 'product', title: 'Industrial Safety Helmet', sub: 'SKU-SAF-001 • Safety • ₹450.00', status: 'In Stock', statusType: 'success', url: sfAppBase + 'Products/ProductList.aspx?q=Helmet', icon: 'bi-shield-check', iconBg: '#EAF8EF', iconColor: '#006C44' },

        // 2. Orders & Invoices
        { type: 'order', title: 'SO-2026-0124', sub: 'Customer: Rajesh Patel • ₹18,450.00', status: 'Paid', statusType: 'success', url: sfAppBase + 'Sales/Invoice.aspx?id=SO-2026-0124', icon: 'bi-receipt', iconBg: '#EFF6FF', iconColor: '#2563EB' },
        { type: 'order', title: 'SO-2026-0123', sub: 'Customer: Anita Sharma • ₹6,200.00', status: 'Paid', statusType: 'success', url: sfAppBase + 'Sales/Invoice.aspx?id=SO-2026-0123', icon: 'bi-receipt', iconBg: '#EFF6FF', iconColor: '#2563EB' },
        { type: 'order', title: 'SO-2026-0122', sub: 'Customer: BuildPro Contractors • ₹42,800.00', status: 'Partial', statusType: 'warning', url: sfAppBase + 'Sales/Invoice.aspx?id=SO-2026-0122', icon: 'bi-receipt', iconBg: '#EFF6FF', iconColor: '#2563EB' },
        { type: 'order', title: 'SO-2026-0121', sub: 'Customer: Vikram Singh • ₹3,450.00', status: 'Unpaid', statusType: 'danger', url: sfAppBase + 'Sales/Invoice.aspx?id=SO-2026-0121', icon: 'bi-receipt', iconBg: '#EFF6FF', iconColor: '#2563EB' },
        { type: 'order', title: 'PO-2026-0089', sub: 'Supplier: Stanley Black & Decker • ₹48,000.00', status: 'Received', statusType: 'success', url: sfAppBase + 'Purchases/PurchaseOrderDetails.aspx?id=PO-2026-0089', icon: 'bi-bag-check', iconBg: '#F3E8FF', iconColor: '#7C3AED' },
        { type: 'order', title: 'PO-2026-0088', sub: 'Supplier: Bosch India Pvt Ltd • ₹1,25,000.00', status: 'Pending', statusType: 'warning', url: sfAppBase + 'Purchases/PurchaseOrderDetails.aspx?id=PO-2026-0088', icon: 'bi-bag-check', iconBg: '#F3E8FF', iconColor: '#7C3AED' },
        { type: 'order', title: 'PO-2026-0087', sub: 'Supplier: Shree Hardware Supplies • ₹32,400.00', status: 'Partial', statusType: 'warning', url: sfAppBase + 'Purchases/PurchaseOrderDetails.aspx?id=PO-2026-0087', icon: 'bi-bag-check', iconBg: '#F3E8FF', iconColor: '#7C3AED' },

        // 3. Customers & Suppliers
        { type: 'contact', title: 'Rajesh Patel', sub: 'Customer • +91 98765 43210 • rajesh@patel.com', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Customers/CustomerDetails.aspx?id=1', icon: 'bi-person', iconBg: '#FEF3C7', iconColor: '#D97706' },
        { type: 'contact', title: 'Anita Sharma', sub: 'Customer • +91 98220 11223 • anita.sharma@gmail.com', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Customers/CustomerDetails.aspx?id=2', icon: 'bi-person', iconBg: '#FEF3C7', iconColor: '#D97706' },
        { type: 'contact', title: 'BuildPro Contractors', sub: 'Customer • +91 98111 22334 • info@buildpro.in', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Customers/CustomerDetails.aspx?id=3', icon: 'bi-building', iconBg: '#FEF3C7', iconColor: '#D97706' },
        { type: 'contact', title: 'Vikram Singh', sub: 'Customer • +91 97654 32109 • vikram@infra.com', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Customers/CustomerDetails.aspx?id=4', icon: 'bi-person', iconBg: '#FEF3C7', iconColor: '#D97706' },
        { type: 'contact', title: 'Shree Hardware Supplies', sub: 'Supplier • Ahmedabad, Gujarat • GSTIN verified', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Suppliers/SupplierDetails.aspx?id=1', icon: 'bi-truck', iconBg: '#E0E7FF', iconColor: '#4338CA' },
        { type: 'contact', title: 'Patel Industrial Hardware', sub: 'Supplier • Vadodara, Gujarat • Mechanical parts', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Suppliers/SupplierDetails.aspx?id=2', icon: 'bi-truck', iconBg: '#E0E7FF', iconColor: '#4338CA' },
        { type: 'contact', title: 'Bosch India Pvt Ltd', sub: 'Supplier • Bengaluru • Power tools vendor', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Suppliers/SupplierDetails.aspx?id=3', icon: 'bi-truck', iconBg: '#E0E7FF', iconColor: '#4338CA' },
        { type: 'contact', title: 'Stanley Black & Decker', sub: 'Supplier • Mumbai • Hand tools vendor', status: 'Active', statusType: 'neutral', url: sfAppBase + 'Suppliers/SupplierDetails.aspx?id=4', icon: 'bi-truck', iconBg: '#E0E7FF', iconColor: '#4338CA' },

        // 4. Quick Actions & Pages
        { type: 'action', title: 'Add New Product', sub: 'Create a new inventory hardware item with SKU', status: 'Action', statusType: 'action', url: sfAppBase + 'Products/AddProduct.aspx', icon: 'bi-plus-circle', iconBg: '#F5F3FF', iconColor: '#7C3AED' },
        { type: 'action', title: 'New Sale / POS Counter', sub: 'Create an invoice or scan item barcodes', status: 'Action', statusType: 'action', url: sfAppBase + 'Sales/NewSale.aspx', icon: 'bi-cart-plus', iconBg: '#F5F3FF', iconColor: '#7C3AED' },
        { type: 'action', title: 'Products Catalog', sub: 'View all hardware products, pricing and inventory', status: 'Page', statusType: 'neutral', url: sfAppBase + 'Products/ProductList.aspx', icon: 'bi-grid', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Stock Overview & Alerts', sub: 'Monitor low stock, out of stock, and reorder levels', status: 'Page', statusType: 'neutral', url: sfAppBase + 'Inventory/StockOverview.aspx', icon: 'bi-box-seam', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Stock Adjustment', sub: 'Record inventory count discrepancy or damaged stock', status: 'Action', statusType: 'action', url: sfAppBase + 'Inventory/StockAdjustment.aspx', icon: 'bi-sliders', iconBg: '#F5F3FF', iconColor: '#7C3AED' },
        { type: 'action', title: 'Stock Movement History', sub: 'Audit trail of purchases, sales, and transfers', status: 'Page', statusType: 'neutral', url: sfAppBase + 'Inventory/StockMovementHistory.aspx', icon: 'bi-clock-history', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Sales Order History', sub: 'Browse all completed and pending sales orders', status: 'Page', statusType: 'neutral', url: sfAppBase + 'Sales/SalesList.aspx', icon: 'bi-receipt', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Purchase Orders', sub: 'Manage supplier purchases, delivery and bills', status: 'Page', statusType: 'neutral', url: sfAppBase + 'Purchases/MyPurchase.aspx', icon: 'bi-bag', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Sales Analytics Report', sub: 'Revenue, margin and top selling hardware report', status: 'Report', statusType: 'neutral', url: sfAppBase + 'Reports/SalesReport.aspx', icon: 'bi-bar-chart', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'Inventory Valuation Report', sub: 'Total hardware assets, cost valuation and stock value', status: 'Report', statusType: 'neutral', url: sfAppBase + 'Reports/StockValuationReport.aspx', icon: 'bi-pie-chart', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'User Management', sub: 'Manage warehouse managers, staff and permissions', status: 'System', statusType: 'neutral', url: sfAppBase + 'Users/UserManagement.aspx', icon: 'bi-people', iconBg: '#F3F4F6', iconColor: '#374151' },
        { type: 'action', title: 'System Settings', sub: 'Store profile, tax settings and preferences', status: 'System', statusType: 'neutral', url: sfAppBase + 'Settings/Settings.aspx', icon: 'bi-gear', iconBg: '#F3F4F6', iconColor: '#374151' }
    ];

    var currentActiveIndex = -1;

    function handleSearchFocus() {
        var input = document.getElementById('topbarGlobalSearchInput');
        if (input) {
            input.style.borderColor = '#006C44';
            input.style.background = '#FFFFFF';
            input.style.boxShadow = '0 0 0 3px rgba(0, 108, 68, 0.12)';
        }
        var kbd = document.getElementById('topbarSearchKbd');
        if (kbd) kbd.style.display = 'none';
        
        renderSearchResults(input ? input.value : '');
        var dd = document.getElementById('topbarSearchResults');
        if (dd) dd.style.display = 'block';
    }

    function clearGlobalSearch(e) {
        if (e) {
            e.preventDefault();
            e.stopPropagation();
        }
        var input = document.getElementById('topbarGlobalSearchInput');
        if (input) {
            input.value = '';
            input.focus();
        }
        var clearBtn = document.getElementById('topbarSearchClearBtn');
        if (clearBtn) clearBtn.style.display = 'none';
        renderSearchResults('');
    }

    function escapeHtml(str) {
        return (str || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }

    function highlightMatch(text, query) {
        if (!query || !text) return escapeHtml(text);
        var q = query.trim();
        var lowerText = text.toLowerCase();
        var lowerQ = q.toLowerCase();
        var index = lowerText.indexOf(lowerQ);
        if (index === -1) return escapeHtml(text);

        var before = text.substring(0, index);
        var match = text.substring(index, index + q.length);
        var after = text.substring(index + q.length);

        return escapeHtml(before) + '<span class="sf-search-match">' + escapeHtml(match) + '</span>' + escapeHtml(after);
    }

    function renderSearchResults(query) {
        var listContainer = document.getElementById('topbarResultsList');
        var fullLink = document.getElementById('topbarSearchFullLink');
        var clearBtn = document.getElementById('topbarSearchClearBtn');
        var kbd = document.getElementById('topbarSearchKbd');
        
        var cleanQ = (query || '').trim();

        if (clearBtn) {
            clearBtn.style.display = cleanQ.length > 0 ? 'block' : 'none';
        }
        if (kbd) {
            kbd.style.display = cleanQ.length > 0 ? 'none' : 'block';
        }

        if (fullLink) {
            fullLink.href = sfAppBase + 'Products/ProductList.aspx?q=' + encodeURIComponent(cleanQ);
            fullLink.innerHTML = cleanQ ? 'Search "' + escapeHtml(cleanQ) + '" in Catalog <i class="bi bi-arrow-right"></i>' : 'Catalog Search <i class="bi bi-arrow-right"></i>';
        }

        currentActiveIndex = -1;

        if (!cleanQ) {
            // Default Quick Shortcuts
            var shortcuts = sfSearchIndex.filter(function (item) {
                return item.type === 'action' || item.title === 'Steel Ball Bearing' || item.title === 'SO-2026-0124';
            }).slice(0, 7);

            var html = '<div class="sf-search-cat-title"><span><i class="bi bi-lightning-charge"></i> Quick Shortcuts & Pages</span><span>Jump directly</span></div>';
            shortcuts.forEach(function (item, idx) {
                html += renderItemHtml(item, '', idx);
            });
            listContainer.innerHTML = html;
            return;
        }

        var lowerQ = cleanQ.toLowerCase();
        var matches = sfSearchIndex.filter(function (item) {
            return item.title.toLowerCase().indexOf(lowerQ) >= 0 ||
                   item.sub.toLowerCase().indexOf(lowerQ) >= 0 ||
                   (item.status && item.status.toLowerCase().indexOf(lowerQ) >= 0);
        });

        if (matches.length === 0) {
            listContainer.innerHTML = `
                <div style="padding: 28px 16px; text-align: center;">
                    <div style="width: 44px; height: 44px; border-radius: 50%; background: #F3F4F6; color: #9CA3AF; font-size: 20px; display: inline-flex; align-items: center; justify-content: center; margin-bottom: 8px;">
                        <i class="bi bi-search"></i>
                    </div>
                    <div style="font-size: 13.5px; font-weight: 600; color: #111827;">No matching records found</div>
                    <div style="font-size: 12px; color: #6B7280; margin-top: 4px;">
                        No results for "<span style="font-weight: 600; color: #111827;">` + escapeHtml(cleanQ) + `</span>".
                    </div>
                    <div style="margin-top: 12px;">
                        <button type="button" onclick="goToCatalogSearch()" style="padding: 6px 14px; background: #006C44; color: #FFFFFF; border: none; border-radius: 6px; font-size: 12.5px; font-weight: 600; cursor: pointer;">
                            Search in Hardware Catalog <i class="bi bi-arrow-right"></i>
                        </button>
                    </div>
                </div>
            `;
            return;
        }

        // Group by category
        var products = matches.filter(function (m) { return m.type === 'product'; });
        var orders = matches.filter(function (m) { return m.type === 'order'; });
        var contacts = matches.filter(function (m) { return m.type === 'contact'; });
        var actions = matches.filter(function (m) { return m.type === 'action'; });

        var html = '';
        var itemCounter = 0;

        if (products.length > 0) {
            html += '<div class="sf-search-cat-title"><span><i class="bi bi-box-seam"></i> Products & Inventory</span><span>' + products.length + ' found</span></div>';
            products.forEach(function (item) {
                html += renderItemHtml(item, cleanQ, itemCounter++);
            });
        }

        if (orders.length > 0) {
            html += '<div class="sf-search-cat-title"><span><i class="bi bi-receipt"></i> Orders & Invoices</span><span>' + orders.length + ' found</span></div>';
            orders.forEach(function (item) {
                html += renderItemHtml(item, cleanQ, itemCounter++);
            });
        }

        if (contacts.length > 0) {
            html += '<div class="sf-search-cat-title"><span><i class="bi bi-people"></i> Customers & Suppliers</span><span>' + contacts.length + ' found</span></div>';
            contacts.forEach(function (item) {
                html += renderItemHtml(item, cleanQ, itemCounter++);
            });
        }

        if (actions.length > 0) {
            html += '<div class="sf-search-cat-title"><span><i class="bi bi-lightning-charge"></i> Navigation & Quick Actions</span><span>' + actions.length + ' found</span></div>';
            actions.forEach(function (item) {
                html += renderItemHtml(item, cleanQ, itemCounter++);
            });
        }

        listContainer.innerHTML = html;
    }

    function renderItemHtml(item, query, index) {
        var pillStyle = '';
        if (item.statusType === 'success') {
            pillStyle = 'background: #EAF8EF; color: #15803D;';
        } else if (item.statusType === 'warning') {
            pillStyle = 'background: #FEF3C7; color: #B45309;';
        } else if (item.statusType === 'danger') {
            pillStyle = 'background: #FEE2E2; color: #DC2626;';
        } else if (item.statusType === 'action') {
            pillStyle = 'background: #F5F3FF; color: #7C3AED;';
        } else {
            pillStyle = 'background: #F3F4F6; color: #374151;';
        }

        var highlightedTitle = highlightMatch(item.title, query);
        var highlightedSub = highlightMatch(item.sub, query);

        return `
            <a href="` + item.url + `" class="sf-search-item" data-index="` + index + `" data-url="` + item.url + `">
                <div class="sf-search-icon-box" style="background: ` + item.iconBg + `; color: ` + item.iconColor + `;">
                    <i class="bi ` + item.icon + `"></i>
                </div>
                <div style="flex: 1; min-width: 0;">
                    <div style="display: flex; align-items: center; justify-content: space-between; gap: 8px;">
                        <span style="font-size: 13px; font-weight: 600; color: #111827; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;">
                            ` + highlightedTitle + `
                        </span>
                        <span class="sf-search-pill" style="` + pillStyle + `">
                            ` + escapeHtml(item.status) + `
                        </span>
                    </div>
                    <div style="font-size: 11.5px; color: #6B7280; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; margin-top: 1px;">
                        ` + highlightedSub + `
                    </div>
                </div>
            </a>
        `;
    }

    function goToCatalogSearch() {
        var input = document.getElementById('topbarGlobalSearchInput');
        var query = input ? input.value.trim() : '';

        // If currently on a searchable table page, execute search on that page!
        if (triggerLocalPageSearch(query)) {
            closeGlobalSearch();
            return;
        }

        // Otherwise navigate to ProductList.aspx with query parameter
        window.location.href = sfAppBase + 'Products/ProductList.aspx?q=' + encodeURIComponent(query);
    }

    function triggerLocalPageSearch(query) {
        var prodInput = document.getElementById('prodSearchInput');
        if (prodInput && typeof filterProductsTable === 'function') {
            prodInput.value = query;
            filterProductsTable();
            return true;
        }

        var salesInput = document.getElementById('salesSearchInput');
        if (salesInput && typeof filterRows === 'function') {
            salesInput.value = query;
            filterRows();
            return true;
        }

        var suppInput = document.getElementById('suppSearchInput');
        if (suppInput && typeof filterSuppliersTable === 'function') {
            suppInput.value = query;
            filterSuppliersTable();
            return true;
        }

        var custInput = document.getElementById('custSearchInput');
        if (custInput && typeof filterCustomerTable === 'function') {
            custInput.value = query;
            filterCustomerTable();
            return true;
        }

        var movInput = document.getElementById('movSearchInput');
        if (movInput && typeof filterMovementsTable === 'function') {
            movInput.value = query;
            filterMovementsTable();
            return true;
        }

        return false;
    }

    function closeGlobalSearch() {
        var dd = document.getElementById('topbarSearchResults');
        if (dd) dd.style.display = 'none';
        var input = document.getElementById('topbarGlobalSearchInput');
        if (input) {
            input.style.borderColor = '#D1D5DB';
            input.style.background = input.value ? '#FFFFFF' : '#FFFFFF';
            input.style.boxShadow = 'none';
            input.blur();
        }
        var kbd = document.getElementById('topbarSearchKbd');
        if (kbd && (!input || !input.value)) {
            kbd.style.display = 'block';
        }
        currentActiveIndex = -1;
    }

    function toggleMobileSearch(e) {
        if (e) e.stopPropagation();
        var wrap = document.getElementById('topbarSearchContainer');
        if (wrap) {
            wrap.classList.toggle('mobile-search-open');
            if (wrap.classList.contains('mobile-search-open')) {
                var input = document.getElementById('topbarGlobalSearchInput');
                if (input) {
                    input.focus();
                }
            } else {
                closeGlobalSearch();
            }
        }
    }

    // Input events and keyboard navigation
    document.addEventListener('DOMContentLoaded', function () {
        var input = document.getElementById('topbarGlobalSearchInput');
        if (!input) return;

        // Sync input if URL has ?q=
        var urlParams = new URLSearchParams(window.location.search);
        var qParam = urlParams.get('q') || urlParams.get('search');
        if (qParam) {
            input.value = qParam;
            var clearBtn = document.getElementById('topbarSearchClearBtn');
            if (clearBtn) clearBtn.style.display = 'block';
            var kbd = document.getElementById('topbarSearchKbd');
            if (kbd) kbd.style.display = 'none';
        }

        input.addEventListener('input', function () {
            renderSearchResults(this.value);
            var dd = document.getElementById('topbarSearchResults');
            if (dd) dd.style.display = 'block';
        });

        input.addEventListener('keydown', function (e) {
            var dd = document.getElementById('topbarSearchResults');
            var items = dd ? dd.querySelectorAll('.sf-search-item') : [];

            if (e.key === 'ArrowDown') {
                e.preventDefault();
                if (items.length > 0) {
                    currentActiveIndex = (currentActiveIndex + 1) % items.length;
                    updateActiveItem(items);
                }
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                if (items.length > 0) {
                    currentActiveIndex = (currentActiveIndex - 1 + items.length) % items.length;
                    updateActiveItem(items);
                }
            } else if (e.key === 'Enter') {
                e.preventDefault();
                e.stopPropagation();
                if (currentActiveIndex >= 0 && items[currentActiveIndex]) {
                    var targetUrl = items[currentActiveIndex].getAttribute('data-url') || items[currentActiveIndex].getAttribute('href');
                    if (targetUrl) {
                        window.location.href = targetUrl;
                        return false;
                    }
                }
                // No item selected, proceed to general catalog / in-page search
                goToCatalogSearch();
                return false;
            } else if (e.key === 'Escape') {
                e.preventDefault();
                closeGlobalSearch();
            }
        });

        function updateActiveItem(items) {
            items.forEach(function (it, idx) {
                if (idx === currentActiveIndex) {
                    it.classList.add('sf-active');
                    it.scrollIntoView({ block: 'nearest', behavior: 'smooth' });
                } else {
                    it.classList.remove('sf-active');
                }
            });
        }
    });

    // Global keyboard shortcut: Ctrl+K or Cmd+K or "/"
    document.addEventListener('keydown', function (e) {
        if ((e.ctrlKey || e.metaKey) && (e.key === 'k' || e.key === 'K')) {
            e.preventDefault();
            var input = document.getElementById('topbarGlobalSearchInput');
            if (input) {
                input.focus();
                input.select();
                handleSearchFocus();
            }
        } else if (e.key === '/' && document.activeElement.tagName !== 'INPUT' && document.activeElement.tagName !== 'TEXTAREA') {
            e.preventDefault();
            var input = document.getElementById('topbarGlobalSearchInput');
            if (input) {
                input.focus();
                input.select();
                handleSearchFocus();
            }
        } else if (e.key === 'Escape') {
            closeGlobalSearch();
        }
    });

    // Close on click outside
    document.addEventListener('click', function (e) {
        var wrap = document.getElementById('topbarSearchContainer');
        var mobileBtn = document.getElementById('btnMobileSearchToggle');
        if (wrap && !wrap.contains(e.target) && (!mobileBtn || !mobileBtn.contains(e.target))) {
            var dd = document.getElementById('topbarSearchResults');
            if (dd && dd.style.display === 'block') {
                closeGlobalSearch();
            }
            if (wrap.classList.contains('mobile-search-open')) {
                wrap.classList.remove('mobile-search-open');
            }
        }

        // Also handle user dropdown
        var userDropdown = document.getElementById('topbarUserDropdown');
        if (userDropdown && userDropdown.style.display === 'block') {
            if (!userDropdown.contains(e.target) && !e.target.closest('.topbar-user-btn')) {
                userDropdown.style.display = 'none';
            }
        }
    });

    function toggleUserDropdown(e) {
        if (e) e.stopPropagation();
        var dd = document.getElementById('topbarUserDropdown');
        if (dd) {
            dd.style.display = (dd.style.display === 'none' || dd.style.display === '') ? 'block' : 'none';
        }
    }
</script>
