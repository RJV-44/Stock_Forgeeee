using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Sales
{
    public partial class EditSale : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected DropDownList ddlCustomer;
        protected TextBox txtSalesDate;
        protected DropDownList ddlStatus;
        protected DropDownList ddlPaymentMethod;
        protected TextBox txtQty;
        protected TextBox txtNotes;
        protected Button btnSaveChanges;

        protected TextBox txtInvoiceNo;
        protected TextBox txtTax;
        protected TextBox txtShipping;
        protected Button btnUpdateSale;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadCustomers();
                LoadSale();
            }
        }

        private void LoadCustomers()
        {
            try
            {
                IList<Customer> customers = new CustomerRepository().GetAllActive();
                if (ddlCustomer != null && customers.Count > 0)
                {
                    ddlCustomer.Items.Clear();
                    foreach (Customer c in customers)
                    {
                        ddlCustomer.Items.Add(new ListItem(c.CustomerName, c.CustomerId.ToString()));
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadSale()
        {
            try
            {
                var repo = new SaleRepository();
                int? saleId = WebFormHelpers.GetQueryInt(Request, "id");
                Sale sale = saleId.HasValue
                    ? repo.GetById(saleId.Value)
                    : (!string.IsNullOrWhiteSpace(Request.QueryString["id"])
                        ? repo.GetByInvoiceNumber(Request.QueryString["id"])
                        : null);

                if (sale == null) return;

                ViewState["EditingSaleId"] = sale.SaleId;
                WebFormHelpers.SelectDropDownByValue(ddlCustomer, sale.CustomerId.ToString());
                if (txtSalesDate != null) txtSalesDate.Text = sale.SaleDate.ToString("yyyy-MM-dd");
                WebFormHelpers.SelectDropDownByValue(ddlStatus, sale.PaymentStatus);
                WebFormHelpers.SelectDropDownByValue(ddlPaymentMethod, sale.PaymentMethod);
                if (txtNotes != null) txtNotes.Text = sale.Notes ?? string.Empty;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please resolve any validation errors.");
                return;
            }

            int qty;
            if (txtQty != null && (!int.TryParse(txtQty.Text.Trim(), out qty) || qty <= 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please enter a valid positive product quantity.");
                return;
            }

            int? saleId = ViewState["EditingSaleId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!saleId.HasValue)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing sale identifier.");
                return;
            }

            try
            {
                var repo = new SaleRepository();
                Sale existing = repo.GetById(saleId.Value);
                if (existing == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Sale record no longer exists.");
                    return;
                }
                if (string.Equals(existing.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existing.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A cancelled or refunded sale cannot be edited.");
                    return;
                }

                int customerId;
                if (ddlCustomer != null && int.TryParse(ddlCustomer.SelectedValue, out customerId))
                    existing.CustomerId = customerId;

                DateTime saleDate;
                if (txtSalesDate != null && DateTime.TryParse(txtSalesDate.Text.Trim(), out saleDate))
                    existing.SaleDate = saleDate;

                if (ddlStatus != null && !string.IsNullOrEmpty(ddlStatus.SelectedValue))
                    existing.PaymentStatus = ddlStatus.SelectedValue;
                if (ddlPaymentMethod != null && !string.IsNullOrEmpty(ddlPaymentMethod.SelectedValue))
                    existing.PaymentMethod = ddlPaymentMethod.SelectedValue;
                if (txtNotes != null)
                    existing.Notes = txtNotes.Text.Trim();

                repo.Update(existing);
                Response.Redirect("SaleDetails.aspx?id=" + existing.SaleId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnUpdateSale_Click(object sender, EventArgs e)
        {
            btnSaveChanges_Click(sender, e);
        }
    }
}
