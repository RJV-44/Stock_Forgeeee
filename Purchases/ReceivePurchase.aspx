<%@ Page Title="Receive Purchase" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReceivePurchase.aspx.cs" Inherits="Stock_Forgeeee.Purchases.ReceivePurchase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1280px; margin: 0 auto;">
        <div class="sf-breadcrumb" style="display: flex; align-items: center; gap: 6px; font-size: 12px; margin-bottom: 12px;">
            <a href="<%= ResolveUrl("~/Purchases/MyPurchase.aspx") %>" style="color: #6B7280; text-decoration: none;">Purchases</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <a href="<%= BackToPoUrl %>" style="color: #6B7280; text-decoration: none;"><asp:Literal ID="litBreadcrumbPo" runat="server" /></a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 600;">Receive Purchase</span>
        </div>

        <div class="sf-page-header" style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px;">
            <div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <h1 class="sf-page-title" style="font-size: 24px; font-weight: 700; color: #111827; margin: 0;">Receive Purchase</h1>
                    <span style="display: inline-block; padding: 2px 10px; background: #FEF3C7; border-radius: 9999px; font-size: 12px; font-weight: 600; color: #B45309;">
                        <asp:Literal ID="litPoStatus" runat="server" />
                    </span>
                </div>
                <div style="font-size: 13px; color: #6B7280; margin-top: 4px;">Record accepted (Good), Damaged, and Rejected quantities separately per line item.</div>
            </div>
            <div class="sf-header-actions">
                <a href="<%= BackToPoUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 14px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                    <i class="bi bi-arrow-left" style="font-size: 12px;"></i> Back to Purchase Order
                </a>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 20px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlReceiveBody" runat="server">
            <!-- Summary Info Strip -->
            <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 18px 24px; margin-bottom: 24px;">
                <div style="display: grid; grid-template-columns: 1fr 1.6fr 1fr 1fr; gap: 20px;">
                    <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Purchase Order</div><div style="font-size: 14px; font-weight: 700; margin-top: 4px; color: #006C44;"><asp:Literal ID="litPoNumber" runat="server" /></div></div>
                    <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Supplier</div><div style="font-size: 14px; font-weight: 700; margin-top: 4px;"><asp:Literal ID="litSupplierName" runat="server" /></div></div>
                    <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Order Date</div><div style="font-size: 14px; font-weight: 600; margin-top: 4px;"><asp:Literal ID="litOrderDate" runat="server" /></div></div>
                    <div><div style="font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase;">Expected Delivery</div><div style="font-size: 14px; font-weight: 600; margin-top: 4px;"><asp:Literal ID="litExpectedDelivery" runat="server" /></div></div>
                </div>
            </div>

            <!-- Main 2-Column Section -->
            <div style="display: grid; grid-template-columns: 2.5fr 1fr; gap: 20px; margin-bottom: 24px; align-items: start;">
                <!-- Left Table -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden;">
                    <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; font-size: 15px; font-weight: 700; color: #111827;">Items to Receive</div>
                    <div style="overflow-x: auto;">
                        <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 12.5px;">
                            <thead>
                                <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; color: #6B7280; font-size: 10.5px; font-weight: 600; text-transform: uppercase;">
                                    <th style="padding: 12px 16px;">Product</th>
                                    <th style="padding: 12px 10px; text-align: center;">Ordered</th>
                                    <th style="padding: 12px 10px; text-align: center;">Rcvd / Rej</th>
                                    <th style="padding: 12px 10px; text-align: center;">Open</th>
                                    <th style="padding: 12px 10px; text-align: center; color: #15803D;">Good Now</th>
                                    <th style="padding: 12px 10px; text-align: center; color: #B45309;">Damaged</th>
                                    <th style="padding: 12px 10px; text-align: center; color: #DC2626;">Rejected</th>
                                    <th style="padding: 12px 16px;">Rejection / Damage Reason</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptReceiveItems" runat="server">
                                    <ItemTemplate>
                                        <tr style="border-bottom: 1px solid #F3F4F6;">
                                            <td style="padding: 14px 16px;">
                                                <asp:HiddenField ID="hfPurchaseItemId" runat="server" Value='<%# Eval("PurchaseItemId") %>' />
                                                <asp:HiddenField ID="hfProductId" runat="server" Value='<%# Eval("ProductId") %>' />
                                                <div style="font-weight: 600; color: #111827;"><%# Server.HtmlEncode(Convert.ToString(Eval("ProductName"))) %></div>
                                                <div style="font-size: 11px; color: #6B7280; font-family: monospace;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sku"))) %> • <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %></div>
                                            </td>
                                            <td style="padding: 14px 10px; text-align: center; font-weight: 600;"><%# Eval("Quantity") %></td>
                                            <td style="padding: 14px 10px; text-align: center; color: #6B7280;">
                                                <%# Eval("ReceivedQuantity") %> / <span style="color:#DC2626"><%# Eval("RejectedQuantity") %></span>
                                            </td>
                                            <td style="padding: 14px 10px; text-align: center; font-weight: 700; color: #15803D;"><%# Eval("RemainingQuantity") %></td>
                                            <td style="padding: 14px 10px; text-align: center;">
                                                <asp:TextBox ID="txtGoodQty" runat="server" Text='<%# Eval("RemainingQuantity") %>' Enabled='<%# Convert.ToInt32(Eval("RemainingQuantity")) > 0 %>'
                                                    CssClass="recv-good" onchange="recalcReceivingSummary()" onkeyup="recalcReceivingSummary()"
                                                    style="width: 58px; height: 32px; text-align: center; border: 1px solid #BBF7D0; border-radius: 6px; font-weight: 600;" />
                                            </td>
                                            <td style="padding: 14px 10px; text-align: center;">
                                                <asp:TextBox ID="txtDamagedQty" runat="server" Text="0" Enabled='<%# Convert.ToInt32(Eval("RemainingQuantity")) > 0 %>'
                                                    CssClass="recv-damaged" onchange="recalcReceivingSummary()" onkeyup="recalcReceivingSummary()"
                                                    style="width: 58px; height: 32px; text-align: center; border: 1px solid #FDE68A; border-radius: 6px; font-weight: 600;" />
                                            </td>
                                            <td style="padding: 14px 10px; text-align: center;">
                                                <asp:TextBox ID="txtRejectedQty" runat="server" Text="0" Enabled='<%# Convert.ToInt32(Eval("RemainingQuantity")) > 0 %>'
                                                    CssClass="recv-rejected" onchange="recalcReceivingSummary()" onkeyup="recalcReceivingSummary()"
                                                    style="width: 58px; height: 32px; text-align: center; border: 1px solid #FCA5A5; border-radius: 6px; font-weight: 600;" />
                                            </td>
                                            <td style="padding: 14px 16px;">
                                                <asp:TextBox ID="txtRejectionReason" runat="server" placeholder="Reason if rejected/damaged" Enabled='<%# Convert.ToInt32(Eval("RemainingQuantity")) > 0 %>'
                                                    style="width: 100%; min-width: 150px; height: 32px; padding: 4px 8px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 12px; box-sizing: border-box;" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Right Card: Receiving Summary -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                    <div style="font-size: 14px; font-weight: 700; color: #111827; margin-bottom: 16px;">Receiving Summary</div>
                    <div style="display: flex; justify-content: space-between; padding-bottom: 8px; font-size: 13px; color: #4B5563;">
                        <span>Total Ordered</span>
                        <strong><asp:Literal ID="litTotalOrdered" runat="server" /></strong>
                    </div>
                    <div style="display: flex; justify-content: space-between; padding-bottom: 8px; font-size: 13px; color: #4B5563;">
                        <span>Previously Accepted</span>
                        <strong><asp:Literal ID="litPrevReceived" runat="server" /></strong>
                    </div>
                    <div style="display: flex; justify-content: space-between; padding-bottom: 12px; font-size: 13px; color: #DC2626; border-bottom: 1px solid #E5E7EB;">
                        <span>Previously Rejected</span>
                        <strong><asp:Literal ID="litPrevRejected" runat="server" /></strong>
                    </div>
                    <div style="padding-top: 12px; display: flex; flex-direction: column; gap: 8px;">
                        <div style="display: flex; justify-content: space-between; font-size: 13px; color: #15803D;">
                            <span>Good Qty (Added to Stock)</span>
                            <strong id="sumGoodQty">0</strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; font-size: 13px; color: #B45309;">
                            <span>Damaged Qty (Excluded)</span>
                            <strong id="sumDamagedQty">0</strong>
                        </div>
                        <div style="display: flex; justify-content: space-between; font-size: 13px; color: #DC2626;">
                            <span>Rejected Qty (Returned)</span>
                            <strong id="sumRejectedQty">0</strong>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Bottom Fields & Submit -->
            <div style="display: grid; grid-template-columns: 2.5fr 1fr; gap: 20px; align-items: center;">
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px;">
                    <div style="display: grid; grid-template-columns: 1fr 1fr 1fr 1.5fr; gap: 14px;">
                        <div>
                            <label style="display: block; font-size: 10.5px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">RECEIVED DATE</label>
                            <asp:TextBox ID="txtReceivedDate" runat="server" TextMode="Date" style="width: 100%; height: 34px; padding: 4px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; box-sizing: border-box;" />
                        </div>
                        <div>
                            <label style="display: block; font-size: 10.5px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">RECEIVED BY</label>
                            <asp:TextBox ID="txtReceivedBy" runat="server" ReadOnly="true" style="width: 100%; height: 34px; padding: 4px 10px; border: 1px solid #E5E7EB; border-radius: 6px; font-size: 13px; background: #F3F4F6; box-sizing: border-box;" />
                        </div>
                        <div>
                            <label style="display: block; font-size: 10.5px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">WAYBILL / REF #</label>
                            <asp:TextBox ID="txtWaybill" runat="server" placeholder="e.g. WB-12345" style="width: 100%; height: 34px; padding: 4px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; box-sizing: border-box;" />
                        </div>
                        <div>
                            <label style="display: block; font-size: 10.5px; font-weight: 600; color: #6B7280; text-transform: uppercase; margin-bottom: 4px;">NOTES</label>
                            <asp:TextBox ID="txtNotes" runat="server" placeholder="Optional inspection notes" style="width: 100%; height: 34px; padding: 4px 10px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; box-sizing: border-box;" />
                        </div>
                    </div>
                </div>

                <div style="display: flex; flex-direction: column; gap: 8px;">
                    <asp:Button ID="btnConfirmReceipt" runat="server" Text="Confirm Receipt" OnClick="btnConfirmReceipt_Click"
                        style="width: 100%; height: 42px; background: #006C44; border: 1px solid #006C44; border-radius: 6px; color: #FFFFFF; font-size: 14px; font-weight: 600; cursor: pointer;" />
                    <a href="<%= BackToPoUrl %>" style="display: flex; align-items: center; justify-content: center; width: 100%; height: 38px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; color: #374151; font-size: 13px; font-weight: 500; text-decoration: none; box-sizing: border-box;">Cancel</a>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        function recalcReceivingSummary() {
            var good = 0, damaged = 0, rejected = 0;
            document.querySelectorAll('.recv-good').forEach(function (el) { good += Math.max(0, parseInt(el.value || '0', 10) || 0); });
            document.querySelectorAll('.recv-damaged').forEach(function (el) { damaged += Math.max(0, parseInt(el.value || '0', 10) || 0); });
            document.querySelectorAll('.recv-rejected').forEach(function (el) { rejected += Math.max(0, parseInt(el.value || '0', 10) || 0); });
            var sg = document.getElementById('sumGoodQty');
            var sd = document.getElementById('sumDamagedQty');
            var sr = document.getElementById('sumRejectedQty');
            if (sg) sg.innerText = good;
            if (sd) sd.innerText = damaged;
            if (sr) sr.innerText = rejected;
        }
        window.addEventListener('DOMContentLoaded', recalcReceivingSummary);
    </script>
</asp:Content>
