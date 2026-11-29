using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Users
{
    public partial class AddUser : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtFullName;
        protected TextBox txtEmail;
        protected TextBox txtPhone;
        protected TextBox txtPassword;
        protected TextBox txtConfirmPassword;
        protected DropDownList ddlRole;
        protected TextBox txtNotes;
        protected Button btnCreateUser;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadRoles();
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
                    WebFormHelpers.SelectDropDownByText(ddlRole, "Staff");
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please check the form for validation errors.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "User full name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Valid email address is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Temporary password must be at least 6 characters.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Passwords do not match.");
                return;
            }

            try
            {
                int roleId;
                if (ddlRole == null || !int.TryParse(ddlRole.SelectedValue, out roleId))
                {
                    Role fallbackRole = new RolePermissionRepository().GetByName(ddlRole != null ? ddlRole.SelectedValue : "Staff");
                    roleId = fallbackRole != null ? fallbackRole.RoleId : 3;
                }

                var user = new User
                {
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone != null ? txtPhone.Text.Trim() : null,
                    PasswordHash = AuthService.HashPassword(txtPassword.Text),
                    RoleId = roleId,
                    Notes = txtNotes != null ? txtNotes.Text.Trim() : null,
                    IsActive = true
                };

                new UserRepository().Add(user);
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
