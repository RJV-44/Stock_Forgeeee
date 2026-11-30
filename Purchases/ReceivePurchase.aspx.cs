using System;
using System.Collections.Generic;
using System.Globalization;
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
        protected Panel pnlReceiveBody;
        protected Literal litBreadcrumbPo;
        protected Literal litPoStatus;
        protected Literal litPoNumber;
        protected Literal litSupplierName;
        protected Literal litOrderDate;
        protected Literal litExpectedDelivery;
        protected Repeater rptReceiveItems;
        protected Literal litTotalOrdered;
        protected Literal litPrevReceived;
        protected Literal litPrevRejected;
        protected TextBox txtReceivedDate;
        protected TextBox txtReceivedBy;
        protected TextBox txtWaybill;
        protected TextBox txtNotes;
        protected Button btnConfirmReceipt;

        protected string BackToPoUrl { get; private set; } = "~/Purchases/MyPurchase.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                if (txtReceivedDate != null)
                    txtReceivedDate.Text = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (txtReceivedBy != null)
                    txtReceivedBy.Text = Session["UserName"] as string ?? "System";
                LoadOrderForReceiving();
            }
        }

        private Purchase ResolvePurchase()
        {
            var repo = new PurchaseRepository();
            int? purchaseId = ViewState["PurchaseId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (purchaseId.HasValue)
                return repo.GetById(purchaseId.Value);

            string raw = Request.QueryString["id"];
            return !string.IsNullOrWhiteSpace(raw) ? repo.GetByPoNumber(raw) : null;
        }

        private void LoadOrderForReceiving()
        {
            try
            {
                Purchase purchase = ResolvePurchase();
                if (purchase == null)
                {
                    pnlReceiveBody.Visible = false;
                    BackToPoUrl = ResolveUrl("~/Purchases/MyPurchase.aspx");
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order was not found.");
                    return;
                }

                ViewState["PurchaseId"] = purchase.PurchaseId;
                BackToPoUrl = ResolveUrl("~/Purchases/PurchaseOrderDetails.aspx?id=" + purchase.PurchaseId);
                pnlReceiveBody.Visible = true;

                litBreadcrumbPo.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litPoStatus.Text = Server.HtmlEncode(purchase.Status);
                litPoNumber.Text = Server.HtmlEncode(purchase.PurchaseOrderNumber);
                litSupplierName.Text = Server.HtmlEncode(purchase.SupplierName);
                litOrderDate.Text = purchase.OrderDate.ToString("dd MMM yyyy");
                litExpectedDelivery.Text = purchase.ExpectedDeliveryDate.HasValue
                    ? purchase.ExpectedDeliveryDate.Value.ToString("dd MMM yyyy")
                    : "Not specified";

                IList<PurchaseItem> items = new PurchaseItemRepository().GetByPurchaseId(purchase.PurchaseId);
                int totalOrdered = 0;
                int totalPrevReceived = 0;
                int totalPrevRejected = 0;
                int openQty = 0;

                foreach (PurchaseItem item in items)
                {
                    totalOrdered += item.Quantity;
                    totalPrevReceived += item.ReceivedQuantity;
                    totalPrevRejected += item.RejectedQuantity;
                    openQty += item.RemainingQuantity;
                }

                litTotalOrdered.Text = totalOrdered.ToString("N0");
                litPrevReceived.Text = totalPrevReceived.ToString("N0");
                litPrevRejected.Text = totalPrevRejected.ToString("N0");

                rptReceiveItems.DataSource = items;
                rptReceiveItems.DataBind();

                bool isFinal = string.Equals(purchase.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(purchase.Status, "Returned", StringComparison.OrdinalIgnoreCase) ||
                               openQty == 0;
                btnConfirmReceipt.Enabled = !isFinal;
                if (isFinal)
                {
                    WebFormHelpers.ShowAlert(
                        pnlAlert,
                        lblAlertMessage,
                        openQty == 0
                            ? "All items on this purchase order have already been accounted for."
                            : "Cannot receive goods for a cancelled or returned purchase order.");
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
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
                !DateTime.TryParse(txtReceivedDate.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out receivedDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid received date format.");
                return;
            }

            Purchase purchase = ResolvePurchase();
            if (purchase == null)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order could not be found.");
                return;
            }

            var receiptItems = new List<PurchaseReceiptItem>();
            foreach (RepeaterItem row in rptReceiveItems.Items)
            {
                var hfItemId = row.FindControl("hfPurchaseItemId") as HiddenField;
                var hfProdId = row.FindControl("hfProductId") as HiddenField;
                var txtGood = row.FindControl("txtGoodQty") as TextBox;
                var txtDamaged = row.FindControl("txtDamagedQty") as TextBox;
                var txtRejected = row.FindControl("txtRejectedQty") as TextBox;
                var txtReason = row.FindControl("txtRejectionReason") as TextBox;

                int purchaseItemId, productId;
                if (hfItemId == null || hfProdId == null ||
                    !int.TryParse(hfItemId.Value, out purchaseItemId) ||
                    !int.TryParse(hfProdId.Value, out productId))
                    continue;

                int goodQty = 0, damagedQty = 0, rejectedQty = 0;
                if (txtGood != null && !string.IsNullOrWhiteSpace(txtGood.Text) && (!int.TryParse(txtGood.Text.Trim(), out goodQty) || goodQty < 0))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Good quantity must be a non-negative integer.");
                    return;
                }
                if (txtDamaged != null && !string.IsNullOrWhiteSpace(txtDamaged.Text) && (!int.TryParse(txtDamaged.Text.Trim(), out damagedQty) || damagedQty < 0))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Damaged quantity must be a non-negative integer.");
                    return;
                }
                if (txtRejected != null && !string.IsNullOrWhiteSpace(txtRejected.Text) && (!int.TryParse(txtRejected.Text.Trim(), out rejectedQty) || rejectedQty < 0))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Rejected quantity must be a non-negative integer.");
                    return;
                }

                string reason = txtReason != null ? txtReason.Text.Trim() : null;

                if (goodQty > 0)
                {
                    receiptItems.Add(new PurchaseReceiptItem
                    {
                        PurchaseItemId = purchaseItemId,
                        ProductId = productId,
                        QuantityReceived = goodQty,
                        Condition = "Good"
                    });
                }

                if (damagedQty > 0)
                {
                    receiptItems.Add(new PurchaseReceiptItem
                    {
                        PurchaseItemId = purchaseItemId,
                        ProductId = productId,
                        QuantityReceived = damagedQty,
                        Condition = "Damaged",
                        RejectionReason = string.IsNullOrWhiteSpace(reason) ? "Damaged upon arrival" : reason
                    });
                }

                if (rejectedQty > 0)
                {
                    receiptItems.Add(new PurchaseReceiptItem
                    {
                        PurchaseItemId = purchaseItemId,
                        ProductId = productId,
                        QuantityReceived = rejectedQty,
                        Condition = "Rejected",
                        RejectionReason = string.IsNullOrWhiteSpace(reason) ? "Rejected during inspection" : reason
                    });
                }
            }

            if (receiptItems.Count == 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please enter at least one Good, Damaged, or Rejected quantity greater than zero.");
                return;
            }

            try
            {
                var receiptRepo = new PurchaseReceiptRepository();
                string combinedNotes = txtNotes != null ? txtNotes.Text.Trim() : string.Empty;
                if (txtWaybill != null && !string.IsNullOrWhiteSpace(txtWaybill.Text))
                {
                    combinedNotes = "Waybill: " + txtWaybill.Text.Trim() +
                        (string.IsNullOrWhiteSpace(combinedNotes) ? string.Empty : " | " + combinedNotes);
                }

                var receipt = new PurchaseReceipt
                {
                    PurchaseId = purchase.PurchaseId,
                    ReceiptNumber = receiptRepo.GenerateNextReceiptNumber(),
                    ReceiptDate = receivedDate,
                    ReceivedBy = txtReceivedBy != null ? txtReceivedBy.Text.Trim() : (Session["UserName"] as string),
                    Notes = combinedNotes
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
