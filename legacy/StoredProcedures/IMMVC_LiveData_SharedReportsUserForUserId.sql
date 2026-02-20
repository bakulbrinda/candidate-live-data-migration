/****** Object:  StoredProcedure [dbo].[IMMVC_LiveData_SharedReportsUserForUserId]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




-- =============================================
-- Author:		Nilesh Pethani
-- Create date: 12-April-2018
-- Description:	Return the list of all shared test users with appeared candidate count for UserId
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_LiveData_SharedReportsUserForUserId] 
	@Userid bigint
AS
BEGIN
	SELECT 
		um.UserId, um.Email, COUNT(urswu.SharedReportId) TestTaken
	FROM
		dbo.User_ReportSharedWithUser urswu
		INNER JOIN dbo.UserMaster um ON urswu.SharedByUserId = um.UserId
	WHERE
		urswu.SharedWithUserId = @Userid
		AND 
		urswu.Status = 1
	GROUP BY
		um.UserId, um.Email
	ORDER BY
		um.Email desc

END
GO
