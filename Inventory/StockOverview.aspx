<%@ Page Title="Stock Overview" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockOverview.aspx.cs" Inherits="Stock_Forgeeee.Inventory.StockOverview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex;justify-content:space-between;align-items:flex-start;margin-bottom:24px">
        <div>
            <h1 style="font-size:24px;font-weight:700;color:#111827;margin:0 0 4px">Inventory Overview</h1>
            <div style="font-size:13.5px;color:#6B7280">Live on-hand, reserved for pending sales, and available sellable stock.</div>
        </div>
        <div style="display:flex;gap:10px">
            <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx") %>" style="padding:8px 16px;background:#006C44;border-radius:6px;color:#fff;text-decoration:none;font-weight:600">Adjust Stock</a>
            <a href="<%= ResolveUrl("~/Inventory/StockMovementHistory.aspx") %>" style="padding:8px 16px;border:1px solid #D1D5DB;border-radius:6px;color:#374151;text-decoration:none;background:#fff">Movement History</a>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background:#FEE2E2;border:1px solid #FCA5A5;color:#991B1B;padding:12px 16px;border-radius:6px;margin-bottom:16px;font-size:13px">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <div style="display:grid;grid-template-columns:repeat(5,1fr);gap:14px;margin-bottom:20px">
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:16px 18px"><div style="font-size:11px;font-weight:700;color:#6B7280">TOTAL ITEMS</div><div style="font-size:22px;font-weight:700;margin-top:6px"><asp:Literal ID="litTotalItems" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:16px 18px"><div style="font-size:11px;font-weight:700;color:#6B7280">RESERVED UNITS</div><div style="font-size:22px;font-weight:700;color:#B45309;margin-top:6px"><asp:Literal ID="litReservedUnits" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:16px 18px"><div style="font-size:11px;font-weight:700;color:#6B7280">AVAILABLE UNITS</div><div style="font-size:22px;font-weight:700;color:#15803D;margin-top:6px"><asp:Literal ID="litAvailableUnits" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:16px 18px"><div style="font-size:11px;font-weight:700;color:#6B7280">LOW / OUT STOCK</div><div style="font-size:22px;font-weight:700;color:#DC2626;margin-top:6px"><asp:Literal ID="litLowStock" runat="server" /></div></div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:16px 18px"><div style="font-size:11px;font-weight:700;color:#6B7280">INVENTORY VALUE</div><div style="font-size:22px;font-weight:700;margin-top:6px"><asp:Literal ID="litInventoryValue" runat="server" /></div></div>
    </div>

    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 16px;margin-bottom:16px;display:flex;gap:10px;align-items:center;flex-wrap:wrap">
        <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by product name or SKU..." style="flex:1;min-width:220px;height:36px;padding:6px 12px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px" />
        <asp:DropDownList ID="ddlStockStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="btnFilter_Click" style="height:36px;padding:6px 12px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff">
            <asp:ListItem Value="">All Statuses</asp:ListItem>
            <asp:ListItem Value="Healthy">Healthy</asp:ListItem>
            <asp:ListItem Value="Low">Low Stock</asp:ListItem>
            <asp:ListItem Value="Out">Out of Stock</asp:ListItem>
            <asp:ListItem Value="Reserved">Has Reserved Stock</asp:ListItem>
        </asp:DropDownList>
        <asp:Button ID="btnFilter" runat="server" Text="Apply" OnClick="btnFilter_Click" style="height:36px;padding:0 16px;background:#006C44;color:#fff;border:none;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer" />
        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="false" style="height:36px;padding:0 14px;background:#fff;color:#374151;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;cursor:pointer" />
    </div>

    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;overflow:hidden">
        <table style="width:100%;border-collapse:collapse;font-size:13px;text-align:left">
            <thead><tr style="background:#FAFAFA;border-bottom:1px solid #E5E7EB;color:#6B7280;font-size:11px;text-transform:uppercase">
                <th style="padding:12px 20px">Product</th><th style="padding:12px 16px">Category</th><th style="padding:12px 16px">SKU</th>
                <th style="padding:12px 14px;text-align:center">On Hand</th><th style="padding:12px 14px;text-align:center">Reserved</th>
                <th style="padding:12px 14px;text-align:center">Available</th><th style="padding:12px 14px;text-align:center">Reorder</th>
                <th style="padding:12px 14px;text-align:right">Unit Price</th><th style="padding:12px 14px;text-align:center">Status</th><th style="padding:12px 20px;text-align:right">Actions</th>
            </tr></thead>
            <tbody><asp:Literal ID="litInventoryRows" runat="server" /></tbody>
        </table>
    </div>
</asp:Content>
