-- ============================================
-- SEED DUMMY DATA
-- Complete test data for Candidate Live Data migration
-- ============================================

USE CandidatePlatformDB;
GO

-- ============================================
-- STEP 1: Create Test Users
-- ============================================

-- BCrypt hash for password: Test@123
-- Generated using bcrypt with cost 12
-- You can verify at: https://bcrypt-generator.com/
DECLARE @BcryptHash NVARCHAR(256) = '$2a$12$/bDcx/qJJwx89lxJOkFHi.QTqEpxgB7hWf6WatObCDCeaRJz8Bch.';

SET IDENTITY_INSERT UserMaster ON;

-- User 1: Admin/Owner user (can create tests)
INSERT INTO UserMaster (
    UserId, CustomerId, Email, PasswordHash, RoleId, FirstName, LastName,
    Status, CreatedOn, Verified, TimeZoneId, AccountType
)
VALUES (
    999999, 999999, 'test@example.com', @BcryptHash, 1, 'Test', 'User',
    1, GETUTCDATE(), 1, 1, 1
);

-- User 2: Talent Admin user (AccountType=2, can see Department/JobRole filters)
INSERT INTO UserMaster (
    UserId, CustomerId, Email, PasswordHash, RoleId, FirstName, LastName,
    Status, CreatedOn, Verified, TimeZoneId, AccountType
)
VALUES (
    999998, 999999, 'admin@example.com', @BcryptHash, 1, 'Admin', 'User',
    1, GETUTCDATE(), 1, 1, 2
);

-- User 3: Regular user
INSERT INTO UserMaster (
    UserId, CustomerId, Email, PasswordHash, RoleId, FirstName, LastName,
    Status, CreatedOn, Verified, TimeZoneId, AccountType
)
VALUES (
    999997, 999999, 'user@example.com', @BcryptHash, 2, 'Regular', 'User',
    1, GETUTCDATE(), 1, 1, 1
);

SET IDENTITY_INSERT UserMaster OFF;

PRINT 'Users created successfully';
GO

-- ============================================
-- STEP 2: Create Candidate Statuses
-- ============================================

SET IDENTITY_INSERT CandidateStatusMaster ON;

INSERT INTO CandidateStatusMaster (CandidateStatusId, CustomerId, CandidateStatus, Status)
VALUES
    (1, 999999, 'Selected', 1),
    (2, 999999, 'Rejected', 1),
    (3, 999999, 'On Hold', 1),
    (4, 999999, 'Under Review', 1),
    (5, 999999, 'Interview Scheduled', 1);

SET IDENTITY_INSERT CandidateStatusMaster OFF;

PRINT 'Candidate statuses created successfully';
GO

-- ============================================
-- STEP 3: Create Departments & Job Roles (for Talent Admin)
-- ============================================

SET IDENTITY_INSERT Department ON;

INSERT INTO Department (DepartmentId, DepartmentName, CustomerId, Status)
VALUES
    (1, 'Engineering', 999999, 1),
    (2, 'Sales', 999999, 1),
    (3, 'Marketing', 999999, 1),
    (4, 'Human Resources', 999999, 1);

SET IDENTITY_INSERT Department OFF;

SET IDENTITY_INSERT JobRole ON;

INSERT INTO JobRole (JobRoleId, JobRoleName, DepartmentId, CustomerId, Status)
VALUES
    (1, 'Software Engineer', 1, 999999, 1),
    (2, 'Senior Software Engineer', 1, 999999, 1),
    (3, 'Sales Executive', 2, 999999, 1),
    (4, 'Marketing Manager', 3, 999999, 1),
    (5, 'HR Specialist', 4, 999999, 1);

SET IDENTITY_INSERT JobRole OFF;

PRINT 'Departments and Job Roles created successfully';
GO

-- ============================================
-- STEP 4: Create Tests
-- ============================================

SET IDENTITY_INSERT CustTest ON;

INSERT INTO CustTest (
    TestId, CustomerId, UserID, TestName, Duration, PublishStatus, Status,
    CreatedOn, ModifiedOn, CutOff, AvgTestTime, TestTypeId, NoOfQues
)
VALUES
    (999999, 999999, 999999, 'JavaScript Fundamentals', 60, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 60, 45, 1, 20),
    (999998, 999999, 999999, 'React Advanced Concepts', 90, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 70, 60, 1, 25),
    (999997, 999999, 999999, 'SQL Database Design', 45, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 50, 35, 1, 15),
    (999996, 999999, 999999, 'System Design', 120, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 75, 90, 1, 10),
    (999995, 999999, 999999, 'Python Programming', 75, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 65, 55, 1, 18);

SET IDENTITY_INSERT CustTest OFF;

PRINT 'Tests created successfully';
GO

-- ============================================
-- STEP 5: Create Test Access (ownership)
-- ============================================

SET IDENTITY_INSERT TestAccess ON;

INSERT INTO TestAccess (TestAccessId, TestId, CustomerId, UserId, Owner, Status, CreatedOn)
VALUES
    (999999, 999999, 999999, 999999, 1, 1, GETUTCDATE()),
    (999998, 999998, 999999, 999999, 1, 1, GETUTCDATE()),
    (999997, 999997, 999999, 999999, 1, 1, GETUTCDATE()),
    (999996, 999996, 999999, 999999, 1, 1, GETUTCDATE()),
    (999995, 999995, 999999, 999999, 1, 1, GETUTCDATE());

SET IDENTITY_INSERT TestAccess OFF;

PRINT 'Test access created successfully';
GO

-- ============================================
-- STEP 6: Create Performance Categories
-- ============================================

SET IDENTITY_INSERT ReportPerformanceCategory ON;

-- Categories for all tests
DECLARE @TestIds TABLE (TestId BIGINT);
INSERT INTO @TestIds VALUES (999999), (999998), (999997), (999996), (999995);

DECLARE @CurrentTestId BIGINT;
DECLARE @Counter BIGINT = 9999990;

DECLARE test_cursor CURSOR FOR SELECT TestId FROM @TestIds;
OPEN test_cursor;
FETCH NEXT FROM test_cursor INTO @CurrentTestId;

WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO ReportPerformanceCategory (
        PerformanceCategoryId, TestId, PerformanceCategory, Color, MinPercentage, MaxPercentage, Status
    )
    VALUES
        (@Counter + 1, @CurrentTestId, 'Excellent', '33D288', 90, 100, 1),
        (@Counter + 2, @CurrentTestId, 'Good', '4382E0', 70, 89, 1),
        (@Counter + 3, @CurrentTestId, 'Average', 'FFA500', 50, 69, 1),
        (@Counter + 4, @CurrentTestId, 'Below Average', 'FF5E7E', 0, 49, 1);

    SET @Counter = @Counter + 10;
    FETCH NEXT FROM test_cursor INTO @CurrentTestId;
END

CLOSE test_cursor;
DEALLOCATE test_cursor;

SET IDENTITY_INSERT ReportPerformanceCategory OFF;

PRINT 'Performance categories created successfully';
GO

-- ============================================
-- STEP 7: Create Test Invitations & Candidate Results
-- ============================================

-- Use a temp table to store generated data, then bulk-insert
-- This avoids IDENTITY_INSERT conflicts (only one table at a time)

CREATE TABLE #SeedData (
    RowNum INT, InvitationId BIGINT, CandidateTestId BIGINT,
    Email NVARCHAR(256), FullName NVARCHAR(100), TestId BIGINT,
    DaysAgo INT, Score DECIMAL(5,2), TestStatus NVARCHAR(50), MFRTestStatus INT,
    TimeTaken INT, TestDuration INT, IsReattempt INT, EvalManually INT,
    IsRead INT, WV INT, TV INT, ProcImages INT, ViolatedImages INT,
    CandidateStatusId BIGINT NULL, ReportReviewStatus INT,
    ImageProcFlag INT, ImageProcColor NVARCHAR(20)
);

DECLARE @CandidateNames TABLE (RowId INT IDENTITY(1,1), FirstName NVARCHAR(50), LastName NVARCHAR(50));
INSERT INTO @CandidateNames VALUES
    ('John', 'Doe'), ('Jane', 'Smith'), ('Michael', 'Johnson'), ('Emily', 'Williams'),
    ('David', 'Brown'), ('Sarah', 'Davis'), ('James', 'Miller'), ('Jennifer', 'Wilson'),
    ('Robert', 'Moore'), ('Linda', 'Taylor'), ('William', 'Anderson'), ('Patricia', 'Thomas'),
    ('Richard', 'Jackson'), ('Barbara', 'White'), ('Thomas', 'Harris'), ('Elizabeth', 'Martin'),
    ('Charles', 'Thompson'), ('Susan', 'Garcia'), ('Christopher', 'Martinez'), ('Jessica', 'Robinson');

DECLARE @i INT = 1;
WHILE @i <= 50
BEGIN
    DECLARE @nameIdx INT = ((@i - 1) % 20) + 1;
    DECLARE @fn NVARCHAR(50), @ln NVARCHAR(50);
    SELECT @fn = FirstName, @ln = LastName FROM @CandidateNames WHERE RowId = @nameIdx;

    DECLARE @tid BIGINT = 999999 - ((@i - 1) % 5);
    DECLARE @da INT = ABS(CHECKSUM(NEWID())) % 90;
    DECLARE @sc DECIMAL(5,2) = 30 + (ABS(CHECKSUM(NEWID())) % 71);
    DECLARE @rnd INT = ABS(CHECKSUM(NEWID())) % 100;
    DECLARE @ts NVARCHAR(50) = CASE WHEN @rnd < 2 THEN 'Incomplete' WHEN @rnd < 4 THEN 'Terminated' ELSE 'Complete' END;
    DECLARE @mfr INT = CASE WHEN @ts = 'Complete' THEN 8 WHEN @ts = 'Terminated' THEN 8 WHEN @rnd < 2 THEN 8 ELSE 0 END;
    DECLARE @dur INT, @avg INT, @tt INT;
    SELECT @dur = Duration, @avg = ISNULL(AvgTestTime, Duration) FROM CustTest WHERE TestId = @tid;
    SET @tt = @avg * (85 + (ABS(CHECKSUM(NEWID())) % 31)) / 100;

    INSERT INTO #SeedData VALUES (
        @i, 999999 - @i + 1, 999999 - @i + 1,
        LOWER(@fn) + '.' + LOWER(@ln) + '@candidate.com',
        @fn + ' ' + @ln, @tid, @da, @sc, @ts, @mfr, @tt, @dur,
        CASE WHEN @i % 5 = 0 THEN 1 ELSE 0 END,
        CASE WHEN @i % 7 = 0 THEN 1 ELSE 0 END,
        CASE WHEN @i % 3 = 0 THEN 1 ELSE 0 END,
        ABS(CHECKSUM(NEWID())) % 5,
        (ABS(CHECKSUM(NEWID())) % 60) * 10,
        ABS(CHECKSUM(NEWID())) % 20,
        ABS(CHECKSUM(NEWID())) % 8,
        CASE WHEN @i % 4 = 0 THEN NULL ELSE ((ABS(CHECKSUM(NEWID())) % 5) + 1) END,
        CASE WHEN @i % 7 = 0 THEN 1 ELSE 0 END,
        ABS(CHECKSUM(NEWID())) % 10,
        CASE WHEN (ABS(CHECKSUM(NEWID())) % 10) < 3 THEN 'Red'
             WHEN (ABS(CHECKSUM(NEWID())) % 10) < 7 THEN 'Yellow'
             ELSE 'Green' END
    );
    SET @i = @i + 1;
END

-- Insert invitations (IDENTITY_INSERT one table at a time)
SET IDENTITY_INSERT TestInvitaion ON;

INSERT INTO TestInvitaion (TestInvitationID, CandidateEmail, TestID, SentOn, FullName, StatusId, IsReattemptAllowed, EvaluateReportManually)
SELECT InvitationId, Email, TestId, DATEADD(day, -(DaysAgo + 1), GETUTCDATE()), FullName, 1, IsReattempt, EvalManually
FROM #SeedData ORDER BY RowNum;

SET IDENTITY_INSERT TestInvitaion OFF;

-- Insert candidate test results
SET IDENTITY_INSERT CandidateTest ON;

INSERT INTO CandidateTest (
    CandidateTestID, TestInvitationID, CustomerId, UserID,
    AttemptedOn, CompletedOn, CandidateTestResult, TestStatus, MFRTestStatus,
    TotalScore, ActualScore, IsRead, WindowViolation, TimeViolation,
    TestDuration, TotalTime, ProctoringImages, ViolatedProctoringImages,
    CandidateStatusId, ReportReviewStatus, ImageProctoringFlag, ImageProctoringColorFlag
)
SELECT
    CandidateTestId, InvitationId, 999999, 999999,
    DATEADD(day, -DaysAgo, GETUTCDATE()),
    DATEADD(day, -DaysAgo, DATEADD(minute, TimeTaken, GETUTCDATE())),
    Score, TestStatus, MFRTestStatus,
    100.00, Score, IsRead, WV, TV,
    TestDuration, TimeTaken, ProcImages, ViolatedImages,
    CandidateStatusId, ReportReviewStatus, ImageProcFlag, ImageProcColor
FROM #SeedData ORDER BY RowNum;

SET IDENTITY_INSERT CandidateTest OFF;

DROP TABLE #SeedData;

PRINT 'Test invitations and candidate results created successfully';
GO

-- ============================================
-- VERIFICATION QUERIES
-- ============================================

PRINT '============================================';
PRINT 'DATABASE SEEDING COMPLETE!';
PRINT '============================================';
PRINT '';

PRINT 'Users created:';
SELECT UserId, Email, FirstName + ' ' + LastName AS Name, AccountType
FROM UserMaster
WHERE UserId IN (999999, 999998, 999997);

PRINT '';
PRINT 'Tests created:';
SELECT TestId, TestName, Duration, AvgTestTime
FROM CustTest
WHERE TestId BETWEEN 999995 AND 999999;

PRINT '';
PRINT 'Candidate results summary:';
SELECT
    COUNT(*) AS TotalResults,
    SUM(CASE WHEN TestStatus = 'Complete' THEN 1 ELSE 0 END) AS Completed,
    SUM(CASE WHEN TestStatus = 'Incomplete' AND MFRTestStatus = 8 THEN 1 ELSE 0 END) AS TestLeft,
    SUM(CASE WHEN TestStatus = 'Terminated' THEN 1 ELSE 0 END) AS Terminated,
    SUM(CASE WHEN TestStatus = 'Incomplete' AND MFRTestStatus = 0 THEN 1 ELSE 0 END) AS Suspended
FROM CandidateTest
WHERE CandidateTestID BETWEEN 999950 AND 999999;

PRINT '';
PRINT '============================================';
PRINT 'LOGIN CREDENTIALS (for JWT authentication):';
PRINT '============================================';
PRINT 'User 1 (Owner): test@example.com / Test@123';
PRINT 'User 2 (Talent Admin): admin@example.com / Test@123';
PRINT 'User 3 (Regular): user@example.com / Test@123';
PRINT '';
PRINT 'All users have AccountType set.';
PRINT 'Use admin@example.com to test Department/JobRole filters (AccountType=2)';
PRINT '============================================';
GO
