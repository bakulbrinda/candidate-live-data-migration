
/************************************************************************************
SP Description: All reports data from MyTest report, SharedTest report, Shared report
Revision History:
RevisionID  Date        Changed By      Change Description
1.0         27/10/2018  Namita Kandhare Initial Creation
1.1         18/03/2024  Ragini Raj      Add column to get External empId
1.2         20/03/2025  Divya Trivedi   For Fetch TimeFlag #TCK
1.3         Migration   Migration team  Fix table name TestInvitaion (singular),
                                        LEFT JOIN TestInvitationSettings,
                                        remove TestAccessPermissionMapping/Upskilling deps
EXEC [dbo].[IMMVC_LiveData_Report]
*************************************************************************************/

CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_Report]
 @UserId BIGINT,
 @TestId bigint = -1,
 @candidateStatus bigint = -1,
 @TestStatus nvarchar(32),
 @MFRTestStatus bigint,
 @StartDate datetime,
 @EndDate Datetime,
 @Search nvarchar(max) = '',
 @Offset int = 0,
 @PageSize int = 50,
 @Order nvarchar(32) = '0',
 @OrderDirction nvarchar(32) = 'desc',
 @DepartmentId bigint=-1,
 @JobRoleId bigint=-1,
 @TimeFlag INT = -1,
 @TotalRecords int = 0 OUTPUT

AS

BEGIN

   DECLARE @TempUserId BIGINT
    SET @TempUserId = @UserId

    DECLARE @AvgTestTime BIGINT SELECT @AvgTestTime = ISNULL(AvgTestTime, 0) FROM dbo.CustTest WHERE UserId = @UserId

    DECLARE @lowerBound BIGINT = CEILING(@AvgTestTime * 0.7)
    DECLARE @upperBound BIGINT = CEILING(@AvgTestTime * 1.3)

    SELECT
        @TotalRecords = COUNT(ct.CandidateTestID)
    FROM
        dbo.TestAccess stwu WITH (NOLOCK)
        INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID
        INNER JOIN dbo.TestInvitaion ti WITH (NOLOCK) ON c.TestId = ti.TestID
        LEFT  JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID = ti.TestInvitationID
        INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID
    WHERE
        stwu.UserId = @TempUserId
        AND (ct.AttemptedOn between @StartDate and @EndDate)
        AND c.Status = 1
        AND stwu.Status = 1
        AND (@TestId = -1 OR stwu.TestId = @TestId)
        AND (@TestStatus='-1' OR ct.TestStatus=@TestStatus)
        AND (@candidateStatus=-1 OR ct.CandidateStatusId=@candidateStatus OR (@candidateStatus=0 AND ct.CandidateStatusId IS NULL))
        AND (@MFRTestStatus=-1 OR ct.MFRTestStatus=@MFRTestStatus)
        AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')
        AND (@DepartmentId = -1 OR tis.DepartmentId = @DepartmentId)
        AND (@JobRoleId = -1 OR tis.JobRoleId = @JobRoleId)
        AND (
            @TimeFlag = -1
            OR (@TimeFlag = 0 AND ct.TotalTime <= @lowerBound)
            OR (@TimeFlag = 1 AND ct.TotalTime > @upperBound)
        )

    SELECT
        ISNULL(c.TestName, '') TestName,
        c.TestId,
        ISNULL(c.CutOff, 40) CutOff,
        ISNULL(ti.FullName, '') FullName,
        ISNULL(ti.CandidateEmail, '') CandidateEmail,
        ISNULL(ti.IsReattemptAllowed, 0) IsReattemptAllowed,
        ISNULL(ct.TestStatus, 'Complete') TestStatus,
        ISNULL(ct.CandidateTestResult, 0) CandidateTestResult,
        ISNULL(ct.TotalScore, 0) TotalScore,
        ISNULL(ct.IsRead, 0) IsRead,
        ISNULL(ct.WindowViolation, 0) WindowViolation,
        ISNULL(ct.TimeViolation, 0) TimeViolation,
        ISNULL(ct.TestInvitationID, 0) TestInvitationID,
        ISNULL(ct.AttemptedOn, GETUTCDATE()) AttemptedOn,
        ISNULL(ct.ProctoringImages, 0) ProctoringImages,
        ISNULL(ct.ViolatedProctoringImages, 0) ViolatedProctoringImages,
        ISNULL(ct.MFRTestStatus, 8) MFRTestStatus,
        ISNULL(ct.CandidateStatusId, 0) CandidateStatusId,
        ISNULL(ct.ReportReviewStatus, 0) ReportReviewStatus,
        ISNULL(ti.EvaluateReportManually, 0) EvaluateReportManually,
        ISNULL(ct.ImageProctoringFlag, 0) ImageProctoringFlag,
        ISNULL(tis.DepartmentId, 0) DepartmentID,
        ISNULL(tis.JobRoleId, 0) JobRoleID,
        ISNULL(tis.VideoProctoring, 0) VideoProctoring,
        ISNULL(tis.ImageProctoring, 1) ImageProctoring,
        ISNULL(ct.ImageProctoringColorFlag, 'Green') ImageProctoringColorFlag,
        ISNULL(ct.TotalTime, 0) AS TimeTaken,
        CASE
            WHEN ct.TotalTime <= @lowerBound THEN 0
            WHEN ct.TotalTime > @upperBound THEN 1
            ELSE -1
        END AS FinisherFlag
    FROM
        dbo.TestAccess stwu WITH (NOLOCK)
        INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID
        INNER JOIN dbo.TestInvitaion ti WITH (NOLOCK) ON c.TestId = ti.TestID
        LEFT  JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID = ti.TestInvitationID
        INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID
    WHERE
        stwu.UserId = @TempUserId
        AND (ct.AttemptedOn between @StartDate and @EndDate)
        AND c.Status = 1
        AND stwu.Status = 1
        AND (@TestStatus='-1' OR ct.TestStatus=@TestStatus)
        AND (@candidateStatus=-1 OR ct.CandidateStatusId=@candidateStatus OR (@candidateStatus=0 AND ct.CandidateStatusId IS NULL))
        AND (@MFRTestStatus=-1 OR ct.MFRTestStatus=@MFRTestStatus)
        AND (@TestId = -1 OR stwu.TestId = @TestId)
        AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')
        AND (@DepartmentId = -1 OR tis.DepartmentId = @DepartmentId)
        AND (@JobRoleId = -1 OR tis.JobRoleId = @JobRoleId)
        AND (
            @TimeFlag = -1
            OR (@TimeFlag = 0 AND ct.TotalTime <= @lowerBound)
            OR (@TimeFlag = 1 AND ct.TotalTime > @upperBound)
        )
    ORDER BY
        CASE WHEN (@OrderDirction = 'asc'  AND @Order='0') THEN ct.AttemptedOn END ASC,
        CASE WHEN (@OrderDirction = 'desc' AND @Order='0') THEN ct.AttemptedOn END DESC,
        CASE WHEN (@OrderDirction = 'asc'  AND @Order='5') THEN ct.CandidateTestResult END ASC,
        CASE WHEN (@OrderDirction = 'desc' AND @Order='5') THEN ct.CandidateTestResult END DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY

END
