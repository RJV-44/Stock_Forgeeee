using System;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Validates, stores, and safely resolves uploaded product images under App_Data/ProductImages.
    /// </summary>
    public static class ProductImageHelper
    {
        public const int MaxImageBytes = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public static string SaveUploadedImage(FileUpload fileUpload, HttpServerUtility server)
        {
            if (fileUpload == null || !fileUpload.HasFile)
                return null;

            string extension = (Path.GetExtension(fileUpload.FileName) ?? string.Empty).ToLowerInvariant();
            bool allowed = false;
            for (int i = 0; i < AllowedExtensions.Length; i++)
            {
                if (extension == AllowedExtensions[i])
                {
                    allowed = true;
                    break;
                }
            }

            if (!allowed)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Product image must be a JPG, PNG, GIF, or WEBP file.");
            }

            if (fileUpload.PostedFile == null || fileUpload.PostedFile.ContentLength <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Uploaded image file is empty.");
            }

            if (fileUpload.PostedFile.ContentLength > MaxImageBytes)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Product image cannot exceed 2 MB.");
            }

            string folder = server.MapPath("~/App_Data/ProductImages");
            Directory.CreateDirectory(folder);

            string fileName = "prod-" + Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(folder, fileName);
            fileUpload.SaveAs(fullPath);

            return "~/App_Data/ProductImages/" + fileName;
        }

        public static string ResolveStoredImagePath(string imageUrl, HttpServerUtility server)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || server == null)
                return null;

            string baseFolder = Path.GetFullPath(server.MapPath("~/App_Data/ProductImages"));
            string candidate = imageUrl.StartsWith("~/", StringComparison.Ordinal)
                ? server.MapPath(imageUrl)
                : Path.Combine(baseFolder, Path.GetFileName(imageUrl));

            string fullCandidate = Path.GetFullPath(candidate);
            if (!fullCandidate.StartsWith(baseFolder, StringComparison.OrdinalIgnoreCase))
                return null;

            return File.Exists(fullCandidate) ? fullCandidate : null;
        }

        public static string GetContentType(string filePath)
        {
            string ext = (Path.GetExtension(filePath) ?? string.Empty).ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".webp":
                    return "image/webp";
                default:
                    return "application/octet-stream";
            }
        }
    }
}
