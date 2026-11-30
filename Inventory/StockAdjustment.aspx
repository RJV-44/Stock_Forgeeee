<%@ Page Title="Stock Adjustment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockAdjustment.aspx.cs" Inherits="Stock_Forgeeee.Inventory.StockAdjustment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1200px; margin: 0 auto;">
        <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 22px;">
            <div>
                <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0; letter-spacing: -0.02em;">
                    <asp:Literal ID="litPageTitle" runat="server" Text="Stock Adjustment" />
                </h1>
                <div style="font-size: 13.5px; color: #6B7280;">
                    <asp:Literal ID="litPageSubtitle" runat="server" Text="Update inventory quantities and keep every stock change recorded." />
                </div>
            </div>
            <div style="display:flex;gap:8px">
                <a href="<%= ResolveUrl("~/Inventory/StockMovementHistory.aspx") %>" style="display: inline-flex; align-items: center; justify-content: center; padding: 7px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    Movement History
                </a>
                <a href="<%= ResolveUrl("~/Inventory/StockOverview.aspx") %>" style="display: inline-flex; align-items: center; justify-content: center; padding: 7px 18px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    Cancel
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 20px; font-size: 13px; display: flex; align-items: center; gap: 8px;">
            <i class="bi bi-exclamation-triangle-fill"></i>
            <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
        </asp:Panel>

        <asp:Panel ID="pnlCorrectionBanner" runat="server" Visible="false" style="background: #EFF6FF; border: 1px solid #BFDBFE; color: #1E40AF; padding: 12px 16px; border-radius: 6px; margin-bottom: 20px; font-size: 13px;">
            <strong>Correction Mode:</strong> <asp:Literal ID="litCorrectionInfo" runat="server" />
        </asp:Panel>

        <asp:HiddenField ID="hfCorrectTxId" runat="server" />
        <asp:HiddenField ID="hfBaseStock" runat="server" Value="0" />
        <asp:HiddenField ID="hfReservedStock" runat="server" Value="0" />
        <asp:HiddenField ID="hfUnitName" runat="server" Value="Units" />

        <div style="display: grid; grid-template-columns: 1fr 340px; gap: 24px; align-items: start;">
            <!-- Left Column: Form Card -->
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 24px;">
                <!-- Section 1: Product Selection -->
                <div style="margin-bottom: 24px;">
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827; margin-bottom: 12px;">
                        1. Product Selection
                    </div>

                    <div style="display:grid;grid-template-columns:1fr auto;gap:8px;margin-bottom:10px">
                        <asp:TextBox ID="txtProductSearch" runat="server" placeholder="Filter products by name or SKU..." style="height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                        <asp:Button ID="btnSearchProduct" runat="server" Text="Find" OnClick="btnSearchProduct_Click" CausesValidation="false"
                            style="height: 38px; padding: 0 16px; background: #F3F4F6; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 600; color: #374151; cursor: pointer;" />
                    </div>

                    <div style="margin-bottom: 14px;">
                        <asp:DropDownList ID="ddlProduct" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                            style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;" />
                    </div>

                    <!-- Selected Product Card -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 14px 16px; display: flex; align-items: center; justify-content: space-between;">
                        <div style="display: flex; align-items: center; gap: 14px;">
                            <div style="width: 44px; height: 44px; border-radius: 6px; background: #F3F4F6; border: 1px solid #E5E7EB; display: flex; align-items: center; justify-content: center; color: #006C44; font-size: 22px; flex-shrink: 0;">
                                <i class="bi bi-box-seam"></i>
                            </div>
                            <div>
                                <div style="font-size: 14px; font-weight: 700; color: #111827;"><asp:Literal ID="litSelectedProductName" runat="server" /></div>
                                <div style="font-size: 11.5px; color: #6B7280; margin-top: 1px;">SKU: <asp:Literal ID="litSelectedSku" runat="server" /></div>
                                <div style="font-size: 12px; color: #374151; margin-top: 4px;">
                                    <span>On Hand: <strong><asp:Literal ID="litCurrentStock" runat="server" /></strong> <asp:Literal ID="litUnit" runat="server" /></span>
                                    <span style="color: #9CA3AF; margin: 0 6px;">|</span>
                                    <span>Reserved: <strong style="color:#B45309"><asp:Literal ID="litReservedStock" runat="server" /></strong></span>
                                    <span style="color: #9CA3AF; margin: 0 6px;">|</span>
                                    <span>Available: <strong style="color:#15803D"><asp:Literal ID="litAvailableStock" runat="server" /></strong></span>
                                    <span style="color: #9CA3AF; margin: 0 6px;">|</span>
                                    <span>Reorder: <asp:Literal ID="litReorderLevel" runat="server" /></span>
                                </div>
                            </div>
                        </div>
                        <div>
                            <span style='display: inline-flex; align-items: center; gap: 4px; padding: 3px 10px; border-radius: 9999px; font-size: 11px; font-weight: 600; <%= StockBadgeStyle %>'>
                                <asp:Literal ID="litStockStatus" runat="server" />
                            </span>
                        </div>
                    </div>
                </div>

                <!-- Section 2: Adjustment -->
                <div style="margin-bottom: 24px;">
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827; margin-bottom: 12px;">
                        2. Adjustment
                    </div>

                    <div style="display: grid; grid-template-columns: 1.2fr 1fr 1fr; gap: 14px;">
                        <div>
                            <label style="display: block; font-size: 12px; color: #4B5563; margin-bottom: 6px;">Type</label>
                            <asp:DropDownList ID="ddlAdjustmentType" runat="server" onchange="calculateNewStock()" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;">
                                <asp:ListItem Value="Increase" Selected="True">Increase Stock</asp:ListItem>
                                <asp:ListItem Value="Decrease">Decrease Stock</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div>
                            <label style="display: block; font-size: 12px; color: #4B5563; margin-bottom: 6px;">Quantity</label>
                            <asp:TextBox ID="txtQuantity" runat="server" Text="1" onkeyup="calculateNewStock()" onchange="calculateNewStock()" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;"></asp:TextBox>
                        </div>

                        <div>
                            <label style="display: block; font-size: 12px; color: #4B5563; margin-bottom: 6px;">Projected Stock</label>
                            <asp:TextBox ID="txtNewStock" runat="server" ReadOnly="true" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #E5E7EB; border-radius: 6px; font-size: 13px; color: #111827; background: #F9FAFB; box-sizing: border-box;"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <!-- Section 3: Reason & Notes -->
                <div>
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827; margin-bottom: 12px;">
                        3. Reason &amp; Notes
                    </div>

                    <div style="margin-bottom: 16px;">
                        <label style="display: block; font-size: 12px; color: #4B5563; margin-bottom: 6px;">Reason</label>
                        <asp:DropDownList ID="ddlReason" runat="server" onchange="updateSummaryReason()" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box;">
                            <asp:ListItem Value="Inventory Count Sync" Selected="True">Inventory Count Sync</asp:ListItem>
                            <asp:ListItem Value="Purchase Received">Purchase Received</asp:ListItem>
                            <asp:ListItem Value="Customer Return">Customer Return</asp:ListItem>
                            <asp:ListItem Value="Damaged Item">Damaged Item</asp:ListItem>
                            <asp:ListItem Value="Other">Other Adjustment</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div>
                        <label style="display: block; font-size: 12px; color: #4B5563; margin-bottom: 6px;">Notes <asp:Literal ID="litNotesRequiredHint" runat="server" Text="(Recommended; mandatory for corrections)" /></label>
                        <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="4" placeholder="Add adjustment or correction details..." style="width: 100%; padding: 10px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; background: #FFFFFF; box-sizing: border-box; font-family: inherit;"></asp:TextBox>
                    </div>
                </div>
            </div>

            <!-- Right Column: Adjustment Summary Card -->
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                <div style="display: flex; align-items: center; gap: 8px; font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">
                    <i class="bi bi-file-earmark-text" style="color: #006C44; font-size: 16px;"></i>
                    <span>Adjustment Summary</span>
                </div>

                <div style="margin-bottom: 14px;">
                    <div style="font-size: 11px; color: #6B7280; text-transform: uppercase;">Product</div>
                    <div style="font-size: 13.5px; font-weight: 700; color: #111827; margin-top: 2px;"><asp:Literal ID="litSummaryProductName" runat="server" /></div>
                    <div style="font-size: 11px; color: #6B7280;"><asp:Literal ID="litSummarySku" runat="server" /></div>
                </div>

                <div style="border-top: 1px solid #E5E7EB; margin: 12px 0;"></div>

                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; font-size: 13px;">
                    <span style="color: #6B7280;">Base On-Hand Stock</span>
                    <strong style="color: #111827;"><asp:Literal ID="litSummaryCurrentStock" runat="server" /></strong>
                </div>

                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; font-size: 13px;">
                    <span style="color: #6B7280;">Reserved (Minimum Allowed)</span>
                    <strong style="color: #B45309;"><asp:Literal ID="litSummaryReserved" runat="server" /></strong>
                </div>

                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; font-size: 13px;">
                    <span style="color: #6B7280;">Adjustment</span>
                    <span id="summaryAdj" style="font-weight: 700; color: #15803D;">+ 1</span>
                </div>

                <div style="border-top: 1px solid #E5E7EB; margin: 12px 0;"></div>

                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 18px; font-size: 14px;">
                    <span style="font-weight: 700; color: #111827;">Projected Stock</span>
                    <strong id="summaryNewStock" style="font-size: 16px; font-weight: 700; color: #111827;">0</strong>
                </div>

                <div style="background: #F9FAFB; border: 1px dashed #D1D5DB; border-radius: 6px; padding: 12px; margin-bottom: 20px;">
                    <div style="font-size: 11px; color: #6B7280;">Reason:</div>
                    <div id="summaryReasonText" style="font-size: 13px; font-weight: 600; color: #111827; margin-top: 2px;">Inventory Count Sync</div>
                </div>

                <asp:Button ID="btnSaveAdjustment" runat="server" Text="Confirm Adjustment" OnClick="btnSaveAdjustment_Click" style="width: 100%; padding: 10px; background: #006C44; color: #FFFFFF; font-size: 13.5px; font-weight: 600; border-radius: 6px; border: none; cursor: pointer;" />
            </div>
        </div>
    </div>

    <script>
        function calculateNewStock() {
            var typeEl = document.getElementById('<%= ddlAdjustmentType.ClientID %>');
            var qtyInput = document.getElementById('<%= txtQuantity.ClientID %>');
            var baseEl = document.getElementById('<%= hfBaseStock.ClientID %>');
            var unitEl = document.getElementById('<%= hfUnitName.ClientID %>');
            var type = typeEl ? typeEl.value : 'Increase';
            var qty = parseInt(qtyInput ? qtyInput.value : '0', 10) || 0;
            var base = parseInt(baseEl ? baseEl.value : '0', 10) || 0;
            var unit = unitEl ? unitEl.value : 'Units';

            var newStock = type === 'Increase' ? (base + qty) : (base - qty);
            if (newStock < 0) newStock = 0;

            var newStockTxt = document.getElementById('<%= txtNewStock.ClientID %>');
            if (newStockTxt) {
                newStockTxt.value = newStock + ' ' + unit;
            }

            var sumAdj = document.getElementById('summaryAdj');
            if (sumAdj) {
                if (type === 'Increase') {
                    sumAdj.innerText = '+ ' + qty;
                    sumAdj.style.color = '#15803D';
                } else {
                    sumAdj.innerText = '- ' + qty;
                    sumAdj.style.color = '#DC2626';
                }
            }

            var sumNew = document.getElementById('summaryNewStock');
            if (sumNew) {
                sumNew.innerText = newStock;
            }
        }

        function updateSummaryReason() {
            var rEl = document.getElementById('<%= ddlReason.ClientID %>');
            var txt = document.getElementById('summaryReasonText');
            if (rEl && txt) {
                txt.innerText = rEl.value;
            }
        }

        window.addEventListener('DOMContentLoaded', function () {
            calculateNewStock();
            updateSummaryReason();
        });
    </script>
</asp:Content>
