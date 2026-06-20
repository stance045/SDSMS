# SchoolMS — School Management System

A production-ready, full-stack School Management System built with **.NET 10** (Clean Architecture) and **Angular 21** (Material UI). Manages academic years, classes, sections, subjects, students, teachers, attendance, fees, and examinations — all behind JWT-secured role-based access.

---

## Architecture Overview

```
SchoolMS/
├── src/
│   ├── SchoolMS.Domain/          # Entities, enums — no dependencies
│   ├── SchoolMS.Application/     # CQRS commands/queries (MediatR), interfaces, validators (FluentValidation)
│   ├── SchoolMS.Infrastructure/  # EF Core (SQL Server), JWT, BCrypt, file storage, email
│   └── SchoolMS.Api/             # ASP.NET Core Web API — controllers, middleware, DI composition root
├── tests/
│   ├── SchoolMS.UnitTests/        # xUnit unit tests (5 green)
│   └── SchoolMS.IntegrationTests/ # Testcontainers scaffolding (extend as needed)
├── client/
│   └── school-ms-web/             # Angular 21 standalone app (Material UI, lazy routes)
├── Dockerfile                     # Multi-stage .NET build
├── docker-compose.yml             # SQL Server + API + Angular/Nginx
└── .github/workflows/ci.yml       # GitHub Actions: build, test, lint
```

### Dependency Rule

```
Domain ← Application ← Infrastructure ← Api
                ↑
            (interfaces only)
```

No layer references a layer above it. Infrastructure implements interfaces defined in Application; the API wires everything together via DI.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10, C# 13 |
| API framework | ASP.NET Core Web API |
| ORM | Entity Framework Core 10 (SQL Server) |
| CQRS | MediatR 12 |
| Validation | FluentValidation 11 |
| Auth | JWT Bearer + Refresh Token rotation |
| Passwords | BCrypt.Net-Next |
| Logging | Serilog (console + rolling file) |
| API docs | Swashbuckle 10 (OpenAPI 3) |
| Frontend | Angular 21 (standalone, lazy routes) |
| UI components | Angular Material 21 |
| HTTP | Angular HttpClient (functional interceptors) |
| Container | Docker + Nginx |
| CI/CD | GitHub Actions |

---

## Quick Start — Docker (recommended)

**Prerequisites**: Docker Desktop installed and running.

```bash
git clone <repo-url>
cd SchoolMS
docker-compose up --build
```

Services start in order:
1. `sqlserver` — SQL Server 2022 on port 1433 (with healthcheck)
2. `api` — ASP.NET Core API on port 5000, seeds data on first boot
3. `web` — Angular served via Nginx on **http://localhost:4200**

**Default credentials**

| Field | Value |
|---|---|
| Email | `admin@schoolms.com` |
| Password | `Admin@123` |

---

## Quick Start — Local Development

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- SQL Server (or use the Docker Compose `sqlserver` service alone)
- Angular CLI: `npm install -g @angular/cli`

### 1 — Backend

```bash
cd SchoolMS

# Restore and build
dotnet restore
dotnet build

# Apply migrations and seed (runs automatically on startup, or manually):
cd src/SchoolMS.Api
dotnet ef database update --project ../SchoolMS.Infrastructure

# Run API (listens on https://localhost:7001 / http://localhost:5000)
dotnet run
```

Open **http://localhost:5000/swagger** to explore all endpoints.

### 2 — Frontend

```bash
cd SchoolMS/client/school-ms-web

npm install
ng serve          # http://localhost:4200
```

### 3 — Run Tests

```bash
cd SchoolMS
dotnet test tests/SchoolMS.UnitTests
```

---

## Environment Configuration

### Backend — `src/SchoolMS.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Database=SchoolMS;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "SchoolMS_SuperSecretKey_AtLeast32Chars_2024!!",
    "Issuer": "SchoolMS.Api",
    "Audience": "SchoolMS.Client",
    "ExpiryMinutes": "60"
  },
  "FileStorage": {
    "BasePath": "wwwroot/uploads"
  }
}
```

For production, override `JwtSettings:Secret` and `ConnectionStrings:Default` via environment variables or a secrets manager.

### Frontend — `src/environments/environment.prod.ts`

```typescript
export const environment = {
  production: true,
  apiUrl: '/api'   // proxied by Nginx in Docker
};
```

For local dev (`environment.ts`): `apiUrl: 'http://localhost:5000/api'`

---

## API Reference

All endpoints return a unified envelope:

```json
{
  "succeeded": true,
  "message": "",
  "data": { ... },
  "errors": []
}
```

Paginated list responses include `items`, `totalCount`, `page`, `pageSize` inside `data`.

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/login` | Returns `accessToken` + `refreshToken` |
| POST | `/api/auth/refresh` | Rotates refresh token |
| POST | `/api/auth/logout` | Revokes refresh token |
| POST | `/api/auth/change-password` | Requires `Current-User` |

### Core Modules

| Module | Base URL | Key Operations |
|---|---|---|
| Academic Years | `/api/academic-years` | CRUD, set current |
| Classes | `/api/classes` | CRUD + subjects assignment |
| Sections | `/api/sections` | CRUD, link to class |
| Subjects | `/api/subjects` | CRUD |
| Students | `/api/students` | Admit, list (paginated + search), promote, documents |
| Teachers | `/api/teachers` | CRUD, assign subjects |
| Attendance | `/api/attendance` | Mark bulk, get by date/class |
| Fees | `/api/fees` | Define structure, record payments |
| Examination | `/api/examination` | Create exams, enter marks, generate results |
| Dashboard | `/api/dashboard` | Summary statistics |
| Roles | `/api/roles` | CRUD, assign permissions |

Full interactive docs available at `/swagger` when running locally.

---

## Roles & Permissions

Three seeded roles:

| Role | Permissions |
|---|---|
| **Admin** | All 49 permissions across all 12 modules |
| **Teacher** | View students/classes/sections/subjects; mark attendance; enter marks |
| **Student** | View own profile, own attendance, own fees, own exam results |

Permissions follow the pattern `Module.Action` (e.g. `Students.Create`, `Fees.View`). Custom roles can be created and assigned via the Roles API.

---

## Database Schema (key entities)

```
Users ──── UserRoles ──── Roles ──── RolePermissions ──── Permissions
                    
AcademicYears
    └── Classes ──── ClassSubjects ──── Subjects
            └── Sections
                    └── Students ──── StudentDocuments
                    └── Teachers ──── TeacherSubjects
                    └── Attendance
                    └── FeeStructures ──── FeePayments
                    └── Examinations ──── ExamResults
```

All entities inherit from `SoftDeleteEntity` — deletes are logical (`IsDeleted = true`), never physical. EF global query filters exclude soft-deleted rows automatically.

---

## Security

- **JWT access tokens** — 60-minute expiry, HMAC-SHA256 signed
- **Refresh tokens** — 64-byte cryptographically random, 7-day expiry, rotated on each use (old token revoked)
- **Passwords** — BCrypt work factor 12
- **CORS** — restricted to `http://localhost:4200` in dev; update `AllowedOrigins` in `Program.cs` for production
- **Global exception middleware** — catches unhandled exceptions, returns `500` with `ApiResponse` envelope; never leaks stack traces in production
- **Soft deletes** — data is never permanently destroyed from the API

---

## Project Structure Detail

### Application Layer — CQRS Commands & Queries

Each feature follows the pattern:

```
Application/Features/AcademicYears/
  Commands/
    CreateAcademicYear/
      CreateAcademicYearCommand.cs
      CreateAcademicYearCommandHandler.cs
      CreateAcademicYearCommandValidator.cs
  Queries/
    GetAcademicYears/
      GetAcademicYearsQuery.cs
      GetAcademicYearsQueryHandler.cs
```

MediatR dispatches commands/queries from controllers; FluentValidation runs as a pipeline behaviour before handlers execute.

### Infrastructure Layer

- `SchoolMSDbContext` — EF Core DbContext with auditing interceptor (auto-sets `CreatedAt/By`, `UpdatedAt/By` on `SaveChangesAsync`)
- `DataSeeder` — idempotent seed (checks existence before inserting permissions, roles, admin user)
- `TokenService` — JWT + refresh token generation/validation
- `LocalFileStorageService` — saves uploaded files to `wwwroot/uploads/{subfolder}/{guid}{ext}`

---

## CI/CD — GitHub Actions

`.github/workflows/ci.yml` runs on every push/PR to `main`:

1. **Backend**: `dotnet restore` → `dotnet build -c Release` → `dotnet test`
2. **Frontend**: `npm ci` → `ng lint` → `ng build --configuration production`

Extend by adding a `deploy` job that pushes the Docker image to a registry and updates the target environment.

---

## Production Checklist

Before going live:

- [ ] Rotate `JwtSettings:Secret` to a 64+ character random string (store in secrets manager, not appsettings)
- [ ] Update `ConnectionStrings:Default` to production SQL Server (consider Managed Identity)
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production` (disables Swagger, enables structured logging to file)
- [ ] Update CORS `AllowedOrigins` to production domain
- [ ] Set `FileStorage:BasePath` to a persistent volume path (not inside the container)
- [ ] Enable HTTPS and configure TLS certificates
- [ ] Set up database backups
- [ ] Review `DataSeeder` — change default admin password immediately after first login

---

## Contributing

1. Fork and create a feature branch: `git checkout -b feature/my-feature`
2. Follow Clean Architecture conventions — no Domain/Application layer touching HTTP or EF directly
3. Add/update unit tests for Application layer handlers
4. `dotnet test` must pass; `ng build --configuration production` must succeed
5. Open a pull request

---

## License

MIT
