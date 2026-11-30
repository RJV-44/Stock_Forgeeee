<%@ Page Title="Customer Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerDetails.aspx.cs" Inherits="Stock_Forgeeee.Customers.CustomerDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1360px; margin: 0 auto;">
        <!-- Breadcrumb -->
        <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
            <a href="<%= ResolveUrl("~/Customers/CustomerList.aspx") %>" style="color: #6B7280; text-decoration: none;">Customers</a>
            <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
            <span style="color: #111827; font-weight: 600;">
                <asp:Literal ID="litBreadcrumbName" runat="server" Text="Customer Details" />
            </span>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 16px; font-size: 13px;">
            <asp:Label ID="lblAlertMessage" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlCustomerBody" runat="server">
            <!-- Page Header -->
            <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 16px; flex-wrap: wrap; gap: 12px;">
                <div>
                    <div style="display: flex; align-items: center; gap: 12px;">
                        <h1 style="font-size: 26px; font-weight: 700; color: #111827; margin: 0; letter-spacing: -0.02em;">
                            <asp:Literal ID="litCustomerName" runat="server" />
                        </h1>
                        <asp:Literal ID="litStatusBadge" runat="server" />
                    </div>
                    <div style="font-size: 13.5px; color: #6B7280; margin-top: 4px;">
                        Code: <asp:Literal ID="litCustomerCode" runat="server" /> • Customer information and sales activity
                    </div>
                </div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <a href="<%= EditCustomerUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 16px; background: #FFFFFF; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; font-weight: 500; color: #374151; text-decoration: none;">
                        <i class="bi bi-pencil" style="font-size: 12px;"></i>
                        <span>Edit</span>
                    </a>
                    <a href="<%= NewSaleUrl %>" style="display: inline-flex; align-items: center; gap: 6px; padding: 7px 18px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; text-decoration: none;">
                        <i class="bi bi-plus-lg" style="font-size: 12px; font-weight: 700;"></i>
                        <span>New Sale</span>
                    </a>
                    <asp:LinkButton ID="btnToggleStatus" runat="server" OnClick="btnToggleStatus_Click" CausesValidation="false"
                        style="padding: 7px 14px; border-radius: 6px; font-size: 13px; font-weight: 500; text-decoration: none; border: 1px solid #D1D5DB; background: #FFFFFF; color: #374151;">
                    </asp:LinkButton>
                </div>
            </div>

            <!-- Sub-details Strip -->
            <div style="display: flex; align-items: center; gap: 24px; font-size: 13px; color: #4B5563; padding-bottom: 20px; margin-bottom: 24px; border-bottom: 1px solid #E5E7EB; flex-wrap: wrap;">
                <div><strong style="color: #111827; font-weight: 600;">Customer:</strong> <asp:Literal ID="litSubCustomer" runat="server" /></div>
                <div><strong style="color: #111827; font-weight: 600;">Customer Type:</strong> <asp:Literal ID="litSubType" runat="server" /></div>
                <div><strong style="color: #111827; font-weight: 600;">Phone:</strong> <asp:Literal ID="litSubPhone" runat="server" /></div>
                <div><strong style="color: #111827; font-weight: 600;">Email:</strong> <asp:Literal ID="litSubEmail" runat="server" /></div>
            </div>

            <!-- 2 Column Layout -->
            <div style="display: grid; grid-template-columns: 320px 1fr; gap: 24px; align-items: start;">
                <!-- Left Column -->
                <div style="display: flex; flex-direction: column; gap: 16px;">
                    <!-- Metric Card 1: Total Sales -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px; display: flex; justify-content: space-between; align-items: center;">
                        <div>
                            <div style="font-size: 12px; font-weight: 500; color: #6B7280;">Total Sales</div>
                            <div style="font-size: 22px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2;">
                                <asp:Literal ID="litTotalSalesCount" runat="server" Text="0" />
                            </div>
                        </div>
                        <div style="width: 38px; height: 38px; border-radius: 8px; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                            <i class="bi bi-receipt" style="color: #15803D; font-size: 18px;"></i>
                        </div>
                    </div>

                    <!-- Metric Card 2: Total Spent -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px; display: flex; justify-content: space-between; align-items: center;">
                        <div>
                            <div style="font-size: 12px; font-weight: 500; color: #6B7280;">Total Spent</div>
                            <div style="font-size: 20px; font-weight: 700; color: #111827; margin-top: 4px; line-height: 1.2; font-variant-numeric: tabular-nums;">
                                <asp:Literal ID="litTotalSpent" runat="server" Text="₹0.00" />
                            </div>
                        </div>
                        <div style="width: 38px; height: 38px; border-radius: 8px; background: #EAF8EF; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                            <i class="bi bi-wallet2" style="color: #15803D; font-size: 18px;"></i>
                        </div>
                    </div>

                    <!-- Metric Card 3: Outstanding -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 16px 20px; display: flex; justify-content: space-between; align-items: center;">
                        <div>
                            <div style="font-size: 12px; font-weight: 500; color: #6B7280;">Outstanding</div>
                            <div style="font-size: 20px; font-weight: 700; color: #DC2626; margin-top: 4px; line-height: 1.2; font-variant-numeric: tabular-nums;">
                                <asp:Literal ID="litOutstanding" runat="server" Text="₹0.00" />
                            </div>
                        </div>
                        <div style="width: 38px; height: 38px; border-radius: 8px; background: #FEE2E2; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                            <i class="bi bi-credit-card-2-front" style="color: #DC2626; font-size: 18px;"></i>
                        </div>
                    </div>

                    <!-- Information Card -->
                    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; padding: 20px;">
                        <div style="font-size: 14.5px; font-weight: 700; color: #111827; margin-bottom: 16px;">
                            Information
                        </div>

                        <!-- Contact Details -->
                        <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 12px;">
                            CONTACT DETAILS
                        </div>
                        <div style="display: flex; flex-direction: column; gap: 10px; font-size: 13px; color: #374151; margin-bottom: 16px;">
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <i class="bi bi-telephone" style="color: #6B7280; font-size: 14px;"></i>
                                <span><asp:Literal ID="litInfoPhone" runat="server" /></span>
                            </div>
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <i class="bi bi-envelope" style="color: #6B7280; font-size: 14px;"></i>
                                <span><asp:Literal ID="litInfoEmail" runat="server" /></span>
                            </div>
                        </div>

                        <div style="border-top: 1px solid #E5E7EB; margin: 16px 0;"></div>

                        <!-- Business Info -->
                        <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 12px;">
                            BUSINESS INFO
                        </div>
                        <div style="display: flex; flex-direction: column; gap: 10px; font-size: 13px; color: #374151; margin-bottom: 16px;">
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <i class="bi bi-building" style="color: #6B7280; font-size: 14px;"></i>
                                <span><asp:Literal ID="litInfoCompany" runat="server" /></span>
                            </div>
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <i class="bi bi-card-text" style="color: #6B7280; font-size: 14px;"></i>
                                <span>GSTIN: <asp:Literal ID="litInfoGstin" runat="server" /></span>
                            </div>
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <i class="bi bi-clock" style="color: #6B7280; font-size: 14px;"></i>
                                <span>Terms: <asp:Literal ID="litInfoPaymentTerms" runat="server" /></span>
                            </div>
                        </div>

                        <div style="border-top: 1px solid #E5E7EB; margin: 16px 0;"></div>

                        <!-- Address -->
                        <div style="font-size: 11px; font-weight: 700; color: #6B7280; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 12px;">
                            ADDRESS
                        </div>
                        <div style="display: flex; align-items: flex-start; gap: 10px; font-size: 13px; color: #374151; line-height: 1.5;">
                            <i class="bi bi-geo-alt" style="color: #6B7280; font-size: 15px; margin-top: 2px;"></i>
                            <span><asp:Literal ID="litInfoAddress" runat="server" /></span>
                        </div>
                    </div>
                </div>

                <!-- Right Column: Recent Sales -->
                <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,0.02);">
                    <div style="padding: 16px 20px; border-bottom: 1px solid #E5E7EB; display: flex; justify-content: space-between; align-items: center;">
                        <div style="font-size: 15px; font-weight: 700; color: #111827;">Sales History</div>
                        <a href="<%= ViewAllSalesUrl %>" style="color: #006C44; font-size: 13px; font-weight: 600; text-decoration: none;">
                            View All <i class="bi bi-arrow-right"></i>
                        </a>
                    </div>

                    <div style="overflow-x: auto;">
                        <table style="width: 100%; border-collapse: collapse; text-align: left; font-size: 13px;">
                            <thead>
                                <tr style="background: #FAFAFA; border-bottom: 1px solid #E5E7EB; font-size: 11px; font-weight: 600; color: #6B7280; text-transform: uppercase; letter-spacing: 0.4px;">
                                    <th style="padding: 12px 20px;">INVOICE</th>
                                    <th style="padding: 12px 16px;">DATE</th>
                                    <th style="padding: 12px 16px; text-align: right;">TOTAL</th>
                                    <th style="padding: 12px 16px; text-align: center;">PAYMENT</th>
                                    <th style="padding: 12px 20px; text-align: right;">STATUS</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptRecentSales" runat="server">
                                    <ItemTemplate>
                                        <tr style="border-bottom: 1px solid #F3F4F6; transition: background 0.15s ease;">
                                            <td style="padding: 14px 20px;">
                                                <a href='<%# ResolveUrl("~/Sales/SaleDetails.aspx?id=" + Eval("SaleId")) %>' style="color: #006C44; font-weight: 600; text-decoration: none;">
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("InvoiceNumber"))) %>
                                                </a>
                                            </td>
                                            <td style="padding: 14px 16px; color: #4B5563;">
                                                <%# FormatDate(Eval("SaleDate")) %>
                                            </td>
                                            <td style="padding: 14px 16px; text-align: right; font-weight: 600; color: #111827; font-variant-numeric: tabular-nums;">
                                                <%# FormatMoney(Eval("TotalAmount")) %>
                                            </td>
                                            <td style="padding: 14px 16px; text-align: center;">
                                                <span style='<%# "display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600;" + GetPaymentBadgeStyle(Convert.ToString(Eval("PaymentStatus"))) %>'>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("PaymentStatus"))) %>
                                                </span>
                                            </td>
                                            <td style="padding: 14px 20px; text-align: right; color: #4B5563;">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("OrderStatus"))) %>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>

                    <asp:Panel ID="pnlNoSales" runat="server" Visible="false" style="padding: 36px 20px; text-align: center; color: #6B7280;">
                        <i class="bi bi-receipt" style="font-size: 28px; color: #9CA3AF;"></i>
                        <div style="font-size: 13.5px; font-weight: 600; color: #111827; margin-top: 6px;">No sales found for this customer</div>
                        <div style="font-size: 12.5px; margin-top: 2px;">Create a new sale order using the button above.</div>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
