# StockForge Pending Work

This checklist contains only work that remains incomplete.

## 1. Authentication and Account Security

- [x] Enable HTTPS for production deployment.

## 2. Inventory and Stock Movement

- [x] Reserve stock for pending sales if reservation is part of the business workflow.
- [x] Complete stock movement history filters and pagination.
- [x] Implement correction/void rules for incorrect adjustments.

## 3. Suppliers and Purchasing

- [x] Implement supplier list loading and active/inactive filtering.
- [x] Implement complete supplier view workflow.
- [x] Record rejected quantities separately.
- [x] Add supplier payable or outstanding-balance tracking.
- [x] Implement purchase print/PDF output.
- [x] Add purchase search, date filters, pagination, and history.

## 4. Customers and Sales

- [ ] Implement customer list loading and active/inactive filtering.
- [ ] Implement complete customer view workflow.
- [ ] Select only available products and quantities.
- [ ] Implement invoice print/PDF output.
- [ ] Add sales search, date filters, pagination, and history.

## 5. User and Permission Management

- [ ] Implement user list loading.
- [ ] Implement add, view, edit, activate, and deactivate user workflows.
- [ ] Assign one role per user.
- [ ] Complete role and permission matrix management.
- [ ] Enforce create/view/edit/delete permissions.
- [ ] Prevent the last active administrator from being removed or deactivated.
- [ ] Prevent users from changing their own role in unsafe ways.
- [ ] Add login-history viewing.
- [ ] Add audit history for sensitive user changes.
- [ ] Hide unavailable actions instead of relying only on disabled UI controls.

## 6. Notifications and System Settings

- [ ] Load notifications from `dbo.Notifications`.
- [ ] Mark individual notifications as read.
- [ ] Mark all notifications as read.
- [ ] Apply notification links correctly.
- [ ] Create notifications for low stock, new sales, purchase receipt, and account events.
- [ ] Set notification count in the master page from live data.
- [ ] Load settings from `dbo.Settings`.
- [ ] Save store name, address, phone, email, GSTIN, currency, and tax settings.
- [ ] Apply default tax rates to sales and purchases.
- [ ] Apply configured currency formatting throughout the project.
- [ ] Store settings for pagination and reporting limits.
- [ ] Add validation for GSTIN and postal code formats.

## 7. UI, Validation, and Browser Compatibility

- [ ] Perform a responsive review on desktop, tablet, and mobile widths.
- [ ] Verify master-page navigation on every module.
- [ ] Fix missing or broken page links.
- [ ] Verify every form in Chrome, Edge, and Firefox.
- [ ] Add server-side required-field validation.
- [ ] Add email, phone, decimal, integer, and GSTIN format validation.
- [ ] Prevent duplicate form submission.
- [ ] Use Post/Redirect/Get where appropriate.
- [ ] Add clear success, warning, and error messages.
- [ ] Prevent raw exception or SQL text from being shown.
- [ ] Add loading/empty/no-result states to lists.
- [ ] Verify keyboard navigation and form focus.
- [ ] Add labels and accessible names to icon-only actions.
- [ ] Verify color contrast and readable validation messages.
- [ ] Remove unused CSS, JavaScript, and duplicate page styles.

## 8. Security Hardening

- [ ] Review every SQL statement for parameterization.
- [ ] Review every write operation for authorization.
- [ ] Add anti-forgery protection to state-changing requests.
- [ ] Encode all database values before rendering HTML.
- [ ] Configure secure cookies and session settings.
- [ ] Set secure and HTTP-only session cookie options.
- [ ] Enforce HTTPS in deployed environments.
- [ ] Remove or protect demo credentials.
- [ ] Remove seed passwords from a production database or change them immediately.
- [ ] Add file-upload allowlists and size limits.
- [ ] Store uploaded files outside executable directories where possible.
- [ ] Avoid exposing connection strings or credentials in source control.
- [ ] Add centralized exception logging.
- [ ] Add request and login audit logging.
- [ ] Complete a security review before release.

## 9. Testing and Quality Assurance

- [ ] Add unit tests for repositories and validators.
- [ ] Add unit tests for purchase totals.
- [ ] Add unit tests for sale totals.
- [ ] Add unit tests for GST calculations.
- [ ] Add unit tests for discounts.
- [ ] Add unit tests for invoice balance.
- [ ] Add unit tests for stock valuation.
- [ ] Add integration tests for SQL Server/LocalDB access.
- [ ] Test database transaction rollback behavior.
- [ ] Add end-to-end tests for login and logout.
- [ ] Add end-to-end tests for product CRUD.
- [ ] Add end-to-end tests for customer and supplier CRUD.
- [ ] Add end-to-end tests for purchase receiving.
- [ ] Add end-to-end tests for sale creation and cancellation.
- [ ] Test stock adjustments and stock movement history.
- [ ] Test role permission restrictions.
- [ ] Test password reset end-to-end.
- [ ] Test empty, invalid, duplicate, and concurrent operations.
- [ ] Verify that no build warnings or errors remain.

## 10. Database and Deployment

- [ ] Decide whether the project uses LocalDB attached MDF files or a named SQL Server database.
- [ ] Remove duplicate or unused MDF/LDF files.
- [ ] Verify `StockForge_Schema.sql` creates the database without failing on a clean server.
- [ ] Remove destructive clean-slate behavior when data migration or production use is required.
- [ ] Add seed-data controls separate from schema creation.
- [ ] Add database migration or upgrade scripts.
- [ ] Verify foreign keys and indexes.
- [ ] Add backup and restore instructions.
- [ ] Add environment-specific `Web.config` or deployment configuration.
- [ ] Keep secrets outside source control.
- [ ] Document IIS application-pool requirements.
- [ ] Document SQL Server, LocalDB, and IIS Express setup.
- [ ] Verify deployment on a clean machine.
- [ ] Document application release and rollback steps.

## 11. Project Completion

- [ ] Every page loads real data or clearly defines an intentional demo state.
- [ ] Every database write uses parameterized SQL and proper validation.
- [ ] Purchases, receipts, sales, payments, returns, and adjustments keep inventory consistent.
- [ ] Reports and dashboard totals match database transactions.
- [ ] Password and reset-token handling are secure.
- [ ] Restricted pages and actions are blocked on the server.
- [ ] Automated tests cover the core workflows.
- [ ] The project can be deployed and documented for another machine.
