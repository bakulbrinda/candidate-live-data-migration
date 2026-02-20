-- ============================================
-- COMPLETE DATABASE SCHEMA CREATION
-- Candidate Platform Migration - .NET 8 + Angular 18
-- ============================================

-- This script creates all necessary tables for the Candidate Live Data migration
-- Based on the original ASP.NET 4.8 MVC assessment platform schema

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CandidatePlatformDB')
BEGIN
    CREATE DATABASE CandidatePlatformDB;
END
GO

USE CandidatePlatformDB;
GO

-- ============================================
-- TABLE 1: UserMaster
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserMaster')
BEGIN
    CREATE TABLE UserMaster (
        UserId BIGINT PRIMARY KEY IDENTITY(1,1),
        CustomerId BIGINT NOT NULL,
        Email NVARCHAR(256) NOT NULL UNIQUE,
        Password NVARCHAR(256) NULL,                    -- Legacy encrypted password
        PasswordHash NVARCHAR(256) NULL,                -- BCrypt hash for JWT auth
        RoleId SMALLINT NOT NULL DEFAULT 1,
        FirstName NVARCHAR(100) NULL,
        LastName NVARCHAR(100) NULL,
        TimeZoneId SMALLINT NULL DEFAULT 1,
        CreatedOn DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy BIGINT NULL,
        ModifiedOn DATETIME NULL,
        ModifiedBy BIGINT NULL,
        Status TINYINT NOT NULL DEFAULT 1,              -- 1=Active, 0=Inactive
        Verified INT NULL DEFAULT 0,
        VerifiedEmailId NVARCHAR(256) NULL,
        VerificationGuid NVARCHAR(256) NULL,
        LastSignedIn DATETIME NULL,
        FailedLoginAttempts INT NULL DEFAULT 0,
        LockAccountPeriod DATETIME NULL,
        PasswordChangeOn DATETIME NULL,
        ActivatedOn DATETIME NULL,
        OriginalEmail NVARCHAR(256) NULL,
        CommunicationEmailId NVARCHAR(256) NULL,
        Department NVARCHAR(200) NULL,
        BusinessUnitId BIGINT NULL,
        AccountType BIGINT NULL DEFAULT 1               -- 1=Regular, 2=TalentAdmin
    );

    CREATE INDEX IX_UserMaster_Email ON UserMaster(Email);
    CREATE INDEX IX_UserMaster_CustomerId ON UserMaster(CustomerId);
END
GO

-- ============================================
-- TABLE 2: CustTest
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustTest')
BEGIN
    CREATE TABLE CustTest (
        TestId BIGINT PRIMARY KEY IDENTITY(1,1),
        CustomerId INT NOT NULL,
        UserID INT NOT NULL,
        TestName NVARCHAR(500) NOT NULL,
        JobReqId INT NULL,
        Instructions NVARCHAR(MAX) NULL,
        ConfirmationText NVARCHAR(MAX) NULL,
        Duration INT NULL,                              -- Minutes
        StartDateTime DATETIME NULL,
        EndDateTime DATETIME NULL,
        PassingPercent DECIMAL(5,2) NULL,
        AvailabilityTimeApplicable BIT NULL DEFAULT 0,
        SendLoginCredentials BIT NULL DEFAULT 0,
        SendTestLink BIT NULL DEFAULT 1,
        CreatedOn DATETIME NOT NULL DEFAULT GETUTCDATE(),
        ModifiedOn DATETIME NOT NULL DEFAULT GETUTCDATE(),
        PublishStatus NVARCHAR(50) NULL DEFAULT 'Draft', -- Published/Draft/Inactive
        TestURL NVARCHAR(500) NULL,
        Status TINYINT NOT NULL DEFAULT 1,              -- 1=Active, 3=Inactive
        TestTypeId INT NULL,
        IsSndGrpInv INT NULL,
        NoOfQues INT NULL,
        AccessKey NVARCHAR(100) NULL,
        InSequence INT NULL DEFAULT 0,
        Subject NVARCHAR(500) NULL,
        MailOnCompletion INT NULL,
        CutOff INT NULL,                                -- Cut-off score
        ReadyToUseTestId BIGINT NULL,
        ReadyTestLogo NVARCHAR(500) NULL,
        AllowImageProctoring TINYINT NULL DEFAULT 0,
        AllowCopyPaste TINYINT NULL DEFAULT 1,
        IsRandomAnswer INT NULL DEFAULT 0,
        Premium INT NULL DEFAULT 0,
        ModifiedBy BIGINT NULL,
        TestMode INT NULL DEFAULT 1,
        AvgTestTime INT NULL                            -- Average completion time (minutes)
    );

    CREATE INDEX IX_CustTest_UserID ON CustTest(UserID);
    CREATE INDEX IX_CustTest_CustomerId ON CustTest(CustomerId);
    CREATE INDEX IX_CustTest_PublishStatus ON CustTest(PublishStatus);
END
GO

-- ============================================
-- TABLE 3: TestInvitaion (preserve typo for compatibility)
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestInvitaion')
BEGIN
    CREATE TABLE TestInvitaion (
        TestInvitationID BIGINT PRIMARY KEY IDENTITY(1,1),
        CandidateEmail NVARCHAR(256) NOT NULL,
        Passcode NVARCHAR(100) NULL,
        TestID BIGINT NOT NULL,
        SentOn DATETIME NOT NULL DEFAULT GETUTCDATE(),
        InvMode INT NULL,
        StatusId INT NULL DEFAULT 1,
        RestartAttempted INT NULL DEFAULT 0,
        IsRemind BIT NULL DEFAULT 0,
        ReminderFrequency TINYINT NULL,
        StartDateTime DATETIME NULL,
        EndDateTime DATETIME NULL,
        LastFollowupOn DATETIME NULL,
        NoOfReminders INT NULL DEFAULT 0,
        InvitedBy BIGINT NULL,
        TimeZoneId BIGINT NULL,
        SMAssessmentOrderId NVARCHAR(100) NULL,
        FullName NVARCHAR(200) NULL,
        IsReattemptAllowed INT NULL DEFAULT 0,
        InvitationResentOn DATETIME NULL,
        TestLinkId BIGINT NULL,
        EvaluateReportManually INT NULL DEFAULT 0,
        NoOfFollowupSend INT NULL DEFAULT 0,
        NextFollowUp DATETIME NULL,
        ApplicantId NVARCHAR(100) NULL,
        FK_MicrositeListId UNIQUEIDENTIFIER NULL,
        FK_CampusId UNIQUEIDENTIFIER NULL,

        FOREIGN KEY (TestID) REFERENCES CustTest(TestId)
    );

    CREATE INDEX IX_TestInvitaion_TestID ON TestInvitaion(TestID);
    CREATE INDEX IX_TestInvitaion_CandidateEmail ON TestInvitaion(CandidateEmail);
END
GO

-- ============================================
-- TABLE 4: CandidateTest
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CandidateTest')
BEGIN
    CREATE TABLE CandidateTest (
        CandidateTestID BIGINT PRIMARY KEY IDENTITY(1,1),
        TestInvitationID BIGINT NOT NULL,
        CustomerId BIGINT NOT NULL,
        UserID BIGINT NOT NULL,
        AttemptedOn DATETIME NULL,
        CompletedOn DATETIME NULL,
        CandidateTestResult DECIMAL(18,2) NULL,         -- Score percentage
        TestStatus NVARCHAR(50) NULL,                   -- Completed/Test Left/Terminated/Suspended
        DiscReportPath NVARCHAR(500) NULL,
        WindowViolation INT NULL DEFAULT 0,
        TimeViolation INT NULL DEFAULT 0,               -- Seconds
        TotalTime INT NULL,                             -- Total time taken (minutes)
        TotalScore DECIMAL(18,2) NULL,                  -- Maximum possible score
        TestDuration INT NULL,                          -- Duration in minutes
        MFRTestStatus INT NULL,
        IsRead INT NULL DEFAULT 0,                      -- 0=unread, 1=read
        TestType INT NULL,
        ToBeEval INT NULL DEFAULT 0,
        NegativeMark DECIMAL(18,2) NULL,
        ActualScore DECIMAL(18,2) NULL,
        SMAssessmentOrderId NVARCHAR(100) NULL,
        ProctoringImages INT NULL DEFAULT 0,
        ViolatedProctoringImages INT NULL DEFAULT 0,
        BetaTest INT NULL DEFAULT 0,
        CandidateStatusId BIGINT NULL,
        ReportReviewStatus INT NULL DEFAULT 0,          -- 0=Not Assigned, 1=Pending, 3=Reviewed
        ImageProctoringFlag INT NULL DEFAULT 0,
        ImageProctoringColorFlag NVARCHAR(20) NULL,     -- Green/Yellow/Red
        CustomerSubscriptionMasterId BIGINT NULL,

        FOREIGN KEY (TestInvitationID) REFERENCES TestInvitaion(TestInvitationID)
    );

    CREATE INDEX IX_CandidateTest_TestInvitationID ON CandidateTest(TestInvitationID);
    CREATE INDEX IX_CandidateTest_CustomerId ON CandidateTest(CustomerId);
    CREATE INDEX IX_CandidateTest_UserID ON CandidateTest(UserID);
    CREATE INDEX IX_CandidateTest_CompletedOn ON CandidateTest(CompletedOn);
    CREATE INDEX IX_CandidateTest_TestStatus ON CandidateTest(TestStatus);
END
GO

-- ============================================
-- TABLE 5: CandidateStatusMaster
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CandidateStatusMaster')
BEGIN
    CREATE TABLE CandidateStatusMaster (
        CandidateStatusId BIGINT PRIMARY KEY IDENTITY(1,1),
        CustomerId BIGINT NULL,
        CandidateStatus NVARCHAR(100) NOT NULL,         -- e.g., Selected, Rejected, On Hold
        CreatedOn DATETIME NULL DEFAULT GETUTCDATE(),
        CreatedBy BIGINT NULL,
        ModifiedOn DATETIME NULL,
        ModifiedBy BIGINT NULL,
        Status INT NULL DEFAULT 1                       -- 1=Active, 0=Inactive
    );

    CREATE INDEX IX_CandidateStatusMaster_CustomerId ON CandidateStatusMaster(CustomerId);
END
GO

-- ============================================
-- TABLE 6: ReportPerformanceCategory
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ReportPerformanceCategory')
BEGIN
    CREATE TABLE ReportPerformanceCategory (
        PerformanceCategoryId BIGINT PRIMARY KEY IDENTITY(1,1),
        TestId BIGINT NULL,
        PerformanceCategory NVARCHAR(100) NULL,         -- e.g., Excellent, Good, Average
        Color NVARCHAR(20) NULL,                        -- Hex color without #
        MinPercentage INT NULL,
        MaxPercentage INT NULL,
        CreatedOn DATETIME NULL DEFAULT GETUTCDATE(),
        CreatedBy BIGINT NULL,
        ModifiedOn DATETIME NULL,
        ModifiedBy BIGINT NULL,
        Status INT NULL DEFAULT 1,
        Description NVARCHAR(500) NULL,

        FOREIGN KEY (TestId) REFERENCES CustTest(TestId)
    );

    CREATE INDEX IX_ReportPerformanceCategory_TestId ON ReportPerformanceCategory(TestId);
END
GO

-- ============================================
-- TABLE 7: Department (for Upskilling - AccountType=2)
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Department')
BEGIN
    CREATE TABLE Department (
        DepartmentId BIGINT PRIMARY KEY IDENTITY(1,1),
        DepartmentName NVARCHAR(200) NOT NULL,
        CustomerId BIGINT NULL,
        Status INT NULL DEFAULT 1,
        CreatedOn DATETIME NULL DEFAULT GETUTCDATE(),
        CreatedBy BIGINT NULL
    );
END
GO

-- ============================================
-- TABLE 8: JobRole (for Upskilling - AccountType=2)
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'JobRole')
BEGIN
    CREATE TABLE JobRole (
        JobRoleId BIGINT PRIMARY KEY IDENTITY(1,1),
        JobRoleName NVARCHAR(200) NOT NULL,
        DepartmentId BIGINT NULL,
        CustomerId BIGINT NULL,
        Status INT NULL DEFAULT 1,
        CreatedOn DATETIME NULL DEFAULT GETUTCDATE(),
        CreatedBy BIGINT NULL,

        FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId)
    );
END
GO

-- ============================================
-- TABLE 9: TestAccess (for test sharing/permissions)
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestAccess')
BEGIN
    CREATE TABLE TestAccess (
        TestAccessId BIGINT PRIMARY KEY IDENTITY(1,1),
        TestId BIGINT NULL,
        CustomerId BIGINT NULL,
        UserId BIGINT NULL,
        SharedByUserId BIGINT NULL,
        ModifiedBy BIGINT NULL,
        CreatedOn DATETIME NULL DEFAULT GETUTCDATE(),
        SharedOn DATETIME NULL,
        ModifiedOn DATETIME NULL,
        Owner INT NULL DEFAULT 0,                       -- 1=owner, 0=shared
        Status INT NULL DEFAULT 1,
        Favorite INT NULL DEFAULT 0,

        FOREIGN KEY (TestId) REFERENCES CustTest(TestId),
        FOREIGN KEY (UserId) REFERENCES UserMaster(UserId)
    );

    CREATE INDEX IX_TestAccess_TestId ON TestAccess(TestId);
    CREATE INDEX IX_TestAccess_UserId ON TestAccess(UserId);
END
GO

-- ============================================
-- TABLE 10: TestInvitationSettings
-- Stores per-invitation settings: DepartmentId, JobRoleId, VideoProctoring, ImageProctoring
-- Required for AccountType=2 Dept/JobRole filtering and flag columns
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestInvitationSettings')
BEGIN
    CREATE TABLE TestInvitationSettings (
        TestInvitationSettingsId BIGINT PRIMARY KEY IDENTITY(1,1),
        TestInvitationID BIGINT NOT NULL,
        DepartmentId BIGINT NULL DEFAULT 0,
        JobRoleId BIGINT NULL DEFAULT 0,
        VideoProctoring INT NULL DEFAULT 0,
        ImageProctoring INT NULL DEFAULT 1,
        Status INT NULL DEFAULT 1,

        FOREIGN KEY (TestInvitationID) REFERENCES TestInvitaion(TestInvitationID)
    );

    CREATE INDEX IX_TestInvitationSettings_TestInvitationID ON TestInvitationSettings(TestInvitationID);
    CREATE INDEX IX_TestInvitationSettings_DepartmentId ON TestInvitationSettings(DepartmentId);
    CREATE INDEX IX_TestInvitationSettings_JobRoleId ON TestInvitationSettings(JobRoleId);
END
GO

-- ============================================
-- TABLE 11: ErrorLog
-- Referenced by SP CATCH blocks
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ErrorLog')
BEGIN
    CREATE TABLE ErrorLog (
        ErrorId BIGINT PRIMARY KEY IDENTITY(1,1),
        SPName NVARCHAR(100) NULL,
        ErrorDesc NVARCHAR(MAX) NULL,
        TmeStamp DATETIME NULL DEFAULT GETUTCDATE(),  -- preserve column name typo from legacy SPs
        OtherInfo NVARCHAR(MAX) NULL
    );
END
GO

-- ============================================
-- Verification
-- ============================================
PRINT '============================================';
PRINT 'Database Schema Creation Complete!';
PRINT '============================================';
PRINT '';
PRINT 'Tables created:';
SELECT name AS TableName
FROM sys.tables
WHERE name IN (
    'UserMaster', 'CustTest', 'TestInvitaion', 'CandidateTest',
    'CandidateStatusMaster', 'ReportPerformanceCategory',
    'Department', 'JobRole', 'TestAccess',
    'TestInvitationSettings', 'ErrorLog'
)
ORDER BY name;
GO
