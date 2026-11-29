using System;
using System.Globalization;
using System.Web;
using System.Web.SessionState;
using System.Web.UI.WebControls;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Shared Web Forms helpers for query parameter parsing, session identity lookup,
    /// safe dropdown selection, and formatted numeric parsing.
    /// </summary>
    public static class WebFormHelpers
    {
        public static int? GetQueryInt(HttpRequest request, string key = "id")
        {
            if (request == null) return null;
            string raw = request.QueryString[key];
            int parsed;
            return int.TryParse(raw, out parsed) && parsed > 0 ? parsed : (int?)null;
        }

        public static int? GetCurrentUserId(HttpSessionState session)
        {
            if (session == null || session["UserId"] == null) return null;
            int userId;
            return int.TryParse(session["UserId"].ToString(), out userId) && userId > 0 ? userId : (int?)null;
        }

        public static void SelectDropDownByValue(DropDownList ddl, string value)
        {
            if (ddl == null || string.IsNullOrWhiteSpace(value)) return;
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }

        public static void SelectDropDownByText(DropDownList ddl, string text)
        {
            if (ddl == null || string.IsNullOrWhiteSpace(text)) return;
            ListItem item = ddl.Items.FindByText(text);
            if (item == null)
            {
                foreach (ListItem candidate in ddl.Items)
                {
                    if (string.Equals(candidate.Text, text, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(candidate.Value, text, StringComparison.OrdinalIgnoreCase))
                    {
                        item = candidate;
                        break;
                    }
                }
            }
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }

        public static bool TryParseDecimal(string input, out decimal value)
        {
            string cleaned = (input ?? string.Empty).Replace("₹", string.Empty).Replace(",", string.Empty).Trim();
            return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out value) ||
                   decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
        }

        public static void ShowAlert(Panel panel, Label label, string message, bool isSuccess = false)
        {
            if (panel == null || label == null) return;
            panel.Visible = true;
            if (!string.IsNullOrEmpty(panel.CssClass))
            {
                panel.CssClass = isSuccess ? "val-alert val-alert-success" : "val-alert val-alert-danger";
            }
            label.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
        }
    }
}
