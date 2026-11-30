<%@ Page Title="Stock Overview" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockOverview.aspx.cs" Inherits="Stock_Forgeeee.Inventory.StockOverview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex;justify-content:space-between;align-items:flex-start;margin-bottom:24px">
        <div>
            <h1 style="font-size:24px;font-weight:700;color:#111827;margin:0 0 4px">Inventory Overview</h1>
            <div style="font-size:13.5px;color:#6B7280">Live available stock, reorder pressure, and inventory valuation.</div>
        </div>
        <div style="display:flex;gap:10px">
            <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx") %>" style="padding:8px 16px;background:#006C44;border-radius:6px;color:#fff;text-decoration:none;font-weight:600">Adjust Stock</a>
            <a href="<%= ResolveUrl("~/Inventory/StockMovementHistory.aspx") %>" style="padding:8px 16px;border:1px solid #D1D5DB;border-radius:6px;color:#374151;text-decoration:none">Movement History</a>
        </div>
    </div>

    <div style="display:grid;grid-template-columns:repeat(4,1fr);gap:16px;margin-bottom:24px">
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:18px 20px"><div style="font-size:11px;font-weight:700;color:#6B7280">TOTAL ITEMS</div><div style="font-size:22px;font-weight:700;margin-top:8px"><asp:Literal ID="litTotalItems" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:18px 20px"><div style="font-size:11px;font-weight:700;color:#6B7280">LOW STOCK</div><div style="font-size:22px;font-weight:700;color:#DC2626;margin-top:8px"><asp:Literal ID="litLowStock" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:18px 20px"><div style="font-size:11px;font-weight:700;color:#6B7280">INVENTORY VALUE</div><div style="font-size:22px;font-weight:700;margin-top:8px"><asp:Literal ID="litInventoryValue" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:18px 20px"><div style="font-size:11px;font-weight:700;color:#6B7280">STATUS</div><div style="font-size:22px;font-weight:700;color:#15803D;margin-top:8px"><asp:Literal ID="litStockAccuracy" runat="server" /></div></div>
    </div>

    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;overflow:hidden">
        <table style="width:100%;border-collapse:collapse;font-size:13px;text-align:left">
            <thead><tr style="background:#FAFAFA;border-bottom:1px solid #E5E7EB;color:#6B7280;font-size:11px;text-transform:uppercase">
                <th style="padding:12px 20px">Product</th><th style="padding:12px 16px">Category</th><th style="padding:12px 16px">SKU</th>
                <th style="padding:12px 16px;text-align:center">On Hand</th><th style="padding:12px 16px;text-align:center">Reorder Level</th>
                <th style="padding:12px 16px;text-align:right">Unit Price</th><th style="padding:12px 16px;text-align:center">Status</th><th style="padding:12px 20px;text-align:right">Actions</th>
            </tr></thead>
            <tbody><asp:Literal ID="litInventoryRows" runat="server" /></tbody>
        </table>
    </div>
</asp:Content>
