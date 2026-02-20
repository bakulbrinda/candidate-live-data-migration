# Migration Execution Guide - ASP.NET 4.8 to Angular 18 + .NET 8

## Quick Start

### 1. Create New Workspace
```bash
cd ~/Desktop
mkdir CandidatePlatform
cd CandidatePlatform
git init
```

### 2. Setup Backend (.NET 8 API)

#### Create Solution & Projects
```bash
dotnet new sln -n CandidatePlatform

dotnet new webapi -n CandidatePlatform.API
dotnet new classlib -n CandidatePlatform.Core
dotnet new classlib -n CandidatePlatform.Infrastructure

dotnet sln add CandidatePlatform.API/CandidatePlatform.API.csproj
dotnet sln add CandidatePlatform.Core/CandidatePlatform.Core.csproj
dotnet sln add CandidatePlatform.Infrastructure/CandidatePlatform.Infrastructure.csproj
```

#### Add Project References
```bash
cd CandidatePlatform.API
dotnet add reference ../CandidatePlatform.Core/CandidatePlatform.Core.csproj
dotnet add reference ../CandidatePlatform.Infrastructure/CandidatePlatform.Infrastructure.csproj

cd ../CandidatePlatform.Infrastructure
dotnet add reference ../CandidatePlatform.Core/CandidatePlatform.Core.csproj
cd ..
```

#### Install NuGet Packages
```bash
# API Project
cd CandidatePlatform.API
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore

# Infrastructure Project
cd ../CandidatePlatform.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next
cd ..
```

### 3. Setup Frontend (Angular 18)

```bash
mkdir frontend
cd frontend
ng new candidate-portal --routing --style=scss --standalone
cd candidate-portal

npm install @angular/material @angular/cdk
npm install @auth0/angular-jwt
npm install date-fns
```

---

## Phase-by-Phase Execution

### PHASE 1: Backend - Database & Entities

**File:** `CandidatePlatform.Core/Entities/UserMaster.cs`
```csharp
public class UserMaster
{
    public long UserId { get; set; }
    public long CustomerId { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public short RoleId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public byte Status { get; set; }
}
```

**Copy remaining entities from:** `/Users/bakulbrindachakravarty/Desktop/COPY3/EDCL/`
- CandidateTest.cs
- TestInvitaion.cs (preserve typo)
- CustTest.cs
- CandidateStatusMaster.cs
- ReportPerformanceCategory.cs

**File:** `CandidatePlatform.Infrastructure/Data/CandidatePlatformDbContext.cs`
```csharp
public class CandidatePlatformDbContext : DbContext
{
    public CandidatePlatformDbContext(DbContextOptions<CandidatePlatformDbContext> options) : base(options) { }

    public DbSet<UserMaster> UserMasters { get; set; }
    public DbSet<CandidateTest> CandidateTests { get; set; }
    public DbSet<TestInvitaion> TestInvitaions { get; set; }
    public DbSet<CustTest> CustTests { get; set; }
    public DbSet<CandidateStatusMaster> CandidateStatusMasters { get; set; }
    public DbSet<ReportPerformanceCategory> ReportPerformanceCategories { get; set; }
}
```

**File:** `CandidatePlatform.API/appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DB;User ID=YOUR_USER;Password=YOUR_PWD;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "YOUR_SECURE_256_BIT_KEY_HERE_MINIMUM_32_CHARS",
    "Issuer": "CandidatePlatformAPI",
    "Audience": "CandidatePlatformClient",
    "ExpiryMinutes": 120
  }
}
```

---

### PHASE 2: Backend - Authentication

**File:** `CandidatePlatform.Core/DTOs/Auth/LoginRequestDto.cs`
```csharp
public class LoginRequestDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}
```

**File:** `CandidatePlatform.Core/DTOs/Auth/LoginResponseDto.cs`
```csharp
public class LoginResponseDto
{
    public string Token { get; set; }
    public long UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public long CustomerId { get; set; }
    public int AccountType { get; set; }
    public DateTime ExpiresAt { get; set; }
}
```

**File:** `CandidatePlatform.Infrastructure/Services/AuthService.cs`
```csharp
public class AuthService : IAuthService
{
    private readonly CandidatePlatformDbContext _context;
    private readonly IConfiguration _config;

    public async Task<LoginResponseDto> Login(string email, string password)
    {
        var user = await _context.UserMasters.FirstOrDefaultAsync(u => u.Email == email && u.Status == 1);
        if (user == null) return null;

        bool verified = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        if (!verified) return null;

        var token = GenerateJwtToken(user);

        return new LoginResponseDto
        {
            Token = token,
            UserId = user.UserId,
            UserName = $"{user.FirstName} {user.LastName}",
            Email = user.Email,
            CustomerId = user.CustomerId,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Jwt:ExpiryMinutes"))
        };
    }

    private string GenerateJwtToken(UserMaster user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("customerId", user.CustomerId.ToString()),
            new Claim("role", user.RoleId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Jwt:ExpiryMinutes")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

**File:** `CandidatePlatform.API/Controllers/AuthController.cs`
```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.Login(request.Email, request.Password);
        if (result == null) return Unauthorized(new { message = "Invalid credentials" });
        return Ok(result);
    }
}
```

**File:** `CandidatePlatform.API/Program.cs` (JWT Config)
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
```

---

### PHASE 3: Backend - Live Data Endpoints

**File:** `CandidatePlatform.Core/DTOs/Candidates/LiveDataRequestDto.cs`
```csharp
public class LiveDataRequestDto
{
    public int Start { get; set; } = 0;
    public int Length { get; set; } = 50;
    public long TestId { get; set; } = -1;
    public string Order { get; set; } = "0";
    public string OrderDirection { get; set; } = "desc";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public long CandidateStatus { get; set; } = -1;
    public long DepartmentId { get; set; } = -1;
    public long JobRoleId { get; set; } = -1;
    public long TimeFlag { get; set; } = -1;
    public string TestStatus { get; set; } = "";
    public int Draw { get; set; } = 1;
    public string Search { get; set; } = "";
}
```

**File:** `CandidatePlatform.Infrastructure/Repositories/CandidateRepository.cs`
```csharp
public class CandidateRepository : ICandidateRepository
{
    private readonly CandidatePlatformDbContext _context;

    public async Task<LiveDataResponseDto> GetLiveData(long userId, LiveDataRequestDto request)
    {
        var userIdParam = new SqlParameter("@UserId", userId);
        var testIdParam = new SqlParameter("@TestId", request.TestId);
        var testStatusParam = new SqlParameter("@TestStatus", request.TestStatus);
        var candidateStatusParam = new SqlParameter("@candidateStatus", request.CandidateStatus);
        var mfrStatusParam = new SqlParameter("@MFRTestStatus", 0);
        var searchParam = new SqlParameter("@Search", request.Search);
        var offsetParam = new SqlParameter("@Offset", request.Start);
        var pageSizeParam = new SqlParameter("@PageSize", request.Length);
        var orderParam = new SqlParameter("@Order", request.Order);
        var orderDirectionParam = new SqlParameter("@OrderDirction", request.OrderDirection);
        var deptParam = new SqlParameter("@DepartmentId", request.DepartmentId);
        var jobRoleParam = new SqlParameter("@JobRoleId", request.JobRoleId);
        var startDateParam = new SqlParameter("@StartDate", request.StartDate.ToUniversalTime());
        var endDateParam = new SqlParameter("@EndDate", request.EndDate.ToUniversalTime());
        var timeFlagParam = new SqlParameter("@TimeFlag", request.TimeFlag);
        var totalRecordsParam = new SqlParameter("@TotalRecords", SqlDbType.Int) { Direction = ParameterDirection.Output };

        var data = await _context.CandidateTests
            .FromSqlRaw("EXEC IMMVC_LiveData_Report @UserId, @TestId, @TestStatus, @candidateStatus, @MFRTestStatus, @Search, @Offset, @PageSize, @Order, @OrderDirction, @DepartmentId, @JobRoleId, @StartDate, @EndDate, @TimeFlag, @TotalRecords OUTPUT",
                userIdParam, testIdParam, testStatusParam, candidateStatusParam, mfrStatusParam, searchParam, offsetParam, pageSizeParam, orderParam, orderDirectionParam, deptParam, jobRoleParam, startDateParam, endDateParam, timeFlagParam, totalRecordsParam)
            .ToListAsync();

        int totalRecords = (int)totalRecordsParam.Value;

        return new LiveDataResponseDto
        {
            Draw = request.Draw,
            RecordsTotal = totalRecords,
            RecordsFiltered = totalRecords,
            Data = MapToDtos(data)
        };
    }
}
```

**File:** `CandidatePlatform.API/Controllers/CandidatesController.cs`
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateRepository _repository;

    [HttpPost("live-data")]
    public async Task<IActionResult> GetLiveData([FromBody] LiveDataRequestDto request)
    {
        var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var result = await _repository.GetLiveData(userId, request);
        return Ok(result);
    }

    [HttpGet("tests")]
    public async Task<IActionResult> GetTests()
    {
        var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var tests = await _repository.GetTestsByUserId(userId);
        return Ok(tests);
    }
}
```

---

### PHASE 4: Frontend - Setup

**File:** `frontend/candidate-portal/proxy.conf.json`
```json
{
  "/api": {
    "target": "https://localhost:7001",
    "secure": false,
    "changeOrigin": true
  }
}
```

**Update:** `angular.json`
```json
"serve": {
  "options": {
    "proxyConfig": "proxy.conf.json"
  }
}
```

**File:** `src/app/core/services/auth.service.ts`
```typescript
@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = '/api/auth';

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, { email, password })
      .pipe(tap(response => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('user', JSON.stringify(response));
      }));
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }
}
```

**File:** `src/app/core/interceptors/jwt.interceptor.ts`
```typescript
export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');
  if (token) {
    req = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }
  return next(req);
};
```

**File:** `src/app/core/guards/auth.guard.ts`
```typescript
export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  router.navigate(['/login']);
  return false;
};
```

---

### PHASE 5: Frontend - Login Component

**File:** `src/app/features/auth/login/login.component.ts`
```typescript
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  loginForm = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', Validators.required)
  });

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.authService.login(
        this.loginForm.value.email!,
        this.loginForm.value.password!
      ).subscribe({
        next: () => this.router.navigate(['/candidates/live-data']),
        error: (err) => alert('Login failed')
      });
    }
  }
}
```

**File:** `src/app/features/auth/login/login.component.html`
```html
<div class="login-container">
  <form [formGroup]="loginForm" (ngSubmit)="onSubmit()">
    <h2>Login</h2>
    <input type="email" formControlName="email" placeholder="Email">
    <input type="password" formControlName="password" placeholder="Password">
    <button type="submit">Login</button>
  </form>
</div>
```

---

### PHASE 6: Frontend - Live Data Component

**File:** `src/app/features/candidates/live-data/live-data.component.ts`
```typescript
@Component({
  selector: 'app-live-data',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './live-data.component.html',
  styleUrls: ['./live-data.component.scss']
})
export class LiveDataComponent implements OnInit {
  reports: CandidateReport[] = [];
  filters = new FormGroup({
    testId: new FormControl(-1),
    appearedOn: new FormControl(90),
    testStatus: new FormControl('All'),
    search: new FormControl('')
  });

  pagination = { currentPage: 0, pageSize: 50, totalRecords: 0 };

  ngOnInit(): void {
    this.loadReports();
  }

  loadReports(): void {
    const request = this.buildRequest();
    this.candidateService.getLiveData(request).subscribe(response => {
      this.reports = response.data;
      this.pagination.totalRecords = response.recordsFiltered;
    });
  }

  private buildRequest(): LiveDataRequest {
    const dates = this.calculateDateRange(this.filters.value.appearedOn);
    return {
      start: this.pagination.currentPage * this.pagination.pageSize,
      length: this.pagination.pageSize,
      testId: this.filters.value.testId,
      startDate: dates.startDate,
      endDate: dates.endDate,
      testStatus: this.filters.value.testStatus === 'All' ? '' : this.filters.value.testStatus,
      search: this.filters.value.search
    };
  }
}
```

**File:** `src/app/app.routes.ts`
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
  }
];
```

---

## Database Setup

### Create Dummy User
```sql
INSERT INTO UserMaster (UserId, CustomerId, Email, PasswordHash, RoleId, FirstName, LastName, Status, CreatedOn)
VALUES (999999, 999999, 'test@example.com', '$2a$12$YOUR_BCRYPT_HASH_HERE', 1, 'Test', 'User', 1, GETUTCDATE());
```

**Generate BCrypt Hash:**
```bash
dotnet run --project PasswordHasher
# Input: Test@123
# Output: $2a$12$... (copy to SQL)
```

---

## Run & Test

### Backend
```bash
cd ~/Desktop/CandidatePlatform
dotnet run --project CandidatePlatform.API
# API: https://localhost:7001
```

### Frontend
```bash
cd ~/Desktop/CandidatePlatform/frontend/candidate-portal
ng serve
# App: http://localhost:4200
```

### Test Flow
1. Navigate to http://localhost:4200
2. Login: test@example.com / Test@123
3. Navigate to Live Data page
4. Apply filters and verify results

---

## Reference Files

Copy these from COPY3 for implementation reference:
- `/Users/bakulbrindachakravarty/Desktop/COPY3/EDCL/*.cs` → Entity models
- `/Users/bakulbrindachakravarty/Desktop/COPY3/StoredProcedures/*.sql` → SP reference
- `/Users/bakulbrindachakravarty/Desktop/COPY3/Views/Candidates/LiveData.cshtml` → UI layout
- `/Users/bakulbrindachakravarty/Desktop/COPY3/Scripts/livedatafilter-1.2.js` → Filter logic
- `/Users/bakulbrindachakravarty/Desktop/COPY3/Styles/scss/*.scss` → Styling reference
