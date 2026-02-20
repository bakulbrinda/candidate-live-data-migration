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
DECLARE @BcryptHash NVARCHAR(256) = '$2a$12$/bDcx/qJJwx89lxJOkFHi.QTqEpxgB7hWf6WatObCDCeaRJz8Bch.';

SET IDENTITY_INSERT UserMaster ON;

INSERT INTO UserMaster (
    UserId, CustomerId, Email, PasswordHash, RoleId, FirstName, LastName,
    Status, CreatedOn, Verified, TimeZoneId, AccountType
)
VALUES
    (999999, 999999, 'test@example.com', @BcryptHash, 1, 'Test', 'User', 1, GETUTCDATE(), 1, 1, 1),
    (999998, 999999, 'admin@example.com', @BcryptHash, 1, 'Admin', 'User', 1, GETUTCDATE(), 1, 1, 2),
    (999997, 999999, 'user@example.com', @BcryptHash, 2, 'Regular', 'User', 1, GETUTCDATE(), 1, 1, 1);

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
-- STEP 3: Create Departments & Job Roles
-- ============================================

SET IDENTITY_INSERT Department ON;
INSERT INTO Department (DepartmentId, DepartmentName, CustomerId, Status)
VALUES (1, 'Engineering', 999999, 1), (2, 'Sales', 999999, 1), (3, 'Marketing', 999999, 1), (4, 'Human Resources', 999999, 1);
SET IDENTITY_INSERT Department OFF;

SET IDENTITY_INSERT JobRole ON;
INSERT INTO JobRole (JobRoleId, JobRoleName, DepartmentId, CustomerId, Status)
VALUES (1, 'Software Engineer', 1, 999999, 1), (2, 'Senior Software Engineer', 1, 999999, 1),
       (3, 'Sales Executive', 2, 999999, 1), (4, 'Marketing Manager', 3, 999999, 1), (5, 'HR Specialist', 4, 999999, 1);
SET IDENTITY_INSERT JobRole OFF;
PRINT 'Departments and Job Roles created successfully';
GO

-- ============================================
-- STEP 4: Create Tests (matching screenshot-style names)
-- ============================================

SET IDENTITY_INSERT CustTest ON;

INSERT INTO CustTest (
    TestId, CustomerId, UserID, TestName, Duration, PublishStatus, Status,
    CreatedOn, ModifiedOn, CutOff, AvgTestTime, TestTypeId, NoOfQues
)
VALUES
    (999999, 999999, 999999, 'Abstract Reasoning', 60, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 40, 45, 1, 75),
    (999998, 999999, 999999, 'Big Data Developer - Premium', 90, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 50, 60, 1, 25),
    (999997, 999999, 999999, 'Associate Product Manager', 45, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 35, 35, 1, 3),
    (999996, 999999, 999999, '10-Key Typing (Numbers Only)', 30, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 60, 20, 1, 100),
    (999995, 999999, 999999, 'Java Full Stack Developer', 75, 'Published', 1, GETUTCDATE(), GETUTCDATE(), 45, 55, 1, 30);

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
-- Matching screenshot: "Beginner" in orange for low scores
-- ============================================

SET IDENTITY_INSERT ReportPerformanceCategory ON;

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
        (@Counter + 1, @CurrentTestId, 'Expert', '33D288', 90, 100, 1),
        (@Counter + 2, @CurrentTestId, 'Proficient', '4382E0', 70, 89, 1),
        (@Counter + 3, @CurrentTestId, 'Competent', 'FFA500', 40, 69, 1),
        (@Counter + 4, @CurrentTestId, 'Beginner', 'FF6C4A', 0, 39, 1);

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
-- Using generic names, varied scores, matching screenshot data patterns
-- ============================================

CREATE TABLE #SeedData (
    RowNum INT, InvitationId BIGINT, CandidateTestId BIGINT,
    Email NVARCHAR(256), FullName NVARCHAR(100), TestId BIGINT,
    DaysAgo INT, Score DECIMAL(5,2), TotalScore DECIMAL(5,2),
    TestStatus NVARCHAR(50), MFRTestStatus INT,
    TimeTaken INT, TestDuration INT, IsReattempt INT, EvalManually INT,
    IsRead INT, WV INT, TV INT, ProcImages INT, ViolatedImages INT,
    CandidateStatusId BIGINT NULL, ReportReviewStatus INT,
    ImageProcFlag INT, ImageProcColor NVARCHAR(20)
);

-- 16 candidates with specific data to closely match screenshot patterns
-- Row 1: Completed, 9/75 (12%), Abstract Reasoning
INSERT INTO #SeedData VALUES (1, 999999, 999999, 'alex.morgan@example.com', 'Alex Morgan', 999999,
    11, 9, 75, 'Complete', 8, 40, 60, 0, 0, 0, 0, 0, 0, 0, NULL, 0, 0, 'Green');

-- Row 2: Test Left, 1/75 (1%), Abstract Reasoning, has reattempt icon
INSERT INTO #SeedData VALUES (2, 999998, 999998, 'priya.sharma@example.com', 'Priya Sharma', 999999,
    12, 1, 75, 'Incomplete', 8, 35, 60, 0, 0, 0, 0, 0, 5, 2, NULL, 0, 3, 'Yellow');

-- Row 3: Suspended, 0/0 (0%), Big Data Developer, no report
INSERT INTO #SeedData VALUES (3, 999997, 999997, 'rahul.patel@example.com', 'Rahul Patel', 999998,
    14, 0, 0, 'Incomplete', 0, 0, 90, 0, 0, 0, 0, 0, 0, 0, NULL, 0, 0, 'Green');

-- Row 4: Completed, 0/25 (0%), Big Data Developer, has reattempt icon
INSERT INTO #SeedData VALUES (4, 999996, 999996, 'neha.gupta@example.com', 'Neha Gupta', 999998,
    20, 0, 25, 'Complete', 8, 55, 90, 0, 0, 0, 0, 0, 8, 3, NULL, 0, 5, 'Red');

-- Row 5: Test Left, 0/3 (0%), Associate Product Manager
INSERT INTO #SeedData VALUES (5, 999995, 999995, 'sam.wilson@example.com', 'Sam Wilson', 999997,
    22, 0, 3, 'Incomplete', 8, 20, 45, 0, 0, 0, 0, 0, 0, 0, NULL, 0, 0, 'Green');

-- Row 6: Completed, 0/3 (0%), Associate Product Manager, has proctoring flag
INSERT INTO #SeedData VALUES (6, 999994, 999994, 'meera.reddy@example.com', 'Meera Reddy', 999997,
    33, 0, 3, 'Complete', 8, 30, 45, 0, 0, 0, 0, 0, 10, 4, NULL, 0, 6, 'Red');

-- Row 7: Completed, 0/100 (0%), 10-Key Typing, has proctoring flag
INSERT INTO #SeedData VALUES (7, 999993, 999993, 'arjun.desai@example.com', 'Arjun Desai', 999996,
    41, 0, 100, 'Complete', 8, 18, 30, 0, 0, 0, 0, 0, 12, 5, NULL, 0, 7, 'Yellow');

-- Row 8: Completed, 45/75 (60%), Abstract Reasoning
INSERT INTO #SeedData VALUES (8, 999992, 999992, 'lisa.chen@example.com', 'Lisa Chen', 999999,
    5, 45, 75, 'Complete', 8, 42, 60, 0, 0, 1, 2, 120, 4, 1, 2, 0, 2, 'Green');

-- Row 9: Completed, 18/25 (72%), Big Data Developer
INSERT INTO #SeedData VALUES (9, 999991, 999991, 'omar.hassan@example.com', 'Omar Hassan', 999998,
    8, 18, 25, 'Complete', 8, 58, 90, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 'Green');

-- Row 10: Test Left, 2/30 (7%), Java Full Stack
INSERT INTO #SeedData VALUES (10, 999990, 999990, 'anna.kowalski@example.com', 'Anna Kowalski', 999995,
    3, 2, 30, 'Incomplete', 8, 25, 75, 1, 0, 0, 3, 250, 7, 2, NULL, 0, 4, 'Yellow');

-- Row 11: Completed, 67/75 (89%), Abstract Reasoning
INSERT INTO #SeedData VALUES (11, 999989, 999989, 'ravi.kumar@example.com', 'Ravi Kumar', 999999,
    15, 67, 75, 'Complete', 8, 38, 60, 0, 0, 1, 1, 30, 3, 0, 1, 0, 1, 'Green');

-- Row 12: Terminated, 5/25 (20%), Big Data Developer
INSERT INTO #SeedData VALUES (12, 999988, 999988, 'emily.watson@example.com', 'Emily Watson', 999998,
    25, 5, 25, 'Terminated', 8, 15, 90, 0, 0, 0, 4, 400, 9, 6, NULL, 0, 8, 'Red');

-- Row 13: Completed, 28/30 (93%), Java Full Stack
INSERT INTO #SeedData VALUES (13, 999987, 999987, 'daniel.lee@example.com', 'Daniel Lee', 999995,
    18, 28, 30, 'Complete', 8, 50, 75, 0, 0, 1, 0, 0, 2, 0, 4, 0, 0, 'Green');

-- Row 14: Completed, 22/100 (22%), 10-Key Typing
INSERT INTO #SeedData VALUES (14, 999986, 999986, 'sofia.martinez@example.com', 'Sofia Martinez', 999996,
    30, 22, 100, 'Complete', 8, 22, 30, 0, 0, 0, 0, 0, 0, 0, NULL, 0, 0, 'Green');

-- Row 15: Completed, 1/3 (33%), Associate Product Manager
INSERT INTO #SeedData VALUES (15, 999985, 999985, 'james.taylor@example.com', 'James Taylor', 999997,
    45, 1, 3, 'Complete', 8, 28, 45, 1, 0, 0, 0, 0, 6, 1, 5, 0, 2, 'Green');

-- Row 16: Completed, 55/75 (73%), Abstract Reasoning
INSERT INTO #SeedData VALUES (16, 999984, 999984, 'aisha.khan@example.com', 'Aisha Khan', 999999,
    50, 55, 75, 'Complete', 8, 44, 60, 0, 0, 1, 0, 0, 0, 0, 2, 0, 0, 'Green');

-- Insert invitations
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
    TotalScore, Score, IsRead, WV, TV,
    TestDuration, TimeTaken, ProcImages, ViolatedImages,
    CandidateStatusId, ReportReviewStatus, ImageProcFlag, ImageProcColor
FROM #SeedData ORDER BY RowNum;

SET IDENTITY_INSERT CandidateTest OFF;

DROP TABLE #SeedData;
PRINT 'Test invitations and candidate results created successfully';
GO

-- ============================================
-- STEP 8: TestInvitationSettings
-- Link invitations to Department + JobRole for AccountType=2 filter testing
-- DeptIds: 1=Engineering, 2=Sales, 3=Marketing, 4=Human Resources
-- JobRoleIds: 1=Software Engineer, 2=Senior Software Engineer,
--             3=Sales Executive, 4=Marketing Manager, 5=HR Specialist
-- ============================================

SET IDENTITY_INSERT TestInvitationSettings ON;

INSERT INTO TestInvitationSettings
    (TestInvitationSettingsId, TestInvitationID, DepartmentId, JobRoleId, VideoProctoring, ImageProctoring, Status)
VALUES
    (999999, 999999, 1, 1, 0, 1, 1),   -- Alex Morgan:    Engineering / Software Engineer
    (999998, 999998, 1, 2, 0, 1, 1),   -- Priya Sharma:   Engineering / Senior Software Engineer
    (999997, 999997, 2, 3, 0, 1, 1),   -- Rahul Patel:    Sales / Sales Executive
    (999996, 999996, 1, 1, 0, 1, 1),   -- Neha Gupta:     Engineering / Software Engineer
    (999995, 999995, 3, 4, 0, 1, 1),   -- Sam Wilson:     Marketing / Marketing Manager
    (999994, 999994, 4, 5, 1, 1, 1),   -- Meera Reddy:    HR / HR Specialist (VideoProctoring=1)
    (999993, 999993, 1, 2, 1, 1, 1),   -- Arjun Desai:    Engineering / Senior SE (VideoProctoring=1)
    (999992, 999992, 2, 3, 0, 1, 1),   -- Lisa Chen:      Sales / Sales Executive
    (999991, 999991, 1, 1, 0, 1, 1),   -- Omar Hassan:    Engineering / Software Engineer
    (999990, 999990, 3, 4, 0, 1, 1),   -- Anna Kowalski:  Marketing / Marketing Manager
    (999989, 999989, 1, 2, 0, 1, 1),   -- Ravi Kumar:     Engineering / Senior Software Engineer
    (999988, 999988, 2, 3, 0, 1, 1),   -- Emily Watson:   Sales / Sales Executive
    (999987, 999987, 1, 1, 1, 1, 1),   -- Daniel Lee:     Engineering / Software Engineer (VideoProctoring=1)
    (999986, 999986, 4, 5, 0, 1, 1),   -- Sofia Martinez: HR / HR Specialist
    (999985, 999985, 3, 4, 0, 1, 1),   -- James Taylor:   Marketing / Marketing Manager
    (999984, 999984, 1, 2, 0, 1, 1);   -- Aisha Khan:     Engineering / Senior Software Engineer

SET IDENTITY_INSERT TestInvitationSettings OFF;
PRINT 'TestInvitationSettings created successfully';
GO

-- ============================================
-- VERIFICATION
-- ============================================
PRINT 'DATABASE SEEDING COMPLETE!';
SELECT COUNT(*) AS TotalResults FROM CandidateTest WHERE CandidateTestID BETWEEN 999984 AND 999999;
SELECT UserId, Email, AccountType FROM UserMaster WHERE UserId IN (999999, 999998, 999997);
GO
