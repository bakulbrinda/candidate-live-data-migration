# Candidate Live Data — Project Summary Document

**Project:** Migration of Candidate Live Data page from ASP.NET MVC 4.8 → .NET Core 8 Web API + Angular 18
**Date:** 2026-02-18
**Status:** Fully Implemented

---

## 1. Project Structure (Monorepo)

```
/Users/bakulbrindachakravarty/Desktop/Migration/
├── backend/                         .NET 8 Web API  (MC — Model + Controller)
│   ├── CandidatePlatform.sln
│   ├── CandidatePlatform.API/       Entry point, controllers, auth, config
│   ├── CandidatePlatform.Core/      DTOs, interfaces (no dependencies)
│   └── CandidatePlatform.Infrastructure/  Repositories, DB access (Dapper)
├── frontend/                        Angular 18  (V — View)
│   ├── angular.json
│   ├── package.json
│   ├── proxy.conf.json              Routes /api → http://localhost:5000
│   └── src/app/
│       ├── app.routes.ts
│       ├── app.config.ts
│       ├── auth/
│       │   └── login.component.ts/.html/.scss
│       ├── candidates/
│       │   └── live-data.component.ts/.html/.scss
│       └── core/
│           ├── guards/auth.guard.ts
│           ├── interceptors/jwt.interceptor.ts
│           ├── models/candidate.models.ts
│           ├── services/auth.service.ts
│           └── services/candidate.service.ts
├── database/                        SQL setup scripts (run in order 01–05)
│   ├── 01_create_tables.sql
│   ├── 02_sp_LiveData_Report.sql
│   ├── 03_sp_AuthenticateUser.sql
│   ├── 04_sp_TimeFlagreturn.sql
│   └── 05_seed_dummy_data.sql
└── COPY3 copy/                      READ-ONLY legacy ASP.NET 4.8 reference
```

---

## 2. Technology Stack

| Layer | Technology | Version |
|-------|-----------|---------|
| Backend API | .NET Web API | .NET 8.0 |
| Auth | JWT Bearer + BCrypt | `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.0, `BCrypt.Net-Next` 4.0.3 |
| DB Access | Dapper (raw SQL) | 2.1.35 |
| DB Driver | Microsoft.Data.SqlClient | 5.2.0 |
| Database | MSSQL Server | 2019+ (uses `STRING_SPLIT`, `FOR JSON PATH`) |
| Frontend | Angular 18 | Standalone components |
| Frontend HTTP | Angular HttpClient | with functional interceptors |
| Date Utils | date-fns | npm package |
| Styling | SCSS | component-scoped |

---

## 3. How to Run

### Prerequisites
- .NET 8 SDK
- Node.js + npm
- MSSQL Server running on `localhost:1433`

### Step 1 — Set up the Database
Run scripts in order inside `database/`:
```sql
01_create_tables.sql       -- Creates all tables
02_sp_LiveData_Report.sql  -- IMMVC_LiveData_Report SP
03_sp_AuthenticateUser.sql -- IMMVC_AuthenticateUser_PasswordHash SP
04_sp_TimeFlagreturn.sql   -- IMMVC_TimeFlagreturn SP
05_seed_dummy_data.sql     -- Test users + 16 candidate records
```
Database name: `CandidatePlatformDB`

### Step 2 — Start Backend
```bash
cd /Users/bakulbrindachakravarty/Desktop/Migration/backend
dotnet run --project CandidatePlatform.API
# API listens on: http://localhost:5000  /  https://localhost:7001
```

### Step 3 — Start Frontend
```bash
cd /Users/bakulbrindachakravarty/Desktop/Migration/frontend
npm install
npm start
# Opens at: http://localhost:4200
```

### Step 4 — Login
| Email | Password | Account Type | Notes |
|-------|----------|-------------|-------|
| test@example.com | Test@123 | 1 (Regular) | Standard filters only |
| admin@example.com | Test@123 | 2 (Talent Admin) | Shows Dept + Job Role filters |
| user@example.com | Test@123 | 1 (Regular) | Extra regular user |

---

## 4. Database

### Connection String
**File:** `backend/CandidatePlatform.API/appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=CandidatePlatformDB;User ID=sa;Password=Migration#Pass123;TrustServerCertificate=true;"
}
```

### Key Tables

| Table | Purpose | Key Columns |
|-------|---------|------------|
| `UserMaster` | User accounts | UserId, CustomerId, Email, PasswordHash, RoleId, AccountType, Status |
| `CustTest` | Tests/assessments | TestId, CustomerId, TestName, CutOff, AvgTestTime, Status |
| `TestAccess` | User↔Test ownership | TestAccessId, TestId, UserId, CustomerId, Owner, Status |
| `TestInvitaion` | Candidate invites | TestInvitationID, CandidateEmail, TestID, FullName, IsReattemptAllowed, EvaluateReportManually |
| `CandidateTest` | Test results | CandidateTestID, TestInvitationID, CandidateTestResult, TotalScore, TestStatus, MFRTestStatus, AttemptedOn, WindowViolation, TimeViolation, TotalTime, ProctoringImages, ViolatedProctoringImages, CandidateStatusId, ImageProctoringColorFlag |
| `CandidateStatusMaster` | Candidate status labels | CandidateStatusId, CustomerId, CandidateStatus |
| `ReportPerformanceCategory` | Score band labels | PerformanceCategoryId, TestId, PerformanceCategory, Color (hex), MinPercentage, MaxPercentage |
| `Department` | Departments (AccountType=2) | DepartmentId, DepartmentName, CustomerId |
| `JobRole` | Job roles (AccountType=2) | JobRoleId, JobRoleName, DepartmentId, CustomerId |

### Stored Procedures (legacy, reused in migration)
- `IMMVC_LiveData_Report` — main paginated candidate data query (15 IN params + 1 OUT)
- `IMMVC_AuthenticateUser_PasswordHash` — login auth SP
- `IMMVC_TimeFlagreturn` — time flag enrichment per invitation

> **Note:** The migration's `CandidateRepository` does NOT call the legacy SPs directly. Instead, it replicates the SP logic as parameterized ADO.NET/Dapper queries (see Section 6.3). This avoids dependency on legacy SP deployment.

---

## 5. Backend — .NET 8 Web API

### 5.1 Project Layout

```
backend/
├── CandidatePlatform.sln
├── CandidatePlatform.API/
│   ├── Controllers/
│   │   ├── AuthController.cs         POST /api/auth/login
│   │   └── CandidatesController.cs   5 endpoints (see below)
│   ├── Program.cs                    App bootstrap + DI + JWT + CORS
│   └── appsettings.json              Connection string + JWT config
├── CandidatePlatform.Core/
│   ├── DTOs/
│   │   ├── AuthDtos.cs               LoginRequestDto, LoginResponseDto
│   │   └── LiveDataDtos.cs           LiveDataRequestDto, LiveDataResponseDto,
│   │                                  CandidateReportDto, PerformanceCategoryDto,
│   │                                  TestDropdownDto, DepartmentDto, JobRoleDto,
│   │                                  CandidateStatusDto, TestAverageTimeModel
│   └── Interfaces/
│       ├── IAuthRepository.cs        + UserRecord class
│       └── ICandidateRepository.cs
└── CandidatePlatform.Infrastructure/
    └── Repositories/
        ├── AuthRepository.cs
        └── CandidateRepository.cs
```

### 5.2 Program.cs — Bootstrap

```csharp
// Connection string injected directly into repository constructors (Singleton)
builder.Services.AddSingleton<IAuthRepository>(new AuthRepository(connectionString));
builder.Services.AddSingleton<ICandidateRepository>(new CandidateRepository(connectionString));

// JWT Bearer: validates Issuer, Audience, Lifetime, Signature
// Key: "k8Tz4mN9vQwXjL2pR6sY0bFgHcEdAuIo"
// Issuer: "CandidatePlatformAPI"
// Audience: "CandidatePlatformClient"
// Expiry: 120 minutes

// CORS: AllowAnyMethod + AllowAnyHeader from http://localhost:4200 only
// Middleware order: UseCors → UseAuthentication → UseAuthorization → MapControllers
```

### 5.3 JWT Claims Encoded in Token

| Claim Type | Value Source |
|-----------|-------------|
| `ClaimTypes.NameIdentifier` | `UserId` (BIGINT) |
| `CustomerId` | `CustomerId` (BIGINT) |
| `AccountType` | `AccountType` (1=Regular, 2=Talent Admin) |
| `ClaimTypes.Role` | `RoleId` |
| `ClaimTypes.Name` | `UserName` (FirstName from UserMaster) |
| `ClaimTypes.Email` | `Email` |
| `IsCompletionTimeFlagEnabled` | hardcoded `1` (feature always on) |
| `IsWindowsViolationEnabled` | hardcoded `1` (feature always on) |

### 5.4 API Endpoints

#### `POST /api/auth/login`
- **Auth:** None (public)
- **Request body:** `{ "email": "...", "password": "..." }`
- **Flow:**
  1. Look up user in `UserMaster` by email WHERE `Status = 1`
  2. `BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)`
  3. Generate JWT with claims above, expiry = `DateTime.UtcNow + 120min`
- **Response:** `LoginResponseDto` — Token, UserId, UserName, Email, CustomerId, AccountType, IsCompletionTimeFlagEnabled, IsWindowsViolationEnabled, ExpiresAt

#### `POST /api/candidates/live-data`
- **Auth:** `[Authorize]` — JWT required
- **Request body:** `LiveDataRequestDto` (14 fields — see Section 5.5)
- **Business logic applied before DB call:**
  - `if (TestId == -1) timeFlag = -1` (force all-tests mode)
  - TestStatus string → SP values mapping (see Section 5.6)
  - Default date range: `UtcNow - 90 days` to `UtcNow + 1 day`
- **After DB call — per-row transformations:**
  - Percentage: `Math.Round((CandidateScore * 100) / TestScore)`, 0 if score < 0
  - ResultStatus: `Percentage >= CutOff ? "PASS" : "FAIL"`
  - TV forced to 0 when WV == 0
  - TestStatus display derivation (see Section 5.7)
  - PerformanceCategory matched from `ReportPerformanceCategory` (cached per TestId)
  - EarlyFinishTime/LateFinishTime only populated when TestId == -1 (via `GetTimeFlagDataAsync`)
- **Response:** `LiveDataResponseDto` — draw, recordsTotal, recordsFiltered, data[], error

#### `GET /api/candidates/tests`
- **Auth:** `[Authorize]`
- Returns tests accessible by the logged-in UserId (via `TestAccess` join)

#### `GET /api/candidates/departments`
- **Auth:** `[Authorize]`
- Returns `[]` if `AccountType != 2`, else departments by CustomerId

#### `GET /api/candidates/job-roles`
- **Auth:** `[Authorize]`
- Returns `[]` if `AccountType != 2`, else job roles by CustomerId

#### `GET /api/candidates/statuses`
- **Auth:** `[Authorize]`
- Returns candidate status labels by CustomerId from `CandidateStatusMaster`

### 5.5 LiveDataRequestDto — All Fields

| Field | C# Type | Default | Description |
|-------|---------|---------|-------------|
| Draw | int | — | DataTables draw counter (echoed back) |
| Start | int | — | Pagination offset (0-based) |
| Length | int | 50 | Page size |
| TestId | long | -1 | -1 = all tests |
| Search | string | "" | Name or email search |
| TestStatus | string | "Test Status (All)" | UI dropdown value |
| StartDate | DateTime? | UtcNow-90d | Filter window start |
| EndDate | DateTime? | UtcNow+1d | Filter window end |
| Order | string | "0" | "0"=date, "5"=score |
| OrderDirction | string | "desc" | "asc" or "desc" (typo preserved from legacy) |
| CandidateStatus | long | -1 | -1 = all |
| DepartmentId | long | -1 | -1 = all (AccountType 2 only) |
| JobRoleId | long | -1 | -1 = all (AccountType 2 only) |
| TimeFlag | long | -1 | -1=All, 0=Early, 1=Late |

### 5.6 TestStatus Mapping (Controller layer)

| UI value | SP `@TestStatus` | SP `@MFRTestStatus` |
|----------|-----------------|-------------------|
| "Test Status (All)" | "-1" | -1 |
| "Completed" | "Complete" | 8 |
| "Test Left" | "Incomplete" | 8 |
| "Terminated" | "Terminated" | 8 |
| "Suspended" | "Incomplete" | 0 |

### 5.7 Display TestStatus Derivation (Controller layer)

```
rawTestStatus = row["TestStatus"].ToUpper()
rawMfr        = row["MFRTestStatus"]

if rawTestStatus == "INCOMPLETE" && rawMfr != "8" && rawMfr != "0"  → "In Progress"
if rawTestStatus == "INCOMPLETE" && rawMfr == "8"                   → "Test Left"
if rawTestStatus == "COMPLETE"   && rawMfr == "8"                   → "Completed"
if rawTestStatus == "TERMINATED" && rawMfr == "8"                   → "Terminated"
else → use raw TestStatus value

// Days-based override (applied second):
daysSince = (UtcNow - AttemptedOn).Days
if displayStatus == "INCOMPLETE" && daysSince < 3   → "In Progress"
if displayStatus == "Incomplete" && rawMfr == "0" && daysSince >= 3 → "Suspended"
```

### 5.8 CandidateReportDto — Full Response Shape per Row

| Field | Type | Source / Rule |
|-------|------|--------------|
| TestId | long | `ct.TestId` |
| TestInvitationId | long | `ct.TestInvitationID` |
| CandidateStatusId | long | `ct.CandidateStatusId` |
| TestName | string | `c.TestName` |
| FullName | string | `ti.FullName` |
| EmailId | string | `ti.CandidateEmail` |
| DepartmentId | long | hardcoded `0` (not in simplified schema) |
| JobRoleId | long | hardcoded `0` |
| CandidateScore | decimal | `ct.CandidateTestResult` |
| TestScore | decimal | `ct.TotalScore` |
| Score | string | `CandidateScore + "/ " + TestScore` |
| Percentage | decimal | `Math.Round((CandScore*100)/TestScore)` |
| ResultStatus | string | `Percentage >= CutOff ? "PASS" : "FAIL"` |
| ReportStatus | string | `ct.MFRTestStatus` (raw string) |
| CutOff | int | `c.CutOff` (default 40) |
| IsRead | int | `ct.IsRead` |
| WV | int | `ct.WindowViolation` |
| TV | int | `0 if WV==0 else ct.TimeViolation` |
| FinisherFlag | int | `0` if TotalTime≤lowerBound, `1` if >upperBound, `-1` otherwise |
| TimeTaken | int | `ct.TotalTime` |
| IsReattemptAllowed | int | `ti.IsReattemptAllowed` |
| ProctoringImages | int | `ct.ProctoringImages` |
| ViolatedProctoringImages | int | `ct.ViolatedProctoringImages` |
| AppearedOn | DateTime | `ct.AttemptedOn` |
| AppearedOnString | string | formatted `dd-MMM-yyyy hh:mm tt` |
| TestStatus | string | derived display status (see 5.7) |
| PerformanceCategories | object? | matched from `ReportPerformanceCategory` by percentage range |
| EvaluateReportManually | int | `ti.EvaluateReportManually` |
| ReportReviewStatus | int | `ct.ReportReviewStatus` |
| ImageProctoring | int | hardcoded `1` |
| VideoProctoring | int | hardcoded `0` |
| ImageProctoringColorFlag | string | `ct.ImageProctoringColorFlag` (default "Green") |
| EarlyFinishTime | int? | null unless TestId==-1; then `lowerBound` from TimeFlagreturn SP logic |
| LateFinishTime | int? | null unless TestId==-1; then `upperBound` |

### 5.9 CandidateRepository — SQL Queries

**`GetLiveDataReportAsync`** — dynamic parameterized query (no SP call)

Tables joined:
```sql
FROM dbo.TestAccess ta
INNER JOIN dbo.CustTest c      ON c.TestId = ta.TestId
INNER JOIN dbo.TestInvitaion ti ON c.TestId = ti.TestID
INNER JOIN dbo.CandidateTest ct ON ct.TestInvitationID = ti.TestInvitationID
```

WHERE clause filters: UserId, date range, TestId, TestStatus, CandidateStatus, MFRTestStatus, Search (LIKE on email+name), DepartmentId, JobRoleId, TimeFlag (using `ct.TotalTime` vs computed lowerBound/upperBound)

ORDER BY mapping:
- `("0", "asc")` → `ct.AttemptedOn ASC`
- `("0", "desc")` → `ct.AttemptedOn DESC`
- `("5", "asc")` → `ct.CandidateTestResult ASC`
- `("5", "desc")` → `ct.CandidateTestResult DESC`
- default → `ct.AttemptedOn DESC`

Pagination: `OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY`

**`GetTimeFlagDataAsync`** — for EarlyFinishTime/LateFinishTime enrichment
```sql
SELECT ti.TestInvitationID AS testinvitationid,
       CEILING(ISNULL(c.AvgTestTime, 0) * 0.7) AS lowerBound,
       CEILING(ISNULL(c.AvgTestTime, 0) * 1.3) AS upperBound
FROM TestInvitaion ti INNER JOIN CustTest c ON c.TestId = ti.TestID
WHERE ti.TestInvitationID IN (SELECT CAST(value AS BIGINT) FROM STRING_SPLIT(@Ids, ','))
FOR JSON PATH
```
Returns JSON string, deserialized to `List<TestAverageTimeModel>`.

**`GetPerformanceCategoriesAsync`** — per TestId, cached in controller per request
```sql
SELECT PerformanceCategory AS Name, Color, MinPercentage, MaxPercentage
FROM ReportPerformanceCategory WHERE TestId = @TestId AND Status = 1
```
Matched by: `Minpercentage <= percentage && Maxpercentage >= percentage`

**`GetTestsByUserIdAsync`**
```sql
SELECT c.TestId, c.TestName, ISNULL(ta.Owner, 0) AS Owner
FROM CustTest c INNER JOIN TestAccess ta ON ta.TestId = c.TestId
WHERE ta.UserId = @UserId AND c.Status = 1 AND ta.Status = 1
```

**`GetDepartmentsAsync`** / **`GetJobRolesAsync`** / **`GetCandidateStatusesAsync`** — direct table selects filtered by `CustomerId AND Status = 1`

### 5.10 AuthRepository — User Lookup Query
```sql
SELECT u.UserId, u.CustomerId, u.FirstName AS UserName, u.Email,
       u.PasswordHash, u.RoleId,
       ISNULL(u.AccountType, 1) AS AccountType, u.Status,
       1 AS IsCompletionTimeFlagEnabled,
       1 AS IsWindowsViolationEnabled
FROM UserMaster u
WHERE u.Email = @Email AND u.Status = 1
```
Note: `IsCompletionTimeFlagEnabled` and `IsWindowsViolationEnabled` are hardcoded `1` because the legacy `AccountMasterSettings` table is not in the migration schema.

---

## 6. Frontend — Angular 18

### 6.1 App Configuration

**`app.config.ts`**
```typescript
export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(withInterceptors([jwtInterceptor])),
  ],
};
```
All components are standalone — no NgModule.

**`proxy.conf.json`** — wired in `angular.json` under `serve.options.proxyConfig`
```json
{ "/api": { "target": "http://localhost:5000", "secure": false, "changeOrigin": true } }
```
All `/api/*` calls from Angular dev server are proxied to the .NET backend on port 5000.

### 6.2 Routing (`app.routes.ts`)

```
/           → redirect to /login
/login      → LoginComponent (lazy loaded)
/candidates → [AuthGuard]
  /live-data → LiveDataComponent (lazy loaded)
/**         → redirect to /login
```

### 6.3 AuthGuard (`core/guards/auth.guard.ts`)
```typescript
// Functional guard — checks localStorage for JWT token
if (authService.isAuthenticated()) return true;
return router.createUrlTree(['/login']);
```

### 6.4 JWT Interceptor (`core/interceptors/jwt.interceptor.ts`)
- Functional interceptor (`HttpInterceptorFn`)
- Clones every outgoing request and adds `Authorization: Bearer <token>` header
- On `401` response: calls `authService.logout()` (clears localStorage, navigates to `/login`)

### 6.5 AuthService (`core/services/auth.service.ts`)

| Method | Details |
|--------|---------|
| `login(request)` | POST `/api/auth/login`, stores token in `localStorage['jwt_token']` and full response in `localStorage['user_info']` |
| `logout()` | Clears both localStorage keys, navigates to `/login` |
| `getToken()` | Returns `localStorage['jwt_token']` or null |
| `getUserInfo()` | Parses and returns `localStorage['user_info']` as `LoginResponse` |
| `isAuthenticated()` | Returns `!!localStorage['jwt_token']` |
| `isLoggedIn$` | `BehaviorSubject<boolean>` observable |

### 6.6 CandidateService (`core/services/candidate.service.ts`)

| Method | HTTP | Endpoint |
|--------|------|---------|
| `getLiveData(request)` | POST | `/api/candidates/live-data` |
| `getTests()` | GET | `/api/candidates/tests` |
| `getDepartments()` | GET | `/api/candidates/departments` |
| `getJobRoles()` | GET | `/api/candidates/job-roles` |
| `getStatuses()` | GET | `/api/candidates/statuses` |

All return strongly-typed Observables using interfaces from `candidate.models.ts`.

### 6.7 TypeScript Models (`core/models/candidate.models.ts`)

Complete interface list:
- `LoginRequest` — `{ email, password }`
- `LoginResponse` — `{ token, userId, userName, email, customerId, accountType, isCompletionTimeFlagEnabled, isWindowsViolationEnabled, expiresAt }`
- `LiveDataRequest` — 14 fields matching `LiveDataRequestDto` (camelCase)
- `LiveDataResponse` — `{ draw, recordsTotal, recordsFiltered, data: CandidateReport[], error }`
- `CandidateReport` — 30 fields matching `CandidateReportDto` (camelCase)
- `PerformanceCategory` — `{ name, color, minpercentage, maxpercentage }`
- `TestDropdown` — `{ testId, testName, isSharedTest }`
- `Department` — `{ departmentId, departmentName }`
- `JobRole` — `{ jobRoleId, jobRoleName }`
- `CandidateStatus` — `{ candidateStatusId, candidateStatus }`

### 6.8 LoginComponent (`auth/login.component.ts`)

- Standalone, imports: `CommonModule`, `FormsModule`
- Fields: `email`, `password`, `error`, `loading`
- `onSubmit()`: calls `authService.login()`, on success navigates to `/candidates/live-data`, on error shows API message

### 6.9 LiveDataComponent (`candidates/live-data.component.ts`)

**State fields:**
```typescript
reports: CandidateReport[]     // current page data
tests: TestDropdown[]          // test dropdown options
departments: Department[]      // only loaded if accountType === 2
jobRoles: JobRole[]            // only loaded if accountType === 2
statuses: CandidateStatus[]    // candidate status labels
statusMap: Record<number, string>  // id → label cache

// Filters
testId = -1
appearedOn = 90                // days preset
startDate = ''                 // ISO string
endDate = ''                   // ISO string
testStatus = 'Test Status (All)'
candidateStatus = -1
timeFlag = -1
departmentId = -1
jobRoleId = -1
search = ''

// Pagination
currentPage = 0
pageSize = 50
totalRecords = 0
draw = 0

// Sorting
sortColumn = '0'               // '0'=date, '5'=score
sortDirection = 'desc'

// User context (from JWT localStorage)
accountType = 1
isCompletionTimeFlagEnabled = 0
isWindowsViolationEnabled = 0
userName = ''
userInitials = ''              // first 2 initials of userName
```

**Key methods:**
| Method | Behaviour |
|--------|----------|
| `ngOnInit()` | Reads user info from localStorage, sets date range to last 90 days, loads tests + statuses, loads depts/roles if accountType=2, subscribes search debounce, calls loadReports() |
| `loadReports()` | Builds `LiveDataRequest`, calls `candidateService.getLiveData()`, sets reports + totalRecords |
| `applyFilters()` | Resets page to 0, calls loadReports() |
| `clearFilters()` | Resets all filters to defaults, calls loadReports() |
| `onSearchChange()` | Pushes to `searchSubject` → debounced 300ms → loadReports() |
| `onSearchKeydown(e)` | Immediate loadReports() on Enter key |
| `onSort(column)` | Toggles direction if same column, else resets to desc, calls loadReports() |
| `onPageChange(delta)` | `currentPage += delta`, calls loadReports() |
| `onAppearedOnChange()` | Recalculates startDate/endDate from preset days |
| `calculateDateRange(days)` | Uses `date-fns` `format` + `subDays` to produce ISO strings |
| `toggleFilters()` | Shows/hides the 320px filter panel |
| `logout()` | Delegates to authService.logout() |
| `@HostListener('document:click')` | Closes profile dropdown when clicking outside `.avatar-wrap` |

**Computed getters:**
```typescript
displayRangeStart = totalRecords === 0 ? 0 : currentPage * pageSize + 1
displayRangeEnd   = Math.min((currentPage + 1) * pageSize, totalRecords)
isFirstPage       = currentPage === 0
isLastPage        = (currentPage + 1) * pageSize >= totalRecords
```

**Helper methods:**
- `getTestStatusClass(status)` → CSS class string (ts-completed, ts-test-left, ts-terminated, ts-suspended, ts-in-progress)
- `formatDateLine1(dateStr)` → `dd-MMM-yyyy` (via date-fns)
- `formatDateLine2(dateStr)` → `hh:mm a` (via date-fns)
- `getStatusName(id)` → label from `statusMap` or "Not Assigned"
- `hasReport(r)` → `testStatus` is Completed / Test Left / Terminated
- `hasAnyFlag(r)` → wv > 0 OR violated images > 0 with imageProctoring OR reattempt OR FinisherFlag is 0 or 1

### 6.10 UI Layout (live-data.component.html)

```
.app-layout (flex, full viewport)
├── .sidebar (72px, dark blue #08165B)
│   ├── .sidebar-logo  "iMocha"
│   └── .sidebar-nav   Home / Tests / Reports (active) / AI Interview / AI Skills Match / More
└── .main-content
    ├── .top-bar (header with settings icon, academy icon, notifications, avatar+profile menu)
    ├── .page-header  "Candidates Live Data" + subtitle
    ├── .toolbar (search input + pagination info + prev/next arrows + filter toggle button)
    └── .flex-wrapper
        ├── .auto-width-wrapper [expanded if !showFilters]
        │   └── .table-scroll
        │       └── table.data-table
        │           ├── thead: Candidate Name & Email | Score | Appeared On (sortable) |
        │           │          Test | Flags | Status | Action
        │           └── tbody: *ngFor="let r of reports"
        │               └── <tr *ngIf="loading"> spinner row
        └── .fix-width-wrapper-320 [*ngIf="showFilters"]  (right panel, 320px)
            ├── Filter: Test dropdown
            ├── Filter: Appeared On (7d / 30d / 90d / custom)
            ├── Filter: Custom date range (startDate + endDate inputs, shown when appearedOn == -1)
            ├── Filter: Test Status (Test Status All / Completed / Test Left / Terminated / Suspended)
            ├── Filter: Candidate Status (from API)
            ├── Filter: Time Flag (All / Early / Late)
            ├── Filter: Department (only if accountType === 2)
            ├── Filter: Job Role (only if accountType === 2)
            └── Buttons: Apply Filters + Clear All
```

**Below 1200px:** filter panel becomes fixed-position overlay
**Below 768px:** sidebar collapses, only icons shown

### 6.11 SCSS Color Variables (live-data.component.scss)

All sourced from legacy `COPY3 copy/Styles/scss/color.scss`:

```scss
$body-bg:                  #f5f6f9
$mocha-blue:               #08165b   // sidebar background
$mocha-orange:             #ed6900
$mocha-body-text:          #384c61
$table-header-bg:          #dee7f1
$table-header-text:        #305884
$table-body-text:          #384c61
$table-body-hover:         #f8f9fa
$primary-btn-bg:           #ff6c4a   // Apply Filters button
$secondary-btn-text-border:#6985a5
$link-color:               #4382e0   // View Report links
$grid-candidate-name:      #355c87
$grid-candidate-email:     #424b56
$grid-date-time:           #464e59
$grid-score-absolute:      #424b56
$grid-score-per:           #687f9f
$pagination-text:          #516e93
```

---

## 7. Frontend ↔ Backend ↔ Database Connection Map

```
[Browser: localhost:4200]
        │
        │  Angular HttpClient
        │  + JWT interceptor adds: Authorization: Bearer <token>
        │
        ▼
[Angular Dev Server Proxy]
  /api/* → http://localhost:5000
        │
        ▼
[.NET 8 API: localhost:5000]
  Middleware: CORS → Authentication → Authorization → Controllers
        │
        │  AuthController (no auth required)
        │  ├── POST /api/auth/login
        │  │     └── AuthRepository.GetUserByEmailAsync()
        │  │               └── SQL: SELECT FROM UserMaster WHERE Email = @Email
        │  │     └── BCrypt.Verify(password, hash)
        │  │     └── GenerateJwtToken() → returns token in LoginResponseDto
        │  │
        │  CandidatesController ([Authorize] — reads claims from JWT)
        │  ├── POST /api/candidates/live-data
        │  │     └── Business logic: TestStatus mapping, TimeFlag forcing
        │  │     └── CandidateRepository.GetLiveDataReportAsync()
        │  │               └── SQL: TestAccess ⋈ CustTest ⋈ TestInvitaion ⋈ CandidateTest
        │  │     └── Per-row: GetPerformanceCategoriesAsync(testId) [cached]
        │  │               └── SQL: SELECT FROM ReportPerformanceCategory WHERE TestId=@TestId
        │  │     └── If TestId==-1: GetTimeFlagDataAsync(ids)
        │  │               └── SQL: TestInvitaion ⋈ CustTest FOR JSON PATH
        │  │
        │  ├── GET /api/candidates/tests
        │  │     └── CandidateRepository.GetTestsByUserIdAsync(userId)
        │  │               └── SQL: CustTest ⋈ TestAccess WHERE UserId=@UserId
        │  │
        │  ├── GET /api/candidates/departments (only if AccountType==2)
        │  │     └── SQL: SELECT FROM Department WHERE CustomerId=@CustomerId
        │  │
        │  ├── GET /api/candidates/job-roles (only if AccountType==2)
        │  │     └── SQL: SELECT FROM JobRole WHERE CustomerId=@CustomerId
        │  │
        │  └── GET /api/candidates/statuses
        │        └── SQL: SELECT FROM CandidateStatusMaster WHERE CustomerId=@CustomerId
        │
        ▼
[MSSQL Server: localhost:1433]
  Database: CandidatePlatformDB
  Tables: UserMaster, CustTest, TestAccess, TestInvitaion,
          CandidateTest, CandidateStatusMaster, ReportPerformanceCategory,
          Department, JobRole
```

---

## 8. Security

| Concern | Implementation |
|---------|---------------|
| Password storage | BCrypt hash (`$2a$12$...`) stored in `UserMaster.PasswordHash` |
| Password verification | `BCrypt.Net.BCrypt.Verify(plaintext, hash)` — timing-safe |
| Token auth | JWT HS256, signed with 32-char secret key |
| Token expiry | 120 minutes from issue time |
| Protected routes | All `/api/candidates/*` endpoints require `[Authorize]` |
| CORS | Only `http://localhost:4200` allowed |
| Frontend route guard | `authGuard` checks localStorage token before activating routes |
| Auto-logout | JWT interceptor calls `authService.logout()` on any 401 response |
| SQL injection | All queries use Dapper parameterized queries (`@Param`) — no string concatenation |

---

## 9. NuGet Packages (Backend)

| Package | Version | Project | Purpose |
|---------|---------|---------|---------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.0 | API | JWT middleware |
| BCrypt.Net-Next | 4.0.3 | Infrastructure | Password hash verification |
| Dapper | 2.1.35 | Infrastructure | Micro-ORM for parameterized SQL |
| Microsoft.Data.SqlClient | 5.2.0 | Infrastructure | MSSQL connection driver |

---

## 10. npm Packages (Frontend)

Key packages from `package.json`:
- `@angular/core`, `@angular/common`, `@angular/forms`, `@angular/router` — Angular 18
- `@angular/common/http` — HttpClient + interceptors
- `date-fns` — Date formatting (`format`, `subDays`)

---

## 11. Known Gaps / Notes

1. **DepartmentId / JobRoleId filter:** The query uses a placeholder condition (`ct.CandidateStatusId IS NOT NULL`) instead of actual column joins. The `CandidateTest` table in the migration schema does not have `DepartmentId`/`JobRoleId` columns directly. This filter shows UI for AccountType=2 but does not functionally filter by dept/role in the current data model.

2. **`AccountMasterSettings` table not present:** Feature flags `IsCompletionTimeFlagEnabled` and `IsWindowsViolationEnabled` are hardcoded to `1` in `AuthRepository`. In the legacy system these came from a per-customer settings table.

3. **`EvaluateReportManually` from `TestInvitaion`:** Column mapped correctly — `ti.EvaluateReportManually`.

4. **`TimeTaken` gap fixed:** Legacy SP did not SELECT `TimeTaken` but model code read it. Migration adds `ISNULL(ct.TotalTime, 0) AS TimeTaken` to the SELECT.

5. **Production CORS:** The CORS policy is locked to `http://localhost:4200`. Before deploying, update `appsettings.json` or `Program.cs` with the actual frontend domain.

6. **JWT key in appsettings:** The signing key `"k8Tz4mN9vQwXjL2pR6sY0bFgHcEdAuIo"` is in plaintext. In production, move to environment variables or Azure Key Vault.

---

## 12. Seed Data Summary (05_seed_dummy_data.sql)

- BCrypt hash for `Test@123`: `$2a$12$/bDcx/qJJwx89lxJOkFHi.QTqEpxgB7hWf6WatObCDCeaRJz8Bch.`
- 3 users (UserId 999997–999999), all under CustomerId 999999
- 5 tests: Abstract Reasoning, Big Data Developer, Associate Product Manager, 10-Key Typing, Java Full Stack
- 5 candidate statuses: Selected, Rejected, On Hold, Under Review, Interview Scheduled
- 4 departments: Engineering, Sales, Marketing, Human Resources
- 5 job roles
- 4 performance categories per test: Expert (90–100, #33D288), Proficient (70–89, #4382E0), Competent (40–69, #FFA500), Beginner (0–39, #FF6C4A)
- 16 candidate test records with varied statuses, scores, flag states

---

*Document generated from actual source code. All values and field names are verified against the codebase.*
