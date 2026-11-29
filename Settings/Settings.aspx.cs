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

                txtBusinessName.Text = settings.BusinessName;
                txtBusinessPhone.Text = settings.BusinessPhone;
                txtBusinessEmail.Text = settings.BusinessEmail;
                txtAddress.Text = settings.Address ?? string.Empty;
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
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please address all settings validation errors.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBusinessName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBusinessPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business contact phone is required.");
                return;
            }

            if (!Regex.IsMatch(txtBusinessPhone.Text.Trim(), @"^(\+?[0-9\s\-\(\)]{8,16})$"))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A valid phone number is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBusinessEmail.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business email is required.");
                return;
            }

            if (!Regex.IsMatch(txtBusinessEmail.Text.Trim(), @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$"))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A valid email address is required.");
                return;
            }

            try
            {
                var repo = new SettingsRepository();
                StoreSettings current = repo.GetCurrentSettings() ?? new StoreSettings
                {
                    CurrencySymbol = "₹",
                    DefaultTaxRate = 18.00m
                };

                current.BusinessName = txtBusinessName.Text.Trim();
                current.BusinessPhone = txtBusinessPhone.Text.Trim();
                current.BusinessEmail = txtBusinessEmail.Text.Trim();
                current.Address = txtAddress != null ? txtAddress.Text.Trim() : null;

                repo.SaveSettings(current);
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Business settings saved successfully!", isSuccess: true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
