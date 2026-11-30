using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Settings
{
    public partial class Settings : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;

        protected TextBox txtBusinessName;
        protected TextBox txtBusinessPhone;
        protected TextBox txtBusinessEmail;
        protected TextBox txtAddress;
        protected TextBox txtCity;
        protected TextBox txtState;
        protected TextBox txtPostalCode;
        protected TextBox txtGstin;
        protected TextBox txtCurrencySymbol;
        protected TextBox txtDefaultTaxRate;

        protected Button btnSaveSettings;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadSettings();
            }
        }

        private void LoadSettings()
        {
            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings == null) return;

                if (txtBusinessName != null) txtBusinessName.Text = settings.BusinessName ?? string.Empty;
                if (txtBusinessPhone != null) txtBusinessPhone.Text = settings.BusinessPhone ?? string.Empty;
                if (txtBusinessEmail != null) txtBusinessEmail.Text = settings.BusinessEmail ?? string.Empty;
                if (txtAddress != null) txtAddress.Text = settings.Address ?? string.Empty;
                if (txtCity != null) txtCity.Text = settings.City ?? string.Empty;
                if (txtState != null) txtState.Text = settings.State ?? string.Empty;
                if (txtPostalCode != null) txtPostalCode.Text = settings.PostalCode ?? string.Empty;
                if (txtGstin != null) txtGstin.Text = settings.Gstin ?? string.Empty;
                if (txtCurrencySymbol != null) txtCurrencySymbol.Text = string.IsNullOrWhiteSpace(settings.CurrencySymbol) ? "₹" : settings.CurrencySymbol;
                if (txtDefaultTaxRate != null) txtDefaultTaxRate.Text = settings.DefaultTaxRate.ToString("0.##");
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please address all highlighted settings validation errors.");
                return;
            }

            if (txtBusinessName != null && string.IsNullOrWhiteSpace(txtBusinessName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business name is required.");
                return;
            }

            if (txtBusinessPhone != null && string.IsNullOrWhiteSpace(txtBusinessPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business contact phone is required.");
                return;
            }

            if (txtBusinessEmail != null && string.IsNullOrWhiteSpace(txtBusinessEmail.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business email is required.");
                return;
            }

            decimal taxRate = 18.00m;
            if (txtDefaultTaxRate != null && !string.IsNullOrWhiteSpace(txtDefaultTaxRate.Text))
            {
                if (!decimal.TryParse(txtDefaultTaxRate.Text.Trim(), out taxRate) || taxRate < 0 || taxRate > 100)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Tax rate must be a valid percentage between 0 and 100.");
                    return;
                }
            }

            try
            {
                var repo = new SettingsRepository();
                StoreSettings current = repo.GetCurrentSettings() ?? new StoreSettings();

                current.BusinessName = txtBusinessName != null ? txtBusinessName.Text.Trim() : current.BusinessName;
                current.BusinessPhone = txtBusinessPhone != null ? txtBusinessPhone.Text.Trim() : current.BusinessPhone;
                current.BusinessEmail = txtBusinessEmail != null ? txtBusinessEmail.Text.Trim() : current.BusinessEmail;
                current.Address = txtAddress != null ? txtAddress.Text.Trim() : current.Address;
                current.City = txtCity != null ? txtCity.Text.Trim() : current.City;
                current.State = txtState != null ? txtState.Text.Trim() : current.State;
                current.PostalCode = txtPostalCode != null ? txtPostalCode.Text.Trim() : current.PostalCode;
                current.Gstin = txtGstin != null ? txtGstin.Text.Trim() : current.Gstin;
                current.CurrencySymbol = txtCurrencySymbol != null && !string.IsNullOrWhiteSpace(txtCurrencySymbol.Text)
                    ? txtCurrencySymbol.Text.Trim()
                    : "₹";
                current.DefaultTaxRate = taxRate;

                repo.SaveSettings(current);
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business and tax settings saved successfully!", isSuccess: true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
