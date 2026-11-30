using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Sales
{
    public partial class NewSale : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected DropDownList ddlCustomer;
        protected TextBox txtSalesDate;
        protected TextBox txtInvoiceNo;
        protected DropDownList ddlOrderStatus;
        protected DropDownList ddlPaymentMethod;
        protected TextBox txtAddress;
        protected TextBox txtNotes;
        protected Button btnCreateSale;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadInitialData();
            }
        }

        private void LoadInitialData()
        {
            try
            {
                IList<Customer> customers = new CustomerRepository().GetAllActive();
                if (ddlCustomer != null && customers.Count > 0)
                {
                    ddlCustomer.Items.Clear();
                    ddlCustomer.Items.Add(new ListItem("Select customer", string.Empty));
                    foreach (Customer c in customers)
                    {
                        ddlCustomer.Items.Add(new ListItem(c.CustomerName, c.CustomerId.ToString()));
                    }
                }

                if (txtInvoiceNo != null)
                    txtInvoiceNo.Text = new SaleRepository().GenerateNextInvoiceNumber();

                if (txtSalesDate != null)
                    txtSalesDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnCreateSale_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please complete all required fields correctly.");
                return;
            }

            if (string.IsNullOrEmpty(ddlCustomer.SelectedValue))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a customer for the sale.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtInvoiceNo.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invoice number is required.");
                return;
            }

            DateTime salesDate;
            if (!DateTime.TryParse(txtSalesDate.Text.Trim(), out salesDate))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please enter a valid sales date.");
                return;
            }

            try
            {
                int customerId;
                if (!int.TryParse(ddlCustomer.SelectedValue, out customerId))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a valid customer.");
                    return;
                }

                string orderStatus = ddlOrderStatus != null && !string.IsNullOrWhiteSpace(ddlOrderStatus.SelectedValue)
                    ? ddlOrderStatus.SelectedValue
                    : "Pending";

                var sale = new Sale
                {
                    InvoiceNumber = txtInvoiceNo.Text.Trim(),
                    CustomerId = customerId,
                    SaleDate = salesDate,
                    PaymentMethod = ddlPaymentMethod != null ? ddlPaymentMethod.SelectedValue : "Cash",
                    PaymentStatus = string.Equals(orderStatus, "Completed", StringComparison.OrdinalIgnoreCase) ? "Paid" : "Pending",
                    OrderStatus = orderStatus,
                    DeliveryAddress = txtAddress != null ? txtAddress.Text.Trim() : null,
                    Notes = txtNotes != null ? txtNotes.Text.Trim() : null,
                    CreatedBy = WebFormHelpers.GetCurrentUserId(Session)
                };

                int saleId = new SaleRepository().CreateSaleWithItemsAndPayment(sale, null, null);
                Response.Redirect("SaleDetails.aspx?id=" + saleId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
