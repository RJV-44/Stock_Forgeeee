using System;
using System.Web;
using System.Web.UI;

namespace Stock_Forgeeee
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            EnforceAuthenticationAndAuthorization();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private void EnforceAuthenticationAndAuthorization()
        {
            string rawUrl = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;

            // Allow public pages without login
            if (rawUrl.StartsWith("~/Account/", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Landing.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Login.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Register.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Help.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/About.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Terms.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Privacy.aspx", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("~/Error/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Check State Management: Session["UserId"]
            if (Session["UserId"] == null)
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Account/Login.aspx?ReturnUrl=" + returnUrl, true);
                return;
            }

            // Role-based Access Control: Restrict Users & Roles management to System Admin
            if (rawUrl.StartsWith("~/Users/", StringComparison.OrdinalIgnoreCase))
            {
                string userRole = Session["UserRole"] as string;
                if (!string.Equals(userRole, "System Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/Dashboard.aspx?access=denied", true);
                    return;
                }
            }
        }
    }
}
