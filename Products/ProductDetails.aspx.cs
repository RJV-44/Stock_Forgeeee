using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public partial class ProductDetails : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Panel pnlProductContent;
        protected LinkButton btnToggleActive;

        protected Product CurrentProduct { get; private set; }
        protected string CurrencySymbol { get; private set; } = "₹";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadProduct();
            }
            else
            {
                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            int? productId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!productId.HasValue)
            {
                pnlProductContent.Visible = false;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing product ID.");
                return;
            }

            try
            {
                StoreSettings settings = new SettingsRepository().GetCurrentSettings();
                if (settings != null && !string.IsNullOrWhiteSpace(settings.CurrencySymbol))
                    CurrencySymbol = settings.CurrencySymbol;

                Product product = new ProductRepository().GetById(productId.Value);
                if (product == null)
                {
                    pnlProductContent.Visible = false;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product record was not found.");
                    return;
                }

                CurrentProduct = product;
                pnlProductContent.Visible = true;
                if (btnToggleActive != null)
                {
                    btnToggleActive.Text = product.IsActive ? "Deactivate Product" : "Activate Product";
                    btnToggleActive.OnClientClick = product.IsActive
                        ? "return confirm('Deactivate this product? Inactive products will not be available for new sales or purchases.');"
                        : "return true;";
                }
            }
            catch (DataAccessException ex)
            {
                pnlProductContent.Visible = false;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnToggleActive_Click(object sender, EventArgs e)
        {
            int? productId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!productId.HasValue) return;

            try
            {
                var repo = new ProductRepository();
                Product product = repo.GetById(productId.Value);
                if (product == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product record was not found.");
                    return;
                }

                bool nextState = !product.IsActive;
                repo.SetActiveStatus(product.ProductId, nextState);
                LoadProduct();
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    "Product has been " + (nextState ? "activated" : "deactivated") + ".",
                    isSuccess: true);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected string FormatCurrency(decimal amount)
        {
            return CurrencySymbol + amount.ToString("#,##0.00", new CultureInfo("en-IN"));
        }

        protected string GetStockStatusLabel()
        {
            if (CurrentProduct == null) return string.Empty;
            if (!CurrentProduct.IsActive) return "Inactive";
            if (CurrentProduct.QuantityInStock <= 0) return "Out of Stock";
            if (CurrentProduct.QuantityInStock <= CurrentProduct.ReorderLevel) return "Low Stock";
            return "In Stock";
        }

        protected int GetStockPercentage()
        {
            if (CurrentProduct == null || CurrentProduct.MaxStock <= 0) return 0;
            int pct = (int)Math.Round((decimal)CurrentProduct.QuantityInStock * 100m / CurrentProduct.MaxStock);
            if (pct < 0) return 0;
            if (pct > 100) return 100;
            return pct;
        }
    }
}
