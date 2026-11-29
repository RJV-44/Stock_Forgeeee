using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Customers
{
    public partial class EditCustomer : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtFullName;
        protected TextBox txtEmail;
        protected TextBox txtPhone;
        protected DropDownList ddlCustomerType;
        protected TextBox txtStreetAddress;
        protected TextBox txtCity;
        protected TextBox txtState;
        protected TextBox txtPinCode;
        protected DropDownList ddlCountry;
        protected TextBox txtCompanyName;
        protected TextBox txtGst;
        protected DropDownList ddlPaymentTerms;
        protected TextBox txtNotes;
        protected Button btnSaveChanges;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadCustomer();
            }
        }

        private void LoadCustomer()
        {
            int? customerId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!customerId.HasValue) return;

            try
            {
                Customer customer = new CustomerRepository().GetById(customerId.Value);
                if (customer == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Customer record was not found.");
                    return;
                }

                ViewState["EditingCustomerId"] = customer.CustomerId;
                txtFullName.Text = customer.CustomerName;
                if (txtEmail != null) txtEmail.Text = customer.Email ?? string.Empty;
                if (txtPhone != null) txtPhone.Text = customer.ContactPhone ?? string.Empty;
                WebFormHelpers.SelectDropDownByValue(ddlCustomerType, customer.CustomerType);
                if (txtStreetAddress != null) txtStreetAddress.Text = customer.Address ?? string.Empty;
                if (txtCity != null) txtCity.Text = customer.City ?? string.Empty;
                if (txtState != null) txtState.Text = customer.State ?? string.Empty;
                if (txtPinCode != null) txtPinCode.Text = customer.PostalCode ?? string.Empty;
                WebFormHelpers.SelectDropDownByValue(ddlCountry, customer.Country);
                if (txtCompanyName != null) txtCompanyName.Text = customer.CompanyName ?? string.Empty;
                if (txtGst != null) txtGst.Text = customer.Gstin ?? string.Empty;
                WebFormHelpers.SelectDropDownByValue(ddlPaymentTerms, customer.PaymentTerms);
                if (txtNotes != null) txtNotes.Text = customer.Notes ?? string.Empty;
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
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please address all highlighted validation errors.");
                return;
            }

            if (txtFullName != null && string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Full Name is required.");
                return;
            }

            if (txtPhone != null && string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Phone Number is required.");
                return;
            }

            if (txtEmail != null && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                string email = txtEmail.Text.Trim();
                if (!email.Contains("@") || !email.Contains("."))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid email address format.");
                    return;
                }
            }

            int? customerId = ViewState["EditingCustomerId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!customerId.HasValue)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing customer identifier.");
                return;
            }

            try
            {
                var repo = new CustomerRepository();
                Customer existing = repo.GetById(customerId.Value);
                if (existing == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Customer record no longer exists.");
                    return;
                }

                existing.CustomerName = txtFullName.Text.Trim();
                existing.Email = txtEmail != null ? txtEmail.Text.Trim() : existing.Email;
                existing.ContactPhone = txtPhone.Text.Trim();
                if (ddlCustomerType != null) existing.CustomerType = ddlCustomerType.SelectedValue;
                if (txtStreetAddress != null) existing.Address = txtStreetAddress.Text.Trim();
                if (txtCity != null) existing.City = txtCity.Text.Trim();
                if (txtState != null) existing.State = txtState.Text.Trim();
                if (txtPinCode != null) existing.PostalCode = txtPinCode.Text.Trim();
                if (ddlCountry != null) existing.Country = ddlCountry.SelectedValue;
                if (txtCompanyName != null) existing.CompanyName = txtCompanyName.Text.Trim();
                if (txtGst != null) existing.Gstin = txtGst.Text.Trim();
                if (ddlPaymentTerms != null) existing.PaymentTerms = ddlPaymentTerms.SelectedValue;
                if (txtNotes != null) existing.Notes = txtNotes.Text.Trim();

                repo.Update(existing);
                Response.Redirect("CustomerDetails.aspx?id=" + existing.CustomerId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
