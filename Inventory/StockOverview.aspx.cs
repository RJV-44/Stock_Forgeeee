using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockOverview : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litTotalItems;
        protected Literal litReservedUnits;
        protected Literal litAvailableUnits;
        protected Literal litLowStock;
        protected Literal litInventoryValue;
        protected Literal litInventoryRows;
        protected TextBox txtSearch;
        protected DropDownList ddlStockStatus;
        protected Button btnFilter;
        protected Button btnReset;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadInventory();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = string.Empty;
            if (ddlStockStatus != null) ddlStockStatus.SelectedIndex = 0;
            LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                IList<InventoryItem> allItems = new InventoryRepository().GetAll();
                int lowStock = 0;
                int totalReserved = 0;
                int totalAvailable = 0;
                decimal value = 0m;

                foreach (InventoryItem item in allItems)
                {
                    value += item.QuantityInStock * item.CostPrice;
                    totalReserved += item.ReservedQuantity;
                    totalAvailable += Math.Max(0, item.AvailableQuantity);
                    if (item.AvailableQuantity <= item.ReorderLevel) lowStock++;
                }

                string currencySymbol = "₹";
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    currencySymbol = settings.CurrencySymbol;

                litTotalItems.Text = allItems.Count.ToString("N0");
                litReservedUnits.Text = totalReserved.ToString("N0");
                litAvailableUnits.Text = totalAvailable.ToString("N0");
                litLowStock.Text = lowStock.ToString("N0");
                litInventoryValue.Text = currencySymbol + value.ToString("N2", new CultureInfo("en-IN"));

                string search = txtSearch != null ? txtSearch.Text.Trim() : string.Empty;
                string statusFilter = ddlStockStatus != null ? ddlStockStatus.SelectedValue : string.Empty;

                var html = new StringBuilder();
                foreach (InventoryItem item in allItems)
                {
                    if (!string.IsNullOrEmpty(search))
                    {
                        bool match = (item.ProductName ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     (item.Sku ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     (item.CategoryName ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!match) continue;
                    }

                    if (!string.IsNullOrEmpty(statusFilter))
                    {
                        if (statusFilter == "Out" && item.AvailableQuantity > 0) continue;
                        if (statusFilter == "Low" && (item.AvailableQuantity <= 0 || item.AvailableQuantity > item.ReorderLevel)) continue;
                        if (statusFilter == "Healthy" && item.AvailableQuantity <= item.ReorderLevel) continue;
                        if (statusFilter == "Reserved" && item.ReservedQuantity <= 0) continue;
                    }

                    string status;
                    string statusColor;
                    string statusBackground;
                    if (item.AvailableQuantity <= 0)
                    {
                        status = "Out of stock";
                        statusColor = "#DC2626";
                        statusBackground = "#FEE2E2";
                    }
                    else if (item.AvailableQuantity <= item.ReorderLevel)
                    {
                        status = "Low Stock";
                        statusColor = "#B45309";
                        statusBackground = "#FEF3C7";
                    }
                    else
                    {
                        status = "Healthy";
                        statusColor = "#15803D";
                        statusBackground = "#EAF8EF";
                    }

                    html.Append("<tr style=\"border-bottom:1px solid #F3F4F6\">");
                    html.Append("<td style=\"padding:14px 20px;font-weight:600;color:#111827\">")
                        .Append(HttpUtility.HtmlEncode(item.ProductName)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;color:#4B5563\">")
                        .Append(HttpUtility.HtmlEncode(item.CategoryName ?? "-")).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;font-family:monospace\">")
                        .Append(HttpUtility.HtmlEncode(item.Sku)).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:center;font-weight:700\">")
                        .Append(item.QuantityInStock).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:center;color:")
                        .Append(item.ReservedQuantity > 0 ? "#B45309;font-weight:600" : "#6B7280")
                        .Append("\">").Append(item.ReservedQuantity).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:center;font-weight:700;color:")
                        .Append(item.AvailableQuantity <= item.ReorderLevel ? "#DC2626" : "#15803D")
                        .Append("\">").Append(item.AvailableQuantity).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:center\">")
                        .Append(item.ReorderLevel).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:right\">")
                        .Append(currencySymbol).Append(item.UnitPrice.ToString("N2", new CultureInfo("en-IN"))).Append("</td>");
                    html.Append("<td style=\"padding:14px 14px;text-align:center\"><span style=\"display:inline-block;padding:2px 8px;border-radius:4px;font-size:11px;font-weight:600;background:")
                        .Append(statusBackground).Append(";color:").Append(statusColor).Append("\">")
                        .Append(status).Append("</span></td>");
                    html.Append("<td style=\"padding:14px 20px;text-align:right;white-space:nowrap\"><a href=\"")
                        .Append(ResolveUrl("~/Inventory/StockAdjustment.aspx"))
                        .Append("?productId=").Append(item.ProductId)
                        .Append("\" style=\"color:#006C44;font-weight:600;text-decoration:none;margin-right:10px\">Adjust</a><a href=\"")
                        .Append(ResolveUrl("~/Inventory/StockMovementHistory.aspx"))
                        .Append("?productId=").Append(item.ProductId)
                        .Append("\" style=\"color:#374151;text-decoration:none\">History</a></td></tr>");
                }

                litInventoryRows.Text = html.Length > 0
                    ? html.ToString()
                    : "<tr><td colspan=\"10\" style=\"padding:24px;text-align:center;color:#6B7280\">No inventory records match the selected filters.</td></tr>";
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
                litInventoryRows.Text = "<tr><td colspan=\"10\" style=\"padding:20px;color:#DC2626\">" +
                                        HttpUtility.HtmlEncode(ex.UserMessage) + "</td></tr>";
            }
        }
    }
}
