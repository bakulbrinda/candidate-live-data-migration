# Candidate Live Data Migration Project

## Overview
Migration of Candidate Live Data reporting page from ASP.NET 4.8 MVC to Angular 18 + .NET Core 8 Web API with JWT authentication.

---

## Quick Start

### Prerequisites
Ensure you have installed:
- ✅ .NET 8 SDK (`dotnet --version` should show 8.x.x)
- ✅ Node.js 18+ (`node --version` should show v18.x.x or higher)
- ✅ Angular CLI 18 (`ng version` should show Angular CLI 18.x.x)
- ✅ SQL Server access with connection credentials

### Setup Steps

1. **Prepare Database Connection**
   - Edit `database/connection-string.txt` with your actual MSSQL connection details
   - Run `database/dummy-user.sql` to create test user in your database

2. **Start New Claude Session**
   - Open Claude Code CLI
   - Navigate to this project folder
   - Provide `MIGRATION_CONTEXT.md` as the initial prompt

3. **Execute Migration**
   - AI will read reference files from `reference-copy3/`
   - AI will create .NET 8 backend in phases
   - AI will create Angular 18 frontend in phases
   - AI will guide you through testing

---

## Folder Structure

```
CandidatePlatform_Production/
├── README.md                    ← You are here
├── MIGRATION_CONTEXT.md         ← Complete context & instructions for AI
├── MIGRATION_GUIDE.md           ← Step-by-step execution commands
├── reference-copy3/             ← Original ASP.NET 4.8 source code
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── DAL/
│   ├── EDCL/
│   ├── StoredProcedures/
│   ├── Scripts/
│   ├── Styles/
│   └── ...
└── database/
    ├── connection-string.txt    ← YOUR MSSQL connection string
    └── dummy-user.sql           ← Test user creation script
```

---

## What Gets Created

After migration execution, you'll have:

```
CandidatePlatform/               ← New migrated application
├── backend/
│   ├── CandidatePlatform.API/
│   ├── CandidatePlatform.Core/
│   ├── CandidatePlatform.Infrastructure/
│   └── CandidatePlatform.sln
└── frontend/
    └── candidate-portal/        ← Angular 18 app
```

---

## Running the Application

### Backend (.NET 8 API)
```bash
cd CandidatePlatform/backend
dotnet run --project CandidatePlatform.API
```
API will run at: `https://localhost:7001`
Swagger UI: `https://localhost:7001/swagger`

### Frontend (Angular 18)
```bash
cd CandidatePlatform/frontend/candidate-portal
ng serve
```
App will run at: `http://localhost:4200`

### Login Credentials
Use the dummy user created in database:
- **Email:** `test@example.com`
- **Password:** `Test@123`

---

## Testing Checklist

After migration, verify:

- [x] Login page loads
- [x] Can login with dummy credentials
- [x] JWT token stored in localStorage
- [x] Redirected to Live Data page after login
- [x] Live Data page loads with 90-day default filter
- [x] Data table shows candidate reports
- [x] All filter options available (Test, Date, Status, etc.)
- [x] Apply filters → Table updates
- [x] Clear filters → Reset to defaults
- [x] Pagination works (Next/Previous)
- [x] Sorting works (click column headers)
- [x] Search works (by candidate name/email)
- [x] Filter panel toggles (show/hide)
- [x] TimeFlag filter appears only when specific test selected
- [x] Department/JobRole filters appear only for AccountType=2
- [x] Performance category badges show correct colors
- [x] UI matches original design

---

## Troubleshooting

### Backend Issues

**Problem:** Connection string error
- **Solution:** Verify `database/connection-string.txt` has correct credentials
- **Solution:** Ensure SQL Server is running and accessible

**Problem:** Stored procedure not found
- **Solution:** Verify `IMMVC_LiveData_Report` exists in database
- **Solution:** Check database name in connection string matches where SPs are located

**Problem:** BCrypt password verification fails
- **Solution:** Ensure dummy user was created with BCrypt hash (not plain text)
- **Solution:** Use https://bcrypt-generator.com/ to generate hash for `Test@123`

### Frontend Issues

**Problem:** CORS error
- **Solution:** Verify backend has CORS policy for `http://localhost:4200`
- **Solution:** Check Program.cs has `app.UseCors("AllowAngular");`

**Problem:** 401 Unauthorized on API calls
- **Solution:** Verify JWT token is in localStorage after login
- **Solution:** Check JWT interceptor is configured
- **Solution:** Verify token is not expired

**Problem:** API proxy not working
- **Solution:** Verify `proxy.conf.json` exists in Angular project root
- **Solution:** Verify `angular.json` has `proxyConfig` in serve options
- **Solution:** Restart `ng serve` after proxy changes

---

## Key Features

### Backend (ASP.NET Core 8 Web API)
- Clean Architecture (API/Core/Infrastructure layers)
- JWT authentication with BCrypt password hashing
- Entity Framework Core with existing MSSQL database
- Existing stored procedures reused (no schema changes)
- CORS enabled for Angular dev server
- Swagger UI for API testing

### Frontend (Angular 18)
- Standalone components (modern Angular)
- Reactive forms for filters
- JWT token management (localStorage)
- HTTP interceptor for authentication
- Auth guard for route protection
- Debounced search (300ms)
- Responsive design
- Material-inspired UI (optional: can use Angular Material)

---

## Reference Documentation

- **MIGRATION_CONTEXT.md** - Complete migration instructions for AI
- **MIGRATION_GUIDE.md** - Detailed step-by-step commands
- **reference-copy3/** - Original ASP.NET 4.8 implementation
  - Key files documented in MIGRATION_CONTEXT.md

---

## Support

If migration encounters issues:
1. Check `MIGRATION_CONTEXT.md` for detailed context
2. Reference original files in `reference-copy3/`
3. Verify all prerequisites installed
4. Check database connection and stored procedures exist
5. Verify dummy user created successfully

---

## Next Steps After Successful Migration

1. **Security Hardening:**
   - Move connection string to user secrets / environment variables
   - Use Azure Key Vault for production secrets
   - Implement rate limiting on login endpoint
   - Add HTTPS enforcement

2. **Additional Features:**
   - Implement remaining candidate report types (Shared Reports, All Users Reports)
   - Add Excel export functionality
   - Implement candidate status update functionality
   - Add report viewing (View Report action)

3. **Deployment:**
   - Deploy backend to Azure App Service / IIS
   - Deploy frontend to Azure Static Web Apps / CDN
   - Configure production database connection
   - Set up CI/CD pipeline

---

## License & Credits

Migration based on original ASP.NET 4.8 MVC assessment platform.
Migrated to modern stack: .NET 8 + Angular 18.
