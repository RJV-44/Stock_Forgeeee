using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockAdjustment : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtProductSearch;
        protected DropDownList ddlAdjustmentType;
        protected TextBox txtQuantity;
        protected TextBox txtNewStock;
        protected DropDownList ddlReason;
        protected TextBox txtNotes;
        protected Button btnSaveAdjustment;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadTargetProduct();
            }
        }

        private void LoadTargetProduct()
        {
            try
            {
                int? productId = WebFormHelpers.GetQueryInt(Request, "productId") ?? WebFormHelpers.GetQueryInt(Request, "id");
                Product product = productId.HasValue
                    ? new ProductRepository().GetById(productId.Value)
                    : null;

                if (product != null)
                {
                    ViewState["SelectedProductId"] = product.ProductId;
                    if (txtProductSearch != null) txtProductSearch.Text = product.ProductName;
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveAdjustment_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please resolve all validation errors before saving adjustment.");
                return;
            }

            int qty;
            if (txtQuantity != null && (!int.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Adjustment quantity must be a positive integer greater than zero.");
                return;
            }
            if (!int.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Adjustment quantity must be a positive integer greater than zero.");
                return;
            }

            try
            {
                int? productId = ViewState["SelectedProductId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "productId");
                if (!productId.HasValue && txtProductSearch != null && !string.IsNullOrWhiteSpace(txtProductSearch.Text))
                {
                    IList<Product> matches = new ProductRepository().Search(txtProductSearch.Text.Trim());
                    if (matches.Count > 0)
                        productId = matches[0].ProductId;
                }

                if (!productId.HasValue)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a valid product to adjust stock.");
                    return;
                }

                bool isDecrease = ddlAdjustmentType != null &&
                                  string.Equals(ddlAdjustmentType.SelectedValue, "Decrease", StringComparison.OrdinalIgnoreCase);
                int delta = isDecrease ? -qty : qty;

                string reason = ddlReason != null ? ddlReason.SelectedValue : "ADJUSTMENT";
                string txType = ResolveTransactionType(reason);

                new InventoryRepository().AdjustStock(
                    productId.Value,
                    delta,
                    txType,
                    null,
                    txtNotes != null && !string.IsNullOrWhiteSpace(txtNotes.Text) ? txtNotes.Text.Trim() : reason,
                    WebFormHelpers.GetCurrentUserId(Session),
                    string.Equals(reason, "Inventory Count Sync", StringComparison.OrdinalIgnoreCase));

                Response.Redirect("StockMovementHistory.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private static string ResolveTransactionType(string reason)
        {
            if (string.Equals(reason, "Purchase Received", StringComparison.OrdinalIgnoreCase)) return "PURCHASE RECV";
            if (string.Equals(reason, "Customer Return", StringComparison.OrdinalIgnoreCase)) return "RETURN";
            if (string.Equals(reason, "Damaged Item", StringComparison.OrdinalIgnoreCase)) return "DAMAGED";
            return "ADJUSTMENT";
        }
    }
}
