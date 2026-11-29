using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Account
{
    public partial class MyProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            int userId;
            if (Session["UserId"] == null || !int.TryParse(Session["UserId"].ToString(), out userId))
                return;

            try
            {
                string fullName, email, phone, profilePic, roleName;
                bool isActive;
                DateTime? lastLoginAt;
                DateTime createdAt;
                if (!new AccountService().GetProfile(userId, out fullName, out email, out phone,
                    out profilePic, out roleName, out isActive, out lastLoginAt, out createdAt))
                    return;

                txtFullName.Text = fullName;
                txtEmail.Text = email;
                txtPhone.Text = phone;
                if (txtRole != null) txtRole.Text = roleName;
            }
            catch (DataAccessException ex)
            {
                ShowAlert(ex.UserMessage);
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowAlert("Please address all profile validation errors.");
                return;
            }

            // Server-side controller validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowAlert("Full name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                ShowAlert("Phone number cannot be blank.");
                return;
            }

            int userId;
            if (Session["UserId"] == null || !int.TryParse(Session["UserId"].ToString(), out userId))
            {
                ShowAlert("Your session is invalid. Please sign in again.");
                return;
            }

            string profilePic = null;
            if (fuProfileImage != null && fuProfileImage.HasFile)
            {
                string extension = Path.GetExtension(fuProfileImage.FileName).ToLowerInvariant();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    ShowAlert("Profile image must be a JPG or PNG file.");
                    return;
                }
                if (fuProfileImage.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    ShowAlert("Profile image cannot exceed 2 MB.");
                    return;
                }

                string folder = Server.MapPath("~/App_Data/ProfileImages");
                Directory.CreateDirectory(folder);
                string fileName = "user-" + userId + "-" + Guid.NewGuid().ToString("N") + extension;
                fuProfileImage.SaveAs(Path.Combine(folder, fileName));
                profilePic = "~/App_Data/ProfileImages/" + fileName;
            }

            try
            {
                if (!new AccountService().UpdateProfile(
                    userId, txtFullName.Text.Trim(), txtPhone.Text.Trim(), profilePic))
                {
                    ShowAlert("Profile details could not be updated.");
                    return;
                }

                Session["UserName"] = txtFullName.Text.Trim();
                ShowSuccess("Profile details updated successfully!");
            }
            catch (DataAccessException ex)
            {
                ShowAlert(ex.UserMessage);
            }
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            int userId;
            if (Session["UserId"] == null || !int.TryParse(Session["UserId"].ToString(), out userId))
            {
                ShowAlert("Your session is invalid. Please sign in again.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                txtNewPassword.Text != txtConfirmPassword.Text)
            {
                ShowAlert("Enter the current password and matching new passwords.");
                return;
            }
            if (!HasStrongPassword(txtNewPassword.Text))
            {
                ShowAlert("The new password must contain uppercase, lowercase, a number, and a special character.");
                return;
            }

            try
            {
                if (!new AccountService().ChangePassword(userId,
                    txtCurrentPassword.Text, txtNewPassword.Text))
                {
                    ShowAlert("The current password is incorrect.");
                    return;
                }

                txtCurrentPassword.Text = txtNewPassword.Text = txtConfirmPassword.Text = string.Empty;
                ShowSuccess("Password changed successfully.");
            }
            catch (DataAccessException ex)
            {
                ShowAlert(ex.UserMessage);
            }
        }

        private static bool HasStrongPassword(string password)
        {
            bool upper = false, lower = false, number = false, special = false;
            foreach (char character in password)
            {
                if (char.IsUpper(character)) upper = true;
                if (char.IsLower(character)) lower = true;
                if (char.IsDigit(character)) number = true;
                if (!char.IsLetterOrDigit(character)) special = true;
            }
            return password.Length >= 8 && upper && lower && number && special;
        }

        private void ShowSuccess(string message)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = "val-alert val-alert-success";
            lblAlertMessage.Text = message;
        }

        private void ShowAlert(string message)
        {
            if (pnlAlert != null && lblAlertMessage != null)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "val-alert val-alert-danger";
                lblAlertMessage.Text = message;
            }
        }
    }
}
