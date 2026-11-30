<%@ Page Title="Stock Movement History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockMovementHistory.aspx.cs" Inherits="Stock_Forgeeee.Inventory.StockMovementHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex;justify-content:space-between;align-items:flex-start;margin-bottom:20px">
        <div><h1 style="font-size:24px;font-weight:700;color:#111827;margin:0 0 4px">Stock Movement History</h1><div style="font-size:13.5px;color:#6B7280">Live inventory ledger for purchases, sales, returns, damage, and adjustments.</div></div>
        <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx") %>" style="padding:8px 18px;background:#006C44;color:#fff;border-radius:6px;text-decoration:none;font-weight:600">Adjust Stock</a>
    </div>
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 20px;margin-bottom:16px;display:flex;gap:24px">
        <div><div style="font-size:10.5px;font-weight:700;color:#6B7280">TOTAL MOVEMENTS</div><div style="font-size:18px;font-weight:700"><asp:Literal ID="litTotalMovements" runat="server" /></div></div>
        <div><div style="font-size:10.5px;font-weight:700;color:#6B7280">STOCK IN</div><div style="font-size:18px;font-weight:700;color:#15803D"><asp:Literal ID="litStockIn" runat="server" /></div></div>
        <div><div style="font-size:10.5px;font-weight:700;color:#6B7280">STOCK OUT</div><div style="font-size:18px;font-weight:700;color:#DC2626"><asp:Literal ID="litStockOut" runat="server" /></div></div>
    </div>
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;overflow:hidden">
        <table style="width:100%;border-collapse:collapse;font-size:12.5px;text-align:left">
            <thead><tr style="background:#FAFAFA;border-bottom:1px solid #E5E7EB">
                <th style="padding:12px 18px;font-size:11px;color:#374151">DATE &amp; TIME</th><th style="padding:12px 16px;font-size:11px;color:#374151">PRODUCT</th>
                <th style="padding:12px 16px;font-size:11px;color:#374151">MOVEMENT</th><th style="padding:12px 16px;font-size:11px;color:#374151">REASON</th>
                <th style="padding:12px 16px;font-size:11px;color:#374151">USER</th><th style="padding:12px 16px;font-size:11px;color:#374151;text-align:right">QTY</th>
                <th style="padding:12px 18px;font-size:11px;color:#374151;text-align:right">REFERENCE</th>
            </tr></thead>
            <tbody><asp:Literal ID="litMovementRows" runat="server" /></tbody>
        </table>
    </div>
</asp:Content>
