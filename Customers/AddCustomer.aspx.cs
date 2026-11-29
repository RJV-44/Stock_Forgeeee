using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Customers
{
    public partial class AddCustomer : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtCustomerName;
        protected DropDownList ddlCustomerType;
        protected TextBox txtPhone;
        protected TextBox txtEmail;
        protected TextBox txtAddress;
        protected TextBox txtCity;
        protected DropDownList ddlState;
        protected TextBox txtPinCode;
        protected TextBox txtNotes;
        protected Button btnSaveCustomer;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
            }
        }

        protected void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please fix the validation errors before saving the customer profile.");
                return;
            }

            if (txtCustomerName != null && string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Customer Name is required.");
                return;
            }

            if (txtPhone != null && string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Phone number is required.");
                return;
            }

            if (txtEmail != null && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                string email = txtEmail.Text.Trim();
                if (!email.Contains("@") || !email.Contains("."))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please provide a valid email format.");
                    return;
                }
            }

            try
            {
                var customer = new Customer
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    CustomerType = ddlCustomerType != null ? ddlCustomerType.SelectedValue : "Retail",
                    ContactPhone = txtPhone.Text.Trim(),
                    Email = txtEmail != null ? txtEmail.Text.Trim() : null,
                    Address = txtAddress != null ? txtAddress.Text.Trim() : null,
                    City = txtCity != null ? txtCity.Text.Trim() : null,
                    State = ddlState != null ? ddlState.SelectedValue : null,
                    PostalCode = txtPinCode != null ? txtPinCode.Text.Trim() : null,
                    Country = "India",
                    Notes = txtNotes != null ? txtNotes.Text.Trim() : null,
                    IsActive = true
                };

                new CustomerRepository().Add(customer);
                Response.Redirect("CustomerList.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
