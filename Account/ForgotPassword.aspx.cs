using System;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class ForgotPassword : Page
    {
        private const string SessionResetEmailKey = "StockForge_ResetEmail";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAlert.Visible = false;
                ShowEmailStep();
            }
        }

        protected void btnSendOtp_Click(object sender, EventArgs e)
        {
            Page.Validate("EmailGroup");
            if (!Page.IsValid)
            {
                ShowAlert("Please enter a valid email address.", false);
                return;
            }

            string email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                ShowAlert("Please enter a valid email address.", false);
                return;
            }

            try
            {
                bool sent = new AccountService().SendPasswordResetOtp(email);
                // Save target email in Session for Step 2
                Session[SessionResetEmailKey] = email;

                ShowResetStep(email);
                ShowAlert("A 6-digit verification code has been sent to your email address.", true);
            }
            catch (Exception ex)
            {
                AppLogger.LogError("ForgotPassword.btnSendOtp_Click", ex);
                ShowAlert("Unable to send verification code. Please check your network and try again.", false);
            }
        }

        protected void btnVerifyAndReset_Click(object sender, EventArgs e)
        {
            Page.Validate("ResetGroup");
            if (!Page.IsValid)
            {
                ShowAlert("Please check the fields and try again.", false);
                return;
            }

            string email = Session[SessionResetEmailKey] as string;
            if (string.IsNullOrWhiteSpace(email))
            {
                email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowAlert("Your session has expired. Please restart the reset process.", false);
                ShowEmailStep();
                return;
            }

            string otp = txtOtp != null ? txtOtp.Text.Trim() : string.Empty;
            string newPassword = txtNewPassword != null ? txtNewPassword.Text : string.Empty;
            string confirmPassword = txtConfirmPassword != null ? txtConfirmPassword.Text : string.Empty;

            if (string.IsNullOrWhiteSpace(otp) || otp.Length != 6)
            {
                ShowAlert("Please enter the 6-digit verification code sent to your email.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                ShowAlert("Password must be at least 8 characters long.", false);
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowAlert("Passwords do not match.", false);
                return;
            }

            if (!HasStrongPassword(newPassword))
            {
                ShowAlert("Password must contain uppercase, lowercase, a number, and a special character.", false);
                return;
            }

            try
            {
                string errorMessage;
                bool success = new AccountService().ResetPasswordWithOtp(email, otp, newPassword, out errorMessage);

                if (success)
                {
                    Session.Remove(SessionResetEmailKey);
                    // Redirect to login with success indicator
                    Response.Redirect("~/Account/Login.aspx?reset=success", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ShowAlert(errorMessage ?? "Invalid or expired code. Please try again.", false);
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("ForgotPassword.btnVerifyAndReset_Click", ex);
                ShowAlert("An error occurred while resetting your password. Please try again.", false);
            }
        }

        protected void btnResendOtp_Click(object sender, EventArgs e)
        {
            ShowEmailStep();
            ShowAlert("You can re-enter or confirm your email to receive a new code.", true);
        }

        private void ShowEmailStep()
        {
            pnlStepEmail.Visible = true;
            pnlStepReset.Visible = false;
        }

        private void ShowResetStep(string email)
        {
            pnlStepEmail.Visible = false;
            pnlStepReset.Visible = true;
            litTargetEmail.Text = Server.HtmlEncode(email);
            txtOtp.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = isSuccess ? "auth-alert-box auth-alert-success" : "auth-alert-box auth-alert-danger";
            lblAlertMessage.Text = message;
        }

        private static bool HasStrongPassword(string password)
        {
            bool upper = false, lower = false, number = false, special = false;
            foreach (char ch in password)
            {
                if (char.IsUpper(ch)) upper = true;
                else if (char.IsLower(ch)) lower = true;
                else if (char.IsDigit(ch)) number = true;
                else if (!char.IsWhiteSpace(ch)) special = true;
            }
            return upper && lower && number && special;
        }
    }
}
