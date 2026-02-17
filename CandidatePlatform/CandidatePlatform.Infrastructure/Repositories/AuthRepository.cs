using CandidatePlatform.Core.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CandidatePlatform.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly string _connectionString;

    public AuthRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<UserRecord?> GetUserByEmailAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // AccountMasterSettings table does not exist in the migration DB schema.
        // Feature flags (CompletionTimeFlag, WindowViolation) are hardcoded as enabled (1)
        // since they control UI visibility of flag columns.
        var sql = @"
            SELECT
                u.UserId,
                u.CustomerId,
                u.FirstName AS UserName,
                u.Email,
                u.PasswordHash,
                u.RoleId,
                ISNULL(u.AccountType, 1) AS AccountType,
                u.Status,
                1 AS IsCompletionTimeFlagEnabled,
                1 AS IsWindowsViolationEnabled
            FROM UserMaster u
            WHERE u.Email = @Email AND u.Status = 1";

        return await connection.QueryFirstOrDefaultAsync<UserRecord>(sql, new { Email = email });
    }
}
