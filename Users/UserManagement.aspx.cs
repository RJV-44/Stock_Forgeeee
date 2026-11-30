using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Users
{
    public partial class UserManagement : Page
    {
        private const int DefaultPageSize = 10;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;

        protected Literal litTotalUsers;
        protected Literal litActiveUsers;
        protected Literal litInactiveUsers;
        protected Literal litAdminUsers;

        protected TextBox txtSearch;
        protected DropDownList ddlRoleFilter;
        protected DropDownList ddlStatusFilter;
        protected DropDownList ddlSort;
        protected Button btnApplyFilters;
        protected Button btnClearFilters;

        protected Repeater rptUsers;
        protected Panel pnlNoUsers;
        protected LinkButton btnPrevPage;
        protected LinkButton btnNextPage;
        protected Repeater rptPageNumbers;

        protected int FilteredCount { get; private set; }
        protected int StartRowIndex { get; private set; }
        protected int EndRowIndex { get; private set; }
        protected int TotalPages { get; private set; }

        protected int CurrentPage
        {
            get
            {
                object val = ViewState["CurrentPage"];
                return val is int ? (int)val : 1;
            }
            set { ViewState["CurrentPage"] = value < 1 ? 1 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadRolesDropdown();
                CurrentPage = 1;
                BindUsers();
            }
        }

        private void LoadRolesDropdown()
        {
            try
            {
                var roles = new RolePermissionRepository().GetAll();
                ddlRoleFilter.Items.Clear();
                ddlRoleFilter.Items.Add(new ListItem("All Roles", ""));
                foreach (Role r in roles)
                {
                    ddlRoleFilter.Items.Add(new ListItem(r.RoleName, r.RoleId.ToString()));
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("UserManagement.LoadRolesDropdown", ex);
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindUsers();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindUsers();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = string.Empty;
            if (ddlRoleFilter != null) ddlRoleFilter.SelectedIndex = 0;
            if (ddlStatusFilter != null) ddlStatusFilter.SelectedIndex = 0;
            if (ddlSort != null) ddlSort.SelectedIndex = 0;
            CurrentPage = 1;
            BindUsers();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                BindUsers();
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                BindUsers();
            }
        }

        protected void PageNumber_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            int targetPage;
            if (btn != null && int.TryParse(btn.CommandArgument, out targetPage))
            {
                CurrentPage = targetPage;
                BindUsers();
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "ToggleActive", StringComparison.OrdinalIgnoreCase))
                return;

            int userId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId) || userId <= 0)
                return;

            try
            {
                var repo = new UserRepository();
                User user = repo.GetById(userId);
                if (user == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "User record was not found.");
                    return;
                }

                bool nextStatus = !user.IsActive;
                repo.SetActiveStatus(userId, nextStatus);
                BindUsers();
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    user.FullName + " is now " + (nextStatus ? "Active" : "Inactive") + ".",
                    true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void BindUsers()
        {
            try
            {
                string query = txtSearch != null ? txtSearch.Text.Trim() : null;
                int? roleId = null;
                if (ddlRoleFilter != null && !string.IsNullOrWhiteSpace(ddlRoleFilter.SelectedValue))
                {
                    int rId;
                    if (int.TryParse(ddlRoleFilter.SelectedValue, out rId))
                        roleId = rId;
                }

                string status = ddlStatusFilter != null && !string.IsNullOrWhiteSpace(ddlStatusFilter.SelectedValue)
                    ? ddlStatusFilter.SelectedValue
                    : null;
                string sort = ddlSort != null ? ddlSort.SelectedValue : "name_asc";

                var repo = new UserRepository();
                UserSearchResult result = repo.GetPagedSummaries(
                    query, roleId, status, sort, CurrentPage, DefaultPageSize);

                FilteredCount = result.FilteredCount;
                TotalPages = FilteredCount == 0
                    ? 1
                    : (int)Math.Ceiling(FilteredCount / (double)DefaultPageSize);

                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages;
                    result = repo.GetPagedSummaries(query, roleId, status, sort, CurrentPage, DefaultPageSize);
                }

                StartRowIndex = FilteredCount == 0 ? 0 : ((CurrentPage - 1) * DefaultPageSize) + 1;
                EndRowIndex = Math.Min(CurrentPage * DefaultPageSize, FilteredCount);

                if (litTotalUsers != null) litTotalUsers.Text = result.TotalUsers.ToString("N0");
                if (litActiveUsers != null) litActiveUsers.Text = result.ActiveUsers.ToString("N0");
                if (litInactiveUsers != null) litInactiveUsers.Text = result.InactiveUsers.ToString("N0");
                if (litAdminUsers != null) litAdminUsers.Text = result.AdminUsers.ToString("N0");

                if (rptUsers != null)
                {
                    rptUsers.DataSource = result.Items;
                    rptUsers.DataBind();
                }
                if (pnlNoUsers != null) pnlNoUsers.Visible = result.Items.Count == 0;

                if (btnPrevPage != null) btnPrevPage.Enabled = CurrentPage > 1;
                if (btnNextPage != null) btnNextPage.Enabled = CurrentPage < TotalPages;

                var pages = new List<int>();
                for (int i = 1; i <= TotalPages; i++) pages.Add(i);
                if (rptPageNumbers != null)
                {
                    rptPageNumbers.DataSource = pages;
                    rptPageNumbers.DataBind();
                }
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

        protected string FormatLastLogin(object val)
        {
            if (val == null || val == DBNull.Value) return "Never";
            DateTime dt = Convert.ToDateTime(val);
            if (dt == DateTime.MinValue) return "Never";
            if (dt.Date == DateTime.Today) return "Today " + dt.ToString("hh:mm tt");
            return dt.ToString("dd MMM yyyy, hh:mm tt");
        }
    }
}
