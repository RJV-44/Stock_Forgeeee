using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Users
{
    public partial class RolesPermissions : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;

        protected DropDownList ddlRoles;
        protected Literal litRoleDescription;
        protected Repeater rptPermissionsMatrix;
        protected Button btnSaveChanges;

        protected int SelectedRoleId
        {
            get
            {
                object val = ViewState["SelectedRoleId"];
                return val is int ? (int)val : 1;
            }
            set { ViewState["SelectedRoleId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadRoles();
                LoadPermissionsMatrix();
            }
        }

        private void LoadRoles()
        {
            try
            {
                var repo = new RolePermissionRepository();
                var roles = repo.GetAll();
                ddlRoles.Items.Clear();
                foreach (Role r in roles)
                {
                    ddlRoles.Items.Add(new ListItem(r.RoleName, r.RoleId.ToString()));
                }

                if (ddlRoles.Items.Count > 0)
                {
                    SelectedRoleId = Convert.ToInt32(ddlRoles.Items[0].Value);
                    UpdateRoleDescription();
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlRoles.SelectedValue, out int rId))
            {
                SelectedRoleId = rId;
                UpdateRoleDescription();
                LoadPermissionsMatrix();
            }
        }

        private void UpdateRoleDescription()
        {
            try
            {
                var role = new RolePermissionRepository().GetById(SelectedRoleId);
                if (role != null)
                {
                    litRoleDescription.Text = "<strong>" + Server.HtmlEncode(role.RoleName) + ":</strong> " +
                        Server.HtmlEncode(!string.IsNullOrWhiteSpace(role.Description) ? role.Description : "Role permissions define system access levels.");
                }
            }
            catch (Exception)
            {
                litRoleDescription.Text = "Role permissions define system access levels.";
            }
        }

        private void LoadPermissionsMatrix()
        {
            try
            {
                var repo = new RolePermissionRepository();
                var permissions = repo.GetPermissionsForRole(SelectedRoleId);

                rptPermissionsMatrix.DataSource = permissions;
                rptPermissionsMatrix.DataBind();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            try
            {
                var grants = new Dictionary<int, bool>();

                foreach (RepeaterItem item in rptPermissionsMatrix.Items)
                {
                    var hdnPermissionId = item.FindControl("hdnPermissionId") as HiddenField;
                    var chkGranted = item.FindControl("chkGranted") as CheckBox;

                    if (hdnPermissionId != null && chkGranted != null && int.TryParse(hdnPermissionId.Value, out int permId))
                    {
                        grants[permId] = chkGranted.Checked;
                    }
                }

                new RolePermissionRepository().SaveRolePermissions(SelectedRoleId, grants);
                LoadPermissionsMatrix();
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Permissions updated successfully for " + ddlRoles.SelectedItem.Text + ".", true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
