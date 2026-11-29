using System;
using System.Web.UI;
using System.Web.Security;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                object userIdValue = Session["UserId"];
                int userId = userIdValue is int ? (int)userIdValue : 0;
                string email = Session["UserEmail"] as string ?? string.Empty;
                try
                {
                    new AuthService().RecordLogout(userId > 0 ? (int?)userId : null, email);
                }
                catch
                {
                }
            }
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Landing.aspx");
        }
    }
}
