using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Users
{
    public partial class EditUser : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtFullName;
        protected TextBox txtEmail;
        protected TextBox txtPhone;
        protected DropDownList ddlRole;
        protected DropDownList ddlStatus;
        protected Button btnSaveChanges;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadRoles();
                LoadUser();
            }
        }

        private void LoadRoles()
        {
            try
            {
                IList<Role> roles = new RolePermissionRepository().GetAllActive();
                if (ddlRole != null && roles.Count > 0)
                {
                    ddlRole.Items.Clear();
                    foreach (Role role in roles)
                    {
                        ddlRole.Items.Add(new ListItem(role.RoleName, role.RoleId.ToString()));
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadUser()
        {
            int? userId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!userId.HasValue) return;

            try
            {
                User user = new UserRepository().GetById(userId.Value);
                if (user == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "User account was not found.");
                    return;
                }

                ViewState["EditingUserId"] = user.UserId;
                txtFullName.Text = user.FullName;
                txtEmail.Text = user.Email;
                txtPhone.Text = user.Phone ?? string.Empty;
                WebFormHelpers.SelectDropDownByValue(ddlRole, user.RoleId.ToString());
                WebFormHelpers.SelectDropDownByValue(ddlStatus, user.IsActive ? "Active" : "Inactive");
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please resolve validation errors before saving user details.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Full name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "A valid email address is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Phone number is required.");
                return;
            }

            int? userId = ViewState["EditingUserId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!userId.HasValue)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing user identifier.");
                return;
            }

            try
            {
                var repo = new UserRepository();
                User existing = repo.GetById(userId.Value);
                if (existing == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "User account no longer exists.");
                    return;
                }

                int roleId;
                if (ddlRole != null && int.TryParse(ddlRole.SelectedValue, out roleId))
                    existing.RoleId = roleId;

                existing.FullName = txtFullName.Text.Trim();
                existing.Email = txtEmail.Text.Trim();
                existing.Phone = txtPhone.Text.Trim();
                existing.IsActive = ddlStatus == null ||
                                    string.Equals(ddlStatus.SelectedValue, "Active", StringComparison.OrdinalIgnoreCase);

                repo.Update(existing);
                Response.Redirect("UserManagement.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
