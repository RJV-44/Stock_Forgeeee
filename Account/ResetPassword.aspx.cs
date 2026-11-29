using System;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class ResetPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAlert.Visible = false;
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please correct the errors in the password fields.";
                return;
            }

            string newPassword = txtNewPassword != null ? txtNewPassword.Text : string.Empty;
            string confirmPassword = txtConfirmPassword != null ? txtConfirmPassword.Text : string.Empty;

            // Controller validation
            if (string.IsNullOrEmpty(newPassword))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "New password is required.";
                return;
            }

            if (newPassword.Length < 6)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Password must be at least 6 characters long.";
                return;
            }

            if (newPassword != confirmPassword)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Passwords do not match.";
                return;
            }
            if (!HasStrongPassword(newPassword))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Password must contain uppercase, lowercase, a number, and a special character.";
                return;
            }

            try
            {
                string token = Request.QueryString["token"];
                if (string.IsNullOrWhiteSpace(token) ||
                    !new AccountService().ResetPassword(token, newPassword))
                {
                    pnlAlert.Visible = true;
                    pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                    lblAlertMessage.Text = "This password reset link is invalid or has expired.";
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
            lblAlertMessage.Text = "Your password has been successfully updated.";
            Response.Redirect("~/Account/Login.aspx", false);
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
