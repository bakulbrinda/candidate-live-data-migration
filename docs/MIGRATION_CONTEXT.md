# Candidate Live Data Migration - Full Context

## Goal
Migrate the Candidate Live Data page and its filters from ASP.NET 4.8 MVC to:
- **Backend**: .NET Core 8 Web API
- **Frontend**: Angular 18
- **Authentication**: JWT with dummy credentials (stored in MSSQL)
- **Database**: MSSQL (reuse existing database, tables, and stored procedures)

---

## Context

This is a module from our production-level assessment platform. The Candidate Live Data page displays candidate test reports from the last 90 days with comprehensive filtering capabilities.

**Current Technology Stack:**
- ASP.NET MVC 4.8
- Entity Framework 6.0
- jQuery + Razor views
- SQL Server (primary data + session state)
- Azure Blob Storage

**Source Reference:** `reference-copy3/` folder contains the complete ASP.NET 4.8 implementation.

---

## User Workflow (UX)

1. **Login:** User authenticates with email/password
2. **Navigate:** Goes to Candidates section → Live Data page
3. **Default View:** Page loads showing last 90 days of candidate test reports in a data table (50 records per page)
4. **Filter Panel** (320px fixed sidebar, toggleable on right):
   - **Test Selection** - Dropdown (lazy-loaded, default: "All Tests")
   - **Appeared On** - Last 7/30/90 days or Custom date range
   - **Test Status** - All/Completed/Test Left/Terminated/Suspended
   - **Candidate Status** - Custom status dropdown
   - **Completion Time Flags** - All/Early Finishers/Late Finishers (only shown when specific test selected)
   - **Department & Job Role** - Dropdowns (only shown when AccountType == 2 for Talent Management)
5. **Apply Filters:** User clicks Apply → Table updates with filtered results
6. **Data Table Columns:**
   - Candidate Name & Email
   - Competency (conditional: AccountType == 2)
   - Job Role (conditional: AccountType == 2)
   - Score (absolute + percentage + performance category badge)
   - Appeared On (sortable)
   - Test Name
   - Flags (Time flag, Window violations, Image proctoring, Reattempt allowed)
   - Candidate Status (editable dropdown if permission exists)
   - Actions (View Report link)
7. **Pagination:** Previous/Next buttons, shows "X-Y of Z" records
8. **Sorting:** Click column headers to toggle ascending/descending
9. **Search:** By candidate name or email (debounced)

---

## Task: Execute Migration Phase-by-Phase

### Phase 1 - Analysis & Understanding

**Read these critical files from reference-copy3/:**

**Backend Logic:**
- `/Controllers/CandidatesController.cs` - Lines 25-78
  - `LiveData()` method - Page initialization
  - `dt()` method - Main data endpoint with all filter parameters
  - `GetAllTestDropDownData()` - Test list endpoint
- `/Models/CandidateModel.cs` - Lines 140-314
  - `GetMyTestsReportData()` - Data transformation logic
  - `GetAllUserTest()` - Test list retrieval
- `/DAL/CandidateDCL.cs` - Lines 106-292
  - `IM_GetMyTestsReportData()` - Stored procedure execution
  - `GetAverageTestTimeByInvitationIds()` - Time flag calculations
- `/StoredProcedures/IMMVC_LiveData_Report.sql` - Main stored procedure with all parameters
- `/StoredProcedures/IMMVC_TimeFlagreturn.sql` - Time flag thresholds

**Authentication:**
- `/Auth/LoginModel.cs` - Lines 67-565
  - `IM_Login()` - Complete authentication logic
  - Password verification, session creation
- `/Auth/HomeController.cs` - Lines 413-552
  - `EmailPasswordLogin()` - Login endpoint
- `/DAL/LoginDCL.cs` - Lines 32-48
  - `IM_Login()` - Authentication stored procedure call
- `/StoredProcedures/IMMVC_AuthenticateUser.sql` - Authentication SP
- `/Common/IMEncryptDecrypt.cs` - Password encryption (AES-256)
- `/Common/UserSession.cs` - All session properties stored

**Frontend:**
- `/Views/Candidates/LiveData.cshtml` - Complete UI structure
- `/Scripts/livedatafilter-1.2.js` - All filter logic, AJAX calls, data table rendering
- `/Scripts/filtertoggle.js` - Filter panel toggle
- `/Styles/scss/` - All styling (colors, layout, components)

**Database:**
- `/EDCL/` - All 26 Entity Framework entity classes
- `/EDCL/SEOVellyEntities.Context.cs` - DbContext configuration
- `/Config/Web.config` - Lines 17-22 (connection strings)

**Document your findings:**
- Filter parameters (complete list with types)
- Data transformation logic
- Stored procedure parameters
- Entity relationships
- Session properties needed for JWT claims
- UI component structure

---

### Phase 2 - Backend Implementation (.NET 8 Web API)

**2.1 Create Solution Structure:**
```bash
dotnet new sln -n CandidatePlatform
dotnet new webapi -n CandidatePlatform.API
dotnet new classlib -n CandidatePlatform.Core
dotnet new classlib -n CandidatePlatform.Infrastructure
dotnet sln add **/*.csproj
```

**2.2 Add Project References & Packages:**
- API → Core, Infrastructure
- Infrastructure → Core
- Packages: EF Core SQL Server, JWT Bearer, BCrypt.Net-Next

**2.3 Database Layer (Infrastructure):**

**DbContext:**
- Map existing entities from reference-copy3/EDCL/
- Key entities: UserMaster, CandidateTest, TestInvitaion, CustTest, CandidateStatusMaster, ReportPerformanceCategory
- Connection string from database/connection-string.txt

**Repository Pattern:**
- Create `ICandidateRepository` interface
- Implement stored procedure execution for:
  - `IMMVC_LiveData_Report` (15 parameters + 1 output)
  - `Get_TestByUserId`
  - `IMMVC_TimeFlagreturn`
- Use `FromSqlRaw()` for SP execution
- Map DataTable results to DTOs

**2.4 Authentication (JWT):**

**AuthService:**
- Method: `Login(string email, string password)`
- Logic:
  1. Query UserMaster by email
  2. Verify password using BCrypt (or fallback to legacy AES encryption)
  3. Generate JWT with claims: UserId, CustomerId, AccountType, RoleId
  4. Return token + user info

**JWT Configuration (appsettings.json):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "[FROM database/connection-string.txt]"
  },
  "Jwt": {
    "Key": "[GENERATE 256-BIT KEY]",
    "Issuer": "CandidatePlatformAPI",
    "Audience": "CandidatePlatformClient",
    "ExpiryMinutes": 120
  }
}
```

**Program.cs Configuration:**
- Add JWT authentication
- Add CORS for http://localhost:4200
- Register services (DbContext, Repositories, AuthService)

**2.5 API Endpoints:**

**AuthController:**
- `POST /api/auth/login`
  - Request: `{ email, password }`
  - Response: `{ token, userId, userName, email, customerId, accountType, expiresAt }`

**CandidatesController (all [Authorize]):**
- `GET /api/candidates/tests`
  - Returns: `[{ testId, testName, isSharedTest }]`

- `POST /api/candidates/live-data`
  - Request: `LiveDataRequestDto` (15 filter parameters)
  - Response: `LiveDataResponseDto` with pagination metadata + data array

- `GET /api/candidates/departments` (conditional: AccountType == 2)
  - Returns: `[{ departmentId, departmentName }]`

- `GET /api/candidates/job-roles` (conditional: AccountType == 2)
  - Returns: `[{ jobRoleId, jobRoleName }]`

**2.6 DTOs (Core Project):**

Create all DTOs matching the data structures from reference-copy3/:
- LoginRequestDto, LoginResponseDto
- LiveDataRequestDto (15 properties)
- LiveDataResponseDto (draw, recordsTotal, recordsFiltered, data[], error)
- CandidateReportDto (40+ properties including nested PerformanceCategoryDto)
- TestDropdownDto, DepartmentDto, JobRoleDto

**Reference the exact property names and types from:**
- `/Controllers/CandidatesController.cs` Line 72 (dt method parameters)
- `/Models/CandidateModel.cs` Lines 140-314 (CandidateModel properties)
- `/Scripts/livedatafilter-1.2.js` Lines 1007-1477 (AJAX request/response structure)

---

### Phase 3 - Frontend Implementation (Angular 18)

**3.1 Create Angular Application:**
```bash
ng new candidate-portal --routing --style=scss --standalone
cd candidate-portal
npm install @angular/material @angular/cdk @auth0/angular-jwt date-fns
```

**3.2 Configure API Proxy:**
Create `proxy.conf.json`:
```json
{
  "/api": {
    "target": "https://localhost:7001",
    "secure": false,
    "changeOrigin": true
  }
}
```

Update `angular.json` → serve.options.proxyConfig

**3.3 Authentication Module:**

**Services:**
- `AuthService` - login(), logout(), getToken(), isAuthenticated()
- Store JWT in localStorage
- Store user info in localStorage

**Guards:**
- `authGuard` - Protect /candidates routes
- Redirect to /login if not authenticated

**Interceptors:**
- `jwtInterceptor` - Add Authorization header to all API requests
- Handle 401 responses

**Login Component:**
- Email + Password form
- On success → Navigate to /candidates/live-data
- On error → Show error message

**3.4 Live Data Component:**

**Component Structure:**
```
live-data.component.ts
├── filters: FormGroup (testId, appearedOn, startDate, endDate, testStatus, candidateStatus, timeFlag, departmentId, jobRoleId, search)
├── pagination: { currentPage, pageSize, totalRecords }
├── sorting: { column, direction }
├── reports: CandidateReport[]
├── tests: TestDropdown[]
├── departments: Department[] (conditional)
├── jobRoles: JobRole[] (conditional)
├── loading: boolean
├── showFilters: boolean
└── userAccountType: number (from JWT claims)
```

**Methods:**
- `ngOnInit()` - Load initial data (tests if needed, default 90-day filter)
- `loadTests()` - GET /api/candidates/tests
- `loadDepartments()` - GET /api/candidates/departments (if AccountType == 2)
- `loadJobRoles()` - GET /api/candidates/job-roles (if AccountType == 2)
- `applyFilters()` - Reset pagination, call loadReports()
- `clearFilters()` - Reset to defaults
- `loadReports()` - POST /api/candidates/live-data with all filters + pagination + sorting
- `onPageChange(page)` - Update pagination, reload
- `onSort(column)` - Toggle direction, reload
- `onSearchChange()` - Debounce 300ms, reload
- `toggleFilters()` - Show/hide filter panel
- `calculateDateRange(days)` - Calculate start/end dates for 7/30/90 day filters

**Template Structure (match reference-copy3/Views/Candidates/LiveData.cshtml):**

```html
<div class="live-data-container">
  <!-- Header -->
  <div class="header">
    <h2>Live Data - Last 90 days</h2>
    <div class="search-bar">
      <input [(ngModel)]="filters.value.search" (ngModelChange)="onSearchChange()" placeholder="Search by name or email">
    </div>
    <button (click)="toggleFilters()">Toggle Filters</button>
  </div>

  <!-- Main Layout -->
  <div class="layout">
    <!-- Data Table -->
    <div class="table-container" [class.expanded]="!showFilters">
      <table>
        <thead>
          <tr>
            <th>Candidate Name & Email</th>
            <th *ngIf="userAccountType === 2">Competency</th>
            <th *ngIf="userAccountType === 2">Job Role</th>
            <th (click)="onSort('score')">Score</th>
            <th (click)="onSort('appeared')">Appeared On</th>
            <th>Test</th>
            <th>Flags</th>
            <th>Candidate Status</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let report of reports">
            <!-- Render columns matching the data structure -->
          </tr>
        </tbody>
      </table>

      <!-- Pagination -->
      <div class="pagination">
        <span>{{ displayRange }} of {{ pagination.totalRecords }}</span>
        <button (click)="onPageChange(pagination.currentPage - 1)" [disabled]="pagination.currentPage === 0">Previous</button>
        <button (click)="onPageChange(pagination.currentPage + 1)" [disabled]="isLastPage()">Next</button>
      </div>
    </div>

    <!-- Filter Panel (320px fixed) -->
    <div class="filter-panel" *ngIf="showFilters">
      <h3>Filters</h3>

      <div class="filter-group">
        <label>Test</label>
        <select formControlName="testId">
          <option [value]="-1">All Tests</option>
          <option *ngFor="let test of tests" [value]="test.testId">{{ test.testName }}</option>
        </select>
      </div>

      <div class="filter-group">
        <label>Appeared On</label>
        <select formControlName="appearedOn">
          <option [value]="7">Last 7 days</option>
          <option [value]="30">Last 30 days</option>
          <option [value]="90" selected>Last 90 days</option>
          <option [value]="-1">Custom</option>
        </select>
      </div>

      <div class="filter-group" *ngIf="filters.value.appearedOn === -1">
        <label>Start Date</label>
        <input type="date" formControlName="startDate">
        <label>End Date</label>
        <input type="date" formControlName="endDate">
      </div>

      <div class="filter-group">
        <label>Test Status</label>
        <select formControlName="testStatus">
          <option value="All">All</option>
          <option value="Completed">Completed</option>
          <option value="Test Left">Test Left</option>
          <option value="Terminated">Terminated</option>
          <option value="Suspended">Suspended</option>
        </select>
      </div>

      <div class="filter-group">
        <label>Candidate Status</label>
        <select formControlName="candidateStatus">
          <option [value]="-1">All</option>
          <!-- Populate from backend if available -->
        </select>
      </div>

      <div class="filter-group" *ngIf="filters.value.testId !== -1">
        <label>Completion Time Flags</label>
        <select formControlName="timeFlag">
          <option [value]="-1">All</option>
          <option [value]="0">Early Finishers</option>
          <option [value]="1">Late Finishers</option>
        </select>
      </div>

      <div class="filter-group" *ngIf="userAccountType === 2">
        <label>Department</label>
        <select formControlName="departmentId">
          <option [value]="-1">All Competencies</option>
          <option *ngFor="let dept of departments" [value]="dept.departmentId">{{ dept.departmentName }}</option>
        </select>
      </div>

      <div class="filter-group" *ngIf="userAccountType === 2">
        <label>Job Role</label>
        <select formControlName="jobRoleId">
          <option [value]="-1">All Job Roles</option>
          <option *ngFor="let role of jobRoles" [value]="role.jobRoleId">{{ role.jobRoleName }}</option>
        </select>
      </div>

      <div class="actions">
        <button (click)="applyFilters()">Apply</button>
        <button (click)="clearFilters()">Clear</button>
      </div>
    </div>
  </div>
</div>
```

**3.5 Styling (SCSS):**

**Reference:** `reference-copy3/Styles/scss/`

**Color Variables (from color.scss and common-structure.scss):**
```scss
$primary-blue: #08165B;
$primary-orange: #ED6900;
$link-color: #4382E0;
$body-bg: #F5F6F9;
$body-text: #384C61;
$table-header-bg: #DEE7F1;
$table-header-text: #305884;
```

**Layout:**
- Filter panel: 320px fixed width, white background, box-shadow
- Table container: Auto width (100% when filters hidden, 76% when shown)
- Responsive: Filter panel becomes modal below 1200px

**Components:**
- Performance badge: Dynamic background color from API data
- Flags: Icon badges for violations, proctoring
- Pagination: Custom design (not Material)

**3.6 Routing:**
```typescript
export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  {
    path: 'candidates',
    canActivate: [authGuard],
    children: [
      { path: 'live-data', component: LiveDataComponent }
    ]
  },
  { path: '**', redirectTo: '/login' }
];
```

---

### Phase 4 - Database Setup

**4.1 Run Dummy User Creation:**
Execute `database/dummy-user.sql` to create test user

**4.2 Verify Stored Procedures:**
Ensure these SPs exist in database:
- IMMVC_LiveData_Report
- IMMVC_TimeFlagreturn
- Get_TestByUserId
- IMMVC_AuthenticateUser_PasswordHash (or IMMVC_AuthenticateUser)

**4.3 Optional: Seed Sample Data**
If needed, create test records in:
- CandidateTest
- TestInvitaion
- CustTest

---

### Phase 5 - Integration & Testing

**5.1 Run Backend:**
```bash
cd CandidatePlatform
dotnet run --project CandidatePlatform.API
```
Verify: https://localhost:7001/swagger

**5.2 Run Frontend:**
```bash
cd frontend/candidate-portal
ng serve
```
Verify: http://localhost:4200

**5.3 End-to-End Testing:**

**Test Flow:**
1. Navigate to http://localhost:4200
2. Login with dummy credentials (from database/dummy-user.sql)
3. Verify JWT token stored in localStorage
4. Verify redirect to /candidates/live-data
5. Verify page loads with default filter (Last 90 days, All Tests)
6. Verify data table displays with all columns
7. Test each filter independently:
   - Change test selection → Verify data updates
   - Change date range → Verify data updates
   - Change test status → Verify data updates
   - Select specific test → Verify Time Flag filter appears
   - Apply Time Flag filter → Verify data updates
8. Test pagination:
   - Click Next → Verify page 2 loads
   - Click Previous → Verify page 1 loads
9. Test sorting:
   - Click Score column → Verify sort ascending
   - Click again → Verify sort descending
10. Test search:
    - Type candidate name → Verify filtered results (with 300ms debounce)
11. Test filter panel toggle:
    - Click toggle → Verify panel hides
    - Verify table expands to 100% width
    - Click again → Verify panel shows
12. Test conditional filters (if AccountType == 2 user available):
    - Verify Department and Job Role filters visible
    - Apply filters → Verify data updates
13. Verify logout:
    - Logout → Verify redirect to login
    - Try accessing /candidates/live-data → Verify redirect to login

**5.4 Validation Checks:**
- All filter parameters passed correctly to backend
- Stored procedure called with correct parameter types
- Data transformation matches original logic
- Performance category colors displayed correctly
- Flags (violations, proctoring) rendered correctly
- Pagination metadata correct (X-Y of Z)
- Sorting maintains filter state
- UI matches original design (colors, layout, fonts)

---

## Critical Reference Files

**Must Read for Implementation:**

**Authentication:**
- `reference-copy3/Auth/LoginModel.cs` (Lines 67-565) - Complete login logic
- `reference-copy3/Common/IMEncryptDecrypt.cs` - Password encryption
- `reference-copy3/StoredProcedures/IMMVC_AuthenticateUser.sql` - Auth SP

**Live Data Backend:**
- `reference-copy3/Controllers/CandidatesController.cs` (Lines 25-78) - Controller actions
- `reference-copy3/Models/CandidateModel.cs` (Lines 140-314) - Business logic
- `reference-copy3/DAL/CandidateDCL.cs` (Lines 106-292) - Data access
- `reference-copy3/StoredProcedures/IMMVC_LiveData_Report.sql` - Main SP

**Live Data Frontend:**
- `reference-copy3/Views/Candidates/LiveData.cshtml` - UI structure
- `reference-copy3/Scripts/livedatafilter-1.2.js` - Filter logic
- `reference-copy3/Styles/scss/` - All styling

**Database:**
- `reference-copy3/EDCL/*.cs` - All entity models
- `reference-copy3/Config/Web.config` - Connection strings

---

## Success Criteria

✅ User can login with dummy credentials
✅ JWT token issued and stored
✅ Live Data page loads with default 90-day filter
✅ All filters work independently and in combination
✅ TimeFlag filter shows/hides based on test selection
✅ Department/JobRole filters show/hide based on AccountType
✅ Data table displays all columns correctly
✅ Performance category badges colored correctly
✅ Pagination works (Previous/Next, page info)
✅ Column sorting works (toggle asc/desc)
✅ Search works with debounce
✅ Filter panel toggles show/hide
✅ Table width adjusts when filters toggle
✅ API calls existing stored procedures (no DB schema changes)
✅ UI matches original design (layout, colors, styling)
✅ Responsive design works

---

## Start Execution

**First Command:**
"I will begin Phase 1 - Analysis. Reading critical files from reference-copy3/ to understand the authentication flow and Live Data implementation."

**Model Preference:**
Use Sonnet 4.5 for all code-related tasks as per user preference.
