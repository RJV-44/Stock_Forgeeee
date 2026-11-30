using System;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class ForgotPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAlert.Visible = false;
            }
        }

        protected void btnSendResetLink_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please enter a valid email address.";
                return;
            }

            string email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;

            // Controller validation
            if (string.IsNullOrWhiteSpace(email))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Email address is required.";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "auth-alert-box auth-alert-danger";
                lblAlertMessage.Text = "Please enter a valid email address.";
                return;
            }

            try
            {
                var resetBaseBuilder = new UriBuilder(
                    Request.Url.GetLeftPart(UriPartial.Authority) +
                    ResolveUrl("~/Account/ResetPassword.aspx"));
                if (Global.IsHttpsEnforcementEnabled(Context) || Global.IsHttpsRequest(Request))
                {
                    resetBaseBuilder.Scheme = Uri.UriSchemeHttps;
                    if (resetBaseBuilder.Port == 80)
                        resetBaseBuilder.Port = -1;
                }

                string resetUrl = new AccountService().CreatePasswordReset(
                    email,
                    resetBaseBuilder.Uri);
                // Do not reveal whether an account exists or is active.
            }
            catch
            {
                // Generic response prevents database and mail configuration details from leaking.
            }

            pnlAlert.Visible = true;
            pnlAlert.CssClass = "auth-alert-box auth-alert-success";
            lblAlertMessage.Text = "If that account is active, password reset instructions have been sent.";
            txtEmail.Text = string.Empty;
        }
    }
}
