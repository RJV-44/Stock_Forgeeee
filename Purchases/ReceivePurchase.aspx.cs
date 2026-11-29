using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class ReceivePurchase : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtReceivedDate;
        protected TextBox txtReceivedBy;
        protected TextBox txtWaybill;
        protected TextBox txtNotes;
        protected Button btnConfirmReceipt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                if (txtReceivedDate != null && string.IsNullOrWhiteSpace(txtReceivedDate.Text))
                    txtReceivedDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                if (txtReceivedBy != null && string.IsNullOrWhiteSpace(txtReceivedBy.Text))
                    txtReceivedBy.Text = Session["UserName"] as string ?? string.Empty;
            }
        }

        protected void btnConfirmReceipt_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please check the form for receipt validation errors.");
                return;
            }

            DateTime receivedDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(txtReceivedDate.Text) &&
                !DateTime.TryParse(txtReceivedDate.Text.Trim(), out receivedDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid received date format.");
                return;
            }

            try
            {
                var purchaseRepo = new PurchaseRepository();
                int? purchaseId = WebFormHelpers.GetQueryInt(Request, "id");
                Purchase purchase = purchaseId.HasValue
                    ? purchaseRepo.GetById(purchaseId.Value)
                    : (!string.IsNullOrWhiteSpace(Request.QueryString["id"])
                        ? purchaseRepo.GetByPoNumber(Request.QueryString["id"])
                        : null);

                if (purchase == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order could not be found.");
                    return;
                }

                IList<PurchaseItem> orderItems = new PurchaseItemRepository().GetByPurchaseId(purchase.PurchaseId);
                var receiptItems = new List<PurchaseReceiptItem>();
                foreach (PurchaseItem item in orderItems)
                {
                    int remaining = item.Quantity - item.ReceivedQuantity;
                    if (remaining > 0)
                    {
                        receiptItems.Add(new PurchaseReceiptItem
                        {
                            PurchaseItemId = item.PurchaseItemId,
                            ProductId = item.ProductId,
                            QuantityReceived = remaining,
                            Condition = "Good"
                        });
                    }
                }

                var receiptRepo = new PurchaseReceiptRepository();
                var receipt = new PurchaseReceipt
                {
                    PurchaseId = purchase.PurchaseId,
                    ReceiptNumber = receiptRepo.GenerateNextReceiptNumber(),
                    ReceiptDate = receivedDate,
                    ReceivedBy = txtReceivedBy != null ? txtReceivedBy.Text.Trim() : (Session["UserName"] as string),
                    Notes = txtNotes != null ? txtNotes.Text.Trim() : null
                };

                receiptRepo.RecordGoodsReceipt(receipt, receiptItems, WebFormHelpers.GetCurrentUserId(Session));
                Response.Redirect("PurchaseOrderDetails.aspx?id=" + purchase.PurchaseId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
