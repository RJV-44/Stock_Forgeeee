# CE545 - Enterprise Computing Through .NET Frameworks  
## Assessment Tracker & TSEE Completion Report

**Subject:** Enterprise Computing Through .NET Frameworks (CE545)  
**Branch/Semester:** CE/IT, 5th Semester  
**Academic Year:** 2026-27  
**Project:** StockForge Hardware & Inventory ERP  

---

## Overall Assessment Summary

| Component | Max Marks | Status | Marks/Progress |
|---|---:|---|---|
| Continuous Internal Evaluation (CIE) | 50 | ✅ Completed | TCIE-1 ✅, TCIE-2 ✅, TCIE-3 ✅ |
| Semester End Examination (SEE) | 50 | ✅ Ready for Evaluation | TSEE (50/50 Rubric Met) |
| Practical Continuous Internal Evaluation (PCIE) | 50 | ✅ Completed | PCIE-1 ✅, PCIE-2 ✅, PCIE-3 ✅ |
| Practical Semester End Examination (PSEE) | 50 | ⏳ Pending | Schedule with faculty |

---

## TSEE 50-Mark Rubric Mapping & Verification

### 1. Implementation of Layouts (20 Marks) — Target: Excellent (81-100%)
- [x] All 50+ wireframe activities implemented and responsive.
- [x] **Customer Management:** Listing, filtering, search, add, edit, and profile views.
- [x] **Sales Management:** Cart creation, real-time stock sync, list with status/date filters, payment tracking.
- [x] **Invoice Generation:** Pixel-perfect tax invoice preview with print stylesheets and QuestPDF document download.
- [x] **User Management & RBAC:** User listing, creation, role assignment, and dynamic permission matrix.
- [x] **Store Settings & Live Notifications:** Live alert badges, unread counter, business and GST configuration.

### 2. Database Connectivity (10 Marks) — Target: Excellent (81-100%)
- [x] Fully parameterized ADO.NET SQL commands via `DatabaseService` avoiding SQL injection.
- [x] Two-phase commit / transactional integrity (`ExecuteInTransaction`) across multi-table writes (e.g. Sales order + Inventory stock deduction + Invoice payments).
- [x] Database migrations, seed data, and schema definitions in `StockForge_Schema.sql`.

### 3. OOP Concepts & Collection Implementation (5 Marks) — Target: Excellent (81-100%)
- [x] **Generic Repository Pattern:** `GenericRepository<T>`, `IRepository<T>`, `ISoftDeleteRepository<T>`.
- [x] **Encapsulation & Abstraction:** Separation between Presentation Layer (ASPX), Data Access Layer (Repositories/Services), and Data Models.
- [x] **Polymorphic Mappers:** `ISqlEntityMapper<T>` implemented by entity-specific mappers (`CustomerSqlEntityMapper`, `SaleSqlEntityMapper`, `UserSqlEntityMapper`).
- [x] **Strongly Typed Collections:** `IList<T>`, `List<SaleItem>`, `Dictionary<int, bool>` for permission grants.

### 4. State Management (5 Marks) — Target: Excellent (81-100%)
- [x] **Session State:** `Session["UserId"]`, `Session["UserName"]`, `Session["UserRole"]` with server-side authentication guards in `Site.Master.cs`.
- [x] **ViewState:** Preserving page number, sorting order, active filters, and editing entity IDs across postbacks.
- [x] **Forms Authentication:** Cryptographically signed authentication tickets and HTTP-only session cookies.

### 5. Version Control Using GitHub (5 Marks) — Target: Excellent (81-100%)
- [x] Proper git authoring configured to main account (`khushop03 <khushdobariya03@gmail.com>`).
- [x] Feature commits structured under Conventional Commits (`feat(customers)`, `feat(sales)`, `feat(users)`, `feat(settings-notifications)`, `feat(security)`).
- [x] Repository cleaned of binary outputs (`packages/`, `bin/`, `obj/` in `.gitignore`).

### 6. Voice-Viva Preparation (5 Marks) — Target: Excellent (81-100%)
*(See Viva Defense Cheat-Sheet below)*

---

# Voice-Viva Defense Cheat-Sheet

### Q1: What architecture does StockForge follow?
> **Answer:** StockForge follows an **N-Tier Layered Architecture**:
> 1. **Presentation Layer (UI):** ASP.NET WebForms (`.aspx`), Master Pages (`Site.Master`), User Controls (`Sidebar.ascx`, `Topbar.ascx`).
> 2. **Data Access Layer (DAL):** ADO.NET abstraction using `DatabaseService`, `GenericRepository<T>`, and typed repositories (`CustomerRepository`, `SaleRepository`, `UserRepository`).
> 3. **Model Layer:** Domain POCO entities (`Customer`, `Sale`, `SaleItem`, `User`, `StoreSettings`).
> 4. **Database:** Microsoft SQL Server with foreign key constraints, indexes, and soft-delete support (`IsActive`).

### Q2: How do you handle State Management?
> **Answer:**
> - **Session State (`Session`):** Used to maintain authenticated user identity (`Session["UserId"]`, `Session["UserRole"]`) across page requests. Protected pages verify this in `Site.Master.cs` and redirect unauthenticated requests to `~/Account/Login.aspx`.
> - **ViewState:** Used on list and detail pages to preserve current pagination index (`CurrentPage`), active search filters, and editing IDs across asynchronous postbacks without requiring database roundtrips.
> - **Forms Authentication Ticket:** Encrypted client-side cookie with HTTP-only and Secure flags to prevent session hijacking and XSS attacks.

### Q3: How do you demonstrate OOP principles in your code?
> **Answer:**
> - **Abstraction:** `IRepository<T>` defines contract methods (`GetAll`, `GetById`, `Add`, `Update`, `Delete`) without exposing ADO.NET details to web forms.
> - **Encapsulation:** Repository implementations encapsulate connection lifecycle, parameter binding, and transaction handling.
> - **Inheritance:** Concrete repositories inherit from `GenericRepository<T>`, sharing SQL execution and mapping logic.
> - **Polymorphism:** `ISqlEntityMapper<T>` has distinct mapping behaviors for each model entity (`Customer`, `Sale`, `User`), allowing `GenericRepository<T>` to generically map SQL result sets.
> - **Collections:** We utilize `List<T>`, `IList<T>`, and `Dictionary<int, bool>` for in-memory manipulation, pagination (`Skip`/`Take`), and batch updates (e.g. permission matrix).

### Q4: How is inventory stock kept consistent during a Sale?
> **Answer:**
> - In `SaleRepository.cs`, creating a sale runs inside `Db.ExecuteInTransaction(conn, tx)`.
> - If adding sale items, inserting the record, or deducting inventory units fails, the entire transaction **rolls back** automatically, preventing partial deductions or negative stock anomalies.

### Q5: How is PDF document generation implemented?
> **Answer:**
> - We utilize **QuestPDF** on the backend. When a user requests `Invoice.aspx?id=...&download=pdf`, `InvoicePdfGenerator.cs` builds a vector PDF document using a fluent C# API, calculates tax breakdowns, and streams the binary output with `Content-Disposition: attachment`.
