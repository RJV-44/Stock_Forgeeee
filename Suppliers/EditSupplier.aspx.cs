using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Suppliers
{
    public partial class EditSupplier : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtSupplierName;
        protected TextBox txtContactPerson;
        protected TextBox txtPhone;
        protected TextBox txtEmail;
        protected DropDownList ddlSupplierType;
        protected DropDownList ddlPaymentTerms;
        protected TextBox txtGstin;
        protected TextBox txtNotes;
        protected TextBox txtAddress;
        protected TextBox txtCity;
        protected TextBox txtState;
        protected TextBox txtPinCode;
        protected TextBox txtCountry;
        protected Button btnSaveSupplier;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSupplier();
            }
        }

        private void LoadSupplier()
        {
            int? supplierId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!supplierId.HasValue) return;

            try
            {
                Supplier supplier = new SupplierRepository().GetById(supplierId.Value);
                if (supplier == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier record was not found.");
                    return;
                }

                ViewState["EditingSupplierId"] = supplier.SupplierId;
                txtSupplierName.Text = supplier.SupplierName;
                txtContactPerson.Text = supplier.ContactPerson ?? string.Empty;
                txtPhone.Text = supplier.Phone ?? string.Empty;
                txtEmail.Text = supplier.Email ?? string.Empty;
                WebFormHelpers.SelectDropDownByValue(ddlSupplierType, supplier.SupplierType);
                WebFormHelpers.SelectDropDownByValue(ddlPaymentTerms, supplier.PaymentTerms);
                if (txtGstin != null) txtGstin.Text = supplier.Gstin ?? string.Empty;
                if (txtAddress != null) txtAddress.Text = supplier.Address ?? string.Empty;
                if (txtCity != null) txtCity.Text = supplier.City ?? string.Empty;
                if (txtState != null) txtState.Text = supplier.State ?? string.Empty;
                if (txtPinCode != null) txtPinCode.Text = supplier.PostalCode ?? string.Empty;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please resolve validation errors before updating.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContactPerson.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Contact person is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Phone number is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Valid email address is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text) || string.IsNullOrWhiteSpace(txtState.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "City and State are required fields.");
                return;
            }

            int? supplierId = ViewState["EditingSupplierId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!supplierId.HasValue)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing supplier identifier.");
                return;
            }

            try
            {
                var repo = new SupplierRepository();
                Supplier existing = repo.GetById(supplierId.Value);
                if (existing == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Supplier record no longer exists.");
                    return;
                }

                existing.SupplierName = txtSupplierName.Text.Trim();
                existing.ContactPerson = txtContactPerson.Text.Trim();
                existing.Phone = txtPhone.Text.Trim();
                existing.Email = txtEmail.Text.Trim();
                if (ddlSupplierType != null) existing.SupplierType = ddlSupplierType.SelectedValue;
                if (ddlPaymentTerms != null) existing.PaymentTerms = ddlPaymentTerms.SelectedValue;
                if (txtGstin != null) existing.Gstin = txtGstin.Text.Trim();
                if (txtAddress != null) existing.Address = txtAddress.Text.Trim();
                existing.City = txtCity.Text.Trim();
                existing.State = txtState.Text.Trim();
                if (txtPinCode != null) existing.PostalCode = txtPinCode.Text.Trim();

                repo.Update(existing);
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
