using System;
using System.Web;
using System.Web.SessionState;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public class ProductImage : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            if (context == null ||
                context.Session == null ||
                context.Session["IsAuthenticated"] as bool? != true)
            {
                context.Response.StatusCode = 401;
                return;
            }

            int productId;
            if (!int.TryParse(context.Request.QueryString["id"], out productId) || productId <= 0)
            {
                context.Response.StatusCode = 404;
                return;
            }

            try
            {
                Product product = new ProductRepository().GetById(productId);
                if (product == null || string.IsNullOrWhiteSpace(product.ImageUrl))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                string path = ProductImageHelper.ResolveStoredImagePath(product.ImageUrl, context.Server);
                if (string.IsNullOrEmpty(path))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                context.Response.ContentType = ProductImageHelper.GetContentType(path);
                context.Response.Cache.SetCacheability(HttpCacheability.Private);
                context.Response.WriteFile(path);
            }
            catch (DataAccessException)
            {
                context.Response.StatusCode = 500;
            }
        }
    }
}
