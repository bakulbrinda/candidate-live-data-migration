using System.Data;
using CandidatePlatform.Core.DTOs;

namespace CandidatePlatform.Core.Interfaces;

public interface ICandidateRepository
{
    Task<(DataTable Data, int TotalRecords)> GetLiveDataReportAsync(
        long userId, long testId, string testStatus, long candidateStatus,
        int mfrTestStatus, DateTime startDate, DateTime endDate,
        string search, int offset, int pageSize, string order,
        string orderDirection, long departmentId, long jobRoleId, long timeFlag);

    Task<DataTable> GetTestsByUserIdAsync(long userId);

    Task<string> GetTimeFlagDataAsync(string testInvitationIds);

    Task<List<PerformanceCategoryDto>> GetPerformanceCategoriesAsync(long testId);

    Task<List<DepartmentDto>> GetDepartmentsAsync(long customerId);

    Task<List<JobRoleDto>> GetJobRolesAsync(long customerId);

    Task<List<CandidateStatusDto>> GetCandidateStatusesAsync(long customerId);
}
