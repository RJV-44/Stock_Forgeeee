# StockForge

StockForge is an ASP.NET Web Forms inventory and hardware-store management application built with C#, .NET Framework 4.7.2, SQL Server/LocalDB, HTML, CSS, and JavaScript.

> Status: this project contains implemented application screens, reusable controls, and a SQL database schema, but several modules are still UI-only or rely on demo/session behavior rather than a complete database workflow.

## Pending Work Checklist

Use these checkboxes to track remaining work. Mark an item complete only after its database behavior, validation, authorization, error handling, and browser testing have all been verified.

### Checklist Status Legend

- [ ] Not started
- [ ] Planned or partially implemented
- [x] Completed and verified

The following items describe the work still needed for a complete project.

---

## 1. Authentication and Account Security

**Priority: Critical**

- [x] Replace the current email-format-only login validation with a database lookup.
- [x] Validate the submitted email, active status, role, and password hash against `dbo.Users`.
- [x] Store passwords using a secure password-hashing library or framework-approved implementation.
- [x] Remove plain-text password assumptions from login and registration.
- [x] Replace demo login sessions with controlled test accounts, or remove demo login buttons before deployment.
- [x] Store the authenticated user ID, name, email, and role in the session.
- [x] Clear stale authentication session data when a user logs out.
- [x] Create protected-page authorization logic.
- [x] Redirect unauthenticated users to `/Account/Login.aspx`.
- [x] Redirect unauthorized users to an access-denied page or dashboard.
- [x] Implement access restrictions for System Admin, Manager, and Staff roles.
- [x] Enforce role permissions on both UI controls and server-side actions.
- [x] Record successful and failed login attempts in `dbo.UserLoginHistory`.
- [x] Add account lockout or configurable failed-login protection.
- [x] Configure secure session timeout and cookie settings.
- [ ] Enable HTTPS for production deployment.

**Recommended acceptance criteria**

- An existing database user can log in with the correct password.
- An incorrect password or unknown email is rejected.
- An inactive or unauthorized account cannot access protected pages.
- Direct access to restricted URLs is denied on the server.
- Logout prevents the use of the previous session.

---

## 2. Registration, Password Reset, and Profile

**Priority: Critical**

- [x] Save registration information to `dbo.StoreRegistrations`.
- [x] Save authorized users to `dbo.Users`.
- [x] Assign the default role during registration.
- [x] Verify that registration emails are unique.
- [ ] Validate store name, owner name, phone, email, password, category, and terms acceptance.
- [x] Hash passwords before registration and reset operations.
- [ ] Generate a cryptographically secure password-reset token.
- [ ] Store only the token hash and expiration in `dbo.PasswordResetTokens`.
- [ ] Expire and invalidate password-reset tokens after use.
- [ ] Prevent reset requests for invalid or inactive accounts from leaking account status.
- [ ] Configure email delivery for password-reset links.
- [ ] Add a working reset-link URL for deployed environments.
- [x] Connect profile loading to the authenticated database user.
- [x] Save profile name, phone, and other allowed fields.
- [ ] Add a password-change workflow with the current-password check.
- [ ] Upload and validate profile images if the feature is retained.

**Recommended acceptance criteria**

- A valid registration creates one correct user and store record.
- Duplicate registrations are rejected.
- A reset link works once and expires after the configured time.
- Password changes do not expose or store plaintext passwords.
- Profile changes persist after refresh and logout/login.

---

## 3. Data Access and Shared Architecture

**Priority: Critical**

- [ ] Review and standardize all ADO.NET repository patterns.
- [ ] Add repositories for every major entity:
  - [ ] Category
  - [ ] Brand
  - [ ] Customer
  - [ ] Supplier
  - [ ] Product
  - [ ] Inventory
  - [ ] Inventory transaction
  - [ ] Purchase
  - [ ] Purchase item
  - [ ] Purchase receipt
  - [ ] Sale
  - [ ] Sale item
  - [ ] Invoice payment
  - [ ] User
  - [ ] Role and permission
  - [ ] Settings
  - [ ] Notification
- [ ] Move repeated SQL connection logic into a shared data-access service.
- [ ] Use parameterized SQL or stored procedures for every query.
- [ ] Centralize SQL exception handling and logging.
- [ ] Prevent unhandled database exceptions from reaching the browser.
- [ ] Return clear validation messages for duplicate SKU, email, supplier code, and customer code.
- [ ] Use database transactions for operations containing more than one write.
- [ ] Define a consistent soft-delete or `IsActive` strategy.
- [ ] Replace hardcoded IDs and demo values in code-behind files.
- [ ] Validate database names and connection strings for both LocalDB and SQL Server deployment.

**Recommended acceptance criteria**

- CRUD pages use repositories consistently.
- No user input is concatenated into SQL.
- Multi-table operations are committed or rolled back together.
- Database failures produce safe, logged messages instead of raw stack details.

---

## 4. Product and Catalog Management

**Priority: High**

- [ ] Load products from `dbo.Products` with category and brand names.
- [ ] Complete product add form data persistence.
- [ ] Complete product edit form data persistence.
- [ ] Implement product detail loading by ID.
- [ ] Implement active/inactive product management.
- [ ] Enforce unique SKU validation.
- [ ] Prevent duplicate or blank product names.
- [ ] Load category and brand dropdown values from the database.
- [ ] Load supplier options from active suppliers.
- [ ] Add unit of measure and maximum-stock fields.
- [ ] Add product image upload if required.
- [ ] Validate cost price, sale price, reorder level, and maximum stock.
- [ ] Prevent negative prices and invalid stock thresholds.
- [ ] Complete product search and filtering.
- [ ] Complete product pagination.
- [ ] Ensure deleted or inactive products are not available for new sales or purchases.

**Recommended acceptance criteria**

- A product can be added, viewed, edited, searched, paginated, and activated/deactivated.
- SKU and required-field validation work server-side.
- Product totals and stock values match database records.

---

## 5. Inventory and Stock Movement

**Priority: Critical**

- [ ] Load current stock from `dbo.Inventory`.
- [ ] Add `dbo.InventoryTransactions` records for every approved stock change.
- [ ] Implement purchase receipt stock increase.
- [ ] Implement sale stock decrease.
- [ ] Implement manual stock adjustment.
- [ ] Implement stock return handling.
- [ ] Implement damaged/lost stock handling.
- [ ] Implement stock take/reconciliation.
- [ ] Record transaction reason, quantity, product, user, and timestamp.
- [ ] Prevent stock from becoming negative.
- [ ] Reserve stock for pending sales if reservation is part of the business workflow.
- [ ] Update quantity, reserved quantity, and last stock-take date atomically.
- [ ] Calculate reorder-status and low-stock records.
- [ ] Generate notifications when quantity reaches the reorder level.
- [ ] Complete stock movement history filters and pagination.
- [ ] Implement correction/void rules for incorrect adjustments.

**Recommended acceptance criteria**

- The inventory table always equals the approved movement ledger.
- One stock-changing request cannot commit twice.
- A sale cannot reduce stock below zero.
- A reversal uses a compensating inventory transaction rather than silently editing history.
- Every stock movement is attributable to a user and reason.

---

## 6. Suppliers and Purchasing

**Priority: High**

- [ ] Implement supplier list loading and active/inactive filtering.
- [ ] Implement supplier add, view, edit, and delete/deactivate workflows.
- [ ] Enforce unique supplier codes.
- [ ] Validate GSTIN, phone, email, address, and payment terms.
- [ ] Load supplier purchase history.
- [ ] Implement purchase-order header creation.
- [ ] Implement purchase-order line-item creation.
- [ ] Generate unique purchase-order numbers.
- [ ] Calculate purchase subtotal, tax, shipping/charges, and grand total.
- [ ] Implement draft, approved, received, cancelled, and returned statuses.
- [ ] Prevent edits after an order reaches a final status.
- [ ] Implement partial goods receipt.
- [ ] Record received, damaged, and rejected quantities.
- [ ] Create `dbo.PurchaseReceipts` and `dbo.PurchaseReceiptItems` records.
- [ ] Update inventory only after successful goods receipt.
- [ ] Add supplier payable or outstanding-balance tracking.
- [ ] Implement purchase print/PDF output.
- [ ] Add purchase search, date filters, pagination, and history.

**Recommended acceptance criteria**

- A purchase order contains correct line items and totals.
- Partial receipts preserve the open quantity correctly.
- Damaged goods do not increase sellable inventory.
- Approved receipts update inventory and purchasing records in one transaction.
- Printed purchase orders match saved database values.

---

## 7. Customers and Sales

**Priority: High**

- [ ] Implement customer list loading and active/inactive filtering.
- [ ] Implement customer add, view, edit, and delete/deactivate workflows.
- [ ] Enforce unique customer codes.
- [ ] Validate customer type, GSTIN, phone, email, and address.
- [ ] Load customer purchase/sales history.
- [ ] Implement new-sale header creation.
- [ ] Implement sale line-item creation.
- [ ] Generate unique invoice numbers.
- [ ] Calculate line totals, discounts, GST, and invoice total.
- [ ] Select only available products and quantities.
- [ ] Implement sale draft, confirmed, cancelled, and refunded statuses.
- [ ] Decrease inventory on confirmed sale.
- [ ] Prevent overselling and stale cart quantities.
- [ ] Save multiple invoice payment records.
- [ ] Calculate paid amount and balance due.
- [ ] Implement cash, UPI, card, NEFT, and other configured payment methods.
- [ ] Implement invoice print/PDF output.
- [ ] Implement sale edit rules for confirmed or paid sales.
- [ ] Add sales search, date filters, pagination, and history.

**Recommended acceptance criteria**

- Confirming a sale creates a consistent sale, line items, payments, and inventory movements.
- Cancelling or refunding a completed sale restores stock according to business rules.
- Invoice totals match the sum of its sale items and payments.
- Printed invoices match database records.

---

## 8. Dashboard, Reports, and Analytics

**Priority: High**

- [ ] Replace static dashboard values with database queries.
- [ ] Show total products and active products.
- [ ] Show total inventory value.
- [ ] Show low-stock product count.
- [ ] Show daily, monthly, and yearly sales totals.
- [ ] Show purchase totals.
- [ ] Show outstanding customer balances.
- [ ] Show overdue or pending purchases.
- [ ] Add recent sales and purchase activity.
- [ ] Add live notification counts.
- [ ] Implement inventory report filtering.
- [ ] Implement purchase report filtering.
- [ ] Implement sales report filtering.
- [ ] Implement stock-valuation report calculations.
- [ ] Add date-from and date-to filters.
- [ ] Add category, supplier, customer, product, and status filters.
- [ ] Add CSV/PDF/print export only after totals are verified.
- [ ] Prevent reports from exposing data outside the user's authorized scope.

**Recommended acceptance criteria**

- Dashboard totals match direct database/report calculations.
- Date-filter boundaries are tested across month and year boundaries.
- Reports show no negative stock or duplicate totals.
- Exported data matches the displayed report.

---

## 9. User and Permission Management

**Priority: High**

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

**Recommended acceptance criteria**

- A staff user cannot access or invoke admin-only operations.
- Permissions take effect immediately after reload.
- Restricted data is also protected in server-side code.

---

## 10. Notifications and System Settings

**Priority: Medium**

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

**Recommended acceptance criteria**

- Settings changes affect subsequent new transactions.
- Notification counts and notification pages show the same records.
- Currency and tax formatting are consistent across invoices and reports.

---

## 11. UI, Validation, and Browser Compatibility

**Priority: Medium**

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

---

## 12. Security Hardening

**Priority: Critical before deployment**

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

---

## 13. Testing and Quality Assurance

**Priority: Critical**

- [ ] Add unit tests for repositories and validators.
- [ ] Add unit tests for calculations:
  - [ ] Purchase totals
  - [ ] Sale totals
  - [ ] GST calculations
  - [ ] Discounts
  - [ ] Invoice balance
  - [ ] Stock valuation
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

---

## 14. Database and Deployment

**Priority: Critical**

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

---

## Suggested Implementation Order

1. Database and connection reliability
2. Authentication and role authorization
3. Shared repositories and validation
4. Products and inventory
5. Suppliers and purchase receiving
6. Customers and sales/invoicing
7. Dashboard and reports
8. Notifications and settings
9. User and permission management
10. Security hardening
11. Testing and clean-machine deployment

## Project Completion Criteria

The project should be considered complete when:

- [ ] Every page loads real data or clearly defines an intentional demo state.
- [ ] Every database write uses parameterized SQL and proper validation.
- [ ] Authentication and role authorization are database-backed.
- [ ] Purchases, receipts, sales, payments, returns, and adjustments keep inventory consistent.
- [ ] Reports and dashboard totals match database transactions.
- [ ] Password and reset-token handling are secure.
- [ ] Restricted pages and actions are blocked on the server.
- [ ] Automated tests cover the core workflows.
- [ ] A clean Visual Studio build succeeds with 0 warnings and 0 errors.
- [ ] The project can be deployed and documented for another machine.

## Tech Stack

- ASP.NET Web Forms
- C# / .NET Framework 4.7.2
- SQL Server LocalDB or SQL Server Express
- ADO.NET
- ASP.NET Master Pages and User Controls
- HTML, CSS, and JavaScript

## Current Progress

### Implemented or partially implemented

| Area | Current state |
|---|---|
| Public pages | Landing page and informational pages are present |
| Master layout | `Site.Master`, sidebar, topbar, notifications, and reusable stat/pagination controls are present |
| Authentication UI | Login, registration, forgot-password, reset-password, and profile pages exist |
| Products | Product list reads from SQL Server through `ProductRepository`; add/edit pages contain form and navigation logic |
| Database | A 24-table SQL schema and seed data script is included |
| Customers, suppliers, sales, purchases, inventory, users, reports, settings | Matching ASP.NET pages and navigation are included |
| Build | The project has been built successfully with 0 warnings and 0 errors in `build.log` |

### Not yet complete

The following areas require implementation or verification before the application should be considered production-ready:

1. **Real authentication**
   - Database-backed credential lookup and PBKDF2 password verification are implemented.
   - Failed-login lockout and login/logout history are implemented.
   - Protected routes and role-based UI/server restrictions are implemented.
   - Remaining deployment task: enable HTTPS in the production environment.

2. **Database-backed CRUD**
   - Complete repository/service implementations for customers, suppliers, products, purchases, sales, inventory, users, settings, and notifications.
   - Connect list/detail/add/edit/delete pages to SQL Server rather than static markup.
   - Add server-side validation and parameterized SQL for every write operation.

3. **Inventory transactions**
   - Implement stock receipt, sale deduction, damage/loss, adjustment, and stock-take workflows.
   - Maintain `Inventory` and `InventoryTransactions` together in transactions.
   - Prevent overselling and negative stock.
   - Calculate reorder alerts and low-stock notifications from live data.

4. **Purchases and goods receipt**
   - Implement purchase-order approval and line items.
   - Receive partial and damaged goods.
   - Update inventory and supplier payable totals after goods receipt.
   - Implement purchase print/PDF output.

5. **Sales and invoicing**
   - Save sale headers, sale line items, GST tax values, and payment records.
   - Generate unique invoice numbers.
   - Calculate totals, discounts, tax, and balance due.
   - Complete invoice print/PDF output.

6. **Reports and dashboard**
   - Replace static dashboard/report values with database aggregation.
   - Add sales, purchase, inventory, and stock-valuation calculations.
   - Add date filters, exports, and printable report layouts.

7. **Users and permissions**
   - Wire role, permission, and user-management pages to `Roles`, `Permissions`, `RolePermissions`, and `Users`.
   - Enforce module-level create/view/edit/delete permissions.
   - Record login history and account changes.

8. **Password recovery and registration**
   - Verify registration data against the database.
   - Hash passwords during registration and password reset.
   - Generate secure, expiring password-reset tokens.
   - Send reset email through a configured mail provider or document a local test method.

9. **Data consistency and security**
   - Replace hardcoded credentials and demo values.
   - Store no passwords or reset tokens as plain text.
   - Centralize database exceptions and show safe user-facing messages.
   - Add CSRF protection, secure session configuration, HTTPS, and sensitive-data handling appropriate for deployment.
   - Add anti-forgery and input-length handling to forms.

10. **Quality and deployment**
    - Add automated unit/integration tests for repositories and business workflows.
    - Add end-to-end tests for authentication, stock movement, purchases, and sales.
    - Validate the project on a clean machine.
    - Remove unused/duplicate database files and generated build artifacts if they are not required.
    - Add a deployment-specific configuration and IIS setup instructions.
    - Review the `build.log` and remove or keep it from source control according to team policy.

## Database Setup

The default connection in `Web.config` attaches `App_Data\StockForgeDatabse.mdf` through SQL Server LocalDB.

```xml
<add name="StockForgeDb"
     connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\StockForgeDatabse.mdf;Integrated Security=True;Connect Timeout=30"
     providerName="System.Data.SqlClient" />
```

### Visual Studio setup

1. Open `Stock_Forgeeee.sln` in Visual Studio 2022.
2. Install the SQL Server LocalDB component if it is unavailable.
3. Open `Database\StockForge_Schema.sql`.
4. Select `(localdb)\MSSQLLocalDB` as the target server.
5. Execute the script.
6. Set `Stock_Forgeeee` as the startup project.
7. Press `F5` to run it with IIS Express.

### SQL Server setup

Run the schema script with SQL Server Management Studio or `sqlcmd`:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database\StockForge_Schema.sql"
```

Then update `StockForgeDb` in `Web.config` if the database is hosted under a different LocalDB/SQL Server instance.

For detailed database instructions, see [DATABASE_SETUP_README.md](DATABASE_SETUP_README.md).

## Key Database Tables

The schema currently defines 24 tables, including:

- Roles and permissions: `Roles`, `Permissions`, `RolePermissions`
- Accounts and security: `Users`, `UserLoginHistory`, `PasswordResetTokens`
- Catalog: `Categories`, `Brands`, `Products`
- Inventory: `Inventory`, `InventoryTransactions`
- Procurement: `Suppliers`, `Purchases`, `PurchaseItems`, `PurchaseReceipts`, `PurchaseReceiptItems`
- Sales: `Customers`, `Sales`, `SalesItems`, `InvoicePayments`
- Operations: `Settings`, `Notifications`, `StoreRegistrations`, `ContactInquiries`

See [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md) for the data dictionary and table relationships.

## Run and Build

Open the solution in Visual Studio and run the project with IIS Express, or build from PowerShell:

```powershell
msbuild Stock_Forgeeee.csproj /t:Build /p:Configuration=Debug
```

## Project Layout

```text
Account/       Authentication and profile pages
Controls/      Reusable Web Forms controls
Customers/     Customer screens
DataAccess/    ADO.NET repositories and entity mappers
Database/      SQL schema and database files
Inventory/     Stock overview, adjustments, and movement history
Models/        Application entities
Notifications/ Notification list
Products/      Product CRUD screens
Purchases/     Purchase orders and goods receipt
Reports/       Reporting screens
Sales/         Sales, sales details, and invoices
Settings/      Store configuration
Suppliers/     Supplier CRUD screens
Users/         User and role management
Content/       CSS
Scripts/       JavaScript
```

## Development Priorities

Recommended implementation order:

1. Build one consistent data access layer for all modules.
2. Implement real login, sessions, and role authorization.
3. Complete products and inventory.
4. Complete suppliers and purchase receiving.
5. Complete customers and sales/invoicing.
6. Complete dashboard and reports.
7. Complete notifications, password recovery, settings, and role permissions.
8. Add tests, security hardening, deployment documentation, and final browser validation.

## Known Current Limitations

- Login validates user input and establishes a session, but it does not verify credentials against `dbo.Users`.
- Demo login buttons create role-bearing demo sessions.
- Several screens are present with static UI but no data loading or persistence.
- The product module is the clearest current ADO.NET implementation example.
- Database schema and application implementation are not yet complete for every UI module.
- Default seed credentials should not be used in a production deployment.
