<%@ Page Title="Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="Stock_Forgeeee.Settings.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <div style="display: flex; align-items: center; gap: 6px; font-size: 12px; color: #6B7280; margin-bottom: 12px;">
        <a href="<%= ResolveUrl("~/Dashboard.aspx") %>" style="color: #6B7280; text-decoration: none;">Dashboard</a>
        <i class="bi bi-chevron-right" style="font-size: 10px; color: #9CA3AF;"></i>
        <span style="color: #111827; font-weight: 500;">Settings</span>
    </div>

    <!-- Page Header -->
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; flex-wrap: wrap; gap: 12px;">
        <div>
            <h1 style="font-size: 24px; font-weight: 700; color: #111827; margin: 0 0 4px 0;">Settings</h1>
            <div style="font-size: 13px; color: #6B7280;">Manage business identity, GST details, currency, and default invoice tax rates.</div>
        </div>
        <div>
            <asp:Button ID="btnSaveSettings" runat="server" Text="Save Settings" OnClick="btnSaveSettings_Click"
                style="padding: 8px 22px; background: #006C44; color: #FFFFFF; font-size: 13px; font-weight: 600; border-radius: 6px; border: none; cursor: pointer;" />
        </div>
    </div>

    <!-- Alert Feedback -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="background: #FEE2E2; border: 1px solid #FCA5A5; color: #991B1B; padding: 12px 16px; border-radius: 6px; margin-bottom: 20px; font-size: 13px;">
        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Card 1: Business Profile -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; margin-bottom: 20px; padding: 24px;">
        <div style="font-size: 15px; font-weight: 700; color: #111827; margin-bottom: 18px; display: flex; align-items: center; gap: 8px;">
            <i class="bi bi-shop" style="color: #006C44;"></i> Business Profile &amp; Contact
        </div>

        <div style="margin-bottom: 16px;">
            <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Business Name <span style="color:#DC2626;">*</span></label>
            <asp:TextBox ID="txtBusinessName" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
        </div>

        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 16px;">
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Business Phone <span style="color:#DC2626;">*</span></label>
                <asp:TextBox ID="txtBusinessPhone" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
            </div>
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Business Email <span style="color:#DC2626;">*</span></label>
                <asp:TextBox ID="txtBusinessEmail" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
            </div>
        </div>

        <div style="margin-bottom: 16px;">
            <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Street Address</label>
            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" style="width: 100%; padding: 8px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
        </div>

        <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 20px;">
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">City</label>
                <asp:TextBox ID="txtCity" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
            </div>
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">State</label>
                <asp:TextBox ID="txtState" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
            </div>
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Postal Code</label>
                <asp:TextBox ID="txtPostalCode" runat="server" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
            </div>
        </div>
    </div>

    <!-- Card 2: GST & Tax Configuration -->
    <div style="background: #FFFFFF; border: 1px solid #E5E7EB; border-radius: 8px; margin-bottom: 30px; padding: 24px;">
        <div style="font-size: 15px; font-weight: 700; color: #111827; margin-bottom: 18px; display: flex; align-items: center; gap: 8px;">
            <i class="bi bi-percent" style="color: #006C44;"></i> Tax &amp; Localization
        </div>

        <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 20px;">
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">GSTIN / Tax ID</label>
                <asp:TextBox ID="txtGstin" runat="server" placeholder="24ABCDE1234F1Z5" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
                <div style="font-size: 11px; color: #6B7280; margin-top: 4px;">Appears on printed Tax Invoices and Purchase Orders.</div>
            </div>
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Currency Symbol</label>
                <asp:TextBox ID="txtCurrencySymbol" runat="server" Text="₹" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
                <div style="font-size: 11px; color: #6B7280; margin-top: 4px;">Used for all money displays and reports.</div>
            </div>
            <div>
                <label style="display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px;">Default GST Tax Rate (%)</label>
                <asp:TextBox ID="txtDefaultTaxRate" runat="server" Text="18.00" style="width: 100%; height: 38px; padding: 6px 12px; border: 1px solid #D1D5DB; border-radius: 6px; font-size: 13px; color: #111827; box-sizing: border-box;"></asp:TextBox>
                <div style="font-size: 11px; color: #6B7280; margin-top: 4px;">Applied to newly added sales and purchase line items.</div>
            </div>
        </div>
    </div>
</asp:Content>
