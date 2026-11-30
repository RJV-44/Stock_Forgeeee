<%@ Page Title="Stock Movement History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockMovementHistory.aspx.cs" Inherits="Stock_Forgeeee.Inventory.StockMovementHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex;justify-content:space-between;align-items:flex-start;margin-bottom:20px;flex-wrap:wrap;gap:12px">
        <div>
            <h1 style="font-size:24px;font-weight:700;color:#111827;margin:0 0 4px">Stock Movement History</h1>
            <div style="font-size:13.5px;color:#6B7280">Live inventory ledger for purchases, sales, reservations, returns, damage, adjustments, and voids/corrections.</div>
        </div>
        <div style="display:flex;gap:10px;align-items:center">
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CausesValidation="false"
                style="padding:8px 16px;background:#fff;border:1px solid #D1D5DB;color:#374151;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer" />
            <a href="<%= ResolveUrl("~/Inventory/StockOverview.aspx") %>" style="padding:8px 16px;background:#fff;border:1px solid #D1D5DB;color:#374151;border-radius:6px;text-decoration:none;font-size:13px;font-weight:500">Stock Overview</a>
            <a href="<%= ResolveUrl("~/Inventory/StockAdjustment.aspx") %>" style="padding:8px 18px;background:#006C44;color:#fff;border-radius:6px;text-decoration:none;font-size:13px;font-weight:600">Adjust Stock</a>
        </div>
    </div>

    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background:#FEE2E2;border:1px solid #FCA5A5;color:#991B1B;padding:12px 16px;border-radius:6px;margin-bottom:16px;font-size:13px">
        <asp:Label ID="lblAlertMessage" runat="server" />
    </asp:Panel>

    <!-- Summary Strip -->
    <div style="display:grid;grid-template-columns:repeat(4,1fr);gap:14px;margin-bottom:16px">
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 18px">
            <div style="font-size:10.5px;font-weight:700;color:#6B7280">MATCHING MOVEMENTS</div>
            <div style="font-size:20px;font-weight:700;color:#111827;margin-top:4px"><asp:Literal ID="litTotalMovements" runat="server" /></div>
        </div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 18px">
            <div style="font-size:10.5px;font-weight:700;color:#6B7280">PHYSICAL STOCK IN</div>
            <div style="font-size:20px;font-weight:700;color:#15803D;margin-top:4px"><asp:Literal ID="litStockIn" runat="server" /></div>
        </div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 18px">
            <div style="font-size:10.5px;font-weight:700;color:#6B7280">PHYSICAL STOCK OUT</div>
            <div style="font-size:20px;font-weight:700;color:#DC2626;margin-top:4px"><asp:Literal ID="litStockOut" runat="server" /></div>
        </div>
        <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 18px">
            <div style="font-size:10.5px;font-weight:700;color:#6B7280">VOIDED ADJUSTMENTS</div>
            <div style="font-size:20px;font-weight:700;color:#6B7280;margin-top:4px"><asp:Literal ID="litVoidedCount" runat="server" /></div>
        </div>
    </div>

    <!-- Void Adjustment Confirmation Panel -->
    <asp:Panel ID="pnlVoidBox" runat="server" Visible="false" style="background:#FFFBEB;border:1px solid #FCD34D;border-radius:8px;padding:16px 20px;margin-bottom:16px">
        <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:10px">
            <div style="font-size:14px;font-weight:700;color:#92400E">
                <i class="bi bi-exclamation-circle"></i> Void Adjustment #<asp:Literal ID="litVoidTxId" runat="server" />
            </div>
            <span style="font-size:12px;color:#78350F"><asp:Literal ID="litVoidSummary" runat="server" /></span>
        </div>
        <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap">
            <asp:HiddenField ID="hfVoidTxId" runat="server" />
            <asp:TextBox ID="txtVoidReason" runat="server" placeholder="Enter mandatory reason to void this stock adjustment..."
                style="flex:1;min-width:260px;height:36px;padding:6px 12px;border:1px solid #F59E0B;border-radius:6px;font-size:13px;background:#fff" />
            <asp:Button ID="btnConfirmVoid" runat="server" Text="Confirm Void" OnClick="btnConfirmVoid_Click"
                style="height:36px;padding:0 16px;background:#DC2626;color:#fff;border:none;border-radius:6px;font-size:13px;font-weight:600;cursor:pointer" />
            <asp:Button ID="btnCancelVoid" runat="server" Text="Cancel" OnClick="btnCancelVoid_Click" CausesValidation="false"
                style="height:36px;padding:0 14px;background:#fff;color:#374151;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;cursor:pointer" />
        </div>
    </asp:Panel>

    <!-- Filter Bar -->
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;padding:14px 16px;margin-bottom:16px">
        <div style="display:grid;grid-template-columns:1.5fr 1fr 1fr 1fr;gap:10px;margin-bottom:10px">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search SKU, product, ref #, notes..."
                style="height:36px;padding:6px 12px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px" />
            <asp:DropDownList ID="ddlProduct" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height:36px;padding:6px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff" />
            <asp:DropDownList ID="ddlMovementType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height:36px;padding:6px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff">
                <asp:ListItem Value="">All Movement Types</asp:ListItem>
                <asp:ListItem Value="OPENING STOCK">OPENING STOCK</asp:ListItem>
                <asp:ListItem Value="PURCHASE RECV">PURCHASE RECV</asp:ListItem>
                <asp:ListItem Value="SALE">SALE</asp:ListItem>
                <asp:ListItem Value="RETURN">RETURN</asp:ListItem>
                <asp:ListItem Value="RESERVE">RESERVE</asp:ListItem>
                <asp:ListItem Value="RELEASE">RELEASE</asp:ListItem>
                <asp:ListItem Value="DAMAGED">DAMAGED</asp:ListItem>
                <asp:ListItem Value="ADJUSTMENT">ADJUSTMENT</asp:ListItem>
                <asp:ListItem Value="ADJUSTMENT CORR">ADJUSTMENT CORR</asp:ListItem>
                <asp:ListItem Value="ADJUSTMENT VOID">ADJUSTMENT VOID</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="ddlUser" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged"
                style="height:36px;padding:6px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:13px;background:#fff" />
        </div>
        <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap">
            <div style="display:flex;align-items:center;gap:6px;font-size:12px;color:#4B5563">
                <span>From:</span>
                <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" style="height:34px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:12.5px" />
            </div>
            <div style="display:flex;align-items:center;gap:6px;font-size:12px;color:#4B5563">
                <span>To:</span>
                <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" style="height:34px;padding:4px 10px;border:1px solid #D1D5DB;border-radius:6px;font-size:12.5px" />
            </div>
            <asp:Button ID="btnApplyFilters" runat="server" Text="Apply Filters" OnClick="btnApplyFilters_Click"
                style="height:34px;padding:0 16px;background:#006C44;color:#fff;border:none;border-radius:6px;font-size:12.5px;font-weight:600;cursor:pointer" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Reset Filters" OnClick="btnClearFilters_Click" CausesValidation="false"
                style="height:34px;padding:0 14px;background:#fff;color:#374151;border:1px solid #D1D5DB;border-radius:6px;font-size:12.5px;cursor:pointer" />
        </div>
    </div>

    <!-- Table -->
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:8px;overflow:hidden;margin-bottom:14px">
        <div style="overflow-x:auto">
            <table style="width:100%;border-collapse:collapse;font-size:12.5px;text-align:left">
                <thead>
                    <tr style="background:#FAFAFA;border-bottom:1px solid #E5E7EB">
                        <th style="padding:12px 16px;font-size:11px;color:#374151">TX # / DATE</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151">PRODUCT</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151">MOVEMENT</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151">REASON / NOTES</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151">USER</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151;text-align:right">QTY</th>
                        <th style="padding:12px 14px;font-size:11px;color:#374151;text-align:right">REFERENCE</th>
                        <th style="padding:12px 16px;font-size:11px;color:#374151;text-align:right">ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptMovements" runat="server" OnItemCommand="rptMovements_ItemCommand">
                        <ItemTemplate>
                            <tr style="border-bottom:1px solid #F3F4F6;<%# Convert.ToBoolean(Eval("IsVoided")) ? "opacity:0.65;background:#FAFAFA;" : "" %>">
                                <td style="padding:12px 16px;white-space:nowrap">
                                    <div style="font-weight:700;color:#111827">#<%# Eval("TransactionId") %></div>
                                    <div style="font-size:11px;color:#6B7280"><%# ((DateTime)Eval("CreatedAt")).ToString("dd MMM yyyy hh:mm tt") %></div>
                                </td>
                                <td style="padding:12px 14px;font-weight:600;color:#111827">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %>
                                    <div style="font-size:11px;color:#6B7280;font-weight:400;font-family:monospace">SKU: <%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %></div>
                                </td>
                                <td style="padding:12px 14px">
                                    <span style='display:inline-block;padding:2px 8px;border-radius:4px;font-size:11px;font-weight:600;<%# GetMovementBadgeStyle(Container.DataItem) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("TransactionType"))) %>
                                    </span>
                                    <%# Convert.ToBoolean(Eval("IsVoided")) ? "<span style=\"display:inline-block;margin-left:4px;padding:2px 6px;border-radius:4px;font-size:10px;font-weight:700;background:#FEE2E2;color:#991B1B\">VOIDED</span>" : "" %>
                                </td>
                                <td style="padding:12px 14px;color:#4B5563"><%# Server.HtmlEncode(Convert.ToString(Eval("Notes")) ?? "-") %></td>
                                <td style="padding:12px 14px;color:#374151"><%# Server.HtmlEncode(Convert.ToString(Eval("CreatedByName")) ?? "System") %></td>
                                <td style='padding:12px 14px;text-align:right;font-weight:700;color:<%# GetQuantityColor(Container.DataItem) %>'>
                                    <%# FormatSignedQuantity(Container.DataItem) %>
                                </td>
                                <td style="padding:12px 14px;text-align:right;color:#6B7280;font-family:monospace">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("ReferenceNumber")) ?? "-") %>
                                </td>
                                <td style="padding:12px 16px;text-align:right;white-space:nowrap">
                                    <asp:PlaceHolder ID="phActions" runat="server" Visible='<%# CanModifyAdjustment(Container.DataItem) %>'>
                                        <a href='<%# ResolveUrl("~/Inventory/StockAdjustment.aspx?correctTxId=" + Eval("TransactionId")) %>'
                                           style="color:#006C44;font-weight:600;text-decoration:none;margin-right:10px">Correct</a>
                                        <asp:LinkButton ID="btnVoid" runat="server" CommandName="StartVoid" CommandArgument='<%# Eval("TransactionId") %>'
                                            CausesValidation="false" style="color:#DC2626;font-weight:600;text-decoration:none">Void</asp:LinkButton>
                                    </asp:PlaceHolder>
                                    <asp:PlaceHolder ID="phNoActions" runat="server" Visible='<%# !CanModifyAdjustment(Container.DataItem) %>'>
                                        <span style="color:#9CA3AF;font-size:11px">-</span>
                                    </asp:PlaceHolder>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoMovements" runat="server" Visible="false" style="padding:28px;text-align:center;color:#6B7280;font-size:13px">
                No stock movements match your filter criteria.
            </asp:Panel>
        </div>
    </div>

    <!-- Pagination -->
    <div style="display:flex;justify-content:space-between;align-items:center;padding:4px;font-size:13px;color:#6B7280">
        <div>Showing <%= StartRowIndex %>-<%= EndRowIndex %> of <%= TotalMovementsCount %> movements</div>
        <div style="display:flex;align-items:center;gap:4px">
            <asp:LinkButton ID="btnPrevPage" runat="server" OnClick="btnPrevPage_Click" CausesValidation="false"
                style="padding:6px 12px;color:#374151;text-decoration:none;font-size:13px;border:1px solid #E5E7EB;border-radius:4px;background:#fff">Previous</asp:LinkButton>
            <asp:Repeater ID="rptPageNumbers" runat="server" OnItemCommand="rptPageNumbers_ItemCommand">
                <ItemTemplate>
                    <asp:LinkButton ID="btnPage" runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>' CausesValidation="false"
                        style='width:32px;height:32px;display:inline-flex;align-items:center;justify-content:center;border-radius:4px;font-size:13px;text-decoration:none;<%# Convert.ToInt32(Container.DataItem) == CurrentPage ? "background:#006C44;color:#fff;font-weight:600;" : "color:#374151;border:1px solid #E5E7EB;background:#fff;" %>'>
                        <%# Container.DataItem %>
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:Repeater>
            <asp:LinkButton ID="btnNextPage" runat="server" OnClick="btnNextPage_Click" CausesValidation="false"
                style="padding:6px 12px;color:#374151;text-decoration:none;font-size:13px;border:1px solid #E5E7EB;border-radius:4px;background:#fff">Next</asp:LinkButton>
        </div>
    </div>
</asp:Content>
