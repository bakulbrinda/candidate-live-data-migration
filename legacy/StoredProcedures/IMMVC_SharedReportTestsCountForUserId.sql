/****** Object:  StoredProcedure [dbo].[IMMVC_SharedReportTestsCountForUserId]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




-- =============================================
-- Author:		Nilesh Pethani
-- Create date: 05-April-2018
-- Description:	Return the list of all tests with appeared candidate count for shared reports
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_SharedReportTestsCountForUserId] 
	@ShareReportsWithUserId bigint,
	@ShareReportsByUserId bigint = -1
AS
BEGIN
	--DECLARE @UserId bigint = 69091

	SELECT 
		ct3.TestId, ct3.TestName, COUNT(ct.CandidateTestID) TestTaken
	FROM
		dbo.User_ReportSharedWithUser urswu		
		INNER JOIN dbo.CustTest ct3 ON urswu.TestId = ct3.TestId
		INNER JOIN dbo.CandidateTest ct ON urswu.TestInvitationId = ct.TestInvitationID		
	WHERE
		urswu.SharedWithUserId = @ShareReportsWithUserId
		AND urswu.Status = 1	
		AND (@ShareReportsByUserId = -1 OR urswu.SharedByUserId = @ShareReportsByUserId)
	GROUP BY 
		ct3.TestId, ct3.TestName
	ORDER BY
		ct3.TestName
	
END
GO
