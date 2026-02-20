# 🚀 START HERE - Complete Migration Setup Guide

Welcome! This guide will take you from zero to a fully working Candidate Live Data migration in Angular 18 + .NET 8.

---

## ✅ What You Have

Your `migration/` folder contains:
- ✅ **MIGRATION_CONTEXT.md** - Complete instructions for AI execution
- ✅ **reference-copy3/** - Original ASP.NET 4.8 source code
- ✅ **database/** - Complete database setup scripts
- ✅ **README.md** - Project overview
- ✅ **Project_Setup_Complete.md** - Detailed setup instructions

---

## 🎯 Quick Setup (3 Steps)

### Step 1: Setup Database (5-10 minutes)

1. Navigate to `database/` folder
2. Read `README_DATABASE_SETUP.md` for complete instructions
3. **Quick version:**
   ```bash
   # Open SQL Server Management Studio (SSMS)
   # Execute these scripts IN ORDER:

   1. 01_create_tables.sql          # Creates database + tables
   2. 02_sp_LiveData_Report.sql     # Main stored procedure
   3. 03_sp_AuthenticateUser.sql    # Auth stored procedure
   4. 04_sp_TimeFlagreturn.sql      # Time flag SP
   5. 05_seed_dummy_data.sql        # Dummy users + test data
   ```

4. Update `database/connection-string.txt` with your SQL Server connection details

**Verify:** After running scripts, you should have:
- Database: CandidatePlatformDB
- 3 users (test@example.com, admin@example.com, user@example.com)
- 5 tests
- 50 candidate test results (last 90 days)

**Login credentials:** test@example.com / Test@123

---

### Step 2: Verify Prerequisites

Ensure these are installed:

```bash
# Check .NET 8 SDK
dotnet --version
# Should show: 8.x.x

# Check Node.js
node --version
# Should show: v18.x.x or higher

# Check Angular CLI
ng version
# Should show: Angular CLI 18.x.x
```

**If missing:**
- .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- Node.js: https://nodejs.org/ (download LTS version)
- Angular CLI: `npm install -g @angular/cli@18`

---

### Step 3: Start Migration with AI

Now you're ready to execute the migration!

**Option A: Using This Folder in New Claude Session**

1. Open a new Claude Code session
2. Navigate to this folder: `cd ~/Desktop/migration`
3. Paste this prompt:

```
Migration project: Candidate Live Data page from ASP.NET 4.8 to Angular 18 + .NET 8.

Working directory: ~/Desktop/migration/

Files available:
- MIGRATION_CONTEXT.md = complete phase-by-phase instructions
- reference-copy3/ = original ASP.NET 4.8 source code
- database/ = connection string (already configured) & SQL scripts (already executed)

Database: CandidatePlatformDB is ready with tables, stored procedures, and dummy data.

Task: Read MIGRATION_CONTEXT.md and execute the migration starting with Phase 1 - Analysis.

Important: Use Sonnet 4.5 model for all code-related tasks.

Begin Phase 1 now.
```

**Option B: Manual Step-by-Step**

If you prefer to guide the AI through each phase manually:

1. Start new Claude session
2. Provide MIGRATION_CONTEXT.md content
3. Say: "Begin Phase 1 - Analysis"
4. After Phase 1 completes, say: "Begin Phase 2 - Backend Implementation"
5. Continue through Phase 3 (Frontend), Phase 4 (Integration), Phase 5 (Testing)

---

## 📋 What Happens Next

The AI will execute 5 phases:

### Phase 1: Analysis (5-10 minutes)
- Reads all critical files from reference-copy3/
- Documents authentication flow
- Documents Live Data implementation
- Documents filter parameters and data structures
- **Output:** Complete understanding of existing system

### Phase 2: Backend Implementation (30-45 minutes)
- Creates .NET 8 solution with Clean Architecture
- Implements JWT authentication
- Creates API endpoints for Live Data
- Configures Entity Framework with your database
- Sets up stored procedure execution
- **Output:** Working .NET 8 Web API

### Phase 3: Frontend Implementation (45-60 minutes)
- Creates Angular 18 app
- Implements login page
- Implements Live Data page with all filters
- Sets up JWT interceptor and guards
- Matches original UI design
- **Output:** Working Angular 18 app

### Phase 4: Integration Testing (15-20 minutes)
- Connects frontend to backend
- Tests all filters
- Tests pagination and sorting
- Tests authentication flow
- **Output:** End-to-end working application

### Phase 5: Verification (10-15 minutes)
- Verifies all success criteria
- Documents any issues
- Provides deployment notes
- **Output:** Production-ready migration

**Total Time:** 2-3 hours (mostly automated by AI)

---

## 🎓 What You'll Get

After successful migration:

```
~/Desktop/migration/
├── CandidatePlatform/              ← NEW: Migrated application
│   ├── backend/
│   │   ├── CandidatePlatform.sln
│   │   ├── CandidatePlatform.API/          (Web API with JWT)
│   │   ├── CandidatePlatform.Core/         (DTOs, Entities, Interfaces)
│   │   └── CandidatePlatform.Infrastructure/ (EF Core, Repositories)
│   └── frontend/
│       └── candidate-portal/               (Angular 18 app)
│           ├── src/app/
│           │   ├── features/
│           │   │   ├── auth/
│           │   │   │   └── login/
│           │   │   └── candidates/
│           │   │       └── live-data/
│           │   ├── core/
│           │   │   ├── guards/
│           │   │   ├── interceptors/
│           │   │   └── services/
│           │   └── shared/
│           └── ...
├── reference-copy3/                ← Original code (unchanged)
└── database/                       ← Database scripts (unchanged)
```

---

## 🏃 Running the Application

### Backend (.NET 8 API)
```bash
cd ~/Desktop/migration/CandidatePlatform/backend
dotnet run --project CandidatePlatform.API

# API runs at: https://localhost:7001
# Swagger UI: https://localhost:7001/swagger
```

### Frontend (Angular 18)
```bash
cd ~/Desktop/migration/CandidatePlatform/frontend/candidate-portal
ng serve

# App runs at: http://localhost:4200
```

### Login
- Open: http://localhost:4200
- Email: test@example.com
- Password: Test@123

---

## ✨ Features Included

✅ **Authentication:**
- JWT token-based (no sessions)
- BCrypt password hashing
- Token stored in localStorage
- Auto-logout on 401

✅ **Live Data Page:**
- Last 90 days default filter
- Filter panel (toggleable)
- Test selection dropdown (lazy-loaded)
- Date range filter (7/30/90 days or custom)
- Test status filter
- Candidate status filter
- Time flag filter (Early/Late finishers) - conditional
- Department & Job Role filters - conditional for AccountType=2
- Search by candidate name/email (debounced 300ms)
- Data table with all columns
- Performance category badges (colored)
- Violation flags (window, image proctoring)
- Pagination (50 records/page)
- Column sorting (toggle asc/desc)
- Responsive design

✅ **Technical:**
- Clean Architecture (separation of concerns)
- Repository pattern
- Entity Framework Core
- Stored procedure execution (no DB schema changes!)
- CORS configured
- API documentation (Swagger)
- TypeScript strict mode
- Standalone Angular components (modern Angular)

---

## 🔍 Testing Checklist

After migration completes, test these:

**Authentication:**
- [ ] Login with test@example.com / Test@123 works
- [ ] JWT token stored in localStorage
- [ ] Redirect to /candidates/live-data after login
- [ ] Access /candidates/live-data without login redirects to /login
- [ ] Logout clears token and redirects to login

**Live Data Filters:**
- [ ] Page loads with 90-day default
- [ ] Test dropdown loads (lazy)
- [ ] Date range filters work (7/30/90/custom)
- [ ] Test status filter works
- [ ] Candidate status filter works
- [ ] TimeFlag filter appears only when specific test selected
- [ ] Department/JobRole filters appear only for admin@example.com (AccountType=2)
- [ ] Search works (by name/email)
- [ ] Apply button updates table
- [ ] Clear button resets filters

**Data Table:**
- [ ] All columns display correctly
- [ ] Performance category badges show correct colors
- [ ] Flags display (violations, proctoring)
- [ ] Pagination works (Next/Previous)
- [ ] "X-Y of Z" display correct
- [ ] Column sorting works (click headers)
- [ ] Sorting maintains filter state

**UI/UX:**
- [ ] Filter panel toggles show/hide
- [ ] Table width adjusts (76% → 100%)
- [ ] Colors match original design
- [ ] Responsive on mobile

---

## 🆘 Troubleshooting

### Common Issues

**Issue:** "Connection string error"
- Check `database/connection-string.txt` is correct
- Verify SQL Server is running
- Test connection in SSMS first

**Issue:** "Stored procedure not found"
- Re-run database scripts in order
- Verify all 5 scripts executed successfully
- Check database name matches (CandidatePlatformDB)

**Issue:** "Login fails"
- Verify dummy user exists: `SELECT * FROM UserMaster WHERE Email = 'test@example.com'`
- Check PasswordHash is BCrypt (starts with `$2a$12$`)
- Verify backend logs for error details

**Issue:** "CORS error in browser"
- Check backend has CORS policy for http://localhost:4200
- Verify `app.UseCors("AllowAngular")` in Program.cs
- Restart backend after CORS changes

**Issue:** "No data in table"
- Check filters applied correctly
- Try "Clear" button to reset to defaults
- Verify dummy data seeded: `SELECT COUNT(*) FROM CandidateTest`
- Check date range (default is last 90 days)

---

## 📚 Additional Resources

- **MIGRATION_CONTEXT.md** - Full detailed instructions for AI
- **database/README_DATABASE_SETUP.md** - Database setup guide
- **README.md** - Project overview
- **reference-copy3/** - Original implementation (for reference)

---

## 🎉 Ready to Start?

1. ✅ Database setup complete?
2. ✅ Prerequisites installed?
3. ✅ Connection string updated?

**Then you're ready!** Start a new Claude session and paste the prompt from Step 3 above.

---

**Good luck with your migration!** 🚀

If you encounter any issues, refer to the troubleshooting section or check the reference files for guidance.
