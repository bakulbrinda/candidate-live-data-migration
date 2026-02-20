using iMocha.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace iMocha.Web.Areas.Analytics.Models
{
    public class AdvancedSearchApiRequestModel
    {
       public string Search { get; set; }
        public long? TestId { get; set; }
        public long DepartmentId { get; set; }
        public long JobRoleId { get; set; }
        public DateTime? AttemptedOnStartDate { get; set; }
        public DateTime? AttemptedOnEndDate { get; set; }
        public long? MfrReportStatus { get; set; }
        //public bool? IsTestStatusSuspended { get; set; }
        public int TestStatus { get; set; }
        public int CandidateStatusId { get; set; } //----added by vijay for candidate status on 4/7/2019
        public long? TestLinkId { get; set; }
        public string CandidateScore { get; set; } 
        public string Percentage { get; set; }
        public long? UserId { get; set; }
        public List<AdvancedSearchApiReqModelSectionFilters> Sections { get; set; }
        public int? PageNo { get; set; }
        public int? PageSize { get; set; }
        public string Order { get; set; }
        public string OrderDirection { get; set; }
        public bool IsForExportToExcel { get; set; }
        public int ExportToExcelFormat { get; set; } //-----0 old , 1 New -----

        public int IsRequestForSharedReport { get; set; }
        public string PCategory { get; set; } //added on 11-12-2018 specific for PerformanceCategory for excel!

        public int SectionExcel { get; set; }
        public string WVFlagRange { get; set; }
        //public string IPFlagRange { get; set; }
        public string IPFlagColor { get; set; }
        public int IsRequestForAllUsersReport { get; set; }
        public int EarlyFinishTime {  get; set; }
        public int LateFinishTime { get; set; }
        public string TestIds { get; set; }
        public List<long> TestLabelIds { get; set; }

        public AdvancedSearchApiRequestModel()
        {
            Search = string.Empty;
            TestId = null;
            DepartmentId = 0;
            JobRoleId = 0;
            TestStatus = -1;
            TestLinkId = null;
            CandidateScore = string.Empty;
            Percentage = string.Empty;
            AttemptedOnStartDate = null;
            AttemptedOnEndDate = null;
            UserId = 0;
            MfrReportStatus = null;
            // IsTestStatusSuspended = false;
            PageNo = 1;
            PageSize = 50;
            //Order = "AppearedOnUTC";
            //OrderDirection = "desc";
            IsForExportToExcel = false;
            PCategory = string.Empty;
            WVFlagRange = string.Empty;
            //IPFlagRange = string.Empty;
            IPFlagColor = string.Empty;
            EarlyFinishTime = -1;
			LateFinishTime = -1;
		}
    }

    public class ESSearchApiRequestModel
    {
        public string Search { get; set; }
        public string TestId { get; set; }
        public long DepartmentId { get; set; }
        public long JobRoleId { get; set; }
        public DateTime? AttemptedOnStartDate { get; set; }
        public DateTime? AttemptedOnEndDate { get; set; }
        public long? MfrReportStatus { get; set; }
        //public bool? IsTestStatusSuspended { get; set; }
        public int TestStatus { get; set; }
        public int CandidateStatusId { get; set; } //----added by vijay for candidate status on 4/7/2019
        public long? TestLinkId { get; set; }
        public string CandidateScore { get; set; }
        public string Percentage { get; set; }
        public long? UserId { get; set; }
        public List<AdvancedSearchApiReqModelSectionFilters> Sections { get; set; }
        public int? PageNo { get; set; }
        public int? PageSize { get; set; }
        public string Order { get; set; }
        public string OrderDirection { get; set; }
        public bool IsForExportToExcel { get; set; }
        public int ExportToExcelFormat { get; set; } //-----0 old , 1 New -----

        public int IsRequestForSharedReport { get; set; }
        public string PCategory { get; set; } //added on 11-12-2018 specific for PerformanceCategory for excel!

        public int SectionExcel { get; set; }
        public string WVFlagRange { get; set; }
        //public string IPFlagRange { get; set; }
        public string IPFlagColor { get; set; }
        public int IsRequestForAllUsersReport { get; set; }
        public int EarlyFinishTime { get; set; }
        public int LateFinishTime { get; set; }
        public List<long> TestLabelIds { get; set; }

        public ESSearchApiRequestModel(AdvancedSearchApiRequestModel model)
        {
            Search = model.Search;
            //TestId = !string.IsNullOrEmpty(model.TestIds) ? model.TestIds : model.TestId?.ToString();
            TestId =
    (model.TestId.HasValue && model.TestId.Value != -1)
        ? model.TestId.Value.ToString()
        : (model.TestIds != null
            ? model.TestIds.ToString()
            : model.TestIds=="0"?"-2": "-1");
            DepartmentId = model.DepartmentId;
            JobRoleId = model.JobRoleId;
            AttemptedOnStartDate = model.AttemptedOnStartDate;
            AttemptedOnEndDate = model.AttemptedOnEndDate;
            MfrReportStatus = model.MfrReportStatus;
            TestStatus = model.TestStatus;
            CandidateStatusId = model.CandidateStatusId;
            TestLinkId = model.TestLinkId;
            CandidateScore = model.CandidateScore;
            Percentage = model.Percentage;
            UserId = model.UserId;
            Sections = model.Sections;
            PageNo = model.PageNo;
            PageSize = model.PageSize;
            Order = model.Order;
            OrderDirection = model.OrderDirection;
            IsForExportToExcel = model.IsForExportToExcel;
            ExportToExcelFormat = model.ExportToExcelFormat;
            IsRequestForSharedReport = model.IsRequestForSharedReport;
            PCategory = model.PCategory;
            SectionExcel = model.SectionExcel;
            WVFlagRange = model.WVFlagRange;
            IPFlagColor = model.IPFlagColor;
            IsRequestForAllUsersReport = model.IsRequestForAllUsersReport;
            EarlyFinishTime = model.EarlyFinishTime;
            LateFinishTime = model.LateFinishTime;
            TestLabelIds = model.TestLabelIds;


        }

        public ESSearchApiRequestModel()
        {
            Search = string.Empty;
            TestId = string.Empty;
            DepartmentId = 0;
            JobRoleId = 0;
            TestStatus = -1;
            TestLinkId = null;
            CandidateScore = string.Empty;
            Percentage = string.Empty;
            AttemptedOnStartDate = null;
            AttemptedOnEndDate = null;
            UserId = 0;
            MfrReportStatus = null;
            // IsTestStatusSuspended = false;
            PageNo = 1;
            PageSize = 50;
            //Order = "AppearedOnUTC";
            //OrderDirection = "desc";
            IsForExportToExcel = false;
            PCategory = string.Empty;
            WVFlagRange = string.Empty;
            //IPFlagRange = string.Empty;
            IPFlagColor = string.Empty;
            EarlyFinishTime = -1;
            LateFinishTime = -1;
        }
    }

    public class AdvancedSearchApiReqModelSectionFilters
    {
        public long? SectionId { get; set; }
        public string CandidateScore { get; set; } //commented by Rohit on 1-11-2018 //uncommented on 6-11-2018

        public AdvancedSearchApiReqModelSectionFilters()
        {
            SectionId = null;
            CandidateScore = string.Empty; //uncommented on 6-11-2018
        }
    }


    //API response model
    public class AdvancedSearchApiResponseModel
    {
        public int SC { get; set; }
        public string DC { get; set; }
        public List<AdvancedSearchGridData> Reports { get; set; }
        //public double? MPerFrmAllCndts { get; set; }
        public long? TRCnt { get; set; }
        public int? CPNo { get; set; }
        public int? TP { get; set; }
        public long? AvgTestTime { get; set; }

        public AdvancedSearchApiResponseModel()
        {
            SC = 0;
            DC = "-1";
            Reports = new List<AdvancedSearchGridData>();
            TRCnt = 0;
            CPNo = 0;
            TP = 0;
        }
    /*
    ResponseModel properties description

    SC : StatusCode
    DC :DescriptionCode
    Reports: actual grid data
    MPerFrmAllCndts: maximum percentage from all candidates
    TRCnt : Total records count
    CPNo : Current Page Number
    TP   :  Total pages
    */

    }

    public class AdvancedSearchGridData
    {


        public AdvancedSearchGridData()
        {
            Sections = new List<ASApiTestSectionsResponseModel>();
        }

        public long? TestId { get; set; }
        public string TestName { get; set; } = "";
        public long? TestInvitationId { get; set; }
        public long? CandidateStatusId { get; set; }
        public string EmailId { get; set; }
        public string FullName { get; set; }
        public string TestLinkName { get; set; } = "";
        public DateTime AppearedOnUTC { get; set; } //removed nullable
        public string AppearedOnString { get; set; }
        public string AppearedOnOnlyDate { get; set; }//added by Rohit on 26-11-2018
        public string AppearedOnOnlyTime { get; set; }//added by Rohit on 26-11-2018
        public int? TestDuration { get; set; }
        public int? TimeTaken { get; set; }
        public int? Questions { get; set; }
        public double? TestScore { get; set; }
        public double? CandidateScore { get; set; }
        public double? ActualScore { get; set; }
        public double? NegativeMark { get; set; }
        public double? Percentage { get; set; }
        public int? TestType { get; set; }
        public string TestStatus { get; set; }
        public int? ReportStatus { get; set; }
        public int? WV { get; set; }
        public int? TV { get; set; }
        public long? TestLabelId { get; set; }

        public int? ProctoringImages { get; set; }
        public int? ViolatedProctoringImages { get; set; }
        public int AllowReattempt { get; set; }
        public List<ASApiTestSectionsResponseModel> Sections { get; set; } 

        //--Added by vijay for PerformanceCategories--------
        public PerformanceCategory PerformanceCategories { get; set; }

        //--Added by vijay for reviewer model--------
        public int EvaluateReportManually { get; set; }
        //--Added by vijay for reviewer model--------
        public int ReportReviewStatus { get; set; }

        //----Added by vijay on 2/1/2020------------
        public long InvitedByUserId { get; set; }
        public string InvitedByEmailId { get; set; }
        public int CandidateExperience { get; set; }
        public string CandidateFeedback { get; set; }
        public int Proctoring { get; set; }
        public int ImageProctoringFlag { get; set; }
        public string Department { get; set; }
        public string JobRole { get; set; }
        public string ImageProctoringColorFlag { get; set; }

        public DateTime CompletedOnUTC { get; set; }//added by dewanshu on 17/11/2022

        public String CompletedOnOnlyDate { get; set; }//added by dewanshu on 17/11/2022
        public String CompletedOnOnlyTime { get; set; }//added by dewanshu on 17/11/2022
        public int? EarlyFinishTime { get; set; }
		public int? LateFinishTime { get; set; }

	}

    public class ASApiTestSectionsResponseModel
    {
        public long TestInvitationID { get; set; }
        public long SectionID { get; set; }
        public long TestId { get; set; }
        public string SectionName { get; set; }
        public int? NoOfQue { get; set; }
        public int SecWiseNoOfQueAttempted { get; set; }
        public int SectionTime { get; set; }
        public int SectionTimeTaken { get; set; }
        public double? CandidateScore { get; set; }
        public double? SectionScore { get; set; }
        public double Percentage { get; set; }//added on 1-11-2018
        public double NegativeMark { get; set; }
        public double ActualScore { get; set; }
        public int? AnsweredQuestions { get; set; }
        public int? NotAnsweredQuestions { get; set; }
        public int SkippedQuestions { get; set; }
        public int? CorrectQuestions { get; set; }
        public int? WrongQuestions { get; set; }

        public ASApiTestSectionsResponseModel()
        {
            SectionName = string.Empty;
        }

    }
    public class SectionExcelIndexModel
    {
        public long SectionID { get; set; }
        public string SectionName { get; set; }
        public int Index { get; set; }
    }
}