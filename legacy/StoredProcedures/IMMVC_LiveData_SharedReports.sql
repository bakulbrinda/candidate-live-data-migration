                
                
/************************************************************************************
SP Description:  Get all shared reports with user id 
Revision History:
RevisionID	Date		Changed By		Change Description
1.0			12/04/2018	Nilesh Pethani  Initial Creation
1.1			18/03/2024  Ragini Raj      Add column to get External empId
1.2			20/03/2025  Divya Trivedi   For Fetch TimeFlag #TCK
EXEC [IMMVC_LiveData_SharedReports]  
*************************************************************************************/

CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_SharedReports]                   
 @UserId BIGINT,                  
 @TestId bigint = -1,                  
 @Search nvarchar(max) = '',                  
 @SharedByUserId bigint = -1,                   
 @Offset int = 0,                  
 @PageSize int = 50,                  
 @OrderDirction nvarchar(32) = 'desc',                  
 @DepartmentId bigint=-1,  -- Added by Namita                  
 @JobRoleId bigint=-1,  -- Added by Namita    
 @TimeFlag INT = -1,  -- Added by Divya (-1 = All, 0 = Early Finisher, 1 = Late Finisher)     
 @TotalRecords int = 0 OUTPUT                  
AS                  
BEGIN                  
                  
    DECLARE @TempUserId bigint                  
    SET @TempUserId = @UserId      
     
   -- Fetch AverageTimeTaken from CustTest        
    DECLARE @AvgTestTime BIGINT SELECT @AvgTestTime = ISNULL(AvgTestTime, 0) FROM dbo.CustTest WHERE UserId = @UserId   -- Added by Divya  
        
    -- Calculate earlyThreshold and lateThreshold        
    DECLARE @lowerBound BIGINT = CEILING(@AvgTestTime * 0.7) DECLARE @upperBound BIGINT = CEILING(@AvgTestTime * 1.3)   -- Added by Divya  
                     
 SELECT                       
  @TotalRecords = COUNT(ct.CandidateTestID)                  
 FROM                   
  dbo.User_ReportSharedWithUser urswu                    
    INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON urswu.TestInvitationId = ti.TestInvitationId          
    LEFT JOIN Upskilling_EmployeeMaster uem on ti.candidateemail=uem.Email        
    LEFT JOIN  employeeHrms eh on uem.employeeid=eh.employeeid        
    INNER JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID=ti.TestInvitationID -- Added by Namita                   
    INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON urswu.TestInvitationID = ct.TestInvitationID                    
    INNER JOIN dbo.CustTest c WITH (NOLOCK) ON ti.TestID = c.TestID                  
    INNER JOIN dbo.UserMaster um WITH (NOLOCK) ON urswu.SharedByUserId = um.UserId                  
 WHERE                  
     urswu.SharedWithUserId = @TempUserId                  
     AND c.Status = 1                   
  AND urswu.Status = 1                     
  AND (@TestId = -1 OR urswu.TestId = @TestId)                  
  AND (@SharedByUserId = -1 OR urswu.SharedByUserId = @SharedByUserId)                   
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
  ISNULL(um.Email, '') SharedBy,                  
  ISNULL(c.TestName, '')TestName,                  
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
  ISNULL(tis.DepartmentId,'') DepartmentID, -- Added by Namita for Department                  
  ISNULL(tis.JobRoleId,'') JobRoleID, -- Added by Namita for Job Role                  
                  
  ISNULL(tis.VideoProctoring,0) VideoProctoring, -- Added by Viveka on 07/04/22 for Video Proctoring Analysis                  
  ISNULL(tis.ImageProctoring,0) ImageProctoring, -- Added by Viveka on 07/04/22 for Video Proctoring Analysis                 
                
  --will comment in future as new column 'ImageProctoringColorFlag' is created for IP new logic              
  ISNULL(CT.ImageProctoringFlag,0) ImageProctoringFlag,                
  ISNULL(ct.ImageProctoringColorFlag,'Green') ImageProctoringColorFlag,  --Added by Viveka on 23/08/2022 for IP new Logic    
  -- Calculate Finisher Flag in output        
   CASE    -- Added by Divya     
       WHEN ct.TotalTime <= @lowerBound THEN 0 -- Early Finisher        
       WHEN ct.TotalTime > @upperBound THEN 1 -- Late Finisher        
       ELSE -1 -- Timely Finisher (All)        
   END AS FinisherFlag     
 FROM                   
  dbo.User_ReportSharedWithUser urswu                    
     INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON urswu.TestInvitationId = ti.TestInvitationId           
  LEFT JOIN Upskilling_EmployeeMaster uem on ti.candidateemail=uem.Email        
  LEFT JOIN employeeHrms eh on uem.employeeid=eh.employeeid        
     INNER JOIN dbo.TestInvitationSettings tis WITH (NOLOCK) ON tis.TestInvitationID=ti.TestInvitationID -- Added by Namita                   
     INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON urswu.TestInvitationID = ct.TestInvitationID                    
     INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = ti.TestID                  
     INNER JOIN dbo.UserMaster um WITH (NOLOCK) ON urswu.SharedByUserId = um.UserId                  
 WHERE                  
     urswu.SharedWithUserId = @TempUserId                  
     AND c.Status = 1                   
  AND urswu.Status = 1                     
  AND (@TestId = -1 OR urswu.TestId = @TestId)                  
  AND (@SharedByUserId = -1 OR urswu.SharedByUserId = @SharedByUserId)                   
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
  case when @OrderDirction = 'asc' THEN ct.AttemptedOn END ASC,                   
  case when @OrderDirction = 'desc' then ct.AttemptedOn end DESC                    
 OFFSET @Offset ROWS                   
 FETCH NEXT @PageSize ROWS ONLY                     
END 
GO