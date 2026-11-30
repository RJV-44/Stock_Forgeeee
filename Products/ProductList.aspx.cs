using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Products
{
    public partial class ProductList : Page
    {
        private const int DefaultPageSize = 10;

        protected int TotalProductsCount { get; private set; }
        protected int ActiveProductsCount { get; private set; }
        protected int TotalUnitsCount { get; private set; }
        protected int LowStockCount { get; private set; }
        protected int OutOfStockCount { get; private set; }
        protected int AttentionCount { get { return LowStockCount + OutOfStockCount; } }

        protected int FilteredCount { get; private set; }
        protected int StartRowIndex { get; private set; }
        protected int EndRowIndex { get; private set; }
        protected int TotalPages { get; private set; }

        protected int CurrentPage
        {
            get
            {
                object val = ViewState["CurrentPage"];
                return val is int ? (int)val : 1;
            }
            set { ViewState["CurrentPage"] = value < 1 ? 1 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (pnlAlert != null) pnlAlert.Visible = false;
                LoadFilterDropdowns();
                CurrentPage = 1;
                BindProducts();
            }
        }

        private void LoadFilterDropdowns()
        {
            try
            {
                ddlCategoryFilter.Items.Clear();
                ddlCategoryFilter.Items.Add(new ListItem("Category: All", string.Empty));
                foreach (Category c in new CategoryRepository().GetAllActive())
                {
                    ddlCategoryFilter.Items.Add(new ListItem(c.CategoryName, c.CategoryId.ToString()));
                }

                ddlBrandFilter.Items.Clear();
                ddlBrandFilter.Items.Add(new ListItem("Brand: All", string.Empty));
                foreach (Brand b in new BrandRepository().GetAllActive())
                {
                    ddlBrandFilter.Items.Add(new ListItem(b.BrandName, b.BrandId.ToString()));
                }

                ddlSupplierFilter.Items.Clear();
                ddlSupplierFilter.Items.Add(new ListItem("Supplier: All", string.Empty));
                foreach (Supplier s in new SupplierRepository().GetAllActive())
                {
                    ddlSupplierFilter.Items.Add(new ListItem(s.SupplierName, s.SupplierId.ToString()));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindProducts();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindProducts();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlCategoryFilter.SelectedIndex = 0;
            ddlBrandFilter.SelectedIndex = 0;
            ddlSupplierFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            CurrentPage = 1;
            BindProducts();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
            }
            BindProducts();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            BindProducts();
        }

        protected void rptPageNumbers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int targetPage;
            if (e.CommandName == "Page" && int.TryParse(Convert.ToString(e.CommandArgument), out targetPage))
            {
                CurrentPage = targetPage;
                BindProducts();
            }
        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId) || productId <= 0)
                return;

            try
            {
                var repo = new ProductRepository();
                if (e.CommandName == "ToggleActive")
                {
                    Product product = repo.GetById(productId);
                    if (product != null)
                    {
                        bool nextState = !product.IsActive;
                        repo.SetActiveStatus(productId, nextState);
                        WebFormHelpers.ShowAlert(
                            pnlAlert,
                            lblAlertMessage,
                            "Product \"" + product.ProductName + "\" has been " + (nextState ? "activated" : "deactivated") + ".",
                            isSuccess: true);
                    }
                }
                else if (e.CommandName == "Deactivate")
                {
                    Product product = repo.GetById(productId);
                    if (product != null)
                    {
                        repo.Delete(productId);
                        WebFormHelpers.ShowAlert(
                            pnlAlert,
                            lblAlertMessage,
                            "Product \"" + product.ProductName + "\" has been deactivated.",
                            isSuccess: true);
                    }
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }

            BindProducts();
        }

        private void BindProducts()
        {
            try
            {
                var repo = new ProductRepository();

                // Compute global KPI summary from all products
                IList<Product> allProducts = repo.GetAll();
                TotalProductsCount = allProducts.Count;
                ActiveProductsCount = 0;
                TotalUnitsCount = 0;
                LowStockCount = 0;
                OutOfStockCount = 0;

                foreach (Product p in allProducts)
                {
                    if (!p.IsActive) continue;
                    ActiveProductsCount++;
                    int qty = p.QuantityInStock < 0 ? 0 : p.QuantityInStock;
                    TotalUnitsCount += qty;
                    if (qty <= 0) OutOfStockCount++;
                    else if (qty <= p.ReorderLevel) LowStockCount++;
                }

                // Filtered list
                int catId;
                int? categoryId = int.TryParse(ddlCategoryFilter.SelectedValue, out catId) ? catId : (int?)null;
                int brandIdVal;
                int? brandId = int.TryParse(ddlBrandFilter.SelectedValue, out brandIdVal) ? brandIdVal : (int?)null;
                int supId;
                int? supplierId = int.TryParse(ddlSupplierFilter.SelectedValue, out supId) ? supId : (int?)null;
                string statusFilter = string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) ? "AllActive" : ddlStatusFilter.SelectedValue;

                IList<Product> filtered = repo.GetFiltered(
                    txtSearch != null ? txtSearch.Text : null,
                    categoryId,
                    brandId,
                    supplierId,
                    statusFilter);

                FilteredCount = filtered.Count;
                TotalPages = Math.Max(1, (int)Math.Ceiling((double)FilteredCount / DefaultPageSize));
                if (CurrentPage > TotalPages) CurrentPage = TotalPages;

                int skip = (CurrentPage - 1) * DefaultPageSize;
                var paged = new List<Product>();
                for (int i = skip; i < filtered.Count && paged.Count < DefaultPageSize; i++)
                {
                    paged.Add(filtered[i]);
                }

                StartRowIndex = FilteredCount == 0 ? 0 : skip + 1;
                EndRowIndex = FilteredCount == 0 ? 0 : skip + paged.Count;

                rptProducts.DataSource = paged;
                rptProducts.DataBind();
                pnlNoProducts.Visible = paged.Count == 0;

                btnPrevPage.Enabled = CurrentPage > 1;
                btnNextPage.Enabled = CurrentPage < TotalPages;

                var pages = new List<int>();
                for (int p = 1; p <= TotalPages; p++) pages.Add(p);
                rptPageNumbers.DataSource = pages;
                rptPageNumbers.DataBind();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
                pnlNoProducts.Visible = true;
            }
        }

        protected static string GetStockStatusLabel(object dataItem)
        {
            var p = dataItem as Product;
            if (p == null) return string.Empty;
            if (!p.IsActive) return "Inactive";
            if (p.QuantityInStock <= 0) return "Out of Stock";
            if (p.QuantityInStock <= p.ReorderLevel) return "Low Stock";
            return "In Stock";
        }

        protected static string GetStatusPillStyle(object dataItem)
        {
            string status = GetStockStatusLabel(dataItem);
            if (status == "Inactive")
                return "background: #F3F4F6; color: #6B7280;";
            if (status == "Out of Stock")
                return "background: #FEE2E2; color: #DC2626;";
            if (status == "Low Stock")
                return "background: #FEF3C7; color: #B45309;";
            return "background: #EAF8EF; color: #15803D;";
        }

        protected static string FormatLastUpdated(object dataItem)
        {
            var p = dataItem as Product;
            if (p == null) return string.Empty;
            DateTime dt = p.UpdatedAt ?? p.CreatedAt;
            return dt == DateTime.MinValue ? "-" : dt.ToString("dd MMM yyyy, HH:mm");
        }
    }
}
