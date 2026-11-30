# StockForge (`Stock_Forgeeee`) — Viva Practice Questions & Answers

> Based directly on the implemented codebase in `Stock_Forgeeee` (ASP.NET WebForms, `.NET Framework 4.7.2`, ADO.NET, SQL Server LocalDB).

---

## 1. Architecture & Project Structure

### Q1. What architecture does StockForge follow?
**Answer:**  
StockForge follows a layered **N-Tier Architecture**:
- **Presentation Layer (UI):** ASP.NET WebForms pages (`.aspx`), master layout (`Site.Master`), and reusable user controls (`Controls/Topbar.ascx`, `Controls/StatCard.ascx`, `Controls/NotificationPanel.ascx`).
- **Data Access & Service Layer (`DataAccess/`):** Centralized ADO.NET helper (`DatabaseService`), generic CRUD base class (`GenericRepository<T>`), typed repositories (`CustomerRepository`, `SaleRepository`, `UserRepository`, `SettingsRepository`, `AnalyticsRepository`), and application services (`AuthService`, `AccountService`, `InvoicePdfGenerator`).
- **Model Layer (`Models/`):** Domain model classes (`Customer`, `Sale`, `SaleItem`, `StoreSettings`, etc.).
- **Database Layer (`Database/` & `App_Data/`):** Microsoft SQL Server LocalDB (`App_Data/StockForgeDatabse.mdf`, configured under connection string `StockForgeDb` in `Web.config`) and schema/seed definitions in `Database/StockForge_Schema.sql`.

### Q2. What is the role of `Site.Master` and `.ascx` User Controls?
**Answer:**  
- `Site.Master` defines the shared layout shell (`<asp:ContentPlaceHolder ID="MainContent">`, scripts, sidebar, topbar) so modules stay consistent without duplicating HTML/CSS.
- `.ascx` User Controls (such as `Controls/Topbar.ascx` and `Controls/NotificationPanel.ascx`) encapsulate reusable UI widgets and behavior across pages.

---

## 2. ADO.NET, Database Connectivity & Transactions

### Q3. How do you connect to SQL Server and prevent SQL Injection?
**Answer:**  
- `DataAccess/DatabaseService.cs` resolves and validates `ConfigurationManager.ConnectionStrings["StockForgeDb"]` (`ValidateConnectionString` ensures a valid `DataSource` and either `AttachDBFilename` or `InitialCatalog`).
- Every SQL query executes using **parameterized `SqlCommand` queries** (`cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = ...` and helper `AddNullableStringParameter`) rather than string concatenation.

### Q4. How do you keep multi-table database writes atomic?
**Answer:**  
Multi-step operations run inside `DatabaseService.ExecuteInTransaction`, which shares a single `SqlConnection` and `SqlTransaction`:
- **`AccountService.Register` (`DataAccess/AccountService.cs`):** Looks up the `Store Manager` role ID, inserts into `dbo.Users`, and inserts into `dbo.StoreRegistrations` inside one transaction—if any step fails, the entire registration rolls back.
- **`SaleRepository`:** Wraps order headers, line items, and stock updates in a transaction so partial writes cannot leave inventory inconsistent.

### Q5. Why does `Database/StockForge_Schema.sql` use the `N'...'` prefix for values like `N'₹'`?
**Answer:**  
`CurrencySymbol` in `dbo.Settings` is defined as `NVARCHAR(10)`. Without the `N` prefix (`'₹'`), SQL Server treats string literals as single-byte `VARCHAR` using the database collation codepage (Windows-1252), converting `₹` into `?`. Using `N'₹'` preserves Unicode characters, and `SettingsSqlEntityMapper.NormalizeCurrencySymbol` in `DataAccess/SettingsRepository.cs` also normalizes any corrupted symbol (`?`, mojibake, or HTML entity strings) back to `₹`.

---

## 3. OOP Concepts, Generics & Collections

### Q6. Where are Abstraction, Encapsulation, Inheritance, and Polymorphism applied?
**Answer:**  
- **Abstraction:** Interfaces (`IRepository<T>`, `ITransactionalRepository<T>`, `ISoftDeleteRepository<T>`, `ISqlEntityMapper<T>`) define contracts without exposing ADO.NET internals to `.aspx.cs` pages.
- **Encapsulation:** `DatabaseService` encapsulates connection lifecycle, command execution, and transaction handling; repositories encapsulate table SQL and mapping logic.
- **Inheritance:** Entity repositories such as `SettingsRepository` inherit common CRUD behavior (`GetAll`, `GetAllActive`, `GetById`, `Add`, `Update`, `Delete`) from `GenericRepository<T>`.
- **Polymorphism:** Entity mappers implement `ISqlEntityMapper<T>` (and optionally `ISoftDeleteSqlEntityMapper<T>`), supplying entity-specific `Map(IDataRecord)` and parameter binders to `GenericRepository<T>`.

### Q7. Which strongly typed collections do you use and why?
**Answer:**  
`IList<T>` and `List<T>` are used for repository results and line items (e.g., `IList<SaleItem>`), while `Dictionary<int, bool>` is used to store permission/flag lookups cleanly in memory.

---

## 4. ASP.NET Lifecycle, State Management & Request Pipeline

### Q8. Which State Management mechanisms are used in StockForge?
**Answer:**  
- **Session State (`Session`):** Tracks authenticated identity (`Session["IsAuthenticated"]`, `Session["UserId"]`, `Session["UserRole"]`) and multi-step flows such as `ForgotPassword.aspx.cs` storing `Session["StockForge_ResetEmail"]` between sending the OTP and verifying it. Configured in `Web.config` as `InProc` with `timeout="20"` and `cookieless="UseCookies"`.
- **Forms Authentication Cookies:** Configured in `Web.config` (`loginUrl="~/Account/Login.aspx"`, `slidingExpiration="true"`, `protection="All"`, `httpOnlyCookies="true"`) to protect cookies against client-side script access.
- **ViewState:** Preserves page control values, active filters, pagination index (`CurrentPage`), and record IDs across postbacks.

### Q9. Why does authentication and RBAC enforcement run in `Global.Application_AcquireRequestState` instead of `Application_BeginRequest`?
**Answer:**  
In the ASP.NET pipeline, `Session` is **not yet available** during `Application_BeginRequest`. In `Global.asax.cs`:
- `Application_BeginRequest` handles early pipeline checks like `EnforceProductionHttps(context)`.
- `Application_AcquireRequestState` executes after `Session` state has been loaded, allowing reliable checks of `Session["IsAuthenticated"]` and `Session["UserRole"]` to guard protected `.aspx` routes (`/users/`, `/settings/`, `/purchases/`, `/reports/`), backed up by `SiteMaster.Page_Init` in `Site.Master.cs`.

---

## 5. Authentication, Password Security & OTP Reset

### Q10. How are user passwords stored and verified?
**Answer:**  
`AuthService` (`DataAccess/AuthService.cs`) hashes passwords using **PBKDF2** (`Rfc2898DeriveBytes`) with `HashIterations = 100000` (100,000 iterations) and a cryptographic salt. Plaintext passwords are never saved in the database.

### Q11. How do you prevent brute-force login attacks?
**Answer:**  
`AuthService.Authenticate` queries `dbo.UserLoginHistory` for failed login attempts in the last 15 minutes (`DATEADD(MINUTE, -15, GETDATE())`). Once failed attempts reach `AuthMaxFailedAttempts` (`5` in `Web.config`), it logs a `"Locked"` event and temporarily blocks login for 15 minutes.

### Q12. How does the 6-digit OTP password reset flow work?
**Answer:**  
In `Account/ForgotPassword.aspx.cs`:
1. **Step 1 (`btnSendOtp_Click`):** Validates the email, triggers `AccountService.SendPasswordResetOtp(email)` via configured SMTP settings (`Web.config`), and stores the target email in `Session["StockForge_ResetEmail"]`.
2. **Step 2 (`btnVerifyAndReset_Click`):** Verifies the 6-digit OTP and matching new password before updating the user's password hash.

---

## 6. XSS Protection, Encoding, Error Handling & PDF Export

### Q13. How do you prevent Cross-Site Scripting (XSS)?
**Answer:**  
- ASPX output uses auto-encoded `<%: ... %>` expressions and `Server.HtmlEncode(...)` in `<%# ... %>` data bindings and `Literal` assignments.
- Alert helpers in `DataAccess/WebFormHelpers.cs` encode messages via `HttpUtility.HtmlEncode`.
- Client-side topbar search rendering (`Controls/Topbar.ascx`) escapes dynamic text with `escapeHtml(...)` before building HTML.

### Q14. How are UTF-8 characters (like `₹`) and clean icons handled consistently?
**Answer:**  
- `Web.config` enforces `<globalization fileEncoding="utf-8" requestEncoding="utf-8" responseEncoding="utf-8" culture="en-IN" uiCulture="en-IN" />`.
- `Stock_Forgeeee.csproj` specifies `<CodePage>65001</CodePage>` for Debug and Release builds, and non-ASCII `.cs`/`.aspx`/`.ascx`/`.sql` files carry UTF-8 BOMs.
- UI arrows and navigation cues use Bootstrap Icons (`bi-arrow-right`, `bi-chevron-left`, `bi-chevron-right`) rather than raw HTML entities or platform-dependent emojis.

### Q15. How are downloadable PDF invoices generated?
**Answer:**  
`InvoicePdfGenerator.GenerateInvoicePdf` (`DataAccess/InvoicePdfGenerator.cs`) uses the **QuestPDF** library (`LicenseType.Community`) to build an A4 `byte[]` PDF containing store details/GSTIN, invoice status, billed customer info, line items table, and tax/payment totals, then streams it to the browser for download.

### Q16. How are unhandled database or runtime exceptions handled?
**Answer:**  
`Global.Application_Error` (`Global.asax.cs`) logs exceptions server-side via `AppLogger.LogError` (generating an `ERR-...` reference ID) and redirects `SqlException`/`DataAccessException` or non-debug failures to `~/Error/500.aspx` (paired with `<customErrors mode="RemoteOnly">` in `Web.config`) so raw stack traces or SQL messages are never exposed to end users.

---

## Quick Demo Navigation Cheat-Sheet

If the examiner asks you to open the code behind a feature:
- **Database & Transactions:** `DataAccess/DatabaseService.cs`, `DataAccess/AccountService.cs`
- **OOP & Generic Repository:** `DataAccess/GenericRepository.cs`, `DataAccess/SettingsRepository.cs`
- **Pipeline Auth, RBAC & Error Guard:** `Global.asax.cs`, `Site.Master.cs`
- **Password Hashing & Lockout:** `DataAccess/AuthService.cs`
- **6-Digit OTP Reset:** `Account/ForgotPassword.aspx.cs`
- **PDF Generation:** `DataAccess/InvoicePdfGenerator.cs`
