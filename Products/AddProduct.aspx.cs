using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public partial class AddProduct : Page
    {
        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected FileUpload fuProductImage;
        protected TextBox txtProductName;
        protected TextBox txtSKU;
        protected DropDownList ddlCategory;
        protected DropDownList ddlBrand;
        protected DropDownList ddlUnit;
        protected TextBox txtPurchasePrice;
        protected TextBox txtSellingPrice;
        protected TextBox txtInitialStock;
        protected TextBox txtMinStock;
        protected DropDownList ddlSupplier;
        protected TextBox txtBrand;
        protected TextBox txtDescription;
        protected TextBox txtMaxStock;
        protected Button btnSave;
        protected Button btnSaveBottom;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadDropdowns();
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                IList<Category> categories = new CategoryRepository().GetAllActive();
                if (ddlCategory != null)
                {
                    ddlCategory.Items.Clear();
                    ddlCategory.Items.Add(new ListItem("Select category", string.Empty));
                    foreach (Category cat in categories)
                    {
                        ddlCategory.Items.Add(new ListItem(cat.CategoryName, cat.CategoryId.ToString()));
                    }
                }

                IList<Brand> brands = new BrandRepository().GetAllActive();
                if (ddlBrand != null)
                {
                    ddlBrand.Items.Clear();
                    ddlBrand.Items.Add(new ListItem("Select brand", string.Empty));
                    foreach (Brand brand in brands)
                    {
                        ddlBrand.Items.Add(new ListItem(brand.BrandName, brand.BrandId.ToString()));
                    }
                }

                IList<Supplier> suppliers = new SupplierRepository().GetAllActive();
                if (ddlSupplier != null)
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please correct the errors in the form before submitting.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Product name cannot be empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "SKU code is required.");
                return;
            }

            if (string.IsNullOrEmpty(ddlCategory.SelectedValue))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a valid product category.");
                return;
            }

            if (string.IsNullOrEmpty(ddlUnit.SelectedValue))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please select a unit of measurement.");
                return;
            }

            decimal purchasePrice;
            if (!WebFormHelpers.TryParseDecimal(txtPurchasePrice.Text, out purchasePrice) || purchasePrice < 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Purchase price must be a valid non-negative number.");
                return;
            }

            decimal sellingPrice;
            if (!WebFormHelpers.TryParseDecimal(txtSellingPrice.Text, out sellingPrice) || sellingPrice < 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Selling price must be a valid non-negative number.");
                return;
            }

            if (sellingPrice < purchasePrice)
            {
                WebFormHelpers.ShowAlert(
                    pnlAlert,
                    lblAlertMessage,
                    "Selling price (₹" + sellingPrice.ToString("F2") + ") cannot be lower than purchase cost (₹" + purchasePrice.ToString("F2") + ").");
                return;
            }

            int initialStock = 0;
            if (!string.IsNullOrWhiteSpace(txtInitialStock.Text) &&
                (!int.TryParse(txtInitialStock.Text.Trim(), out initialStock) || initialStock < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Initial stock must be a non-negative integer.");
                return;
            }

            int minStock = 0;
            if (txtMinStock != null && !string.IsNullOrWhiteSpace(txtMinStock.Text) &&
                (!int.TryParse(txtMinStock.Text.Trim(), out minStock) || minStock < 0))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Minimum stock must be a non-negative integer.");
                return;
            }

            int maxStock = 100;
            if (txtMaxStock != null && !string.IsNullOrWhiteSpace(txtMaxStock.Text) &&
                (!int.TryParse(txtMaxStock.Text.Trim(), out maxStock) || maxStock <= 0 || maxStock < minStock))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Maximum stock must be a positive integer greater than or equal to minimum stock.");
                return;
            }

            try
            {
                string imageUrl = ProductImageHelper.SaveUploadedImage(fuProductImage, Server);

                int categoryId;
                int? resolvedCategoryId = int.TryParse(ddlCategory.SelectedValue, out categoryId)
                    ? categoryId
                    : new CategoryRepository().ResolveOrCreateByName(ddlCategory.SelectedItem.Text);

                int supplierId;
                int? resolvedSupplierId = ddlSupplier != null && !string.IsNullOrEmpty(ddlSupplier.SelectedValue) && int.TryParse(ddlSupplier.SelectedValue, out supplierId)
                    ? supplierId
                    : (int?)null;

                int? brandId = null;
                int selectedBrandId;
                if (txtBrand != null && !string.IsNullOrWhiteSpace(txtBrand.Text))
                {
                    brandId = new BrandRepository().ResolveOrCreateByName(txtBrand.Text);
                }
                else if (ddlBrand != null && int.TryParse(ddlBrand.SelectedValue, out selectedBrandId))
                {
                    brandId = selectedBrandId;
                }

                var product = new Product
                {
                    ProductName = txtProductName.Text.Trim(),
                    Sku = txtSKU.Text.Trim(),
                    CategoryId = resolvedCategoryId,
                    BrandId = brandId,
                    SupplierId = resolvedSupplierId,
                    UnitOfMeasure = ddlUnit.SelectedValue,
                    Description = txtDescription != null ? txtDescription.Text.Trim() : null,
                    CostPrice = purchasePrice,
                    UnitPrice = sellingPrice,
                    ReorderLevel = minStock,
                    MaxStock = maxStock,
                    ImageUrl = imageUrl,
                    IsActive = true
                };

                new ProductRepository().AddWithInitialStock(
                    product,
                    initialStock,
                    WebFormHelpers.GetCurrentUserId(Session));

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
