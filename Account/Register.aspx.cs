using System;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAlert.Visible = false;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please correct all validation errors.";
                return;
            }

            string storeName = txtStoreName != null ? txtStoreName.Text.Trim() : string.Empty;
            string fullName = txtFullName != null ? txtFullName.Text.Trim() : string.Empty;
            string email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;
            string password = txtPassword != null ? txtPassword.Text : string.Empty;
            string confirmPassword = txtConfirmPassword != null ? txtConfirmPassword.Text : string.Empty;
            string phone = txtPhone != null ? txtPhone.Text.Trim() : string.Empty;

            // Controller-level server-side validation
            if (string.IsNullOrWhiteSpace(storeName))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Store Name is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Full Name is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please enter a valid email address.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Password is required.";
                return;
            }

            if (password.Length < 8)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Password must be at least 8 characters.";
                return;
            }

            if (!HasStrongPassword(password))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Password must contain uppercase, lowercase, a number, and a special character.";
                return;
            }

            if (password != confirmPassword)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Passwords do not match.";
                return;
            }

            if (!chkTerms.Checked)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "You must agree to the Terms of Service to register.";
                return;
            }
            if (string.IsNullOrWhiteSpace(phone) ||
                !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+?[0-9\s\-\(\)]{8,25}$"))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please enter a valid phone number.";
                return;
            }

            if (ddlStoreCategory == null || string.IsNullOrWhiteSpace(ddlStoreCategory.SelectedValue))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please select a store category.";
                return;
            }

            try
            {
                string error = new AccountService().Register(
                    storeName, fullName, email, phone, ddlStoreCategory.SelectedValue, password);
                if (!string.IsNullOrEmpty(error))
                {
                    pnlAlert.Visible = true;
                    pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                    lblAlertMessage.Text = error;
                    return;
                }
            }
            catch (DataAccessException ex)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = ex.UserMessage;
                return;
            }

            pnlAlert.Visible = true;
            pnlAlert.CssClass = "auth-alert-box auth-alert-success";
            lblAlertMessage.Text = "Registration completed successfully. You can now sign in.";
            Response.Redirect("~/Account/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static bool HasStrongPassword(string password)
        {
            bool upper = false, lower = false, number = false, special = false;
            foreach (char character in password)
            {
                if (char.IsUpper(character)) upper = true;
                if (char.IsLower(character)) lower = true;
                if (char.IsDigit(character)) number = true;
                if (!char.IsLetterOrDigit(character)) special = true;
            }
            return password.Length >= 8 && upper && lower && number && special;
        }
    }
}
