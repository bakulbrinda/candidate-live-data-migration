/************************************************************************************
SP Description:  Fetch TimeFlag based on testinvitations set as parameter
Revision History:
RevisionID	Date		Changed By		Change Description
1.0			20/03/2025	Ayan Banerjee   Initial Creation
1.1			27/03/2025	Divya Trivedi   Remove temp table
EXEC [dbo].[IMMVC_TimeFlagreturn] "3092501,3091850,3091840,3091760,3091678,3091621,3091620,3091155,3090978,3090232" 
*************************************************************************************/

CREATE OR ALTER Procedure [dbo].[IMMVC_TimeFlagreturn]
@testinvitationId NVARCHAR(max)
AS
BEGIN TRY
    SELECT 
        ti.testinvitationid,
        ct.testid,
        ct.AvgTestTime,
        CEILING(ct.AvgTestTime * 0.7) AS lowerBound,
        CEILING(ct.AvgTestTime * 1.3) AS upperBound 
    FROM Testinvitaions ti 
    INNER JOIN CustTest ct ON ti.testid = ct.testid
    WHERE ti.TestInvitationId IN (
        SELECT CAST(Item AS BIGINT) 
        FROM dbo.SplitString(@testinvitationId, ',')
    )
    FOR JSON PATH;
END TRY
BEGIN CATCH
	INSERT INTO dbo.ErrorLog (SPName,ErrorDesc,TmeStamp, OtherInfo)
	SELECT ERROR_PROCEDURE(),ERROR_MESSAGE(),(SELECT DATEadd(minute,330,GetUTCdate())),'TestInvitationId=' + @testinvitationId
END CATCH
GO

