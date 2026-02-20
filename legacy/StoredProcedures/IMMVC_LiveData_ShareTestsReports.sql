/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_ShareTestsReports]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO












-- =============================================
-- Author:		Vijaykumar Handergule
-- Create date: 6/03/2018
-- Description:	All reports data from MyTest report, SharedTest report, Shared report
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_ShareTestsReports] 
	@UserId BIGINT,
	@TestId bigint = -1,
	@Search nvarchar(max) = '',
	@SharedByUserId bigint = -1,	
	@Offset int = 0,
	@PageSize int = 50,
	@OrderDirction nvarchar(32) = 'desc',
	@TotalRecords int = 0 OUTPUT
AS
BEGIN

    DECLARE @TempUserId bigint
    SET @TempUserId = @UserId    
		 
	SELECT	    
		@TotalRecords = COUNT(ct.CandidateTestID)		
	FROM 
	    dbo.TestAccess stwu WITH (NOLOCK)
		INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID AND c.Status=1
	    INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON c.TestId = ti.TestID
	    INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID
		INNER JOIN dbo.TestAccessPermissionMapping stam WITH (NOLOCK) ON stam.TestAccessId= stwu.TestAccessId 
		INNER JOIN dbo.UserMaster um WITH (NOLOCK) ON stwu.SharedByUserId = um.UserId
	WHERE
	    stwu.UserId = @TempUserId
	    AND c.Status = 1 
		AND stwu.Status = 1	
		AND stwu.Owner = 0
		AND stam.ViewReports = 1 AND stam.Status = 1	
		AND (@TestId = -1 OR stwu.TestId = @TestId)
		AND (@SharedByUserId = -1 OR stwu.SharedByUserId = @SharedByUserId)	
		AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')		 
		 	    	
   SELECT	    
		ISNULL(um.Email, '') SharedBy,
		ISNULL(c.TestName, '')TestName,
		ISNULL(c.TestId, 0) TestId,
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
		ISNULL(ct.MFRTestStatus, 8)MFRTestStatus		
	FROM 
	    dbo.TestAccess stwu WITH (NOLOCK)
		INNER JOIN dbo.CustTest c WITH (NOLOCK) ON c.TestID = stwu.TestID AND c.Status=1
	    INNER JOIN dbo.TestInvitaions ti WITH (NOLOCK) ON c.TestId = ti.TestID
	    INNER JOIN dbo.CandidateTest ct WITH (NOLOCK) ON ct.TestInvitationID = ti.TestInvitationID
		INNER JOIN dbo.TestAccessPermissionMapping stam WITH (NOLOCK) ON stam.TestAccessId = stwu.TestAccessId 
		INNER JOIN dbo.UserMaster um WITH (NOLOCK) ON stwu.SharedByUserId = um.UserId
	WHERE
	    stwu.UserId = @TempUserId
	    AND c.Status = 1 
		AND stwu.Status = 1	
		AND stwu.Owner = 0	
		AND stam.ViewReports= 1 AND stam.Status = 1	
		AND (@TestId = -1 OR stwu.TestId = @TestId)
		AND (@SharedByUserId = -1 OR stwu.SharedByUserId = @SharedByUserId)	
		AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')	 
	ORDER BY
		case when @OrderDirction = 'asc' THEN ct.AttemptedOn END ASC, 
		case when @OrderDirction = 'desc' then ct.AttemptedOn end DESC  
	OFFSET @Offset ROWS 
	FETCH NEXT @PageSize ROWS ONLY			
END

GO
