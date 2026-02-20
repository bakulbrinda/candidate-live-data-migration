# ✅ Pre-Migration Checklist

Complete this checklist before starting the migration to ensure smooth execution.

---

## 1. Database Setup

### 1.1 SQL Server Access
- [ ] SQL Server is installed and running
- [ ] You have CREATE DATABASE permissions
- [ ] You can connect using SSMS or sqlcmd

### 1.2 Execute Database Scripts
Navigate to `database/` folder and execute in order:

- [ ] **01_create_tables.sql** - Database + 9 tables created
- [ ] **02_sp_LiveData_Report.sql** - Stored procedure created
- [ ] **03_sp_AuthenticateUser.sql** - Auth SP created
- [ ] **04_sp_TimeFlagreturn.sql** - TimeFlag SP created
- [ ] **05_seed_dummy_data.sql** - Users + test data seeded

### 1.3 Verify Database
Run these queries to verify:

```sql
USE CandidatePlatformDB;

-- Should return 9 tables
SELECT COUNT(*) FROM sys.tables;

-- Should return 3 stored procedures
SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'IMMVC%';

-- Should return 3 users
SELECT COUNT(*) FROM UserMaster WHERE UserId IN (999999, 999998, 999997);

-- Should return 50 candidate results
SELECT COUNT(*) FROM CandidateTest WHERE CandidateTestID BETWEEN 999950 AND 999999;
```

**Expected Results:**
- 9 tables ✅
- 3 stored procedures ✅
- 3 users ✅
- 50 candidate results ✅

### 1.4 Update Connection String
- [ ] Edit `database/connection-string.txt`
- [ ] Replace placeholders with actual values:
  - YOUR_SERVER → e.g., `localhost` or `192.168.1.100`
  - YOUR_DATABASE → `CandidatePlatformDB`
  - YOUR_USERNAME → e.g., `sa` (or use Integrated Security)
  - YOUR_PASSWORD → your actual password

**Example:**
```
Server=localhost;Database=CandidatePlatformDB;User ID=sa;Password=MyPass123;TrustServerCertificate=true;
```

### 1.5 Test Connection
- [ ] Test connection string works (try connecting in SSMS)

---

## 2. Development Tools

### 2.1 .NET 8 SDK
```bash
dotnet --version
```
- [ ] Version shows 8.0.x or higher
- [ ] If not installed: Download from https://dotnet.microsoft.com/download/dotnet/8.0

### 2.2 Node.js
```bash
node --version
```
- [ ] Version shows v18.x.x or higher (v20+ also works)
- [ ] If not installed: Download LTS from https://nodejs.org/

### 2.3 npm
```bash
npm --version
```
- [ ] Version shows 9.x.x or higher
- [ ] Comes with Node.js installation

### 2.4 Angular CLI
```bash
ng version
```
- [ ] Angular CLI version 18.x.x
- [ ] If not installed: Run `npm install -g @angular/cli@18`

---

## 3. Project Files

### 3.1 Essential Files Present
Navigate to `~/Desktop/migration/` and verify:

- [ ] **MIGRATION_CONTEXT.md** - AI execution instructions
- [ ] **START_HERE.md** - Setup guide
- [ ] **README.md** - Project overview
- [ ] **database/** folder exists
- [ ] **reference-copy3/** folder exists (original ASP.NET 4.8 code)

### 3.2 Database Folder Contents
Check `database/` folder:

- [ ] 01_create_tables.sql
- [ ] 02_sp_LiveData_Report.sql
- [ ] 03_sp_AuthenticateUser.sql
- [ ] 04_sp_TimeFlagreturn.sql
- [ ] 05_seed_dummy_data.sql
- [ ] connection-string.txt (updated with your connection)
- [ ] README_DATABASE_SETUP.md

### 3.3 Reference Code
Check `reference-copy3/` folder contains:

- [ ] Controllers/
- [ ] Models/
- [ ] Views/
- [ ] DAL/
- [ ] EDCL/
- [ ] StoredProcedures/
- [ ] Scripts/
- [ ] Styles/

---

## 4. Understanding the Project

### 4.1 Read Key Documents
- [ ] Read **START_HERE.md** - Quick overview
- [ ] Skim **MIGRATION_CONTEXT.md** - Understand what AI will do
- [ ] Skim **database/README_DATABASE_SETUP.md** - Database details

### 4.2 Know the Test Credentials
**Login Details:**
- Email: `test@example.com`
- Password: `Test@123`
- AccountType: 1 (Regular user)

**Admin User (for Department/JobRole testing):**
- Email: `admin@example.com`
- Password: `Test@123`
- AccountType: 2 (Talent Admin)

### 4.3 Understand the Goal
- [ ] Migrate Live Data page from ASP.NET 4.8 → Angular 18 + .NET 8
- [ ] Implement JWT authentication (not session-based)
- [ ] Reuse existing database + stored procedures (no schema changes)
- [ ] Match original UI design exactly

---

## 5. Environment Check

### 5.1 Disk Space
- [ ] At least 2GB free disk space
  - .NET project: ~200MB
  - Angular project: ~500MB
  - node_modules: ~500MB
  - Build outputs: ~300MB

### 5.2 Network Access
- [ ] Can access npm registry (for package downloads)
- [ ] Can access NuGet.org (for .NET packages)

### 5.3 Ports Available
- [ ] Port 4200 available (Angular dev server)
- [ ] Port 7001 available (API HTTPS)
- [ ] Port 5000 available (API HTTP - optional)

Check with:
```bash
# macOS/Linux
lsof -i :4200
lsof -i :7001

# Windows
netstat -ano | findstr :4200
netstat -ano | findstr :7001
```

If ports are in use, you can change them later in Angular/API configs.

---

## 6. Ready to Start?

### Final Verification

All items checked above? Great! You're ready to start.

### What Happens Next

1. **Open new Claude Code session**
2. **Navigate to migration folder:** `cd ~/Desktop/migration`
3. **Paste the startup prompt** (from START_HERE.md Step 3)
4. **AI executes 5 phases:**
   - Phase 1: Analysis (reads all reference code)
   - Phase 2: Backend (.NET 8 API creation)
   - Phase 3: Frontend (Angular 18 app creation)
   - Phase 4: Integration (connect frontend + backend)
   - Phase 5: Testing (verify everything works)

### Time Estimate
- **Total:** 2-3 hours
- **Your involvement:** Minimal (mostly reviewing AI's work)
- **AI does:** 95% of the coding

---

## 7. Troubleshooting Before You Start

### If Database Scripts Failed

**Error: "Object already exists"**
- Drop database and retry: `DROP DATABASE CandidatePlatformDB;`
- Re-run scripts in order

**Error: "Cannot insert explicit value for identity"**
- Scripts already handle this with `SET IDENTITY_INSERT`
- If still failing, check if table was created correctly

**Error: "Invalid object name"**
- Run scripts in exact order (01 → 05)
- Don't skip any scripts

### If Prerequisites Missing

**Can't install .NET 8?**
- Check OS compatibility (macOS 10.15+, Windows 10+, modern Linux)
- Use official installer (don't use package managers like Homebrew for .NET)

**Can't install Node.js?**
- Download LTS version (not Current)
- Restart terminal after installation

**Can't install Angular CLI?**
- Check npm works first: `npm --version`
- If npm fails, reinstall Node.js
- Clear npm cache: `npm cache clean --force`

### If Connection String Issues

**Can't connect to SQL Server?**
- Verify SQL Server service is running
- Check firewall allows SQL Server port (1433)
- Try Windows Authentication first (Integrated Security=true)
- If using SQL Auth, enable it in SQL Server Configuration

---

## 8. After Checklist Complete

Once all items are checked:

1. ✅ **You're ready!**
2. 📖 Open **START_HERE.md**
3. 🚀 Follow Step 3 instructions
4. 🤖 Let AI handle the migration

---

**Good luck!** If you encounter issues during migration, refer to:
- **START_HERE.md** - Troubleshooting section
- **MIGRATION_CONTEXT.md** - Detailed phase instructions
- **database/README_DATABASE_SETUP.md** - Database help

---

## Quick Reference

**Startup Prompt:**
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

**Login Credentials:**
- Email: test@example.com
- Password: Test@123

**Database:** CandidatePlatformDB

**Expected Output:**
- Backend: ~/Desktop/migration/CandidatePlatform/backend/
- Frontend: ~/Desktop/migration/CandidatePlatform/frontend/candidate-portal/
