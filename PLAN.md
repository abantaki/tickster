# Plan: Tickster — Web-Based Ticketing System

A .NET 8 monolithic MVC ticketing system where users create/track tickets and admins manage/resolve them. Uses ASP.NET Core Identity for authentication, EF Core + SQL Server (Docker locally, Azure SQL in production).

---

## Phase 1 — Project Scaffolding & Infrastructure ✅

1. **Create solution and project structure**
   - `dotnet new sln -n Tickster`
   - `dotnet new mvc -n Tickster.Web -o src/Tickster.Web --auth Individual`
     (The `--auth Individual` flag scaffolds ASP.NET Core Identity with EF Core)
   - Add a class library for shared domain: `dotnet new classlib -n Tickster.Core -o src/Tickster.Core`
   - Reference Tickster.Core from Tickster.Web
   - Final structure:
     ```
     Tickster.sln
     src/
       Tickster.Web/        (MVC app, controllers, views, Identity)
       Tickster.Core/       (Domain models, enums, constants)
     ```

2. **Docker Compose for local SQL Server**
   - Create `docker-compose.yml` at repo root with `mcr.microsoft.com/mssql/server:2022-latest`
   - Expose port 1433, set SA password via `.env` file (gitignored)
   - Create `.env.example` with placeholder values

3. **Configure EF Core & connection strings**
   - `appsettings.Development.json` → Docker SQL Server connection string
   - `appsettings.json` → placeholder for Azure SQL (populated via Azure App Settings at deploy time)
   - Register `ApplicationDbContext` in `Program.cs` with `UseSqlServer()`

4. **Configure ASP.NET Core Identity**
   - Seed two roles on startup: `User`, `Admin`
   - Seed a default admin account (email/password from config or environment variable)
   - Configure password policy (reasonable defaults for a prototype)

**Verification:** `docker compose up -d`, `dotnet ef migrations add Init`, `dotnet ef database update`, `dotnet run` → Identity login/register pages work; roles seeded in DB.

---

## Phase 2 — Design System & Theme ✅

5. **Define color palette and design tokens**
   - Choose a primary brand color, secondary/accent color, and semantic colors (success, warning, danger, info)
   - Define the palette as CSS custom properties in `wwwroot/css/site.css` (e.g., `--color-primary`, `--color-accent`, `--status-open`, `--status-inprogress`, `--status-resolved`, `--status-closed`, `--priority-critical`, `--priority-high`, `--priority-medium`, `--priority-low`)
   - Pick a Google Font or system font stack for headings vs. body text

6. **Override Bootstrap 5 defaults**
   - Customize Bootstrap via CSS variable overrides (Bootstrap 5.3+ supports `--bs-primary`, etc.) or a custom `_variables.scss` if using Sass
   - Set consistent border-radius, shadow, and spacing values as design tokens
   - Define reusable component styles: status badges, priority pills, card styles, form input focus states

7. **Build shared layout and chrome**
   - `_Layout.cshtml` — navbar with logo/brand, role-aware links (My Tickets for users, Admin Panel for admins), login/register/logout
   - Footer with project name / thesis attribution
   - Flash message partial (`_FlashMessages.cshtml`) using TempData for success/error feedback
   - Breadcrumb partial (`_Breadcrumbs.cshtml`)

8. **Create a style guide page** (optional but recommended for thesis)
   - A `/StyleGuide` route (dev-only) that renders all design tokens, badge variants, button states, card layouts, and form elements on one page
   - Serves as a living reference and makes the design system demonstrable in the thesis

9. **Client-side validation setup**
   - jQuery Unobtrusive Validation (ships with MVC template) — verify it's wired into the layout
   - Server-side validation always present as primary defense

**Verification:** `dotnet run` → navigate the app skeleton → navbar renders with correct links, design tokens apply, flash messages display, style guide page (if created) shows all components correctly. Test responsive layout on mobile viewport.

---

## Phase 3 — Domain Models & Database Schema ✅

10. **Define domain enums in Tickster.Core**
    - `TicketStatus`: Open, InProgress, Resolved, Closed
    - `TicketPriority`: Low, Medium, High, Critical
    - `TicketCategory`: enum or string — e.g., Bug, FeatureRequest, Question, Other

11. **Define domain entities in Tickster.Core**
    - `Ticket`: Id, Title, Description, Category, Priority, Status, CreatedAt, UpdatedAt, CreatorId (FK → ApplicationUser), AssignedAdminId (nullable FK → ApplicationUser)
    - `Comment`: Id, Content, CreatedAt, AuthorId (FK → ApplicationUser), TicketId (FK → Ticket)

12. **Extend ApplicationUser** (inherits IdentityUser)
    - Add: FirstName, LastName
    - Navigation properties: CreatedTickets, AssignedTickets, Comments

13. **Update ApplicationDbContext**
    - DbSet\<Ticket\>, DbSet\<Comment\>
    - Fluent API configuration for relationships, indexes (e.g., index on Status, CreatorId)
    - Configure cascade delete rules (delete ticket → delete its comments)

14. **Create and apply EF migration**
    - `dotnet ef migrations add AddTicketsAndComments`
    - `dotnet ef database update`

**Verification:** Inspect database with a tool (Azure Data Studio / SSMS / DBeaver) — tables exist with correct columns, FKs, indexes.

---

## Phase 4 — Ticket CRUD (User-Facing) ✅

15. **TicketsController** — User actions
    - `Index` (GET): List current user's tickets, filterable by status/priority
    - `Details/{id}` (GET): Show ticket + comments; authorize only creator or admin
    - `Create` (GET/POST): Form with Title, Description, Category, Priority; auto-set Status=Open, CreatorId
    - `Edit/{id}` (GET/POST): Allow creator to edit title/description/category while status is Open

16. **ViewModels**
    - `TicketListViewModel`, `TicketDetailsViewModel`, `TicketCreateViewModel`, `TicketEditViewModel`
    - Use manual mapping (recommended for a thesis — simpler, more transparent)

17. **Views** (Razor) — using design system from Phase 2
    - `Tickets/Index.cshtml` — table/card list with themed status badges and priority indicators
    - `Tickets/Details.cshtml` — ticket info + comment thread + "Add comment" form
    - `Tickets/Create.cshtml` — creation form with validation
    - `Tickets/Edit.cshtml` — edit form

18. **Comments** — nested within ticket details
    - `CommentsController` or handled via TicketsController
    - `AddComment` (POST): TicketId, Content, AuthorId; redirect back to Details
    - Both users (creators) and admins can comment

**Verification:** Register a user → create a ticket → view in list → open details → add comment → edit ticket. All CRUD flows work with Phase 2 styling applied. Validation errors display correctly.

---

## Phase 5 — Admin Panel ✅

19. **AdminController** (authorize `[Authorize(Roles = "Admin")]`)
    - `Dashboard` (GET): Summary stats — tickets by status, by priority, recent tickets
    - `Tickets` (GET): All tickets across all users, filterable/sortable by status, priority, date, assignee
    - `TicketDetails/{id}` (GET): Full ticket view with admin actions
    - `UpdateStatus` (POST): Change ticket status (enforces valid transitions: Open→InProgress→Resolved→Closed)
    - `AssignToMe` (POST): Set AssignedAdminId to current admin
    - `Unassign` (POST): Clear AssignedAdminId

20. **Admin Views** — using design system from Phase 2
    - `Admin/Dashboard.cshtml` — stat cards/counters using themed cards
    - `Admin/Tickets.cshtml` — full ticket list with filters
    - `Admin/TicketDetails.cshtml` — detail view with status-change buttons, assign/unassign

21. **User management (basic)**
    - `Admin/Users` (GET): List all users with roles
    - `Admin/PromoteToAdmin` / `DemoteToUser` (POST): role management
    - No user deletion for the prototype (soft-delete or out of scope)

**Verification:** Log in as admin → see dashboard with correct counts → browse all tickets → change status → assign ticket → manage users.

---

## Phase 6 — Status Workflow & Business Rules

22. **Status transition validation**
    - Define allowed transitions: Open→InProgress, InProgress→Resolved, Resolved→Closed, Resolved→Open (reopen)
    - Implement as a service: `TicketWorkflowService.CanTransition(currentStatus, newStatus)` → bool
    - Admin-only status changes; users can only request reopen (or this is out of scope)

23. **Audit trail (lightweight)**
    - `UpdatedAt` timestamp on Ticket, updated on every status change
    - Optionally: add a `StatusChange` comment automatically ("Status changed from X to Y by Admin")

**Verification:** Attempt invalid status transitions (e.g., Open→Closed directly) → rejected. Valid transitions succeed. UpdatedAt reflects changes.

---

## Phase 7 — Azure Deployment

24. **Prepare for Azure**
    - Add `Dockerfile` to Tickster.Web (multi-stage build: SDK → runtime image)
    - Add `.dockerignore`
    - Ensure EF migrations can run on startup or via a CLI command

25. **Azure resources** (manual via Azure Portal or Azure CLI)
    - Azure SQL Database (Basic/S0 tier for prototype)
    - Azure App Service (Linux, B1 tier) or Azure Container Apps
    - Configure connection string in App Service → Configuration → Connection Strings
    - Enable HTTPS-only

26. **CI/CD (optional stretch)**
    - GitHub Actions workflow: build → test → publish → deploy to Azure App Service
    - Triggered on push to `main`

**Verification:** App runs on Azure URL. Can register, login, create tickets, admin panel works. Database persists across restarts.

---

## Phase 8 — Testing & Documentation

27. **Manual testing**
    - Create a test matrix: user registration, login, ticket CRUD, admin workflows, edge cases (empty fields, unauthorized access, invalid status transitions)
    - Document test results

28. **Unit tests (recommended)**
    - `Tickster.Tests` project (xUnit)
    - Test `TicketWorkflowService` status transition logic
    - Test controller actions with mocked DbContext (or use in-memory provider)

29. **Technical documentation**
    - README.md: project overview, setup instructions, architecture diagram
    - Document database schema (ER diagram)
    - API/controller action reference
    - Deployment guide

**Verification:** All manual test cases pass. Unit tests pass (`dotnet test`). README is clear enough for another developer to run the project.

---

## Relevant Files (to be created)

| File | Purpose |
|------|---------|
| `Tickster.sln` | Solution file |
| `docker-compose.yml` | Local SQL Server |
| `.env.example` | Environment variable template |
| `src/Tickster.Core/Models/Ticket.cs` | Ticket entity |
| `src/Tickster.Core/Models/Comment.cs` | Comment entity |
| `src/Tickster.Core/Enums/TicketStatus.cs` | Status enum |
| `src/Tickster.Core/Enums/TicketPriority.cs` | Priority enum |
| `src/Tickster.Core/Enums/TicketCategory.cs` | Category enum |
| `src/Tickster.Web/Models/ApplicationUser.cs` | Extended Identity user |
| `src/Tickster.Web/Data/ApplicationDbContext.cs` | EF Core context |
| `src/Tickster.Web/Data/SeedData.cs` | Role + admin seeding |
| `src/Tickster.Web/Services/TicketWorkflowService.cs` | Status transition logic |
| `src/Tickster.Web/Controllers/TicketsController.cs` | User ticket CRUD |
| `src/Tickster.Web/Controllers/CommentsController.cs` | Comment actions |
| `src/Tickster.Web/Controllers/AdminController.cs` | Admin panel |
| `src/Tickster.Web/ViewModels/` | View model classes |
| `src/Tickster.Web/Views/Tickets/` | User ticket views |
| `src/Tickster.Web/Views/Admin/` | Admin views |
| `src/Tickster.Web/Views/Shared/_Layout.cshtml` | Shared layout |
| `src/Tickster.Web/Dockerfile` | Container build |
| `tests/Tickster.Tests/` | Unit test project |

---

## Decisions

- **Monolithic MVC** — single deployable project, simplest for a thesis prototype
- **Manual ViewModel mapping** over AutoMapper — more explicit, easier to explain in thesis
- **Two roles only** (User, Admin) — keeps authorization straightforward
- **No email notifications** — out of scope for prototype
- **No file attachments** — out of scope for prototype
- **SQL Server in Docker locally, Azure SQL in production** — best Azure compatibility
- **Status transitions enforced server-side** — business rule integrity
- **No soft-delete** — hard delete or simply no deletion for prototype scope

---

## Further Considerations

1. **Category as enum vs. DB table** — Enum is simpler but requires redeployment to add categories. A `Categories` table allows admin-managed categories at runtime. *Recommendation: start with enum, migrate to table later if needed.*
2. **Real-time updates** — SignalR could push ticket status changes to connected users. Nice for the thesis but adds complexity. *Recommendation: defer to a stretch goal.*
3. **Pagination** — Ticket lists should paginate for production-readiness. *Recommendation: implement in Phase 4/5 with a simple skip/take approach.*
