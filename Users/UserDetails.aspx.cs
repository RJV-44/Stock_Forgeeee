using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Users
{
    public partial class UserDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlUserBody;

        protected Literal litBreadcrumbName;
        protected Literal litHeaderName;
        protected Literal litStatusBadge;

        protected Literal litAvatarInitials;
        protected Literal litCardFullName;
        protected Literal litCardEmail;
        protected Literal litCardPhone;

        protected Literal litInfoFullName;
        protected Literal litInfoEmail;
        protected Literal litInfoPhone;
        protected Literal litInfoNotes;

        protected Literal litAccountRole;
        protected Literal litAccountLastLogin;
        protected Literal litAccountCreated;
        protected Literal litAccountStatus;

        protected Repeater rptPermissions;
        protected Repeater rptLoginHistory;
        protected Panel pnlNoHistory;

        protected string EditUserUrl { get; private set; } = "#";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadUserDetails();
            }
        }

        private void LoadUserDetails()
        {
            int? userId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!userId.HasValue)
            {
                if (pnlUserBody != null) pnlUserBody.Visible = false;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing user identifier.");
                return;
            }

            try
            {
                var userRepo = new UserRepository();
                User user = userRepo.GetById(userId.Value);
                if (user == null)
                {
                    if (pnlUserBody != null) pnlUserBody.Visible = false;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "User account was not found.");
                    return;
                }

                if (pnlUserBody != null) pnlUserBody.Visible = true;
                EditUserUrl = ResolveUrl("~/Users/EditUser.aspx?id=" + user.UserId);

                if (litBreadcrumbName != null) litBreadcrumbName.Text = Server.HtmlEncode(user.FullName);
                if (litHeaderName != null) litHeaderName.Text = Server.HtmlEncode(user.FullName);

                if (litStatusBadge != null)
                {
                    litStatusBadge.Text = user.IsActive
                        ? "<span class=\"sf-pill sf-pill-success\">Active</span>"
                        : "<span class=\"sf-pill sf-pill-danger\" style=\"background:#FEE2E2;color:#DC2626;\">Inactive</span>";
                }

                string initials = GetInitials(user.FullName);
                if (litAvatarInitials != null) litAvatarInitials.Text = Server.HtmlEncode(initials);
                if (litCardFullName != null) litCardFullName.Text = Server.HtmlEncode(user.FullName);
                if (litCardEmail != null) litCardEmail.Text = Server.HtmlEncode(user.Email);
                if (litCardPhone != null) litCardPhone.Text = Server.HtmlEncode(user.Phone ?? "-");

                if (litInfoFullName != null) litInfoFullName.Text = Server.HtmlEncode(user.FullName);
                if (litInfoEmail != null) litInfoEmail.Text = Server.HtmlEncode(user.Email);
                if (litInfoPhone != null) litInfoPhone.Text = Server.HtmlEncode(user.Phone ?? "-");
                if (litInfoNotes != null) litInfoNotes.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(user.Notes) ? "None" : user.Notes);

                if (litAccountRole != null) litAccountRole.Text = Server.HtmlEncode(user.RoleName ?? "Staff");
                if (litAccountLastLogin != null) litAccountLastLogin.Text = user.LastLoginAt.HasValue ? user.LastLoginAt.Value.ToString("dd MMM yyyy, hh:mm tt") : "Never";
                if (litAccountCreated != null) litAccountCreated.Text = user.CreatedAt.ToString("dd MMM yyyy");
                if (litAccountStatus != null) litAccountStatus.Text = user.IsActive ? "Active" : "Inactive";

                // Load permissions granted to user's role
                var permRepo = new RolePermissionRepository();
                var perms = permRepo.GetPermissionsForRole(user.RoleId);
                var grantedList = new List<RolePermission>();
                foreach (var p in perms)
                {
                    if (p.IsGranted) grantedList.Add(p);
                }
                if (rptPermissions != null)
                {
                    rptPermissions.DataSource = grantedList;
                    rptPermissions.DataBind();
                }

                // Load user login history
                var history = userRepo.GetLoginHistory(user.UserId, 10);
                if (rptLoginHistory != null)
                {
                    rptLoginHistory.DataSource = history;
                    rptLoginHistory.DataBind();
                }
                if (pnlNoHistory != null) pnlNoHistory.Visible = history == null || history.Count == 0;
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "U";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpperInvariant();
            return parts[0].Length >= 2 ? parts[0].Substring(0, 2).ToUpperInvariant() : parts[0].ToUpperInvariant();
        }
    }
}
