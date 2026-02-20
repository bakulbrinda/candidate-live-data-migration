/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_SharedTestUserCountForUserId]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO





-- =============================================
-- Author:		Nilesh Pethani
-- Create date: 12-April-2018
-- Description:	Return the list of all shared test users with appeared candidate count for UserId
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_SharedTestUserCountForUserId] 
	@ShareTestWithUserId bigint
AS
BEGIN
	--SELECT DISTINCT
	--	um.UserId, um.Email, COUNT(ct2.CandidateTestID) TestTaken
	--FROM
	--	dbo.ShareTestWithUsers stwu
	--	INNER JOIN dbo.UserMaster um ON stwu.UserId = um.UserId
	--	INNER JOIN dbo.ShareTestAccessMapping stam ON stwu.SharedTestId = stam.SharedTestId		
	--	LEFT JOIN dbo.TestInvitaions ti ON stwu.TestId = ti.TestID
	--	LEFT JOIN dbo.CandidateTest ct2 ON ti.TestInvitationID = ct2.TestInvitationID

	--WHERE
	--	stwu.ShareTestWithUserId = @ShareTestWithUserId AND stwu.Status = 1
	--	AND 
	--	stam.UserAccessId = 4 AND stam.Status = 1		
	--GROUP BY
	--	um.UserId, um.Email
	--ORDER BY 
	--	um.Email

	SELECT DISTINCT
		um.UserId, um.Email, COUNT(ct2.CandidateTestID) TestTaken
	FROM
		dbo.TestAccess stwu
		INNER JOIN dbo.UserMaster um ON stwu.SharedByUserId = um.UserId
		INNER JOIN dbo.TestAccessPermissionMapping stam ON stwu.TestAccessId = stam.TestAccessId		
		LEFT JOIN dbo.TestInvitaions ti ON stwu.TestId = ti.TestID
		LEFT JOIN dbo.CandidateTest ct2 ON ti.TestInvitationID = ct2.TestInvitationID
	WHERE
		stwu.UserId = @ShareTestWithUserId AND stwu.Status = 1 AND stwu.Owner = 0
		AND 
		stam.ViewReports = 1 AND stam.Status = 1		
	GROUP BY
		um.UserId, um.Email
	ORDER BY 
		um.Email
END
GO
