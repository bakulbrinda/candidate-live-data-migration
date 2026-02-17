# Database Setup Guide

## Complete Database Creation from Scratch

This guide will help you create a **complete working database** with all tables, stored procedures, and dummy data for the Candidate Live Data migration.

---

## Files in This Folder

1. **01_create_tables.sql** - Creates all database tables
2. **02_sp_LiveData_Report.sql** - Main stored procedure for Live Data
3. **03_sp_AuthenticateUser.sql** - Authentication stored procedure
4. **04_sp_TimeFlagreturn.sql** - Time flag calculation stored procedure
5. **05_seed_dummy_data.sql** - Seeds users, tests, and 50 candidate results
6. **connection-string.txt** - Your database connection string template
7. **dummy-user.sql** - (LEGACY - not needed, use 05_seed_dummy_data.sql instead)

---

## Setup Steps

### Step 1: Update Connection String

Edit `connection-string.txt` with your SQL Server details:

```
Server=YOUR_SERVER;Database=CandidatePlatformDB;User ID=YOUR_USER;Password=YOUR_PWD;TrustServerCertificate=true;
```

**Examples:**
- Local with Windows Auth: `Server=localhost;Database=CandidatePlatformDB;Integrated Security=true;TrustServerCertificate=true;`
- Local with SQL Auth: `Server=localhost;Database=CandidatePlatformDB;User ID=sa;Password=YourPassword123;TrustServerCertificate=true;`

### Step 2: Run SQL Scripts in Order

**Option A: Using SQL Server Management Studio (SSMS)**

1. Open SSMS and connect to your SQL Server
2. Execute scripts in this order:
   ```
   File → Open → 01_create_tables.sql
   Execute (F5)

   File → Open → 02_sp_LiveData_Report.sql
   Execute (F5)

   File → Open → 03_sp_AuthenticateUser.sql
   Execute (F5)

   File → Open → 04_sp_TimeFlagreturn.sql
   Execute (F5)

   File → Open → 05_seed_dummy_data.sql
   Execute (F5)
   ```

**Option B: Using sqlcmd (Command Line)**

```bash
# Navigate to database folder
cd ~/Desktop/migration/database

# Run scripts in order
sqlcmd -S YOUR_SERVER -d master -i 01_create_tables.sql
sqlcmd -S YOUR_SERVER -d CandidatePlatformDB -i 02_sp_LiveData_Report.sql
sqlcmd -S YOUR_SERVER -d CandidatePlatformDB -i 03_sp_AuthenticateUser.sql
sqlcmd -S YOUR_SERVER -d CandidatePlatformDB -i 04_sp_TimeFlagreturn.sql
sqlcmd -S YOUR_SERVER -d CandidatePlatformDB -i 05_seed_dummy_data.sql
```

**Note:** If using Windows Authentication, add `-E` flag. If using SQL Auth, add `-U username -P password`.

---

## What Gets Created

### Database
- **Name:** CandidatePlatformDB
- **Tables:** 9 tables (UserMaster, CustTest, TestInvitaion, CandidateTest, etc.)
- **Stored Procedures:** 3 procedures (LiveData_Report, AuthenticateUser, TimeFlagreturn)

### Dummy Data
- **Users:** 3 test users (with BCrypt hashed passwords for JWT)
- **Tests:** 5 published tests
- **Candidate Results:** 50 test results (distributed across last 90 days)
- **Performance Categories:** 4 categories per test (Excellent, Good, Average, Below Average)
- **Candidate Statuses:** 5 statuses (Selected, Rejected, On Hold, etc.)
- **Departments:** 4 departments (for AccountType=2 testing)
- **Job Roles:** 5 job roles linked to departments

---

## Login Credentials

All passwords are: **Test@123** (BCrypt hashed)

| Email | Account Type | Purpose |
|-------|--------------|---------|
| test@example.com | 1 (Regular) | Standard user - test basic filters |
| admin@example.com | 2 (Talent Admin) | Admin user - test Department/JobRole filters |
| user@example.com | 1 (Regular) | Additional regular user |

---

## Verification

After running all scripts, verify the setup:

```sql
USE CandidatePlatformDB;

-- Check tables
SELECT name FROM sys.tables ORDER BY name;

-- Check stored procedures
SELECT name FROM sys.procedures WHERE name LIKE 'IMMVC%' ORDER BY name;

-- Check users
SELECT UserId, Email, FirstName, LastName, AccountType FROM UserMaster;

-- Check tests
SELECT TestId, TestName, Duration FROM CustTest;

-- Check candidate results (should be ~50)
SELECT COUNT(*) AS TotalResults FROM CandidateTest;

-- Check results in last 90 days
SELECT COUNT(*) AS ResultsLast90Days
FROM CandidateTest
WHERE CompletedOn >= DATEADD(day, -90, GETUTCDATE());
```

Expected output:
- 9 tables
- 3 stored procedures
- 3 users
- 5 tests
- 50 candidate results (all within last 90 days)

---

## Troubleshooting

### Issue: "Database already exists"
**Solution:** Drop and recreate:
```sql
USE master;
DROP DATABASE IF EXISTS CandidatePlatformDB;
-- Then re-run 01_create_tables.sql
```

### Issue: "Cannot insert explicit value for identity column"
**Solution:** Already handled in scripts with `SET IDENTITY_INSERT` statements. If still occurring, check if table was created correctly.

### Issue: "Stored procedure has references to missing tables"
**Solution:** The SP references some tables that may not exist (TestInvitationSettings, Upskilling_EmployeeMaster, etc.). You have two options:
1. Create simplified versions of missing tables (recommended for testing)
2. Modify the SP to remove those JOINs (may affect some features)

### Issue: "BCrypt hash verification fails"
**Solution:** The hash in 05_seed_dummy_data.sql is pre-generated for "Test@123". It should work out of the box. If you need to change the password, generate a new BCrypt hash at https://bcrypt-generator.com/ (use 12 rounds).

---

## Next Steps

After successful database setup:

1. ✅ Update `connection-string.txt` with actual connection details
2. ✅ Copy connection string to .NET 8 API `appsettings.json` when you create the backend
3. ✅ Test login with: test@example.com / Test@123
4. ✅ Proceed with migration (backend + frontend creation)

---

## Database Schema Notes

### Key Relationships
- **UserMaster** → creates → **CustTest** (via UserID)
- **CustTest** → has many → **TestInvitaion** (via TestID)
- **TestInvitaion** → has one → **CandidateTest** (via TestInvitationID)
- **CandidateTest** → belongs to → **CandidateStatusMaster** (via CandidateStatusId)
- **CustTest** → has many → **ReportPerformanceCategory** (via TestId)

### Important Columns
- **UserMaster.PasswordHash** - BCrypt hash (NOT plain text!)
- **UserMaster.AccountType** - 1=Regular, 2=TalentAdmin (shows Dept/JobRole filters)
- **CandidateTest.TestStatus** - Completed/Test Left/Terminated/Suspended
- **CandidateTest.ImageProctoringColorFlag** - Green/Yellow/Red
- **CustTest.AvgTestTime** - Used for TimeFlag calculations (early/late finishers)

---

## Support

If you encounter issues:
1. Check SQL error messages for specific issues
2. Verify SQL Server version (2016+  recommended)
3. Ensure you have CREATE DATABASE permissions
4. Check connection string format matches your SQL Server setup

---

**You're now ready to start the migration!** 🚀
