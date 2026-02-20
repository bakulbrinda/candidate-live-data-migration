/************************************************************************************
SP Description:  Fetch TimeFlag based on testinvitations set as parameter
Revision History:
RevisionID  Date        Changed By      Change Description
1.0         20/03/2025  Ayan Banerjee   Initial Creation
1.1         27/03/2025  Divya Trivedi   Remove temp table
1.2         Migration   Migration team  Fix table name TestInvitaion (singular),
                                        replace dbo.SplitString with STRING_SPLIT (SQL 2016+ built-in)
EXEC [dbo].[IMMVC_TimeFlagreturn] '3092501,3091850,3091840'
*************************************************************************************/

CREATE OR ALTER PROCEDURE [dbo].[IMMVC_TimeFlagreturn]
@testinvitationId NVARCHAR(max)
AS
BEGIN TRY
    SELECT
        ti.TestInvitationID AS testinvitationid,
        ct.TestId AS testid,
        ISNULL(ct.AvgTestTime, 0) AS AvgTestTime,
        CEILING(ISNULL(ct.AvgTestTime, 0) * 0.7) AS lowerBound,
        CEILING(ISNULL(ct.AvgTestTime, 0) * 1.3) AS upperBound
    FROM dbo.TestInvitaion ti
    INNER JOIN dbo.CustTest ct ON ti.TestID = ct.TestId
    WHERE ti.TestInvitationID IN (
        SELECT CAST(value AS BIGINT)
        FROM STRING_SPLIT(@testinvitationId, ',')
    )
    FOR JSON PATH;
END TRY
BEGIN CATCH
    INSERT INTO dbo.ErrorLog (SPName, ErrorDesc, TmeStamp, OtherInfo)
    SELECT ERROR_PROCEDURE(), ERROR_MESSAGE(),
           DATEADD(minute, 330, GETUTCDATE()),
           'TestInvitationId=' + @testinvitationId
END CATCH
GO
