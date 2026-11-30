using System;
using System.Web.UI;
using System.Web.Security;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAlert.Visible = false;

                if (Request.QueryString["reset"] == "success")
                {
                    pnlAlert.Visible = true;
                    pnlAlert.CssClass = "auth-alert-box auth-alert-success";
                    lblAlertMessage.Text = "Your password has been reset successfully. Please log in with your new password.";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                pnlAlert.Visible = true;
                lblAlertMessage.Text = "Please enter valid email and password.";
                return;
            }

            string email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;
            string password = txtPassword != null ? txtPassword.Text : string.Empty;

            // Controller validation: check required fields and formats server-side
            if (string.IsNullOrWhiteSpace(email))
            {
                pnlAlert.Visible = true;
                lblAlertMessage.Text = "Email address is required.";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                pnlAlert.Visible = true;
                lblAlertMessage.Text = "Please enter a valid email address.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                pnlAlert.Visible = true;
                lblAlertMessage.Text = "Password is required.";
                return;
            }

            AuthResult result = new AuthService().Authenticate(email, password);
            if (!result.Succeeded)
            {
                pnlAlert.Visible = true;
                lblAlertMessage.Text = result.Message;
                return;
            }

            Session.Clear();
            Session["UserId"] = result.User.UserId;
            Session["UserEmail"] = result.User.Email;
            Session["UserName"] = result.User.FullName;
            Session["UserRole"] = result.User.RoleName;
            Session["IsAuthenticated"] = true;

            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1, result.User.Email, DateTime.Now, DateTime.Now.AddMinutes(20),
                chkRemember.Checked, result.User.RoleName, FormsAuthentication.FormsCookiePath);
            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            var authCookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL || Request.IsSecureConnection,
                SameSite = System.Web.SameSiteMode.Lax,
                Path = FormsAuthentication.FormsCookiePath
            };
            if (chkRemember.Checked)
            {
                authCookie.Expires = ticket.Expiration;
            }
            Response.Cookies.Add(authCookie);

            Response.Redirect(GetSafeReturnUrl(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string GetSafeReturnUrl()
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                returnUrl.StartsWith("/", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("//", StringComparison.Ordinal) &&
                returnUrl.IndexOf("/account/login.aspx", StringComparison.OrdinalIgnoreCase) < 0 &&
                !string.Equals(returnUrl, "/login.aspx", StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl(returnUrl);
            }
            return ResolveUrl("~/Dashboard.aspx");
        }
    }
}
