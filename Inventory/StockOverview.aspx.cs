using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockOverview : Page
    {
        protected Literal litTotalItems;
        protected Literal litLowStock;
        protected Literal litInventoryValue;
        protected Literal litStockAccuracy;
        protected Literal litInventoryRows;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                IList<InventoryItem> inventory = new InventoryRepository().GetAll();
                int lowStock = 0;
                decimal value = 0m;
                foreach (InventoryItem item in inventory)
                {
                    value += item.QuantityInStock * item.CostPrice;
                    if (item.QuantityInStock <= item.ReorderLevel) lowStock++;
                }

                litTotalItems.Text = inventory.Count.ToString("N0");
                litLowStock.Text = lowStock.ToString("N0");
                litInventoryValue.Text = value.ToString("C", new System.Globalization.CultureInfo("en-IN"));
                litStockAccuracy.Text = "Live";

                var html = new StringBuilder();
                foreach (InventoryItem item in inventory)
                {
                    string status;
                    string statusColor;
                    string statusBackground;
                    if (item.QuantityInStock <= 0)
                    {
                        status = "Out of stock";
                        statusColor = "#DC2626";
                        statusBackground = "#FEE2E2";
                    }
                    else if (item.QuantityInStock <= item.ReorderLevel)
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
                        .Append(System.Web.HttpUtility.HtmlEncode(item.ProductName)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;color:#4B5563\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(item.CategoryName)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;font-family:monospace\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(item.Sku)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;text-align:center;font-weight:700\">")
                        .Append(item.QuantityInStock).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;text-align:center\">")
                        .Append(item.ReorderLevel).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;text-align:right\">")
                        .Append(item.UnitPrice.ToString("C", new System.Globalization.CultureInfo("en-IN"))).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;text-align:center\"><span style=\"display:inline-block;padding:2px 8px;border-radius:4px;font-size:11px;font-weight:600;background:")
                        .Append(statusBackground).Append(";color:").Append(statusColor).Append("\">")
                        .Append(status).Append("</span></td>");
                    html.Append("<td style=\"padding:14px 20px;text-align:right\"><a href=\"")
                        .Append(ResolveUrl("~/Inventory/StockAdjustment.aspx"))
                        .Append("?productId=").Append(item.ProductId)
                        .Append("\" style=\"color:#006C44\">Adjust</a></td></tr>");
                }

                litInventoryRows.Text = html.Length > 0
                    ? html.ToString()
                    : "<tr><td colspan=\"8\" style=\"padding:20px;text-align:center;color:#6B7280\">No inventory records found.</td></tr>";
            }
            catch (DataAccessException ex)
            {
                litInventoryRows.Text = "<tr><td colspan=\"8\" style=\"padding:20px;color:#DC2626\">" +
                                        System.Web.HttpUtility.HtmlEncode(ex.UserMessage) + "</td></tr>";
            }
        }
    }
}
