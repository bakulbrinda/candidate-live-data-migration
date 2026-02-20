# Candidate Live Data Migration Project

## CRITICAL RULES

1. **`legacy/` IS READ-ONLY REFERENCE.** NEVER create, edit, or delete any file inside `legacy/`. It is the legacy ASP.NET 4.8 source code for reference only. All new code goes in separate project folders.
2. **DO NOT HALLUCINATE.** Every implementation detail must be traced back to actual code in `legacy/` or the `database/` folder. If you are unsure about a field name, SP parameter, or behavior, READ the reference file first. Never guess column names, parameter types, or business logic.
3. **Use single-agent approach.** Do not spawn multiple sub-agents. Work sequentially.

---

## Project Goal

Migrate the **Candidate Live Data** page from ASP.NET 4.8 MVC to:
- **Backend:** .NET Core 8 Web API
- **Frontend:** Angular 18 (standalone components)
- **Auth:** JWT with BCrypt password verification
- **Database:** MSSQL (reuse existing tables and stored procedures)

---

## Folder Structure

```
/Users/bakulbrindachakravarty/Desktop/Migration/
├── CLAUDE.md                 ← THIS FILE (project instructions)
├── README.md                 ← Project overview
├── .gitignore
│
├── legacy/                   ← READ-ONLY legacy ASP.NET 4.8 reference
│   ├── Auth/                 ← LoginModel.cs, HomeController.cs
│   ├── Common/               ← IMEncryptDecrypt.cs, UserSession.cs
│   ├── Config/               ← Web.config (IMConn connection string)
│   ├── Controllers/          ← CandidatesController.cs
│   ├── Models/               ← CandidateModel.cs
│   ├── DAL/                  ← CandidateDCL.cs, LoginDCL.cs
│   ├── EDCL/                 ← Entity Framework entity classes (26 files)
│   ├── Views/Candidates/     ← LiveData.cshtml
│   ├── Scripts/              ← livedatafilter-1.2.js
│   ├── Styles/scss/          ← color.scss, table.scss, common-structure.scss
│   └── StoredProcedures/     ← Original SQL SP files
│
├── database/                 ← New DB setup scripts (run in order 01→05)
│   ├── 01_create_tables.sql
│   ├── 02_sp_LiveData_Report.sql
│   ├── 03_sp_AuthenticateUser.sql
│   ├── 04_sp_TimeFlagreturn.sql
│   ├── 05_seed_dummy_data.sql
│   ├── connection-string.txt
│   └── README_DATABASE_SETUP.md
│
├── backend/                  ← New .NET 8 Web API (Models + Controllers)
│   ├── CandidatePlatform.sln
│   ├── CandidatePlatform.API/
│   ├── CandidatePlatform.Core/
│   └── CandidatePlatform.Infrastructure/
│
├── frontend/                 ← New Angular 18 standalone components (Views)
│   ├── angular.json
│   ├── proxy.conf.json
│   └── src/
│
└── docs/                     ← All project documentation
    ├── MIGRATION_CONTEXT.md
    ├── MIGRATION_EXECUTION.md
    ├── PRE_MIGRATION_CHECKLIST.md
    ├── PROGRESS.md
    ├── PROJECT_SETUP_COMPLETE.md
    ├── START_HERE.md
    └── Summary_Document.md
```

---

## Phase 1 Analysis Summary (COMPLETED)

### Authentication Flow
- **Reference:** `legacy/Auth/LoginModel.cs` (IM_Login method)
- Login endpoint receives email + password
- Looks up user in `UserMaster` table by email
- Password verified via BCrypt (`PasswordService.VerifyPassword(password, storedHash)`)
- SP used: `IMMVC_AuthenticateUser_PasswordHash` — takes `@Email` IN, returns `@HasTests` and `@TotalTests` OUT
- SP returns single row with: UserId, CustomerId, UserName, RoleId, LoginEmail, AccountTypeId, CompanyName, CompanyType, etc.
- **For migration:** Use JWT instead of session. Essential JWT claims: UserId, CustomerId, AccountTypeId, RoleId, UserName, LoginEmail

### Test Credentials (from `database/05_seed_dummy_data.sql`)
| Email | Password | AccountType | Purpose |
|-------|----------|-------------|---------|
| test@example.com | Test@123 | 1 (Regular) | Basic filters |
| admin@example.com | Test@123 | 2 (Talent Admin) | Dept/JobRole filters |
| user@example.com | Test@123 | 1 (Regular) | Extra user |

### Live Data Controller (`legacy/Controllers/CandidatesController.cs`)
**`dt()` action — POST — main data endpoint. Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| start | int | Pagination offset |
| length | int | Page size (always 50) |
| TestId | long | -1 = all tests |
| order | string | Column index ("0" = date, "5" = score) |
| orderDirction | string | "asc" or "desc" |
| StartDate | DateTime | UTC start date |
| EndDate | DateTime | UTC end date |
| candidateStatus | long | -1 = all |
| DepartmentId | long | -1 = all |
| JobRoleId | long | -1 = all |
| TimeFlag | long | -1=All, 0=Early, 1=Late |
| TestStatus | string | "Test Status (All)", "Completed", "Test Left", "Terminated", "Suspended" |
| draw | int | DataTables draw counter |
| search | string | Search by name/email |

**`GetAllTestDropDownData()` — GET — returns test list for dropdown**

### Stored Procedure: `IMMVC_LiveData_Report` (15 IN + 1 OUT)
| # | Parameter | SQL Type | Default |
|---|-----------|----------|---------|
| 1 | @UserId | BIGINT | required |
| 2 | @TestId | BIGINT | -1 |
| 3 | @candidateStatus | BIGINT | -1 |
| 4 | @TestStatus | NVARCHAR(32) | required |
| 5 | @MFRTestStatus | BIGINT | required |
| 6 | @StartDate | DATETIME | required |
| 7 | @EndDate | DATETIME | required |
| 8 | @Search | NVARCHAR(MAX) | '' |
| 9 | @Offset | INT | 0 |
| 10 | @PageSize | INT | 50 |
| 11 | @Order | NVARCHAR(32) | '0' |
| 12 | @OrderDirction | NVARCHAR(32) | 'desc' |
| 13 | @DepartmentId | BIGINT | -1 |
| 14 | @JobRoleId | BIGINT | -1 |
| 15 | @TimeFlag | INT | -1 |
| OUT | @TotalRecords | INT | 0 |

### TestStatus Mapping (Model layer `legacy/Models/CandidateModel.cs`)
| UI Value | SP TestStatus | SP MFRTestStatus |
|----------|--------------|-----------------|
| "Test Status (All)" | "-1" | -1 |
| "Completed" | "Complete" | 8 |
| "Test Left" | "Incomplete" | 8 |
| "Terminated" | "Terminated" | 8 |
| "Suspended" | "Incomplete" | 0 |

### Business Logic — Key Rules
1. **TimeFlag forced to -1** when TestId == -1 (all tests mode)
2. **TimeViolation (TV)** set to 0 when WindowViolation (WV) == 0
3. **Score:** `CandidateScore + "/ " + TestScore`
4. **Percentage:** `Math.Round((CandidateScore * 100) / TestScore)`, 0 if score < 0
5. **ResultStatus:** `Percentage >= CutOff ? "PASS" : "FAIL"`
6. **PerformanceCategory:** matched by Percentage within min/max percentage range
7. **EarlyFinishTime/LateFinishTime:** Only populated when TestId == -1 (via SP `IMMVC_TimeFlagreturn`)
8. **Department/JobRole filters:** Only shown when `AccountType == 2` (excluding CustomerIds 254954, 255128 — can ignore these exclusions in migration)

### SP Output Columns (what the SP returns)
`ExtId, TestName, TestId, CutOff, FullName, CandidateEmail, IsReattemptAllowed, TestStatus, CandidateTestResult, TotalScore, IsRead, WindowViolation, TimeViolation, TestInvitationID, AttemptedOn, ProctoringImages, ViolatedProctoringImages, MFRTestStatus, CandidateStatusId, ReportReviewStatus, EvaluateReportManually, DepartmentID, JobRoleID, VideoProctoring, ImageProctoring, ImageProctoringColorFlag, FinisherFlag`

**KNOWN GAP:** The model code reads `r["TimeTaken"]` but the SP does NOT SELECT this column. For migration, add `ISNULL(ct.TotalTime, 0) AS TimeTaken` to the SP SELECT or handle it in the API layer.

### Response Structure (JSON to frontend)
```json
{
  "draw": 1,
  "recordsTotal": 450,
  "recordsFiltered": 450,
  "error": "",
  "data": [
    {
      "TestId": 12345,
      "TestInvitationId": 3092501,
      "CandidateStatusId": 2,
      "TestName": "Java Developer Test",
      "FullName": "Jane Smith",
      "EmailId": "jane@company.com",
      "DepartmentId": 10,
      "JobRoleId": 5,
      "CandidateScore": 72.5,
      "TestScore": 100.0,
      "Score": "72.5/ 100",
      "Percentage": 73,
      "ResultStatus": "PASS",
      "ReportStatus": "8",
      "CutOff": 60,
      "IsRead": 1,
      "WV": 0,
      "TV": 0,
      "IsReattemptAllowed": 0,
      "ProctoringImages": 5,
      "ViolatedProctoringImages": 1,
      "FinisherFlag": -1,
      "TimeTaken": 0,
      "AppearedOn": "2025-03-15T10:30:00",
      "AppearedOnString": "15 Mar 2025, 10:30 AM",
      "TestStatus": "Completed",
      "PerformanceCategories": {
        "minpercentage": 70,
        "maxpercentage": 100,
        "name": "Expert",
        "color": "33D288"
      },
      "EvaluateReportManually": 0,
      "ReportReviewStatus": 0,
      "ImageProctoring": 1,
      "VideoProctoring": 0,
      "ImageProctoringColorFlag": "Green",
      "EarlyFinishTime": null,
      "LateFinishTime": null
    }
  ]
}
```

### SCSS Color Variables (from `legacy/Styles/scss/color.scss`)
```scss
$body-bg: #F5F6F9;
$mocha-body-text: #384C61;
$table-header-bg: #DEE7F1;
$table-header-text: #305884;
$table-body-text: #384C61;
$table-body-hover: #F8F9FA;
$primary-btn-bg: #FF6C4A;
$secondary-btn-text-border: #6985A5;
$link-color: #4382E0;
$grid-candidate-name: #355C87;
$grid-candidate-email: #424B56;
$grid-date-time: #464E59;
$grid-score-absolute: #424B56;
$grid-score-per: #687F9F;
$pagination-text: #516E93;
$mocha-blue: #08165B;
$mocha-orange: #ED6900;
$note-bg: #DBEAFE;
$note-text: #384C61;
```

### UI Layout (from `legacy/Views/Candidates/LiveData.cshtml`)
- Filter panel: 320px fixed width on right side (`fix-width-wrapper-320`)
- Table container: auto width, expands when filters hidden (`auto-width-wrapper`)
- Uses `flex-wrapper` for side-by-side layout
- Pagination: Previous/Next buttons with "X-Y of Z" display
- Search: text input for name/email, triggers on Enter key
- Filter toggle: icon button that shows/hides the 320px panel
- Below 1200px: filter panel becomes a modal

### Table Columns
1. Candidate Name & Email (+ TestStatus shown below email)
2. Competency (only if AccountType == 2)
3. Job Role (only if AccountType == 2)
4. Score (absolute + percentage + performance category badge with color)
5. Appeared On (sortable, date formatted as "DD\nMMM YYYY")
6. Test Name
7. Flags (TimeFlag, WindowViolation, ImageProctoring, Reattempt — conditional on feature flags)
8. Candidate Status (editable dropdown if permission exists, or read-only display)
9. Action (View Report link)

---

## Phase 2 — Backend Implementation (.NET 8 Web API)

### Step 2.1: Create Solution Structure
```bash
cd /Users/bakulbrindachakravarty/Desktop/Migration
dotnet new sln -n CandidatePlatform -o backend
cd backend
dotnet new webapi -n CandidatePlatform.API
dotnet new classlib -n CandidatePlatform.Core
dotnet new classlib -n CandidatePlatform.Infrastructure
dotnet sln add CandidatePlatform.API/CandidatePlatform.API.csproj
dotnet sln add CandidatePlatform.Core/CandidatePlatform.Core.csproj
dotnet sln add CandidatePlatform.Infrastructure/CandidatePlatform.Infrastructure.csproj
```

### Step 2.2: Add References & Packages
- API references Core and Infrastructure
- Infrastructure references Core
- Packages: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `BCrypt.Net-Next`, `System.Data.SqlClient`

### Step 2.3: Core Project — DTOs
Create DTOs in `CandidatePlatform.Core/DTOs/`:
- `LoginRequestDto` (Email, Password)
- `LoginResponseDto` (Token, UserId, UserName, Email, CustomerId, AccountType, ExpiresAt)
- `LiveDataRequestDto` (all 14 filter params matching the dt() action)
- `LiveDataResponseDto` (draw, recordsTotal, recordsFiltered, data[], error)
- `CandidateReportDto` (all properties from the response structure above)
- `PerformanceCategoryDto` (name, color, minpercentage, maxpercentage)
- `TestDropdownDto` (TestId, TestName, IsSharedTest)

### Step 2.4: Infrastructure Project — Database
- `AppDbContext` mapping key entities: UserMaster, CandidateTest, CustTest, TestInvitaion, CandidateStatusMaster, ReportPerformanceCategory
- `ICandidateRepository` / `CandidateRepository` — executes SPs via ADO.NET/Dapper
- `IAuthRepository` / `AuthRepository` — user lookup and SP execution
- Connection string from `database/connection-string.txt` template

### Step 2.5: API Project — Controllers
- `AuthController`: POST /api/auth/login
- `CandidatesController` [Authorize]:
  - POST /api/candidates/live-data
  - GET /api/candidates/tests
  - GET /api/candidates/departments (AccountType == 2 only)
  - GET /api/candidates/job-roles (AccountType == 2 only)
  - GET /api/candidates/statuses

### Step 2.6: Program.cs Configuration
- JWT authentication
- CORS for http://localhost:4200
- Service registration (DbContext, repositories, auth service)

---

## Phase 3 — Frontend Implementation (Angular 18)

### Step 3.1: Create Angular App
```bash
cd /Users/bakulbrindachakravarty/Desktop/Migration
ng new frontend --routing --style=scss --standalone
cd frontend
npm install date-fns
```

### Step 3.2: Key Components
- `LoginComponent` — email/password form, calls auth API, stores JWT in localStorage
- `LiveDataComponent` — main page with data table, filters, pagination, sorting, search
- `AuthService` — login/logout/token management
- `CandidateService` — API calls for live data, tests, departments, job roles
- `AuthGuard` — protects /candidates routes
- `JwtInterceptor` — adds Authorization header

### Step 3.3: Routing
```
/ → redirect to /login
/login → LoginComponent
/candidates/live-data → LiveDataComponent (guarded)
/** → redirect to /login
```

### Step 3.4: Proxy Config
```json
{ "/api": { "target": "https://localhost:7001", "secure": false, "changeOrigin": true } }
```

---

## Phase 4 — Database Setup (ALREADY PROVIDED)

Run scripts in `database/` folder in order (01 through 05). See `database/README_DATABASE_SETUP.md` for full instructions.

---

## Implementation Order

1. Set up database (run SQL scripts)
2. Create .NET 8 backend solution structure
3. Implement auth (JWT login endpoint)
4. Implement live data API endpoint (SP execution + data transformation)
5. Test backend with Swagger
6. Create Angular app
7. Implement login page
8. Implement live data page with all filters
9. Style to match original design
10. End-to-end testing

---

## Reference File Quick Index

| Need to understand... | Read this file |
|----------------------|----------------|
| Login flow | `legacy/Auth/LoginModel.cs` lines 67-565 |
| Password encryption (legacy) | `legacy/Common/IMEncryptDecrypt.cs` |
| Session properties | `legacy/Common/UserSession.cs` |
| Auth SP call | `legacy/DAL/LoginDCL.cs` lines 32-48 |
| Controller actions | `legacy/Controllers/CandidatesController.cs` lines 25-78 |
| Data transformation | `legacy/Models/CandidateModel.cs` lines 140-314 |
| SP execution (Live Data) | `legacy/DAL/CandidateDCL.cs` lines 106-292 |
| Frontend AJAX + rendering | `legacy/Scripts/livedatafilter-1.2.js` (embedded in LiveData.cshtml) |
| UI structure | `legacy/Views/Candidates/LiveData.cshtml` |
| Colors | `legacy/Styles/scss/color.scss` |
| Table styles | `legacy/Styles/scss/table.scss` |
| Layout styles | `legacy/Styles/scss/common-structure.scss` |
| Entity models | `legacy/EDCL/*.cs` |
| DB context | `legacy/EDCL/SEOVellyEntities.Context.cs` |
