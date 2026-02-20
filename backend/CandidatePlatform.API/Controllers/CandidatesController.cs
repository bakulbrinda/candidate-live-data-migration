using System.Security.Claims;
using System.Text.Json;
using CandidatePlatform.Core.DTOs;
using CandidatePlatform.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CandidatePlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateRepository _candidateRepository;

    public CandidatesController(ICandidateRepository candidateRepository)
    {
        _candidateRepository = candidateRepository;
    }

    private long GetUserId() =>
        long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    private long GetCustomerId() =>
        long.Parse(User.FindFirst("CustomerId")?.Value ?? "0");

    private long GetAccountType() =>
        long.Parse(User.FindFirst("AccountType")?.Value ?? "1");

    [HttpPost("live-data")]
    public async Task<IActionResult> GetLiveData([FromBody] LiveDataRequestDto request)
    {
        var userId = GetUserId();

        // Business logic from CandidateModel.GetMyTestsReportData():
        // Force TimeFlag to -1 when viewing all tests
        var timeFlag = request.TimeFlag;
        if (request.TestId == -1)
            timeFlag = -1;

        // TestStatus mapping — from reference CandidateModel.cs lines 152-175
        var testStatus = request.TestStatus;
        int mfrTestStatus = -1;

        switch (testStatus)
        {
            case "Test Status (All)":
                testStatus = "-1";
                break;
            case "Completed":
                testStatus = "Complete";
                mfrTestStatus = 8;
                break;
            case "Test Left":
                testStatus = "Incomplete";
                mfrTestStatus = 8;
                break;
            case "Terminated":
                testStatus = "Terminated";
                mfrTestStatus = 8;
                break;
            case "Suspended":
                testStatus = "Incomplete";
                mfrTestStatus = 0;
                break;
        }

        // Default date range: last 90 days
        var startDate = request.StartDate ?? DateTime.UtcNow.AddDays(-90);
        var endDate = request.EndDate ?? DateTime.UtcNow.AddDays(1);

        var (dataTable, totalRecords) = await _candidateRepository.GetLiveDataReportAsync(
            userId, request.TestId, testStatus, request.CandidateStatus,
            mfrTestStatus, startDate, endDate,
            request.Search ?? "", request.Start, request.Length,
            request.Order, request.OrderDirction,
            request.DepartmentId, request.JobRoleId, timeFlag);

        // Transform DataTable rows to DTOs — replicates CandidateModel.cs lines 181-313
        var reports = new List<CandidateReportDto>();
        var categoryCache = new Dictionary<long, List<PerformanceCategoryDto>>();

        foreach (System.Data.DataRow r in dataTable.Rows)
        {
            var testId = Convert.ToInt64(r["TestId"]);

            // Performance category cache per test (same pattern as reference)
            if (!categoryCache.ContainsKey(testId))
            {
                categoryCache[testId] = await _candidateRepository.GetPerformanceCategoriesAsync(testId);
            }
            var categories = categoryCache[testId];

            var candidateScore = Convert.ToDecimal(r["CandidateTestResult"]);
            var testScore = Convert.ToDecimal(r["TotalScore"]);
            var cutOff = Convert.ToInt32(r["CutOff"]);
            var wv = Convert.ToInt32(r["WindowViolation"]);

            // Percentage calculation — CandidateModel.cs lines 235-242
            decimal percentage = 0;
            if (candidateScore >= 0 && testScore != 0)
                percentage = Math.Round((candidateScore * 100) / testScore);

            // TestStatus derivation — CandidateModel.cs lines 226-255
            var rawTestStatus = (r["TestStatus"].ToString() ?? "Complete").ToUpper();
            var rawMfr = r["MFRTestStatus"].ToString();
            string displayTestStatus;

            if (rawTestStatus == "INCOMPLETE" && rawMfr != "8" && rawMfr != "0")
                displayTestStatus = "In Progress";
            else if (rawTestStatus == "INCOMPLETE" && rawMfr == "8")
                displayTestStatus = "Test Left";
            else if (rawTestStatus == "COMPLETE" && rawMfr == "8")
                displayTestStatus = "Completed";
            else if (rawTestStatus == "TERMINATED" && rawMfr == "8")
                displayTestStatus = "Terminated";
            else
                displayTestStatus = r["TestStatus"].ToString() ?? "";

            // Second pass: days-based override — CandidateModel.cs lines 246-255
            int daysSinceAttempt = (DateTime.UtcNow - Convert.ToDateTime(r["AttemptedOn"])).Days;
            if (displayTestStatus.ToUpper() == "INCOMPLETE" && daysSinceAttempt < 3)
                displayTestStatus = "In Progress";
            else if (displayTestStatus == "Incomplete" && rawMfr == "0" && daysSinceAttempt >= 3)
                displayTestStatus = "Suspended";

            // AppearedOn formatting
            var attemptedOn = Convert.ToDateTime(r["AttemptedOn"]);
            var appearedOnString = attemptedOn.ToString("dd-MMM-yyyy hh:mm tt");

            // Performance category match — CandidateModel.cs line 257
            var perfCategory = categories.FirstOrDefault(
                c => c.Minpercentage <= percentage && c.Maxpercentage >= percentage);

            var dto = new CandidateReportDto
            {
                TestId = testId,
                TestInvitationId = Convert.ToInt64(r["TestInvitationID"]),
                CandidateStatusId = Convert.ToInt64(r["CandidateStatusId"]),
                TestName = r["TestName"].ToString() ?? "",
                FullName = r["FullName"].ToString() ?? "",
                EmailId = r["CandidateEmail"].ToString() ?? "",
                DepartmentId = Convert.ToInt64(r["DepartmentID"]),
                JobRoleId = Convert.ToInt64(r["JobRoleID"]),
                CandidateScore = candidateScore,
                TestScore = testScore,
                Score = candidateScore + "/ " + testScore,
                Percentage = percentage,
                ResultStatus = percentage >= cutOff ? "PASS" : "FAIL",
                ReportStatus = rawMfr ?? "",
                CutOff = cutOff,
                IsRead = Convert.ToInt32(r["IsRead"]),
                // TV is forced to 0 when WV == 0 — CandidateModel.cs line 218
                WV = wv,
                TV = wv == 0 ? 0 : Convert.ToInt32(r["TimeViolation"]),
                FinisherFlag = Convert.ToInt32(r["FinisherFlag"]),
                TimeTaken = Convert.ToInt32(r["TimeTaken"]),
                IsReattemptAllowed = Convert.ToInt32(r["IsReattemptAllowed"]),
                ProctoringImages = Convert.ToInt32(r["ProctoringImages"]),
                ViolatedProctoringImages = Convert.ToInt32(r["ViolatedProctoringImages"]),
                AppearedOn = attemptedOn,
                AppearedOnString = appearedOnString,
                TestStatus = displayTestStatus,
                PerformanceCategories = perfCategory,
                EvaluateReportManually = Convert.ToInt32(r["EvaluateReportManually"]),
                ReportReviewStatus = Convert.ToInt32(r["ReportReviewStatus"]),
                ImageProctoring = Convert.ToInt32(r["ImageProctoring"]),
                VideoProctoring = Convert.ToInt32(r["VideoProctoring"]),
                ImageProctoringColorFlag = r["ImageProctoringColorFlag"]?.ToString() ?? "Green"
            };

            reports.Add(dto);
        }

        // EarlyFinishTime/LateFinishTime enrichment — only when TestId == -1
        // CandidateModel.cs lines 273-307
        if (request.TestId == -1 && reports.Count > 0)
        {
            var invitationIds = reports.Select(r => r.TestInvitationId.ToString());
            var idsString = string.Join(",", invitationIds);
            var timeFlagJson = await _candidateRepository.GetTimeFlagDataAsync(idsString);
            var avgTimeData = JsonSerializer.Deserialize<List<TestAverageTimeModel>>(
                timeFlagJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<TestAverageTimeModel>();

            foreach (var report in reports)
            {
                var match = avgTimeData.FirstOrDefault(
                    x => x.Testinvitationid == report.TestInvitationId);
                if (match != null)
                {
                    report.EarlyFinishTime = match.LowerBound;
                    report.LateFinishTime = match.UpperBound;
                }
                else
                {
                    report.EarlyFinishTime = -1;
                    report.LateFinishTime = -1;
                }
            }
        }

        var response = new LiveDataResponseDto
        {
            Draw = request.Draw,
            RecordsTotal = totalRecords,
            RecordsFiltered = totalRecords,
            Data = reports,
            Error = ""
        };

        return Ok(response);
    }

    [HttpGet("tests")]
    public async Task<IActionResult> GetTests()
    {
        var userId = GetUserId();
        var dataTable = await _candidateRepository.GetTestsByUserIdAsync(userId);

        var tests = new List<TestDropdownDto>();
        foreach (System.Data.DataRow row in dataTable.Rows)
        {
            tests.Add(new TestDropdownDto
            {
                TestId = Convert.ToInt64(row["TestId"]),
                TestName = row["TestName"].ToString() ?? "",
                IsSharedTest = Convert.ToInt32(row["Owner"])
            });
        }

        return Ok(tests);
    }

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var accountType = GetAccountType();
        if (accountType != 2)
            return Ok(new List<DepartmentDto>());

        var customerId = GetCustomerId();
        var departments = await _candidateRepository.GetDepartmentsAsync(customerId);
        return Ok(departments);
    }

    [HttpGet("job-roles")]
    public async Task<IActionResult> GetJobRoles()
    {
        var accountType = GetAccountType();
        if (accountType != 2)
            return Ok(new List<JobRoleDto>());

        var customerId = GetCustomerId();
        var jobRoles = await _candidateRepository.GetJobRolesAsync(customerId);
        return Ok(jobRoles);
    }

    [HttpGet("statuses")]
    public async Task<IActionResult> GetStatuses()
    {
        var customerId = GetCustomerId();
        var statuses = await _candidateRepository.GetCandidateStatusesAsync(customerId);
        return Ok(statuses);
    }
}
