using System.Data;
using CandidatePlatform.Core.DTOs;
using CandidatePlatform.Core.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CandidatePlatform.Infrastructure.Repositories;

public class CandidateRepository : ICandidateRepository
{
    private readonly string _connectionString;

    public CandidateRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<(DataTable Data, int TotalRecords)> GetLiveDataReportAsync(
        long userId, long testId, string testStatus, long candidateStatus,
        int mfrTestStatus, DateTime startDate, DateTime endDate,
        string search, int offset, int pageSize, string order,
        string orderDirection, long departmentId, long jobRoleId, long timeFlag)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // Get AvgTestTime for time flag threshold calculation
        // (matches SP logic: CEILING(AvgTestTime * 0.7) and CEILING(AvgTestTime * 1.3))
        long avgTestTime = 0;
        if (testId > 0)
        {
            avgTestTime = await connection.ExecuteScalarAsync<long?>(
                "SELECT ISNULL(AvgTestTime, 0) FROM CustTest WHERE TestId = @TestId",
                new { TestId = testId }) ?? 0;
        }
        long lowerBound = (long)Math.Ceiling(avgTestTime * 0.7);
        long upperBound = (long)Math.Ceiling(avgTestTime * 1.3);

        // Build WHERE clause — matches IMMVC_LiveData_Report SP logic
        var whereClause = @"
            WHERE ta.UserId = @UserId
              AND (ct.AttemptedOn BETWEEN @StartDate AND @EndDate)
              AND c.Status = 1
              AND ta.Status = 1
              AND (@TestId = -1 OR ta.TestId = @TestId)
              AND (@TestStatus = '-1' OR ct.TestStatus = @TestStatus)
              AND (@CandidateStatus = -1 OR ct.CandidateStatusId = @CandidateStatus
                   OR (@CandidateStatus = 0 AND ct.CandidateStatusId IS NULL))
              AND (@MFRTestStatus = -1 OR ct.MFRTestStatus = @MFRTestStatus)
              AND (@Search = '' OR ti.CandidateEmail LIKE '%' + @Search + '%'
                   OR ti.FullName LIKE '%' + @Search + '%')
              AND (@DepartmentId = -1 OR tis.DepartmentId = @DepartmentId)
              AND (@JobRoleId = -1 OR tis.JobRoleId = @JobRoleId)
              AND (
                  @TimeFlag = -1
                  OR (@TimeFlag = 0 AND ct.TotalTime <= @LowerBound)
                  OR (@TimeFlag = 1 AND ct.TotalTime > @UpperBound)
              )";

        var fromClause = @"
            FROM dbo.TestAccess ta
            INNER JOIN dbo.CustTest c ON c.TestId = ta.TestId
            INNER JOIN dbo.TestInvitaion ti ON c.TestId = ti.TestID
            LEFT  JOIN dbo.TestInvitationSettings tis ON tis.TestInvitationID = ti.TestInvitationID
            INNER JOIN dbo.CandidateTest ct ON ct.TestInvitationID = ti.TestInvitationID";

        var parameters = new
        {
            UserId = userId,
            TestId = testId,
            TestStatus = testStatus,
            CandidateStatus = candidateStatus,
            MFRTestStatus = mfrTestStatus,
            StartDate = startDate,
            EndDate = endDate,
            Search = search ?? "",
            Offset = offset,
            PageSize = pageSize,
            DepartmentId = departmentId,
            JobRoleId = jobRoleId,
            TimeFlag = timeFlag,
            LowerBound = lowerBound,
            UpperBound = upperBound
        };

        // Get total count
        var countSql = $"SELECT COUNT(ct.CandidateTestID) {fromClause} {whereClause}";
        var totalRecords = await connection.ExecuteScalarAsync<int>(countSql, parameters);

        // Build ORDER BY
        var orderBy = (order, orderDirection.ToLower()) switch
        {
            ("0", "asc") => "ct.AttemptedOn ASC",
            ("0", "desc") => "ct.AttemptedOn DESC",
            ("5", "asc") => "ct.CandidateTestResult ASC",
            ("5", "desc") => "ct.CandidateTestResult DESC",
            _ => "ct.AttemptedOn DESC"
        };

        // Get data — select columns matching original SP output
        var dataSql = $@"
            SELECT
                ISNULL(c.TestName, '') AS TestName,
                c.TestId,
                ISNULL(c.CutOff, 40) AS CutOff,
                ISNULL(ti.FullName, '') AS FullName,
                ISNULL(ti.CandidateEmail, '') AS CandidateEmail,
                ISNULL(ti.IsReattemptAllowed, 0) AS IsReattemptAllowed,
                ISNULL(ct.TestStatus, 'Complete') AS TestStatus,
                ISNULL(ct.CandidateTestResult, 0) AS CandidateTestResult,
                ISNULL(ct.TotalScore, 0) AS TotalScore,
                ISNULL(ct.IsRead, 0) AS IsRead,
                ISNULL(ct.WindowViolation, 0) AS WindowViolation,
                ISNULL(ct.TimeViolation, 0) AS TimeViolation,
                ISNULL(ct.TestInvitationID, 0) AS TestInvitationID,
                ISNULL(ct.AttemptedOn, GETUTCDATE()) AS AttemptedOn,
                ISNULL(ct.ProctoringImages, 0) AS ProctoringImages,
                ISNULL(ct.ViolatedProctoringImages, 0) AS ViolatedProctoringImages,
                ISNULL(ct.MFRTestStatus, 8) AS MFRTestStatus,
                ISNULL(ct.CandidateStatusId, 0) AS CandidateStatusId,
                ISNULL(ct.ReportReviewStatus, 0) AS ReportReviewStatus,
                ISNULL(ti.EvaluateReportManually, 0) AS EvaluateReportManually,
                ISNULL(ct.ImageProctoringFlag, 0) AS ImageProctoringFlag,
                ISNULL(tis.DepartmentId, 0) AS DepartmentID,
                ISNULL(tis.JobRoleId, 0) AS JobRoleID,
                ISNULL(tis.VideoProctoring, 0) AS VideoProctoring,
                ISNULL(tis.ImageProctoring, 1) AS ImageProctoring,
                ISNULL(ct.ImageProctoringColorFlag, 'Green') AS ImageProctoringColorFlag,
                CASE
                    WHEN ct.TotalTime <= @LowerBound THEN 0
                    WHEN ct.TotalTime > @UpperBound THEN 1
                    ELSE -1
                END AS FinisherFlag,
                ISNULL(ct.TotalTime, 0) AS TimeTaken
            {fromClause}
            {whereClause}
            ORDER BY {orderBy}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var reader = await connection.ExecuteReaderAsync(dataSql, parameters);
        var dataTable = new DataTable();
        dataTable.Load(reader);

        return (dataTable, totalRecords);
    }

    public async Task<DataTable> GetTestsByUserIdAsync(long userId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT
                c.TestId,
                c.TestName,
                ISNULL(ta.Owner, 0) AS Owner
            FROM CustTest c
            INNER JOIN TestAccess ta ON ta.TestId = c.TestId
            WHERE ta.UserId = @UserId
              AND c.Status = 1
              AND ta.Status = 1
            ORDER BY c.TestName";

        var reader = await connection.ExecuteReaderAsync(sql, new { UserId = userId });
        var dt = new DataTable();
        dt.Load(reader);
        return dt;
    }

    public async Task<string> GetTimeFlagDataAsync(string testInvitationIds)
    {
        if (string.IsNullOrWhiteSpace(testInvitationIds))
            return "[]";

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // Replicate IMMVC_TimeFlagreturn SP logic:
        // Split comma-separated IDs, join to CustTest for AvgTestTime,
        // compute lowerBound/upperBound per invitation
        var sql = @"
            SELECT
                ti.TestInvitationID AS testinvitationid,
                c.TestId AS testid,
                ISNULL(c.AvgTestTime, 0) AS AvgTestTime,
                CEILING(ISNULL(c.AvgTestTime, 0) * 0.7) AS lowerBound,
                CEILING(ISNULL(c.AvgTestTime, 0) * 1.3) AS upperBound
            FROM TestInvitaion ti
            INNER JOIN CustTest c ON c.TestId = ti.TestID
            WHERE ti.TestInvitationID IN (SELECT CAST(value AS BIGINT) FROM STRING_SPLIT(@Ids, ','))
            FOR JSON PATH";

        var result = await connection.ExecuteScalarAsync<string>(sql, new { Ids = testInvitationIds });
        return result ?? "[]";
    }

    public async Task<List<PerformanceCategoryDto>> GetPerformanceCategoriesAsync(long testId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT
                PerformanceCategory AS Name,
                ISNULL(Color, '000000') AS Color,
                ISNULL(MinPercentage, 0) AS Minpercentage,
                ISNULL(MaxPercentage, 100) AS Maxpercentage
            FROM ReportPerformanceCategory
            WHERE TestId = @TestId AND Status = 1
            ORDER BY MinPercentage";

        var result = await connection.QueryAsync<PerformanceCategoryDto>(sql, new { TestId = testId });
        return result.ToList();
    }

    public async Task<List<DepartmentDto>> GetDepartmentsAsync(long customerId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT DepartmentId, DepartmentName
            FROM Department
            WHERE CustomerId = @CustomerId AND Status = 1
            ORDER BY DepartmentName";

        var result = await connection.QueryAsync<DepartmentDto>(sql, new { CustomerId = customerId });
        return result.ToList();
    }

    public async Task<List<JobRoleDto>> GetJobRolesAsync(long customerId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT JobRoleId, JobRoleName
            FROM JobRole
            WHERE CustomerId = @CustomerId AND Status = 1
            ORDER BY JobRoleName";

        var result = await connection.QueryAsync<JobRoleDto>(sql, new { CustomerId = customerId });
        return result.ToList();
    }

    public async Task<List<CandidateStatusDto>> GetCandidateStatusesAsync(long customerId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT CandidateStatusId, CandidateStatus
            FROM CandidateStatusMaster
            WHERE CustomerId = @CustomerId AND Status = 1
            ORDER BY CandidateStatus";

        var result = await connection.QueryAsync<CandidateStatusDto>(sql, new { CustomerId = customerId });
        return result.ToList();
    }
}
