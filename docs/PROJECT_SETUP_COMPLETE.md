# ✅ Project Setup Complete - Ready for Migration

## Files You Already Had

1. ✅ **COPY3/** - Original ASP.NET 4.8 MVC source code
2. ✅ **MIGRATION_EXECUTION.md** - Step-by-step commands (now becomes MIGRATION_GUIDE.md)

---

## Files Just Created

3. ✅ **MIGRATION_CONTEXT.md** - Complete enhanced prompt for AI execution
4. ✅ **README.md** - Quick start guide and project overview
5. ✅ **database/connection-string.txt** - Template for your MSSQL connection
6. ✅ **database/dummy-user.sql** - SQL script to create test user with sample data

---

## How to Setup Production Folder

### Step 1: Create Production Folder
```bash
cd ~/Desktop
mkdir CandidatePlatform_Production
cd CandidatePlatform_Production
```

### Step 2: Copy/Move Files
```bash
# Copy README
cp ~/Desktop/README.md .

# Copy migration context (enhanced prompt)
cp ~/Desktop/MIGRATION_CONTEXT.md .

# Copy migration guide (rename from MIGRATION_EXECUTION)
cp ~/Desktop/MIGRATION_EXECUTION.md ./MIGRATION_GUIDE.md

# Copy reference code
cp -r ~/Desktop/COPY3 ./reference-copy3

# Copy database folder
cp -r ~/Desktop/database .
```

### Step 3: Update Database Connection
```bash
# Edit the connection string file
nano database/connection-string.txt

# Replace placeholders with your actual:
# - Server name
# - Database name
# - Username
# - Password
```

### Step 4: Generate BCrypt Hash for Dummy User
1. Go to: https://bcrypt-generator.com/
2. Input: `Test@123`
3. Rounds: `12`
4. Copy the generated hash (starts with `$2a$12$...`)
5. Edit `database/dummy-user.sql`
6. Replace `PASTE_BCRYPT_HASH_HERE` with the actual hash

### Step 5: Create Dummy User in Database
```bash
# Connect to your SQL Server and run:
sqlcmd -S YOUR_SERVER -d YOUR_DATABASE -i database/dummy-user.sql

# OR use SQL Server Management Studio (SSMS):
# - Open database/dummy-user.sql
# - Replace the BCrypt hash placeholder
# - Execute the script
```

---

## Final Folder Structure

After setup, your production folder should look like:

```
~/Desktop/CandidatePlatform_Production/
├── README.md                       ✅ Quick start guide
├── MIGRATION_CONTEXT.md            ✅ Complete prompt for AI
├── MIGRATION_GUIDE.md              ✅ Step-by-step commands
├── reference-copy3/                ✅ Original ASP.NET 4.8 code
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── DAL/
│   ├── EDCL/
│   ├── StoredProcedures/
│   ├── Scripts/
│   ├── Styles/
│   └── ...
└── database/                       ✅ Database setup
    ├── connection-string.txt       ✅ Your MSSQL connection (EDIT THIS!)
    └── dummy-user.sql              ✅ Test user script (EDIT HASH!)
```

---

## Start Migration in New Claude Session

### Option A: Using Claude Code CLI

1. Open terminal
2. Navigate to production folder:
   ```bash
   cd ~/Desktop/CandidatePlatform_Production
   ```
3. Start Claude Code:
   ```bash
   claude
   ```
4. Paste this prompt:
   ```
   I have a migration project to execute. Please read MIGRATION_CONTEXT.md for complete details and begin Phase 1 - Analysis.

   Model preference: Use Sonnet 4.5 for all code-related tasks.
   ```

### Option B: Copy-Paste Context

1. Open `MIGRATION_CONTEXT.md`
2. Copy entire content
3. Start new Claude session
4. Paste the content
5. Add: "Begin Phase 1 - Analysis"

---

## Verification Checklist Before Starting

- [ ] `reference-copy3/` folder exists with all source code
- [ ] `database/connection-string.txt` updated with real credentials
- [ ] `database/dummy-user.sql` has BCrypt hash (not placeholder)
- [ ] Dummy user created in database (run SQL script)
- [ ] .NET 8 SDK installed (`dotnet --version`)
- [ ] Node.js 18+ installed (`node --version`)
- [ ] Angular CLI 18 installed (`ng version`)
- [ ] SQL Server accessible with connection string
- [ ] Stored procedures exist: IMMVC_LiveData_Report, IMMVC_AuthenticateUser_PasswordHash

---

## Expected Outcome

After AI executes the migration, you'll have:

```
~/Desktop/CandidatePlatform_Production/
├── README.md
├── MIGRATION_CONTEXT.md
├── MIGRATION_GUIDE.md
├── reference-copy3/
├── database/
└── CandidatePlatform/              ← NEW: Migrated application
    ├── backend/
    │   ├── CandidatePlatform.API/
    │   ├── CandidatePlatform.Core/
    │   ├── CandidatePlatform.Infrastructure/
    │   └── CandidatePlatform.sln
    └── frontend/
        └── candidate-portal/       ← Angular 18 app
```

**Run the app:**
- Backend: `cd CandidatePlatform/backend && dotnet run --project CandidatePlatform.API`
- Frontend: `cd CandidatePlatform/frontend/candidate-portal && ng serve`
- Login at: http://localhost:4200 with test@example.com / Test@123

---

## Troubleshooting

**Issue: Claude can't find files**
- Ensure you're in `CandidatePlatform_Production/` folder when starting session
- Verify `reference-copy3/` folder exists

**Issue: Connection string error**
- Verify format in `database/connection-string.txt`
- Test connection manually with SQL Server Management Studio

**Issue: BCrypt hash error**
- Don't use plain text password in database
- Generate proper BCrypt hash at https://bcrypt-generator.com/
- Use 12 rounds for security

**Issue: Stored procedures missing**
- Verify your database has the assessment platform schema
- Check if SPs exist: `SELECT * FROM sys.procedures WHERE name LIKE 'IMMVC%'`
- You may need access to production database or a copy

---

## Next Steps After Successful Migration

1. Test all features (login, filters, pagination, sorting, search)
2. Deploy to development/staging environment
3. Plan additional features (Excel export, report viewing, etc.)
4. Security hardening for production

---

## Summary

**Everything is now ready!** You have:
✅ All reference files organized
✅ Complete migration instructions for AI
✅ Database setup scripts
✅ Quick start documentation

**To begin migration:**
1. Setup production folder (follow Step 1-5 above)
2. Update database connection
3. Create dummy user
4. Start new Claude session with MIGRATION_CONTEXT.md

**The AI will execute the complete migration autonomously using Sonnet 4.5!**
