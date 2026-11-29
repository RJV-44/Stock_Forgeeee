using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Suppliers
{
    public partial class AddSupplier : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtCompanyName;
        protected TextBox txtSupplierCode;
        protected TextBox txtContactName;
        protected DropDownList ddlSupplierType;
        protected DropDownList ddlCategory;
        protected TextBox txtPhone;
        protected TextBox txtEmail;
        protected TextBox txtAddress;
        protected TextBox txtCity;
        protected TextBox txtPinCode;
        protected DropDownList ddlState;
        protected TextBox txtGstin;
        protected DropDownList ddlPaymentTerms;
        protected DropDownList ddlStatus;
        protected TextBox txtCreditLimit;
        protected TextBox txtNotes;
        protected Button btnSaveSupplier;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
            }
        }

        protected void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please fix the errors in the form before saving.");
                return;
            }

            if (txtCompanyName != null && string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier name cannot be blank.");
                return;
            }

            if (txtContactName != null && string.IsNullOrWhiteSpace(txtContactName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Contact person name is required.");
                return;
            }

            if (txtPhone != null && string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Phone number is required.");
                return;
            }

            decimal creditLimit = 0m;
            if (txtCreditLimit != null && !string.IsNullOrWhiteSpace(txtCreditLimit.Text) &&
                (!WebFormHelpers.TryParseDecimal(txtCreditLimit.Text, out creditLimit) || creditLimit < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Credit limit must be a non-negative amount.");
                return;
            }

            try
            {
                bool isActive = ddlStatus == null ||
                                !string.Equals(ddlStatus.SelectedValue, "Inactive", StringComparison.OrdinalIgnoreCase);

                var supplier = new Supplier
                {
                    SupplierCode = txtSupplierCode != null ? txtSupplierCode.Text.Trim() : null,
                    SupplierName = txtCompanyName.Text.Trim(),
                    ContactPerson = txtContactName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail != null ? txtEmail.Text.Trim() : null,
                    SupplierType = ddlSupplierType != null ? ddlSupplierType.SelectedValue : "Distributor",
                    Address = txtAddress != null ? txtAddress.Text.Trim() : null,
                    City = txtCity != null ? txtCity.Text.Trim() : null,
                    PostalCode = txtPinCode != null ? txtPinCode.Text.Trim() : null,
                    State = ddlState != null ? ddlState.SelectedValue : null,
                    Gstin = txtGstin != null ? txtGstin.Text.Trim() : null,
                    PaymentTerms = ddlPaymentTerms != null ? ddlPaymentTerms.SelectedValue : "Net 30",
                    CreditLimit = creditLimit,
                    IsActive = isActive
                };

                new SupplierRepository().Add(supplier);
                Response.Redirect("SupplierList.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
