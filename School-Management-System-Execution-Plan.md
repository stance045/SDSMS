# School Management System — Execution Plan

> A step-by-step, command-level playbook for **building** the system described in `School-Management-System-Plan.md`. This is the "sit down and execute" companion: exact commands, ordered tasks, and a clear acceptance check after each step.
>
> Stack: **ASP.NET Core 9 · EF Core 9 · SQL Server · Angular 19 · Clean Architecture**

---

## How to Use This Document

- Work **top to bottom**. Don't skip ahead — later steps assume earlier ones are green.
- Each task has a `✅ Acceptance` line. Don't mark a task done until it passes.
- Each numbered block = one Git branch and one Pull Request (see Git workflow below).
- `[ ]` checkboxes are for you to tick as you go.

---

## 0. Prerequisites & Environment Setup

**Install (one time):**
- [ ] .NET 9 SDK → `dotnet --version` shows 9.x
- [ ] Node.js LTS (20+) → `node -v`
- [ ] Angular CLI → `npm i -g @angular/cli` then `ng version` shows 19.x
- [ ] Docker Desktop → `docker --version`
- [ ] SQL Server (Docker image is fine — see step 1.6)
- [ ] EF Core tools → `dotnet tool install --global dotnet-ef`
- [ ] IDE: Visual Studio 2022 / Rider / VS Code + C# Dev Kit

**✅ Acceptance:** all version commands above return without error.

---

## Git Workflow (apply to every step below)

```bash
git checkout main
git pull
git checkout -b feat/<step-name>     # e.g. feat/auth-module
# ...do the work, commit in small chunks...
git push -u origin feat/<step-name>
# open a PR → CI must pass → merge → delete branch
```

- Branch prefixes: `feat/`, `fix/`, `chore/`, `test/`, `docs/`.
- Commit style: `feat(auth): add refresh token rotation`.
- **Never** commit secrets, connection strings with passwords, or `appsettings.*.Local.json`.

---

# PHASE 0 — Foundation (Walking Skeleton)

Goal: one trivial request flows Angular → API → SQL Server in Docker, with logging, Swagger, and green CI.

### Step 1.1 — Create solution & projects
```bash
mkdir SchoolMS && cd SchoolMS
dotnet new sln -n SchoolMS

dotnet new classlib  -n SchoolMS.Domain         -o src/SchoolMS.Domain
dotnet new classlib  -n SchoolMS.Application     -o src/SchoolMS.Application
dotnet new classlib  -n SchoolMS.Infrastructure  -o src/SchoolMS.Infrastructure
dotnet new webapi    -n SchoolMS.Api             -o src/SchoolMS.Api

dotnet new xunit -n SchoolMS.UnitTests        -o tests/SchoolMS.UnitTests
dotnet new xunit -n SchoolMS.IntegrationTests -o tests/SchoolMS.IntegrationTests

dotnet sln add (Get-ChildItem -Recurse *.csproj)   # PowerShell
# or: dotnet sln add $(find . -name "*.csproj")     # bash
```

**Wire the dependency rule** (`Api → Infrastructure → Application → Domain`):
```bash
dotnet add src/SchoolMS.Application reference src/SchoolMS.Domain
dotnet add src/SchoolMS.Infrastructure reference src/SchoolMS.Application
dotnet add src/SchoolMS.Api reference src/SchoolMS.Infrastructure
dotnet add tests/SchoolMS.UnitTests reference src/SchoolMS.Application
dotnet add tests/SchoolMS.IntegrationTests reference src/SchoolMS.Api
```
✅ **Acceptance:** `dotnet build` succeeds; Domain references nothing.

### Step 1.2 — Install core NuGet packages
```bash
# Infrastructure
dotnet add src/SchoolMS.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/SchoolMS.Infrastructure package Microsoft.EntityFrameworkCore.Design
# Application
dotnet add src/SchoolMS.Application package AutoMapper
dotnet add src/SchoolMS.Application package FluentValidation
dotnet add src/SchoolMS.Application package MediatR        # optional CQRS-lite
# Api
dotnet add src/SchoolMS.Api package Serilog.AspNetCore
dotnet add src/SchoolMS.Api package Serilog.Sinks.Console
dotnet add src/SchoolMS.Api package Serilog.Sinks.File
dotnet add src/SchoolMS.Api package Swashbuckle.AspNetCore
dotnet add src/SchoolMS.Api package Microsoft.AspNetCore.Authentication.JwtBearer
# Tests
dotnet add tests/SchoolMS.UnitTests package Moq
dotnet add tests/SchoolMS.UnitTests package FluentAssertions
dotnet add tests/SchoolMS.IntegrationTests package Testcontainers.MsSql
dotnet add tests/SchoolMS.IntegrationTests package Microsoft.AspNetCore.Mvc.Testing
```
✅ **Acceptance:** `dotnet restore && dotnet build` succeeds.

### Step 1.3 — DbContext + first migration (Ping entity)
- [ ] In Domain: add a throwaway `PingRecord` entity (`Id`, `Message`, `CreatedAt`).
- [ ] In Infrastructure: create `SchoolMSDbContext : DbContext` with `DbSet<PingRecord>`.
- [ ] Register DbContext in Api `Program.cs` using `Configuration.GetConnectionString("Default")`.
```bash
dotnet ef migrations add InitialCreate -p src/SchoolMS.Infrastructure -s src/SchoolMS.Api
dotnet ef database update            -p src/SchoolMS.Infrastructure -s src/SchoolMS.Api
```
✅ **Acceptance:** migration runs; table appears in SQL Server.

### Step 1.4 — Cross-cutting middleware
- [ ] Serilog request logging configured in `Program.cs`.
- [ ] Global exception-handling middleware returning the standard envelope: `{ success, data, message, errors }`.
- [ ] Swagger configured **with JWT bearer support** (so later auth is testable).
✅ **Acceptance:** Swagger UI loads at `/swagger`; an unhandled error returns the JSON envelope, not a stack trace.

### Step 1.5 — Ping endpoint (end-to-end proof)
- [ ] `GET /api/v1/ping` writes + reads a `PingRecord`, returns it in the envelope.
✅ **Acceptance:** calling it via Swagger inserts a row and returns 200.

### Step 1.6 — Dockerize
- [ ] `Dockerfile` for the API (multi-stage build).
- [ ] `docker-compose.yml` with services: `sqlserver`, `api`, (later) `web`.
- [ ] Connection string points to the `sqlserver` service name.
```bash
docker-compose up --build
```
✅ **Acceptance:** `GET /api/v1/ping` works against the containerized stack.

### Step 1.7 — Angular workspace + shell
```bash
cd client
ng new school-ms-web --standalone --routing --style=scss
cd school-ms-web
ng add @angular/material
```
- [ ] App layout (toolbar + sidenav), routing, Material theme.
- [ ] `core/` (interceptors, guards, services), `shared/` (table, dialog), `features/` folders.
- [ ] HTTP interceptor (auth header placeholder + global error toast).
- [ ] A `PingService` that calls the API; a page that displays the ping result.
✅ **Acceptance:** Angular page shows live data fetched from the API.

### Step 1.8 — CI pipeline
- [ ] GitHub Actions workflow: restore → build → `dotnet test` → `ng lint`/`ng test --watch=false`.
✅ **Acceptance:** PR shows a green CI check.

### Step 1.9 — Reusable building blocks (build once, reuse everywhere)
- [ ] Generic paged-result class + base repository (`IRepository<T>` + EF implementation).
- [ ] Soft-delete global query filter + auditing interceptor (`CreatedBy/UpdatedBy/At`).
- [ ] Angular reusable server-side data-table component (sort/filter/paginate) + confirm-dialog + form-field wrappers.
✅ **Acceptance:** the data-table renders paged data from the ping/sample endpoint.

> 🎯 **Phase 0 done when:** `docker-compose up` brings up the full stack, Angular shows live API data, CI is green, and the reusable repo + table components exist. Delete the `PingRecord` later or keep it as a health check.

---

# PHASE 1 — Authentication & Authorization (Milestone 1)

### Step 2.1 — Domain & schema
- [ ] Entities: `User`, `Role`, `Permission`, `UserRole`, `RolePermission`, `RefreshToken`.
- [ ] Migration + update database.
✅ **Acceptance:** identity tables created.

### Step 2.2 — Seeding
- [ ] Seed default roles (Admin, Teacher, etc.), a base permission set, and one Admin user (hashed password) on startup.
✅ **Acceptance:** Admin row + roles + permissions exist after first run.

### Step 2.3 — Auth services
- [ ] Password hashing (ASP.NET Core `PasswordHasher` or BCrypt).
- [ ] JWT generation (claims include userId + permissions).
- [ ] Refresh-token issue + **rotation** (revoke old, store new) + expiry.
✅ **Acceptance:** unit tests cover token issue/refresh/expire/revoke.

### Step 2.4 — Endpoints
- [ ] `POST /auth/login`, `POST /auth/refresh`, `POST /auth/logout`, `POST /auth/change-password`.
- [ ] `[HasPermission("...")]` authorization policy/handler.
✅ **Acceptance:** protected endpoint returns 401 without token, 403 without permission, 200 with both.

### Step 2.5 — Angular auth
- [ ] Login page (reactive form), `AuthService`, token storage, silent refresh on 401 (in interceptor).
- [ ] `authGuard` + `permissionGuard`; role/permission-aware menu rendering.
✅ **Acceptance:** login works; refresh is transparent; menu reflects permissions; logout clears state.

> 🎯 **Milestone 1 demo:** Admin logs in, sees an authorized dashboard shell, unauthorized users are blocked at both API and UI.

---

# PHASE 2 — Master Data: Academic Year, Class, Section, Subject

For **each** of the four entities, repeat this vertical-slice template (this is now the reusable recipe for every CRUD module):

1. **Domain:** entity (with audit/soft-delete base).
2. **EF:** configuration + migration + update.
3. **Application:** DTOs, FluentValidation validators, AutoMapper profile, command/query handlers.
4. **Api:** controller with `GET (paged)`, `GET/{id}`, `POST`, `PUT`, `DELETE`, each behind a permission policy.
5. **Tests:** unit tests for handlers/validators; one integration test for the happy path.
6. **Angular:** feature module, list page (reusable table), create/edit form, delete confirm, wired to API.

✅ **Acceptance (per entity):** full CRUD works through the UI with validation; tests pass.
> 🎯 **Phase 2 demo:** Admin configures the current academic year, classes, sections, and subjects.

---

# PHASE 3 — Student Management (Milestone 2)

- [ ] Student entity + migration (admission no, profile fields, class/section FK, status).
- [ ] CRUD vertical slice (use the Phase 2 recipe).
- [ ] **Admission** workflow (create + assign class/section/year).
- [ ] **Documents**: file upload via `IFileStorage` abstraction (local disk now).
- [ ] **Promotion**: action to move student(s) to next class / academic year.
- [ ] Search + filter + pagination + soft delete.
✅ **Acceptance:** full student lifecycle + document upload + promotion, all tested.
> 🎯 **Milestone 2 demo:** admit a student, upload a document, promote to next class.

---

# PHASE 4 — Teacher Management (Milestone 3)

- [ ] Teacher entity + CRUD slice.
- [ ] `TeacherSubjects` assignment (teacher → subject → class).
✅ **Acceptance:** create teachers and assign them subjects/classes.

---

# PHASE 5 — Attendance (Milestone 4)

- [ ] `StudentAttendance` + `TeacherAttendance` entities + migrations.
- [ ] Bulk-mark endpoint (mark a whole class for a date in one call).
- [ ] Angular bulk-marking grid (class + date → mark all present/absent, adjust individuals).
- [ ] Attendance report by class + date range.
- [ ] Handle holidays / duplicate-day edge cases.
✅ **Acceptance:** mark and report attendance; edge cases handled; tests pass.

---

# PHASE 6 — Fees Management (Milestone 5)

- [ ] `FeeStructure`, `FeePayment` entities + migrations.
- [ ] Define fee structure by class/category.
- [ ] Collect fee → generate receipt (receipt no, PDF).
- [ ] Due/outstanding report.
- [ ] **Online payment**: `IPaymentGateway` abstraction → Stripe/Razorpay **sandbox** implementation; webhook to confirm.
✅ **Acceptance:** structure → collect → receipt → dues; sandbox payment completes and reconciles.

---

# PHASE 7 — Examination (Milestone 6)

- [ ] `Exam`, `ExamSubject`, `Marks` entities + migrations.
- [ ] Exam setup (exam → subjects → max/pass marks).
- [ ] Marks entry grid (per class/subject).
- [ ] Result + grade generation logic.
- [ ] **Report card PDF** export (per student).
✅ **Acceptance:** create exam → enter marks → generate results → export report card PDF.

---

# PHASE 8 — Reports & Analytics + Dashboard (Milestone 7)

- [ ] Dashboard KPIs: total students, attendance %, fee collection, results summary (role-aware).
- [ ] Reports: attendance / fee / exam with **Excel + PDF export**.
- [ ] Cache expensive aggregates where sensible.
✅ **Acceptance:** dashboard loads real aggregates fast; all exports work.

---

# PHASE 9 (Optional) — Timetable · Library · Transport · Communication

Build only if extending past interview-ready. Each follows the same vertical-slice recipe.
- Timetable (class + teacher), Library (issue/return/fines), Transport (routes/assignment), Notifications (email/SMS via abstraction).

---

# FINAL — Hardening & Packaging

- [ ] Raise test coverage on Application + Domain to a meaningful level.
- [ ] Review all endpoints for permission guards + validation.
- [ ] Polished `README.md`: architecture diagram, setup steps, screenshots/GIFs.
- [ ] One-command startup verified on a clean machine (`docker-compose up`).
- [ ] Seed/demo data script for instant demos.
- [ ] Record a 3–5 min walkthrough video.
- [ ] (Optional) Deploy to Azure App Service + Azure SQL via CD.

✅ **Project is portfolio-ready when every box in this section is ticked.**

---

## Daily Execution Rhythm (suggested)

1. Pick the next unchecked step → create its branch.
2. Write the slice **DB → Application → API → tests → UI**, committing in small chunks.
3. Run tests + `docker-compose up` locally.
4. Open PR → CI green → merge → tick the box.
5. Update README/screenshots if the step added a visible feature.

> Discipline rule: **finish a vertical slice before starting the next.** A half-built module across many features is harder to recover than one complete module at a time.
