/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_SharedTestCountForUserId]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		Nilesh Pethani
-- Create date: 05-April-2018
-- Description:	Return the list of all shared tests with appeared candidate count for UserId
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_SharedTestCountForUserId] 
	@ShareTestWithUserId bigint,
	@UserId bigint = -1
AS
BEGIN
	--DECLARE @UserId bigint = 69091
	--Edited By vijay for test multi share new table
	SELECT DISTINCT
		ct.TestName, ct.TestId, COUNT(ct2.CandidateTestID) TestTaken
	FROM
		--dbo.ShareTestWithUsers stwu
		--INNER JOIN dbo.ShareTestAccessMapping stam ON stwu.SharedTestId = stam.SharedTestId
		dbo.TestAccess ta
		INNER JOIN dbo.TestAccessPermissionMapping tapm ON ta.TestAccessId = tapm.TestAccessId AND ta.Owner=0
		INNER JOIN dbo.CustTest ct ON ta.TestId = ct.TestId
		LEFT JOIN dbo.TestInvitaions ti ON ct.TestId = ti.TestID
		LEFT JOIN dbo.CandidateTest ct2 ON ti.TestInvitationID = ct2.TestInvitationID
	WHERE
		ta.UserId = @ShareTestWithUserId AND ta.Status = 1 AND ta.Owner = 0
		AND 
		tapm.ViewReports = 1 AND ta.Status = 1
		AND 
		(@UserId = -1 OR ta.SharedByUserId = @UserId)
	GROUP BY
		ct.TestName, ct.TestId
	ORDER BY 
		ct.TestName
END
GO
