using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public partial class EditProduct : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected TextBox txtProductName;
        protected TextBox txtSKU;
        protected TextBox txtBrand;
        protected DropDownList ddlCategory;
        protected DropDownList ddlSupplier;
        protected DropDownList ddlUnit;
        protected TextBox txtPurchasePrice;
        protected TextBox txtSellingPrice;
        protected TextBox txtStockQty;
        protected TextBox txtMinStock;
        protected TextBox txtMaxStock;
        protected TextBox txtReorderLevel;
        protected TextBox txtDescription;
        protected Button btnUpdateProduct;
        protected LinkButton btnSaveTop;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadDropdowns();
                LoadProduct();
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                IList<Category> categories = new CategoryRepository().GetAllActive();
                if (ddlCategory != null && categories.Count > 0)
                {
                    ddlCategory.Items.Clear();
                    foreach (Category cat in categories)
                    {
                        ddlCategory.Items.Add(new ListItem(cat.CategoryName, cat.CategoryId.ToString()));
                    }
                }

                IList<Supplier> suppliers = new SupplierRepository().GetAllActive();
                if (ddlSupplier != null && suppliers.Count > 0)
                {
                    ddlSupplier.Items.Clear();
                    ddlSupplier.Items.Add(new ListItem("Select supplier", string.Empty));
                    foreach (Supplier sup in suppliers)
                    {
                        ddlSupplier.Items.Add(new ListItem(sup.SupplierName, sup.SupplierId.ToString()));
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void LoadProduct()
        {
            int? productId = WebFormHelpers.GetQueryInt(Request, "id");
            if (!productId.HasValue) return;

            try
            {
                Product product = new ProductRepository().GetById(productId.Value);
                if (product == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product record was not found.");
                    return;
                }

                ViewState["EditingProductId"] = product.ProductId;
                txtProductName.Text = product.ProductName;
                txtSKU.Text = product.Sku;
                if (txtBrand != null) txtBrand.Text = product.BrandName ?? string.Empty;
                if (txtDescription != null) txtDescription.Text = product.Description ?? string.Empty;
                if (txtPurchasePrice != null) txtPurchasePrice.Text = product.CostPrice.ToString("F2");
                if (txtSellingPrice != null) txtSellingPrice.Text = product.UnitPrice.ToString("F2");
                if (txtStockQty != null) txtStockQty.Text = product.QuantityInStock.ToString();
                if (txtMinStock != null) txtMinStock.Text = product.ReorderLevel.ToString();
                if (txtReorderLevel != null) txtReorderLevel.Text = product.ReorderLevel.ToString();
                if (txtMaxStock != null) txtMaxStock.Text = product.MaxStock.ToString();

                if (product.CategoryId.HasValue)
                    WebFormHelpers.SelectDropDownByValue(ddlCategory, product.CategoryId.Value.ToString());
                if (product.SupplierId.HasValue)
                    WebFormHelpers.SelectDropDownByValue(ddlSupplier, product.SupplierId.Value.ToString());
                WebFormHelpers.SelectDropDownByValue(ddlUnit, product.UnitOfMeasure);
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnSaveTop_Click(object sender, EventArgs e)
        {
            btnUpdateProduct_Click(sender, e);
        }

        protected void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please correct the validation errors before saving changes.");
                return;
            }

            if (txtProductName != null && string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product name cannot be empty.");
                return;
            }

            if (txtSKU != null && string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "SKU code is required.");
                return;
            }

            decimal purchasePrice = 0m, sellingPrice = 0m;
            if (txtPurchasePrice != null && (!WebFormHelpers.TryParseDecimal(txtPurchasePrice.Text, out purchasePrice) || purchasePrice < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid purchase price value.");
                return;
            }

            if (txtSellingPrice != null && (!WebFormHelpers.TryParseDecimal(txtSellingPrice.Text, out sellingPrice) || sellingPrice < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid selling price value.");
                return;
            }

            int? productId = ViewState["EditingProductId"] as int? ?? WebFormHelpers.GetQueryInt(Request, "id");
            if (!productId.HasValue)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Missing product identifier.");
                return;
            }

            try
            {
                var repo = new ProductRepository();
                Product existing = repo.GetById(productId.Value);
                if (existing == null)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product record no longer exists.");
                    return;
                }

                int minStock = existing.ReorderLevel;
                if (txtMinStock != null && int.TryParse(txtMinStock.Text.Trim(), out minStock) && minStock < 0)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Minimum stock must be non-negative.");
                    return;
                }

                int maxStock = existing.MaxStock;
                if (txtMaxStock != null && int.TryParse(txtMaxStock.Text.Trim(), out maxStock) && maxStock < minStock)
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Maximum stock cannot be less than minimum stock.");
                    return;
                }

                int categoryId;
                int? resolvedCategoryId = ddlCategory != null && int.TryParse(ddlCategory.SelectedValue, out categoryId)
                    ? categoryId
                    : existing.CategoryId;

                int supplierId;
                int? resolvedSupplierId = ddlSupplier != null && int.TryParse(ddlSupplier.SelectedValue, out supplierId)
                    ? supplierId
                    : (int?)null;

                int? brandId = txtBrand != null && !string.IsNullOrWhiteSpace(txtBrand.Text)
                    ? new BrandRepository().ResolveOrCreateByName(txtBrand.Text)
                    : existing.BrandId;

                existing.ProductName = txtProductName.Text.Trim();
                existing.Sku = txtSKU.Text.Trim();
                existing.CategoryId = resolvedCategoryId;
                existing.SupplierId = resolvedSupplierId;
                existing.BrandId = brandId;
                existing.UnitOfMeasure = ddlUnit != null ? ddlUnit.SelectedValue : existing.UnitOfMeasure;
                existing.Description = txtDescription != null ? txtDescription.Text.Trim() : existing.Description;
                existing.CostPrice = purchasePrice;
                existing.UnitPrice = sellingPrice;
                existing.ReorderLevel = minStock;
                existing.MaxStock = maxStock;

                repo.Update(existing);
                Response.Redirect("ProductList.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }
    }
}
