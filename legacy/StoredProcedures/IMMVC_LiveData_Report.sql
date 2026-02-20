     
/************************************************************************************
SP Description: All reports data from MyTest report, SharedTest report, Shared report
Revision History:
RevisionID  Date        Changed By      Change Description
1.0         27/10/2018  Namita Kandhare Initial Creation
1.1         18/03/2024  Ragini Raj      Add column to get External empId
1.2         20/03/2025  Divya Trivedi   For Fetch TimeFlag #TCK
EXEC [dbo].[IMMVC_LiveData_Report] 
*************************************************************************************/	 
                      
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_Report]                         
 @UserId BIGINT,                        
 @TestId bigint = -1,                        
 @candidateStatus bigint = -1, --Added by vijay for candidate status filter                        
 @TestStatus nvarchar(32),                        
 @MFRTestStatus bigint,                        
 @StartDate datetime,                        
 @EndDate Datetime,                        
 @Search nvarchar(max) = '',                        
 @Offset int = 0,                        
 @PageSize int = 50,                        
 @Order nvarchar(32) = '0',                        
 @OrderDirction nvarchar(32) = 'desc',                        
 @DepartmentId bigint=-1,  -- Added by Namita                        
 @JobRoleId bigint=-1,  -- Added by Namita         
 @TimeFlag INT = -1,  -- Added by Divya (-1 = All, 0 = Early Finisher, 1 = Late Finisher)      
 @TotalRecords int = 0 OUTPUT                        
                        
AS                        
                        
BEGIN                        
                        
   DECLARE @TempUserId BIGINT                        
    SET @TempUserId = @UserId          
      
     -- Fetch AverageTimeTaken from CustTest        
    DECLARE @AvgTestTime BIGINT SELECT @AvgTestTime = ISNULL(AvgTestTime, 0) FROM dbo.CustTest WHERE UserId = @UserId   -- Added by Divya  
        
    -- Calculate earlyThreshold and lateThreshold        
    DECLARE @lowerBound BIGINT = CEILING(@AvgTestTime * 0.7) DECLARE @upperBound BIGINT = CEILING(@AvgTestTime * 1.3)   -- Added by Divya     
    SELECT                             
  @TotalRecords = COUNT(ct.CandidateTestID)                          
 FROM                         
     dbo.TestAccess stwu WITH (NOLOCK)                        
  INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID-- AND c.Status=1                        
     INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON c.TestId = ti.TestID            
 LEFT JOIN Upskilling_EmployeeMaster um on ti.candidateemail=Email          
    LEFT JOIN employeeHrms eh on um.employeeid=eh.employeeid          
  INNER JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID=ti.TestInvitationID -- Added by Namita                         
     INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID                        
  INNER JOIN dbo.TestAccessPermissionMapping stam WITH (NOLOCK) ON stam.TestAccessId= stwu.TestAccessId                         
 WHERE                        
     stwu.UserId = @TempUserId                        
  AND (ct.AttemptedOn between @StartDate and @EndDate)                         
  AND c.Status = 1                         
  AND stwu.Status = 1                         
  AND stam.ViewReports = 1 AND stam.Status = 1                         
  AND (@TestId = -1 OR stwu.TestId = @TestId)                        
  AND (@TestStatus='-1' OR ct.TestStatus=@TestStatus)                        
  AND ( @candidateStatus=-1 OR ct.CandidateStatusId=@candidateStatus OR (@candidateStatus =0 AND ct.CandidateStatusId is null )) --Added by vijay for candidate status filter                         
  AND (@MFRTestStatus=-1 OR ct.MFRTestStatus=@MFRTestStatus)                         
  AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')   
  AND (@DepartmentId = -1 OR tis.DepartmentId = @DepartmentId) -- Added by Namita                        
  AND (@JobRoleId = -1 OR tis.JobRoleId = @JobRoleId) -- Added by Namita      
  -- Added by Divya        
  AND (        
      @TimeFlag = -1 -- All candidates        
      OR (@TimeFlag = 0 AND ct.TotalTime <= @lowerBound) -- Early Finisher        
      OR (@TimeFlag = 1 AND ct.TotalTime > @upperBound) -- Late Finisher        
  )     
   SELECT                        
   ISNULL(eh.ExtId,0)  ExtId,                           
  ISNULL(c.TestName, '')TestName,                        
  c.TestId,                        
  ISNULL(c.CutOff, 40)CutOff,                        
  ISNULL(c.TestID, 0)TestID,                        
  ISNULL(ti.FullName, '')FullName,                        
  ISNULL(ti.CandidateEmail, '')CandidateEmail,                        
  ISNULL(ti.IsReattemptAllowed, 0)IsReattemptAllowed,                        
  ISNULL(ct.TestStatus, 'Complete')TestStatus,                        
  ISNULL(ct.CandidateTestResult, 0)CandidateTestResult,                        
  ISNULL(ct.TotalScore, 0)TotalScore,                        
  ISNULL(ct.IsRead, 0)IsRead,                      
  ISNULL(ct.WindowViolation, 0)WindowViolation,                        
  ISNULL(ct.TimeViolation, 0)TimeViolation,                        
  ISNULL(ct.TestInvitationID, 0)TestInvitationID,                        
  ISNULL(ct.AttemptedOn, GETUTCDATE())AttemptedOn,                        
  ISNULL(ct.ProctoringImages, 0)ProctoringImages,                        
  ISNULL(ct.ViolatedProctoringImages, 0)ViolatedProctoringImages,                        
  ISNULL(ct.MFRTestStatus, 8)MFRTestStatus,                        
  ISNULL(ct.CandidateStatusId, 0)CandidateStatusId, --Added by vijay for candidate status                         
  ISNULL(ct.ReportReviewStatus, 0)ReportReviewStatus, --Added by vijay for candidate status for reviewer                          
  ISNULL(ti.EvaluateReportManually, 0)EvaluateReportManually, --Added by vijay for candidate statusfor reviewer                          
                    
  --will commented in future as new column 'ImageProctoringColorFlag' is created for IP new logic                
  ISNULL(CT.ImageProctoringFlag,0) ImageProctoringFlag, -- Added by Namita for proctoring flag                        
  ISNULL(tis.DepartmentId,'') DepartmentID, -- Added by Namita for Department                        
  ISNULL(tis.JobRoleId,'') JobRoleID, -- Added by Namita for Job Role                        
                      
  ISNULL(tis.VideoProctoring,0) VideoProctoring, -- Added by Viveka on 07/04/22 for Video Proctoring Analysis                      
  ISNULL(tis.ImageProctoring,0) ImageProctoring,  -- Added by Viveka on 07/04/22 for Video Proctoring Analysis                      
                    
  ISNULL(ct.ImageProctoringColorFlag,'Green') ImageProctoringColorFlag,  --Added by Viveka on 23/08/2022 for IP new Logic             
  -- Calculate Finisher Flag in output        
   CASE    -- Added by Divya     
       WHEN ct.TotalTime <= @lowerBound THEN 0 -- Early Finisher        
       WHEN ct.TotalTime > @upperBound THEN 1 -- Late Finisher        
       ELSE -1 -- Timely Finisher (All)        
   END AS FinisherFlag      
                      
 FROM                         
     dbo.TestAccess stwu WITH (NOLOCK)                        
  INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID-- AND c.Status=1            
     INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON c.TestId = ti.TestID            
    LEFT JOIN Upskilling_EmployeeMaster um on ti.candidateemail=Email          
    LEFT JOIN employeeHrms eh on um.employeeid=eh.employeeid          
  INNER JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID=ti.TestInvitationID -- Added by Namita                         
     INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID                        
  INNER JOIN dbo.TestAccessPermissionMapping stam WITH (NOLOCK) ON stam.TestAccessId = stwu.TestAccessId                         
                        
 WHERE                        
       stwu.UserId = @TempUserId                        
  AND (ct.AttemptedOn between @StartDate and @EndDate)                         
  AND c.Status = 1                         
  AND stwu.Status = 1          
  AND (@TestStatus='-1' OR ct.TestStatus=@TestStatus)                        
  AND (@candidateStatus=-1 OR ct.CandidateStatusId=@candidateStatus OR (@candidateStatus =0 AND ct.CandidateStatusId is null ) )  --Added by vijay for candidate status filter                        
  AND (@MFRTestStatus=-1 OR ct.MFRTestStatus=@MFRTestStatus )                         
  AND stam.ViewReports= 1 AND stam.Status = 1                         
  AND (@TestId = -1 OR stwu.TestId = @TestId)                        
  AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')                        
  AND (@DepartmentId = -1 OR tis.DepartmentId = @DepartmentId) -- Added by Namita                        
  AND (@JobRoleId = -1 OR tis.JobRoleId = @JobRoleId) -- Added by Namita      
   -- Apply FinisherFlag filter        
  AND (        
      @TimeFlag = -1 -- All candidates        
      OR (@TimeFlag = 0 AND ct.TotalTime <= @lowerBound) -- Early Finisher        
      OR (@TimeFlag = 1 AND ct.TotalTime > @upperBound) -- Late Finisher        
  )     -- Added by Divya   
 ORDER BY                        
  case when (@OrderDirction = 'asc' AND @Order='0') THEN ct.AttemptedOn END ASC,                         
  case when (@OrderDirction = 'desc' AND @Order='0') then ct.AttemptedOn end DESC,                        
  case when (@OrderDirction = 'asc' AND @Order='5') THEN ct.CandidateTestResult END ASC,                         
  case when (@OrderDirction = 'desc' AND @Order='5') then ct.CandidateTestResult end DESC                            
 OFFSET @Offset ROWS                         
 FETCH NEXT @PageSize ROWS ONLY                        
                         
                           
END 