using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Purchases
{
    public partial class EditPurchaseOrder : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtPoNumber;
        protected DropDownList ddlSupplier;
        protected TextBox txtExpectedDelivery;
        protected TextBox txtNotes;
        protected Button btnSaveOrder;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSuppliers();
                LoadPurchaseOrder();
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                IList<Supplier> suppliers = new SupplierRepository().GetAllActive();
                if (ddlSupplier != null && suppliers.Count > 0)
                {
                    ddlSupplier.Items.Clear();
                    ddlSupplier.Items.Add(new ListItem("Select supplier", string.Empty));
                    foreach (Supplier sup in suppliers)
                    {
                        ddlSupplier.Items.Add(new ListItem(sup.SupplierName, sup.SupplierId.ToString()));
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadPurchaseOrder()
        {
            try
            {
                var repo = new PurchaseRepository();
                int? purchaseId = WebFormHelpers.GetQueryInt(Request, "id");
                Purchase purchase = purchaseId.HasValue
                    ? repo.GetById(purchaseId.Value)
                    : (!string.IsNullOrWhiteSpace(Request.QueryString["id"])
                        ? repo.GetByPoNumber(Request.QueryString["id"])
                        : null);

                if (purchase == null)
                {
                    if (txtPoNumber != null)
                        txtPoNumber.Text = repo.GenerateNextPoNumber();
                    return;
                }

                ViewState["EditingPurchaseId"] = purchase.PurchaseId;
                if (txtPoNumber != null) txtPoNumber.Text = purchase.PurchaseOrderNumber;
                WebFormHelpers.SelectDropDownByValue(ddlSupplier, purchase.SupplierId.ToString());
                if (txtExpectedDelivery != null && purchase.ExpectedDeliveryDate.HasValue)
                    txtExpectedDelivery.Text = purchase.ExpectedDeliveryDate.Value.ToString("yyyy-MM-dd");
                if (txtNotes != null) txtNotes.Text = purchase.Notes ?? string.Empty;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please correct errors in the purchase order.");
                return;
            }

            if (string.IsNullOrEmpty(ddlSupplier.SelectedValue))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a supplier for this order.");
                return;
            }

            DateTime deliveryDate;
            if (!DateTime.TryParse(txtExpectedDelivery.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryDate) &&
                !DateTime.TryParse(txtExpectedDelivery.Text.Trim(), out deliveryDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid expected delivery date format.");
                return;
            }

            try
            {
                var repo = new PurchaseRepository();
                int supplierId;
                if (!int.TryParse(ddlSupplier.SelectedValue, out supplierId))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a valid supplier.");
                    return;
                }

                int? purchaseId = ViewState["EditingPurchaseId"] as int?;
                if (purchaseId.HasValue)
                {
                    Purchase existing = repo.GetById(purchaseId.Value);
                    if (existing == null)
                    {
                        WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase order no longer exists.");
                        return;
                    }
                    if (string.Equals(existing.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existing.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existing.Status, "Returned", StringComparison.OrdinalIgnoreCase))
                    {
                        WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A final purchase order cannot be edited.");
                        return;
                    }

                    existing.SupplierId = supplierId;
                    existing.ExpectedDeliveryDate = deliveryDate;
                    existing.Notes = txtNotes != null ? txtNotes.Text.Trim() : null;
                    repo.Update(existing);
                    Response.Redirect("PurchaseOrderDetails.aspx?id=" + existing.PurchaseId, false);
                }
                else
                {
                    var purchase = new Purchase
                    {
                        PurchaseOrderNumber = string.IsNullOrWhiteSpace(txtPoNumber.Text)
                            ? repo.GenerateNextPoNumber()
                            : txtPoNumber.Text.Trim(),
                        SupplierId = supplierId,
                        OrderDate = DateTime.Now,
                        ExpectedDeliveryDate = deliveryDate,
                        Status = "Pending",
                        PaymentStatus = "Unpaid",
                        Notes = txtNotes != null ? txtNotes.Text.Trim() : null,
                        CreatedBy = WebFormHelpers.GetCurrentUserId(Session)
                    };
                    int newId = repo.Add(purchase);
                    Response.Redirect("PurchaseOrderDetails.aspx?id=" + newId, false);
                }

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
