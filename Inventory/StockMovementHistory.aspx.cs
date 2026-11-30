using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stock_Forgeeee.DataAccess;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.Inventory
{
    public partial class StockMovementHistory : Page
    {
        private const int DefaultPageSize = 15;

        protected Panel pnlAlert;
        protected Label lblAlertMessage;
        protected Literal litTotalMovements;
        protected Literal litStockIn;
        protected Literal litStockOut;
        protected Literal litVoidedCount;

        protected Panel pnlVoidBox;
        protected Literal litVoidTxId;
        protected Literal litVoidSummary;
        protected HiddenField hfVoidTxId;
        protected TextBox txtVoidReason;
        protected Button btnConfirmVoid;
        protected Button btnCancelVoid;

        protected TextBox txtSearch;
        protected DropDownList ddlProduct;
        protected DropDownList ddlMovementType;
        protected DropDownList ddlUser;
        protected TextBox txtDateFrom;
        protected TextBox txtDateTo;
        protected Button btnApplyFilters;
        protected Button btnClearFilters;
        protected Button btnExportCsv;

        protected Repeater rptMovements;
        protected Panel pnlNoMovements;
        protected LinkButton btnPrevPage;
        protected LinkButton btnNextPage;
        protected Repeater rptPageNumbers;

        protected int TotalMovementsCount { get; private set; }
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
                if (pnlVoidBox != null) pnlVoidBox.Visible = false;
                LoadFilterDropdowns();
                ApplyQueryFilters();
                CurrentPage = 1;
                LoadMovements();
            }
        }

        private void LoadFilterDropdowns()
        {
            try
            {
                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("All Products", string.Empty));
                foreach (Product p in new ProductRepository().GetAll())
                {
                    ddlProduct.Items.Add(new ListItem(p.ProductName + " (" + p.Sku + ")", p.ProductId.ToString()));
                }

                ddlUser.Items.Clear();
                ddlUser.Items.Add(new ListItem("All Users", string.Empty));
                foreach (User u in new UserRepository().GetAll())
                {
                    ddlUser.Items.Add(new ListItem(u.FullName, u.UserId.ToString()));
                }
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private void ApplyQueryFilters()
        {
            int? productId = WebFormHelpers.GetQueryInt(Request, "productId");
            if (productId.HasValue)
                WebFormHelpers.SelectDropDownByValue(ddlProduct, productId.Value.ToString());
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadMovements();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadMovements();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlProduct.SelectedIndex = 0;
            ddlMovementType.SelectedIndex = 0;
            ddlUser.SelectedIndex = 0;
            txtDateFrom.Text = string.Empty;
            txtDateTo.Text = string.Empty;
            if (pnlVoidBox != null) pnlVoidBox.Visible = false;
            CurrentPage = 1;
            LoadMovements();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1) CurrentPage--;
            LoadMovements();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            LoadMovements();
        }

        protected void rptPageNumbers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int page;
            if (e.CommandName == "Page" && int.TryParse(Convert.ToString(e.CommandArgument), out page))
            {
                CurrentPage = page;
                LoadMovements();
            }
        }

        protected void rptMovements_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "StartVoid", StringComparison.OrdinalIgnoreCase))
                return;

            if (!CanManageAdjustments())
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "You do not have permission to void stock adjustments.");
                return;
            }

            int txId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out txId) || txId <= 0)
                return;

            InventoryTransaction tx = new InventoryTransactionRepository().GetById(txId);
            if (tx == null || !tx.IsAdjustableMovement)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Only active manual adjustments can be voided.");
                return;
            }

            hfVoidTxId.Value = tx.TransactionId.ToString(CultureInfo.InvariantCulture);
            litVoidTxId.Text = tx.TransactionId.ToString(CultureInfo.InvariantCulture);
            litVoidSummary.Text = Server.HtmlEncode(
                tx.ProductName + " (" + (tx.Quantity >= 0 ? "+" : "") + tx.Quantity + " via " + tx.TransactionType + ")");
            txtVoidReason.Text = string.Empty;
            pnlVoidBox.Visible = true;
        }

        protected void btnConfirmVoid_Click(object sender, EventArgs e)
        {
            if (!CanManageAdjustments())
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "You do not have permission to void stock adjustments.");
                return;
            }

            int txId;
            if (!int.TryParse(hfVoidTxId.Value, out txId) || txId <= 0)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid transaction selected for void.");
                return;
            }

            string reason = txtVoidReason != null ? txtVoidReason.Text.Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(reason))
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Please provide a reason before voiding the adjustment.");
                return;
            }

            try
            {
                new InventoryRepository().VoidAdjustment(txId, reason, WebFormHelpers.GetCurrentUserId(Session));
                pnlVoidBox.Visible = false;
                hfVoidTxId.Value = string.Empty;
                txtVoidReason.Text = string.Empty;
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Adjustment #" + txId + " has been voided and stock restored.", true);
                LoadMovements();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        protected void btnCancelVoid_Click(object sender, EventArgs e)
        {
            pnlVoidBox.Visible = false;
            hfVoidTxId.Value = string.Empty;
            txtVoidReason.Text = string.Empty;
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            int? productId, userId;
            string search, movementType;
            DateTime? fromDate, toDate;
            if (!TryReadFilters(out search, out productId, out movementType, out userId, out fromDate, out toDate))
                return;

            IList<InventoryTransaction> rows = new InventoryTransactionRepository()
                .GetFiltered(search, movementType, userId, fromDate, toDate, productId);

            var csvRows = new List<string[]>();
            foreach (InventoryTransaction tx in rows)
            {
                csvRows.Add(new[]
                {
                    tx.TransactionId.ToString(CultureInfo.InvariantCulture),
                    tx.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    tx.ProductName,
                    tx.Sku,
                    tx.TransactionType + (tx.IsVoided ? " (VOIDED)" : string.Empty),
                    tx.Quantity.ToString(CultureInfo.InvariantCulture),
                    tx.ReferenceNumber ?? string.Empty,
                    tx.CreatedByName ?? "System",
                    tx.Notes ?? string.Empty
                });
            }

            CsvExportHelper.WriteCsvDownload(
                Response,
                "stock-movements-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                new[] { "TxId", "Date", "Product", "SKU", "MovementType", "Quantity", "Reference", "User", "Notes" },
                csvRows);
        }

        private void LoadMovements()
        {
            int? productId, userId;
            string search, movementType;
            DateTime? fromDate, toDate;
            if (!TryReadFilters(out search, out productId, out movementType, out userId, out fromDate, out toDate))
                return;

            try
            {
                var repo = new InventoryTransactionRepository();
                InventoryTransactionSearchResult result = repo.GetPagedFiltered(
                    search, movementType, userId, fromDate, toDate, productId, CurrentPage, DefaultPageSize);

                TotalMovementsCount = result.TotalCount;
                TotalPages = TotalMovementsCount == 0
                    ? 1
                    : (int)Math.Ceiling(TotalMovementsCount / (double)DefaultPageSize);
                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages;
                    result = repo.GetPagedFiltered(
                        search, movementType, userId, fromDate, toDate, productId, CurrentPage, DefaultPageSize);
                }

                StartRowIndex = TotalMovementsCount == 0 ? 0 : ((CurrentPage - 1) * DefaultPageSize) + 1;
                EndRowIndex = Math.Min(CurrentPage * DefaultPageSize, TotalMovementsCount);

                litTotalMovements.Text = result.TotalCount.ToString("N0");
                litStockIn.Text = "+" + result.TotalStockIn.ToString("N0");
                litStockOut.Text = "-" + result.TotalStockOut.ToString("N0");
                litVoidedCount.Text = result.VoidedCount.ToString("N0");

                rptMovements.DataSource = result.Items;
                rptMovements.DataBind();
                pnlNoMovements.Visible = result.Items.Count == 0;

                btnPrevPage.Enabled = CurrentPage > 1;
                btnNextPage.Enabled = CurrentPage < TotalPages;

                var pages = new List<int>();
                for (int i = 1; i <= TotalPages; i++) pages.Add(i);
                rptPageNumbers.DataSource = pages;
                rptPageNumbers.DataBind();
            }
            catch (DataAccessException ex)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, ex.UserMessage);
            }
        }

        private bool TryReadFilters(
            out string search,
            out int? productId,
            out string movementType,
            out int? userId,
            out DateTime? fromDate,
            out DateTime? toDate)
        {
            search = txtSearch != null ? txtSearch.Text.Trim() : null;

            int parsedProduct;
            productId = ddlProduct != null && int.TryParse(ddlProduct.SelectedValue, out parsedProduct)
                ? parsedProduct
                : (int?)null;

            movementType = ddlMovementType != null && !string.IsNullOrWhiteSpace(ddlMovementType.SelectedValue)
                ? ddlMovementType.SelectedValue
                : null;

            int parsedUser;
            userId = ddlUser != null && int.TryParse(ddlUser.SelectedValue, out parsedUser)
                ? parsedUser
                : (int?)null;

            fromDate = null;
            if (txtDateFrom != null && !string.IsNullOrWhiteSpace(txtDateFrom.Text))
            {
                DateTime parsedFrom;
                if (!DateTime.TryParse(txtDateFrom.Text.Trim(), out parsedFrom))
                {
                    toDate = null;
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid From Date filter.");
                    return false;
                }
                fromDate = parsedFrom;
            }

            toDate = null;
            if (txtDateTo != null && !string.IsNullOrWhiteSpace(txtDateTo.Text))
            {
                DateTime parsedTo;
                if (!DateTime.TryParse(txtDateTo.Text.Trim(), out parsedTo))
                {
                    WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "Invalid To Date filter.");
                    return false;
                }
                toDate = parsedTo;
            }

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                WebFormHelpers.ShowAlert(pnlAlert, lblAlertMessage, "From Date cannot be later than To Date.");
                return false;
            }

            return true;
        }

        protected bool CanModifyAdjustment(object dataItem)
        {
            var tx = dataItem as InventoryTransaction;
            return tx != null && tx.IsAdjustableMovement && CanManageAdjustments();
        }

        private bool CanManageAdjustments()
        {
            string role = Session["UserRole"] as string ?? string.Empty;
            return string.Equals(role, "System Admin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Store Manager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase);
        }

        protected string GetMovementBadgeStyle(object dataItem)
        {
            var tx = dataItem as InventoryTransaction;
            if (tx == null) return "background:#F3F4F6;color:#374151;";
            string type = (tx.TransactionType ?? string.Empty).ToUpperInvariant();
            if (type == "ADJUSTMENT VOID" || type == "DAMAGED") return "background:#FEE2E2;color:#DC2626;";
            if (type == "ADJUSTMENT CORR") return "background:#E0F2FE;color:#0369A1;";
            if (type == "RESERVE") return "background:#FEF3C7;color:#B45309;";
            if (type == "RELEASE") return "background:#F3F4F6;color:#4B5563;";
            if (tx.Quantity > 0) return "background:#EAF8EF;color:#15803D;";
            return "background:#FEF2F2;color:#B91C1C;";
        }

        protected string GetQuantityColor(object dataItem)
        {
            var tx = dataItem as InventoryTransaction;
            if (tx == null) return "#111827";
            if (tx.IsReservationEvent) return "#B45309";
            return tx.Quantity >= 0 ? "#15803D" : "#DC2626";
        }

        protected string FormatSignedQuantity(object dataItem)
        {
            var tx = dataItem as InventoryTransaction;
            if (tx == null) return "0";
            if (string.Equals(tx.TransactionType, "RESERVE", StringComparison.OrdinalIgnoreCase))
                return "Res +" + tx.Quantity;
            if (string.Equals(tx.TransactionType, "RELEASE", StringComparison.OrdinalIgnoreCase))
                return "Rel " + tx.Quantity;
            return (tx.Quantity >= 0 ? "+" : string.Empty) + tx.Quantity;
        }
    }
}
