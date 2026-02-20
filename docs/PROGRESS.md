# Migration Progress — Candidate Live Data

> ASP.NET 4.8 MVC → .NET 8 Web API + Angular 18 + JWT + MSSQL

---

## Phase 1 — Analysis (Complete)

- Analyzed all reference files in `COPY3 copy/` (LiveData.cshtml, CandidateModel.cs, SCSS files, database scripts)
- Documented findings in `CLAUDE.md` and `MIGRATION_CONTEXT.md`

---

## Phase 2 — Backend API (Complete + Verified)

### Solution Structure

```
CandidatePlatform/
├── CandidatePlatform.API/             # Web API, controllers, JWT config
├── CandidatePlatform.Core/            # DTOs, interfaces
└── CandidatePlatform.Infrastructure/  # Dapper repositories, SQL queries
```

### API Endpoints (All Verified Working)

| Method | Endpoint | Status |
|--------|----------|--------|
| POST | `/api/auth/login` | BCrypt password verification, JWT token with claims |
| POST | `/api/candidates/live-data` | Full data transformation, all 50 records return correctly |
| GET | `/api/candidates/tests` | Returns 5 tests |
| GET | `/api/candidates/departments` | Returns 4 departments (AccountType==2 only) |
| GET | `/api/candidates/job-roles` | Returns 5 job roles (AccountType==2 only) |
| GET | `/api/candidates/statuses` | Returns 5 statuses |

### Database

- **Docker MSSQL 2022** — container `mssql-migration`, port `1433`, password `Migration#Pass123`
- **9 tables** created
- **Seed data**: 3 users, 5 tests, 50 candidate results, 20 performance categories, 5 statuses, 4 departments, 5 job roles
- **Data access**: Dapper with direct SQL

### Key Fixes Applied

- BCrypt hash regenerated (original was invalid for `Test@123`)
- IDENTITY_INSERT fixed: uses temp table approach to avoid SQL Server single-table limitation
- TestStatus seed data fixed to use raw DB values (`Complete`/`Incomplete`/`Terminated` + `MFRTestStatus`)
- Docker password changed to `Migration#Pass123` (avoids `!` shell escaping issues)

---

## Phase 3 — Angular 18 Frontend (Complete)

### Project Structure

```
candidate-portal/
├── src/app/
│   ├── auth/                         # Login component
│   │   ├── login.component.ts
│   │   ├── login.component.html
│   │   └── login.component.scss
│   ├── candidates/                   # Live Data component
│   │   ├── live-data.component.ts
│   │   ├── live-data.component.html
│   │   └── live-data.component.scss
│   ├── core/
│   │   ├── guards/auth.guard.ts
│   │   ├── interceptors/jwt.interceptor.ts
│   │   ├── models/candidate.models.ts
│   │   └── services/
│   │       ├── auth.service.ts
│   │       └── candidate.service.ts
│   ├── app.component.ts/html/scss
│   ├── app.config.ts
│   └── app.routes.ts
├── proxy.conf.json                   # Proxies /api → http://localhost:5000
└── angular.json
```

### Features Implemented

- **Login page** — Email/password form, JWT stored in localStorage
- **Auth guard** — Protects `/candidates/*` routes, redirects to `/login`
- **JWT interceptor** — Auto-adds `Authorization: Bearer` header, handles 401
- **Live Data page**:
  - Server-side pagination (Previous/Next, X-Y of Z display)
  - Column sorting (date, score — toggleable asc/desc)
  - Debounced search by name/email (300ms)
  - Filter panel (320px fixed right side):
    - Test dropdown
    - Appeared On (7/30/90 days + custom date range)
    - Test Status (All/Completed/Test Left/Terminated/Suspended)
    - Candidate Status
    - Completion Time Flags (only when specific test selected)
    - Department & Job Role (only for AccountType==2)
  - Filter toggle (show/hide panel, table expands)
  - Flag icons: Time flag, Window Violation, Image Proctoring, Reattempt
  - Performance category badges with dynamic colors
  - PASS/FAIL badges
  - Test status color-coded badges
  - Responsive: filter panel becomes overlay below 1200px
- **SCSS** — Colors match original reference (`color.scss`, `table.scss`, `common-structure.scss`)

---

## Phase 4 — Integration (Complete)

- Proxy config routes `/api` calls to backend at `http://localhost:5000`
- Login → token → authenticated API calls working end-to-end
- Angular build succeeds (production bundle: ~268kB initial)

---

## Steps Remaining

### Phase 5 — Polish & Testing

1. Manual end-to-end testing of all filter combinations
2. Candidate Status column — show status name instead of ID
3. View Report action — link placeholder
4. Error handling and loading states refinement
5. Responsive layout testing

---

## How to Run

### 1. Start Database
```bash
docker start mssql-migration
# If container doesn't exist:
docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=Migration#Pass123' -p 1433:1433 --name mssql-migration -d mcr.microsoft.com/mssql/server:2022-latest
# Then run SQL scripts 01-05 from database/ folder
```

### 2. Start Backend
```bash
cd CandidatePlatform
dotnet run --project CandidatePlatform.API --urls "http://localhost:5000"
```

### 3. Start Frontend
```bash
cd candidate-portal
ng serve
# Opens at http://localhost:4200
```

### Test Credentials
| Email | Password | AccountType |
|-------|----------|-------------|
| test@example.com | Test@123 | 1 (Regular) |
| admin@example.com | Test@123 | 2 (Talent Admin — sees Dept/JobRole filters) |
| user@example.com | Test@123 | 1 (Regular) |

---

## Configuration Reference

| Setting | Value |
|---------|-------|
| API (HTTP) | `http://localhost:5000` |
| Angular Dev Server | `http://localhost:4200` |
| MSSQL Docker | `localhost:1433` |
| DB Name | `CandidatePlatformDB` |
| DB User | `sa` |
| DB Password | `Migration#Pass123` |
| JWT Issuer | `CandidatePlatformAPI` |
| JWT Audience | `CandidatePlatformClient` |
| JWT Expiry | 120 minutes |
