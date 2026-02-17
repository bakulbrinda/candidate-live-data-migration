namespace CandidatePlatform.Core.DTOs;

public class LiveDataRequestDto
{
    public int Draw { get; set; }
    public int Start { get; set; }
    public int Length { get; set; } = 50;
    public long TestId { get; set; } = -1;
    public string Search { get; set; } = string.Empty;
    public string TestStatus { get; set; } = "Test Status (All)";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Order { get; set; } = "0";
    public string OrderDirction { get; set; } = "desc";
    public long CandidateStatus { get; set; } = -1;
    public long DepartmentId { get; set; } = -1;
    public long JobRoleId { get; set; } = -1;
    public long TimeFlag { get; set; } = -1;
}

public class LiveDataResponseDto
{
    public int Draw { get; set; }
    public int RecordsTotal { get; set; }
    public int RecordsFiltered { get; set; }
    public List<CandidateReportDto> Data { get; set; } = new();
    public string Error { get; set; } = string.Empty;
}

public class CandidateReportDto
{
    public long TestId { get; set; }
    public long TestInvitationId { get; set; }
    public long CandidateStatusId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public long DepartmentId { get; set; }
    public long JobRoleId { get; set; }
    public decimal CandidateScore { get; set; }
    public decimal TestScore { get; set; }
    public string Score { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public string ReportStatus { get; set; } = string.Empty;
    public int CutOff { get; set; }
    public int IsRead { get; set; }
    public int WV { get; set; }
    public int TV { get; set; }
    public int FinisherFlag { get; set; }
    public int TimeTaken { get; set; }
    public int IsReattemptAllowed { get; set; }
    public int ProctoringImages { get; set; }
    public int ViolatedProctoringImages { get; set; }
    public DateTime AppearedOn { get; set; }
    public string AppearedOnString { get; set; } = string.Empty;
    public string TestStatus { get; set; } = string.Empty;
    public PerformanceCategoryDto? PerformanceCategories { get; set; }
    public int EvaluateReportManually { get; set; }
    public int ReportReviewStatus { get; set; }
    public int ImageProctoring { get; set; }
    public int VideoProctoring { get; set; }
    public string ImageProctoringColorFlag { get; set; } = "Green";
    public int? EarlyFinishTime { get; set; }
    public int? LateFinishTime { get; set; }
}

public class PerformanceCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Minpercentage { get; set; }
    public decimal Maxpercentage { get; set; }
}

public class TestDropdownDto
{
    public long TestId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public int IsSharedTest { get; set; }
}

public class DepartmentDto
{
    public long DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}

public class JobRoleDto
{
    public long JobRoleId { get; set; }
    public string JobRoleName { get; set; } = string.Empty;
}

public class CandidateStatusDto
{
    public long CandidateStatusId { get; set; }
    public string CandidateStatus { get; set; } = string.Empty;
}

public class TestAverageTimeModel
{
    public long Testinvitationid { get; set; }
    public long Testid { get; set; }
    public int AvgTestTime { get; set; }
    public int? LowerBound { get; set; }
    public int? UpperBound { get; set; }
}
