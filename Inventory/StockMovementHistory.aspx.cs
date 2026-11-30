using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockMovementHistory : Page
    {
        protected Literal litTotalMovements;
        protected Literal litStockIn;
        protected Literal litStockOut;
        protected Literal litMovementRows;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMovements();
        }

        private void LoadMovements()
        {
            try
            {
                IList<InventoryTransaction> movements = new InventoryTransactionRepository().GetAll();
                int stockIn = 0;
                int stockOut = 0;
                var html = new StringBuilder();

                foreach (InventoryTransaction movement in movements)
                {
                    if (movement.Quantity > 0) stockIn += movement.Quantity;
                    else stockOut += Math.Abs(movement.Quantity);

                    html.Append("<tr style=\"border-bottom:1px solid #F3F4F6\">");
                    html.Append("<td style=\"padding:14px 18px\">")
                        .Append(movement.CreatedAt.ToString("dd MMM yyyy<br/>hh:mm tt")).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;font-weight:600\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.ProductName))
                        .Append("<div style=\"font-size:11px;color:#6B7280\">SKU: ")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.Sku)).Append("</div></td>");
                    html.Append("<td style=\"padding:14px 16px\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.TransactionType)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;color:#4B5563\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.Notes)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.CreatedByName)).Append("</td>");
                    html.Append("<td style=\"padding:14px 16px;text-align:right;font-weight:700;color:")
                        .Append(movement.Quantity >= 0 ? "#15803D" : "#DC2626").Append("\">")
                        .Append(movement.Quantity >= 0 ? "+" : string.Empty).Append(movement.Quantity)
                        .Append("</td>");
                    html.Append("<td style=\"padding:14px 18px;text-align:right;color:#6B7280\">")
                        .Append(System.Web.HttpUtility.HtmlEncode(movement.ReferenceNumber)).Append("</td>");
                    html.Append("</tr>");
                }

                litTotalMovements.Text = movements.Count.ToString("N0");
                litStockIn.Text = "+" + stockIn.ToString("N0");
                litStockOut.Text = "-" + stockOut.ToString("N0");
                litMovementRows.Text = html.Length > 0
                    ? html.ToString()
                    : "<tr><td colspan=\"7\" style=\"padding:20px;text-align:center;color:#6B7280\">No stock movements found.</td></tr>";
            }
            catch (DataAccessException ex)
            {
                litMovementRows.Text = "<tr><td colspan=\"7\" style=\"padding:20px;color:#DC2626\">" +
                                       System.Web.HttpUtility.HtmlEncode(ex.UserMessage) + "</td></tr>";
            }
        }
    }
}
