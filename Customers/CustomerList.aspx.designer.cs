namespace Stock_Forgeeee.Customers
{
    public partial class CustomerList
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Label lblAlertMessage;
        protected global::System.Web.UI.WebControls.Literal litTotalCustomers;
        protected global::System.Web.UI.WebControls.Literal litActiveCustomers;
        protected global::System.Web.UI.WebControls.Literal litInactiveCustomers;
        protected global::System.Web.UI.WebControls.Literal litTotalSales;
        protected global::System.Web.UI.WebControls.Button btnExportCsv;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;
        protected global::System.Web.UI.WebControls.DropDownList ddlCustomerType;
        protected global::System.Web.UI.WebControls.DropDownList ddlSort;
        protected global::System.Web.UI.WebControls.Button btnApplyFilters;
        protected global::System.Web.UI.WebControls.Button btnClearFilters;
        protected global::System.Web.UI.WebControls.Repeater rptCustomers;
        protected global::System.Web.UI.WebControls.Panel pnlNoCustomers;
        protected global::System.Web.UI.WebControls.Panel pnlPagination;
        protected global::System.Web.UI.WebControls.LinkButton btnPrevPage;
        protected global::System.Web.UI.WebControls.Repeater rptPageNumbers;
        protected global::System.Web.UI.WebControls.LinkButton btnNextPage;
    }
}
