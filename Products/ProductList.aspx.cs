using System;
using System.Collections.Generic;
using System.Web.UI;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public partial class ProductList : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts();
            }
        }

        private void BindProducts()
        {
            try
            {
                IList<Product> products = new ProductRepository().GetAllActive();
                if (rptProducts != null)
                {
                    rptProducts.DataSource = products;
                    rptProducts.DataBind();
                }
                if (pnlNoProducts != null)
                {
                    pnlNoProducts.Visible = products.Count == 0;
                }
            }
            catch (DataAccessException ex)
            {
                AppLogger.LogError("ProductList.BindProducts", ex);
                if (pnlNoProducts != null)
                {
                    pnlNoProducts.Visible = true;
                }
            }
        }
    }
}
