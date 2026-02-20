/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_MyTestsReports]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO












-- =============================================
-- Author:		Vijaykumar Handergule
-- Create date: 6/03/2018
-- Description:	All reports data from MyTest report, SharedTest report, Shared report
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_MyTestsReports] 
	@UserId BIGINT,
	@TestId bigint = -1,
	@Search nvarchar(max) = '',	
	@Offset int = 0,
	@PageSize int = 50,
	@OrderDirction nvarchar(32) = 'asc',
	@TotalRecords int = 0 OUTPUT
AS
BEGIN
	IF (@TestId = -1 AND @Search = '')
	BEGIN
		--Count
		SELECT 
			@TotalRecords = COUNT(ct2.CandidateTestID)
		FROM
			dbo.CandidateTest ct2
			INNER JOIN dbo.TestInvitaions ti ON ct2.TestInvitationID = ti.TestInvitationID
			INNER JOIN dbo.CustTest ct ON ti.TestID = ct.TestId 
		WHERE
			ct2.UserID = @UserId AND ct.Status = 1 		
		
		--List
		SELECT 
			ti.TestInvitationID,
			ct.TestName, 
			ct.TestId,
			ISNULL(ct2.AttemptedOn, GETUTCDATE()) AttemptedOn,
			ti.FullName, 
			ti.CandidateEmail,
			ct2.TestStatus,
			ct2.CandidateTestResult,
			ct2.TotalScore,
			ct2.MFRTestStatus,	 			
			ISNULL(ct.CutOff, 40) CutOff,
			ISNULL(ct2.IsRead, 0) IsRead,
			ISNULL(ti.IsReattemptAllowed, 0) IsReattemptAllowed,
			ISNULL(ct2.ProctoringImages, 0) ProctoringImages,
			ISNULL(ct2.ViolatedProctoringImages, 0) ViolatedProctoringImages,
			ISNULL(ct2.WindowViolation, 0) WindowViolation,
			ISNULL(ct2.TimeViolation, 0) TimeViolation
		FROM
			dbo.CandidateTest ct2
			INNER JOIN dbo.TestInvitaions ti ON ct2.TestInvitationID = ti.TestInvitationID
			INNER JOIN dbo.CustTest ct ON ti.TestID = ct.TestId 
		WHERE
			ct2.UserID = @UserId AND ct.Status = 1 		
		ORDER BY
			case when @OrderDirction = 'asc' THEN ct2.AttemptedOn END ASC, 
			case when @OrderDirction = 'desc' then ct2.AttemptedOn end DESC  
		OFFSET @Offset ROWS
				FETCH NEXT @PageSize ROWS ONLY
	END
	ELSE 
	BEGIN
		--Count
		SELECT 
			@TotalRecords = COUNT(ct2.CandidateTestID)
		FROM
			dbo.CandidateTest ct2
			INNER JOIN dbo.TestInvitaions ti ON ct2.TestInvitationID = ti.TestInvitationID
			INNER JOIN dbo.CustTest ct ON ti.TestID = ct.TestId 
		WHERE
			ct2.UserID = @UserId AND ct.Status = 1
			AND (@TestId = -1 OR ct.TestId = @TestId)
			AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')		

		--List
		SELECT 
			ti.TestInvitationID,
			ct.TestName, 
			ct.TestId,
			ISNULL(ct2.AttemptedOn, GETUTCDATE()) AttemptedOn,
			ti.FullName, 
			ti.CandidateEmail,
			ct2.TestStatus,
			ct2.CandidateTestResult,
			ct2.TotalScore,
			ct2.MFRTestStatus,	 			
			ISNULL(ct.CutOff, 40) CutOff,
			ISNULL(ct2.IsRead, 0) IsRead,
			ISNULL(ti.IsReattemptAllowed, 0) IsReattemptAllowed,
			ISNULL(ct2.ProctoringImages, 0) ProctoringImages,
			ISNULL(ct2.ViolatedProctoringImages, 0) ViolatedProctoringImages,
			ISNULL(ct2.WindowViolation, 0) WindowViolation,
			ISNULL(ct2.TimeViolation, 0) TimeViolation
		FROM
			dbo.CandidateTest ct2
			INNER JOIN dbo.TestInvitaions ti ON ct2.TestInvitationID = ti.TestInvitationID
			INNER JOIN dbo.CustTest ct ON ti.TestID = ct.TestId 
		WHERE
			ct2.UserID = @UserId AND ct.Status = 1
			AND (@TestId = -1 OR ct.TestId = @TestId)
			AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%' OR ti.FullName LIKE '%' + @Search + '%')
		ORDER BY
			case when @OrderDirction = 'asc' THEN ct2.AttemptedOn END ASC, 
			case when @OrderDirction = 'desc' then ct2.AttemptedOn end DESC  
		OFFSET @Offset ROWS
				FETCH NEXT @PageSize ROWS ONLY
	END	 
END

GO
