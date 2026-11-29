using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Writes RFC-4180 CSV downloads directly from verified report row models
    /// with CSV formula-injection neutralization.
    /// </summary>
    public static class CsvExportHelper
    {
        public static void WriteCsvDownload(
            HttpResponse response,
            string fileName,
            string[] headers,
            IEnumerable<string[]> rows)
        {
            if (response == null) throw new ArgumentNullException("response");

            var sb = new StringBuilder();
            sb.AppendLine(FormatRow(headers));

            if (rows != null)
            {
                foreach (string[] row in rows)
                {
                    sb.AppendLine(FormatRow(row));
                }
            }

            byte[] utf8Bytes = Encoding.UTF8.GetBytes(sb.ToString());
            byte[] bom = Encoding.UTF8.GetPreamble();

            response.Clear();
            response.Buffer = true;
            response.ContentType = "text/csv; charset=utf-8";
            response.AddHeader("Content-Disposition", "attachment; filename=\"" + SanitizeFileName(fileName) + "\"");
            response.BinaryWrite(bom);
            response.BinaryWrite(utf8Bytes);
            response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        private static string FormatRow(string[] fields)
        {
            if (fields == null || fields.Length == 0) return string.Empty;
            var parts = new string[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                parts[i] = EscapeCell(fields[i]);
            }
            return string.Join(",", parts);
        }

        private static string EscapeCell(string value)
        {
            string cell = value ?? string.Empty;
            if (cell.Length > 0 && (cell[0] == '=' || cell[0] == '+' || cell[0] == '-' || cell[0] == '@'))
            {
                cell = "'" + cell;
            }
            return "\"" + cell.Replace("\"", "\"\"") + "\"";
        }

        private static string SanitizeFileName(string fileName)
        {
            string name = string.IsNullOrWhiteSpace(fileName) ? "report.csv" : fileName.Trim();
            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                name = name.Replace(invalid, '_');
            }
            return name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? name : name + ".csv";
        }
    }
}
