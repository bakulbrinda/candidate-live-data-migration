/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_TestCount]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Vijaykumar Handergule
-- Create date: 12/03/2018
-- Description:	All reports data from MyTest report, SharedTest report, Shared report
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_TestCount] 
@UserId BIGINT	
AS
BEGIN

--My tests
	SELECT 
		ct.TestId, ct.TestName, COUNT(ct2.CandidateTestID) 
	FROM	   
		dbo.CustTest ct    
		LEFT JOIN dbo.TestInvitaions ti ON ct.TestId = ti.TestID
		LEFT JOIN dbo.CandidateTest ct2 ON ct2.TestInvitationID = ti.TestInvitationID
	WHERE
		ct.UserID = @UserId AND ct.Status=1
	GROUP BY
		ct.TestId, ct.TestName

--Shared tests
	SELECT 
		ct.TestId, ct.TestName, COUNT(ct2.CandidateTestID)
	FROM	   
		dbo.ShareTestWithUsers stwu
		INNER JOIN dbo.CustTest ct ON ct.TestId = stwu.TestId
		LEFT JOIN dbo.TestInvitaions ti ON ct.TestId = ti.TestID
		LEFT JOIN dbo.CandidateTest ct2 ON ct2.TestInvitationID = ti.TestInvitationID
		INNER JOIN dbo.ShareTestAccessMapping stam ON stam.SharedTestId = stwu.SharedTestId AND stam.UserAccessId = 4 AND stam.Status = 1
	WHERE
		stwu.ShareTestWithUserId = @UserId AND stwu.Status = 1 AND ct.Status=1
	GROUP BY
		ct.TestId, ct.TestName


--Shared reports
SELECT 
		ct.TestId, ct.TestName, COUNT(urswu.SharedReportId)
	FROM
		dbo.CustTest ct
		INNER JOIN dbo.User_ReportSharedWithUser urswu ON urswu.TestId = ct.TestId
	WHERE
		urswu.SharedWithUserId = @UserId AND ct.Status=1 AND urswu.Status=1
	GROUP BY
		ct.TestId, ct.TestName
END





GO
