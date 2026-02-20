/****** Object:  StoredProcedure [dbo].[IMMVC_AuthenticateUser_PasswordHash] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:  Migration Team
-- Description: Authenticate user by email for JWT migration.
--              Simplified from legacy IMMVC_AuthenticateUser:
--              - Removed ImPayment_CustomerSubscriptions / Impayment_Locks (not in migration schema)
--              - Removed v_UserMaster VIEW dependency (reads UserMaster directly)
--              - Removed ErrorLog CATCH (ErrorLog table now exists but kept minimal)
--              - PasswordHash column used instead of legacy encrypted Password
-- NOTE: The .NET 8 AuthRepository does NOT call this SP at runtime.
--       BCrypt verification happens in C# (BCrypt.Net.BCrypt.Verify).
--       This SP is provided for reference / manual testing only.
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_AuthenticateUser_PasswordHash]
    @Email NVARCHAR(256),
    @HasTests INT = 0 OUT,
    @TotalTests BIGINT = NULL OUT
AS
BEGIN TRY

    -- Return user record for BCrypt verification in application layer
    SELECT TOP 1
        ISNULL(UserId, 0)           AS UserId,
        ISNULL(CustomerId, 0)       AS CustomerId,
        ISNULL(FirstName, '')       AS UserName,
        ISNULL(Email, '')           AS LoginEmail,
        ISNULL(PasswordHash, '')    AS PasswordHash,
        ISNULL(RoleId, 1)           AS RoleId,
        ISNULL(AccountType, 1)      AS AccountTypeId,
        ISNULL(Status, 0)           AS Status
    FROM dbo.UserMaster
    WHERE Email = @Email
      AND Status = 1
    ORDER BY UserId ASC

    -- HasTests output
    IF EXISTS (
        SELECT 1 FROM dbo.CustTest ct
        INNER JOIN dbo.UserMaster um ON ct.UserID = um.UserId
        WHERE um.Email = @Email AND um.Status = 1 AND ct.Status = 1
    )
        SET @HasTests = 1
    ELSE
        SET @HasTests = 0

    -- TotalTests output (count of accessible tests)
    SET @TotalTests = (
        SELECT COUNT(*)
        FROM dbo.CustTest ct
        INNER JOIN dbo.UserMaster um ON ct.UserID = um.UserId
        WHERE um.Email = @Email AND um.Status = 1 AND ct.Status = 1
    )

END TRY
BEGIN CATCH
    INSERT INTO dbo.ErrorLog (SPName, ErrorDesc, TmeStamp, OtherInfo)
    SELECT ERROR_PROCEDURE(), ERROR_MESSAGE(),
           DATEADD(minute, 330, GETUTCDATE()),
           'Email=' + ISNULL(@Email, '')
END CATCH
GO
