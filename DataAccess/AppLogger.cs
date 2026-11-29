using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Thread-safe centralized application and database error logger.
    /// Writes sanitized diagnostics to App_Data/Logs and System.Diagnostics.Trace
    /// without exposing sensitive credentials or raw stack traces to the browser.
    /// </summary>
    public static class AppLogger
    {
        private static readonly object SyncRoot = new object();

        public static string LogError(string operation, Exception exception, string context = null)
        {
            string errorId = "ERR-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" +
                             Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();

            var sb = new StringBuilder();
            sb.AppendFormat("[{0:yyyy-MM-dd HH:mm:ss} UTC] [ERROR] [{1}] Operation: {2}",
                DateTime.UtcNow, errorId, operation ?? "Unknown");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(context))
            {
                sb.AppendLine("Context: " + context);
            }

            if (exception != null)
            {
                sb.AppendLine("ExceptionType: " + exception.GetType().FullName);
                sb.AppendLine("Message: " + exception.Message);
                if (exception.InnerException != null)
                {
                    sb.AppendLine("InnerException: " + exception.InnerException.GetType().FullName +
                                  " - " + exception.InnerException.Message);
                }
                sb.AppendLine("StackTrace: " + exception.StackTrace);
            }

            sb.AppendLine(new string('-', 72));
            WriteEntry(sb.ToString(), isError: true);
            return errorId;
        }

        public static void LogWarning(string operation, string message)
        {
            string entry = string.Format("[{0:yyyy-MM-dd HH:mm:ss} UTC] [WARN] {1}: {2}{3}",
                DateTime.UtcNow, operation ?? "General", message ?? string.Empty, Environment.NewLine);
            WriteEntry(entry, isError: false);
        }

        public static void LogInfo(string operation, string message)
        {
            string entry = string.Format("[{0:yyyy-MM-dd HH:mm:ss} UTC] [INFO] {1}: {2}{3}",
                DateTime.UtcNow, operation ?? "General", message ?? string.Empty, Environment.NewLine);
            WriteEntry(entry, isError: false);
        }

        private static void WriteEntry(string entry, bool isError)
        {
            if (isError)
                Trace.TraceError(entry);
            else
                Trace.TraceInformation(entry);

            try
            {
                string logDirectory = ResolveLogDirectory();
                if (string.IsNullOrWhiteSpace(logDirectory))
                    return;

                Directory.CreateDirectory(logDirectory);
                string filePath = Path.Combine(
                    logDirectory,
                    "stockforge-" + DateTime.UtcNow.ToString("yyyy-MM-dd") + ".log");

                lock (SyncRoot)
                {
                    File.AppendAllText(filePath, entry, Encoding.UTF8);
                }
            }
            catch
            {
                // Logging must never crash the application.
            }
        }

        private static string ResolveLogDirectory()
        {
            try
            {
                HttpContext context = HttpContext.Current;
                if (context != null && context.Server != null)
                {
                    return context.Server.MapPath("~/App_Data/Logs");
                }
            }
            catch
            {
                // Fall back to AppDomain base directory when outside an HTTP request.
            }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return string.IsNullOrWhiteSpace(baseDir)
                ? null
                : Path.Combine(baseDir, "App_Data", "Logs");
        }
    }
}
