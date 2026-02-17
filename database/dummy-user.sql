-- ============================================
-- Dummy User Creation Script
-- For Candidate Live Data Migration Testing
-- ============================================

-- This script creates a test user for JWT authentication
-- Email: test@example.com
-- Password: Test@123

-- ============================================
-- IMPORTANT: Generate BCrypt Hash First
-- ============================================
-- Go to: https://bcrypt-generator.com/
-- Input: Test@123
-- Rounds: 12
-- Copy the generated hash (starts with $2a$12$ or $2b$12$)
-- Replace 'PASTE_BCRYPT_HASH_HERE' below with the actual hash

-- ============================================
-- Step 1: Create Dummy User
-- ============================================

INSERT INTO UserMaster (
    UserId,
    CustomerId,
    Email,
    PasswordHash,
    RoleId,
    FirstName,
    LastName,
    Status,
    CreatedOn,
    Verified,
    TimeZoneId
)
VALUES (
    999999,                                     -- UserId (dummy ID)
    999999,                                     -- CustomerId (dummy ID)
    'test@example.com',                         -- Email
    'PASTE_BCRYPT_HASH_HERE',                   -- PasswordHash (REPLACE THIS!)
    1,                                          -- RoleId (1 = Admin or standard role)
    'Test',                                     -- FirstName
    'User',                                     -- LastName
    1,                                          -- Status (1 = Active)
    GETUTCDATE(),                               -- CreatedOn
    1,                                          -- Verified (1 = Email verified)
    1                                           -- TimeZoneId (default timezone)
);

-- ============================================
-- Step 2: (Optional) Create Sample Test Data
-- ============================================

-- Create a dummy test
INSERT INTO CustTest (
    TestId,
    CustomerId,
    UserID,
    TestName,
    Duration,
    PublishStatus,
    Status,
    CreatedOn,
    ModifiedOn,
    CutOff,
    AvgTestTime
)
VALUES (
    999999,                                     -- TestId
    999999,                                     -- CustomerId
    999999,                                     -- UserID
    'Sample Assessment Test',                   -- TestName
    60,                                         -- Duration (minutes)
    'Published',                                -- PublishStatus
    1,                                          -- Status (1 = Active)
    GETUTCDATE(),                               -- CreatedOn
    GETUTCDATE(),                               -- ModifiedOn
    50,                                         -- CutOff (passing percentage)
    45                                          -- AvgTestTime (average completion time in minutes)
);

-- Create a dummy test invitation
INSERT INTO TestInvitaion (
    TestInvitationID,
    CandidateEmail,
    TestID,
    SentOn,
    FullName,
    StatusId
)
VALUES (
    999999,                                     -- TestInvitationID
    'candidate@example.com',                    -- CandidateEmail
    999999,                                     -- TestID
    GETUTCDATE(),                               -- SentOn
    'John Doe',                                 -- FullName
    1                                           -- StatusId
);

-- Create a dummy candidate test result
INSERT INTO CandidateTest (
    CandidateTestID,
    TestInvitationID,
    CustomerId,
    UserID,
    AttemptedOn,
    CompletedOn,
    CandidateTestResult,
    TestStatus,
    TotalScore,
    ActualScore,
    IsRead,
    WindowViolation,
    TimeViolation,
    TestDuration,
    TotalTime
)
VALUES (
    999999,                                     -- CandidateTestID
    999999,                                     -- TestInvitationID
    999999,                                     -- CustomerId
    999999,                                     -- UserID
    DATEADD(day, -10, GETUTCDATE()),           -- AttemptedOn (10 days ago)
    DATEADD(day, -10, GETUTCDATE()),           -- CompletedOn
    75.50,                                      -- CandidateTestResult (score percentage)
    'Completed',                                -- TestStatus
    100.00,                                     -- TotalScore
    75.50,                                      -- ActualScore
    0,                                          -- IsRead (0 = unread)
    2,                                          -- WindowViolation (count)
    30,                                         -- TimeViolation (seconds)
    60,                                         -- TestDuration (minutes)
    45                                          -- TotalTime (actual time taken in minutes)
);

-- ============================================
-- Step 3: (Optional) Create Performance Categories
-- ============================================

INSERT INTO ReportPerformanceCategory (
    PerformanceCategoryId,
    TestId,
    PerformanceCategory,
    Color,
    MinPercentage,
    MaxPercentage,
    Status
)
VALUES
    (9999991, 999999, 'Excellent', '33D288', 90, 100, 1),
    (9999992, 999999, 'Good', '4382E0', 70, 89, 1),
    (9999993, 999999, 'Average', 'FFA500', 50, 69, 1),
    (9999994, 999999, 'Below Average', 'FF5E7E', 0, 49, 1);

-- ============================================
-- Verification Queries
-- ============================================

-- Verify user created
SELECT UserId, Email, FirstName, LastName, Status, PasswordHash
FROM UserMaster
WHERE UserId = 999999;

-- Verify test created
SELECT TestId, TestName, PublishStatus, Status
FROM CustTest
WHERE TestId = 999999;

-- Verify test invitation created
SELECT TestInvitationID, CandidateEmail, FullName
FROM TestInvitaion
WHERE TestInvitationID = 999999;

-- Verify candidate test result created
SELECT CandidateTestID, TestStatus, ActualScore, TotalScore
FROM CandidateTest
WHERE CandidateTestID = 999999;

-- ============================================
-- Cleanup Script (if needed)
-- ============================================

/*
-- Run this to remove dummy data:

DELETE FROM CandidateTest WHERE CandidateTestID = 999999;
DELETE FROM TestInvitaion WHERE TestInvitationID = 999999;
DELETE FROM ReportPerformanceCategory WHERE PerformanceCategoryId BETWEEN 9999991 AND 9999994;
DELETE FROM CustTest WHERE TestId = 999999;
DELETE FROM UserMaster WHERE UserId = 999999;
*/

-- ============================================
-- Notes
-- ============================================

-- 1. CRITICAL: Replace 'PASTE_BCRYPT_HASH_HERE' with actual BCrypt hash before running
--    Generate hash at: https://bcrypt-generator.com/ (use 12 rounds)
--    For password: Test@123
--    Example hash: $2a$12$KIXxNw6VY8JMqF9p0Hx0zOqY8xN3J7YvZ5dZ8nN1qW2eR3tY4uH5i

-- 2. Adjust table/column names if your schema is different

-- 3. Dummy IDs (999999) chosen to avoid conflicts with production data

-- 4. Sample data is minimal - add more test results for realistic testing

-- 5. If AccountType = 2 is needed for Department/JobRole testing, update UserMaster:
--    UPDATE UserMaster SET AccountType = 2 WHERE UserId = 999999;

-- 6. Ensure these stored procedures exist in your database:
--    - IMMVC_AuthenticateUser_PasswordHash (or IMMVC_AuthenticateUser)
--    - IMMVC_LiveData_Report
--    - Get_TestByUserId
--    - IMMVC_TimeFlagreturn
