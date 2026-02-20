using iMocha.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iMocha.DAL;
using System.Data;
using iMocha.Web.EDCL;
using im.events;
using iMocha.Web.Models.AzureEntity;

namespace iMocha.Web.Models
{
    public class MicrositeModel
    {
        public class MicrositeCandidateDetailsModel
        {          
            public long TestInvitationId { get; set; }
            public long RemoteInterviewId { get; set; }
            public Guid? MicrositeListId { get; set; }
            public string CandidateName { get; set; }
            public string CandidateEmail { get; set; }
            public decimal? TenthPercentage { get; set; }
            public decimal? TwelfthPercentage { get; set; }
            public decimal? DiplomaPercentage { get; set; }
            public string BachelorCampus { get; set; }
            public string BachelorDiscipline { get; set; }

            public decimal? BachelorPercentage { get; set; }
            public string BachelorActiveBacklog { get; set; }
            public byte? CandidateStatusId { get; set; }

            public string CandidateStatus { get; set; }
            public int CandidateStatusInt { get; set; }
            public int? TotalRecords { get; set; }

            public int ReportStatus { get; set; }

            public int EvaluateReportManually { get; set; }

            public int ReportReviewStatus { get; set; }
            public string InterviewStatus { get; set; }

            public MicrositeCandidateDetailsWrapperModel IM_GetMicrositeCandidateDetails(int Offset, int PageSize, string SearchValue, decimal? TenthPercentage, decimal? TwelfthPercentage, decimal? DiplomaPercentage, string BachelorCampus, string BachelorDiscipline, decimal? BachelorPercentage, string BachelorActiveBacklog, string CandidateStatus)
            {
                int totalRecords = 0;
                try
                {
                    MicrositeCandidateDetailsWrapperModel CandidateDetailsWrapperM = new MicrositeCandidateDetailsWrapperModel();
                    List<MicrositeCandidateDetailsModel> CandidateDetailsM = new List<MicrositeCandidateDetailsModel>();
                    MicrositeDCL Mdcl = new MicrositeDCL();

                    var CanididateDetails = Mdcl.IM_GetMicrositeCandidateDetailsByCustomerId(Offset, PageSize, SearchValue, TenthPercentage, TwelfthPercentage, DiplomaPercentage, BachelorCampus, BachelorDiscipline, BachelorPercentage, BachelorActiveBacklog, CandidateStatus, out totalRecords);

                    if (CanididateDetails.Rows.Count > 0)
                    {

                        CandidateDetailsM = (from code in CanididateDetails.AsEnumerable()
                                             select new MicrositeCandidateDetailsModel()
                                             {
                                                 MicrositeListId = code.Field<Guid?>("micrositeListId"),
                                                 CandidateName = (code.Field<string>("CandidateName") != null ? code.Field<string>("CandidateName") : "-"),
                                                 CandidateEmail = (code.Field<string>("emailId") != null ? code.Field<string>("emailId") : "-"),
                                                 TenthPercentage = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("percent10").ToString()) ? code.Field<decimal?>("percent10").ToString() : "-1"),
                                                 TwelfthPercentage = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("percent12").ToString()) ? code.Field<decimal?>("percent12").ToString() : "-1"),
                                                 DiplomaPercentage = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("diplomaAgg").ToString()) ? code.Field<decimal?>("diplomaAgg").ToString() : "-1"),
                                                 BachelorCampus = (code.Field<string>("bachelorsCollege") != null ? code.Field<string>("bachelorsCollege") : "-"),
                                                 BachelorDiscipline = (code.Field<string>("bachelorsStream") != null ? code.Field<string>("bachelorsStream") : "-"),
                                                 BachelorPercentage = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("bachelorsAgg").ToString()) ? code.Field<decimal?>("bachelorsAgg").ToString() : "-1"),
                                                 BachelorActiveBacklog = (code.Field<string>("ActiveBacklog_bachelors") != null ? code.Field<string>("ActiveBacklog_bachelors") : "-"),
                                                 CandidateStatus = (code.Field<string>("status") != null ? code.Field<string>("status") : "-"),
                                                 ReportStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("MFRTestStatus").ToString()) ? code.Field<int?>("MFRTestStatus").ToString() : "-1"),
                                                 EvaluateReportManually = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("EvaluateReportManually").ToString()) ? code.Field<int?>("EvaluateReportManually").ToString() : "-1"),
                                                 ReportReviewStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("ReportReviewStatus").ToString()) ? code.Field<int?>("ReportReviewStatus").ToString() : "-1"),
                                                 TestInvitationId = Convert.ToInt64(!string.IsNullOrEmpty(code.Field<long?>("TestInvitationID").ToString()) ? code.Field<long?>("TestInvitationID").ToString() : "-1"),
                                                 RemoteInterviewId = Convert.ToInt64(!string.IsNullOrEmpty(code.Field<long?>("RemoteInterviewId").ToString()) ? code.Field<long?>("RemoteInterviewId").ToString() : "-1"),                                                
                                                 InterviewStatus = (Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 0 ? "Scheduled"
                                                 : Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 1 ? "In progress"
                                                 : Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 7 ? "In progress"
                                                 : Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 3 ? "Completed"
                                                 : Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 8 ? "Completed"
                                                 : Convert.ToInt32(code.Field<int?>("InterviewStatus")) == 4 ? "Cancelled"
                                                 : "-"),
                                             }).ToList<MicrositeCandidateDetailsModel>();

                    }
                    CandidateDetailsWrapperM.MicrositeCandidateDetails = CandidateDetailsM;
                    CandidateDetailsWrapperM.TotalRecords = totalRecords;
                    return CandidateDetailsWrapperM;

                }
                catch (Exception ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeCandidateDetailsModel.cs/IM_GetMicrositeCandidateDetails.Exception- UserId = " + UserSession.UserId + " : " + ex.ToString());
                }
                return new MicrositeCandidateDetailsWrapperModel();

            }

            public MicrositeCandidateDetailsTabDataWrapperModel IM_GetDataForMicrositeCandidateDetailsTab()
            {
                try
                {
                    List<Tuple<Guid?, string, Guid?>> MicrositeTabFiltersData = new List<Tuple<Guid?, string, Guid?>>();
                    List<Tuple<long, string, int?>> TestsDetailsByCustomerId = new List<Tuple<long, string, int?>>();
                    var backlogid = new Guid("75d7606f-3380-ed11-a84f-000d3a1532b7");
                    var collegeid = new Guid("7da53afe-8e82-ed11-a84f-000d3a1532b7");
                    var discipline = new Guid("70d7606f-3380-ed11-a84f-000d3a1532b7");

                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        MicrositeTabFiltersData = (from mlv in db.MicrositeListValues join mlt in db.MicrositeListTypes on mlv.fk_micrositeListTypeId equals mlt.micrositeListTypeId where (mlt.micrositeListTypeId == backlogid && mlv.micrositeListValueId != new Guid("4c9dd8d9-3780-ed11-a84f-000d3a1532b7")) || mlt.micrositeListTypeId == collegeid || mlt.micrositeListTypeId == discipline select new { mlv.fk_micrositeListTypeId, mlv.listValue, mlv.micrositeListValueId }).AsEnumerable().Select(c => new Tuple<Guid?, string, Guid?>(c.fk_micrositeListTypeId, c.listValue.ToString(), c.micrositeListValueId)).ToList();
                        TestsDetailsByCustomerId = (from ti in db.CustTests where ti.CustomerId == UserSession.CustomerId && ti.Status == 1 && ti.TestMode == 1 select new { ti.TestId, ti.TestName, ti.Duration }).AsEnumerable().Select(c => new Tuple<long, string, int?>(c.TestId, c.TestName, c.Duration)).ToList();//need to confirm whether to take customerid test or userid
                    }
                    MicrositeCandidateDetailsTabDataWrapperModel mcdtfdwm = new MicrositeCandidateDetailsTabDataWrapperModel();
                    mcdtfdwm.TestsInfo = TestsDetailsByCustomerId;
                    mcdtfdwm.BackLogFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    mcdtfdwm.CollegeFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    mcdtfdwm.DisciplineFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    mcdtfdwm.CandidateStatusData = CandidateStatusEnum.CandidateStatus;
                    foreach (var ele in MicrositeTabFiltersData)
                    {
                        if (ele.Item1.ToString() == "75d7606f-3380-ed11-a84f-000d3a1532b7")
                        {
                            mcdtfdwm.BackLogFilterData.Add(ele);
                        }
                        else if (ele.Item1.ToString() == "7da53afe-8e82-ed11-a84f-000d3a1532b7")
                        {
                            mcdtfdwm.CollegeFilterData.Add(ele);
                        }
                        else
                        {
                            mcdtfdwm.DisciplineFilterData.Add(ele);
                        }
                    }

                    return mcdtfdwm;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeCandidateDetailsModel.cs/IM_GetDataForMicrositeCandidateDetailsTab.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }
                return new MicrositeCandidateDetailsTabDataWrapperModel();
            }



            public class MicrositeCandidateDetailsWrapperModel
            {
                public List<MicrositeCandidateDetailsModel> MicrositeCandidateDetails { get; set; }

                public int TotalRecords { get; set; }
                public int PageSize { get; set; }
                public int OffSet { get; set; }

                public string SearchValue { get; set; }
            }
            public class MicrositeCandidateDetailsTabDataWrapperModel
            {
                public List<Tuple<Guid?, string, Guid?>> BackLogFilterData { get; set; }
                public List<Tuple<Guid?, string, Guid?>> CollegeFilterData { get; set; }
                public List<Tuple<Guid?, string, Guid?>> DisciplineFilterData { get; set; }

                public List<Tuple<long, string, int?>> TestsInfo { get; set; }

                public Dictionary<int, string> CandidateStatusData;
            }

        }

        public class MicrositeInvitationDetailsModel
        {
            public long TestInvitationId { get; set; }
            public string InvitedOnString { get; set; }
            public string CandidateName { get; set; }
            public string CandidateEmail { get; set; }
            public string CampusName { get; set; }

            public string BachelorCampus { get; set; }
            public string BachelorDiscipline { get; set; }
            public long TestId { get; set; }

            public string TestName { get; set; }
            public string AccessTimeFromString { get; set; }
            public string AccessTimeToString { get; set; }

            public string LastFollowUpString { get; set; }

            public int Proctoring { get; set; }
            public int TestStatusId { get; set; }

            public string TestStatus { get; set; }

            public int MFRTestStatus { get; set; }

            public string AttemptedOnString { get; set; }

            public int ReportStatus { get; set; }

            public MicrositeInvitationDetailsWrapperModel IM_GetMicrositeInvitationDetails(int Offset, int PageSize, string SearchValue, string CampusName, string BachelorCampus, string BachelorDiscipline, long TestId, string TestStatus)
            {
                int totalRecords = 0;
                try
                {
                    MicrositeInvitationDetailsWrapperModel InvitationDetailsWrapperM = new MicrositeInvitationDetailsWrapperModel();
                    List<MicrositeInvitationDetailsModel> InvitationDetailsM = new List<MicrositeInvitationDetailsModel>();
                    MicrositeDCL Mdcl = new MicrositeDCL();
                    if (TestStatus == "Test Status (All)")
                    {
                        TestStatus = "-1";
                        MFRTestStatus = -1;
                    }
                    if (TestStatus == "Completed")
                    {
                        TestStatus = "Complete";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Test Left")
                    {
                        TestStatus = "Incomplete";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Terminated")
                    {
                        TestStatus = "Terminated";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Suspended")
                    {
                        TestStatus = "Incomplete";
                        MFRTestStatus = 0;
                    }
                    var InvitationDetails = Mdcl.IM_GetMicrositeInvitationDetailsByCustomerId(UserSession.CustomerId, Offset, PageSize, SearchValue, CampusName, BachelorCampus, BachelorDiscipline, TestId, TestStatusId, MFRTestStatus, TestStatus, out totalRecords);

                    if (InvitationDetails.Rows.Count > 0)
                    {

                        InvitationDetailsM = (from code in InvitationDetails.AsEnumerable()
                                              select new MicrositeInvitationDetailsModel()
                                              {
                                                  TestInvitationId = code.Field<long>("TestInvitationID"),
                                                  InvitedOnString = (!string.IsNullOrEmpty(code.Field<DateTime?>("SentOn").ToString()) ? DateTime.Parse(code.Field<DateTime?>("SentOn").ToString()).ToString("dd-MMM-yyyy hh:mm tt") : "-"),
                                                  CandidateName = (code.Field<string>("CandidateName") != null ? code.Field<string>("CandidateName") : "-"),
                                                  CandidateEmail = (code.Field<string>("emailId") != null ? code.Field<string>("emailId") : "-"),
                                                  CampusName = (code.Field<string>("campus") != null ? code.Field<string>("campus") : "-"),
                                                  BachelorCampus = (code.Field<string>("BachelorCampus") != null ? code.Field<string>("BachelorCampus") : "-"),
                                                  BachelorDiscipline = (code.Field<string>("BachelorDiscipline") != null ? code.Field<string>("BachelorDiscipline") : "-"),
                                                  TestId = code.Field<long>("TestId"),
                                                  TestName = (code.Field<string>("TestName") != null ? code.Field<string>("TestName") : "-"),
                                                  AccessTimeFromString = (code.Field<string>("StartDateTime") != null ? DateTime.Parse(code.Field<string>("StartDateTime").ToString()).ToString("dd MMM,yyyy hh:mm tt") : "-"),
                                                  AccessTimeToString = (code.Field<string>("EndDateTime") != null ? DateTime.Parse(code.Field<string>("EndDateTime").ToString()).ToString("dd MMM,yyyy hh:mm tt") : "-"),
                                                  LastFollowUpString = (!string.IsNullOrEmpty(code.Field<DateTime?>("LastFollowupOn").ToString()) ? DateTime.Parse(code.Field<DateTime?>("LastFollowupOn").ToString()).ToString("dd MMM,yyyy hh:mm tt") : "-"),
                                                  Proctoring = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("ImageProctoring").ToString()) ? code.Field<int?>("ImageProctoring").ToString() : "0"),
                                                  TestStatusId = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int>("StatusId").ToString()) ? code.Field<int>("StatusId").ToString() : "0"),
                                                  TestStatus = (code.Field<string>("TestStatus") != null ? code.Field<string>("TestStatus") : null),
                                                  MFRTestStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("MFRTestStatus").ToString()) ? code.Field<int?>("MFRTestStatus").ToString() : "0"),
                                                  AttemptedOnString = (!string.IsNullOrEmpty(code.Field<DateTime?>("AttemptedOn").ToString()) ? DateTime.Parse(code.Field<DateTime?>("AttemptedOn").ToString()).ToString("dd MMM,yyyy hh:mm tt") : "-"),
                                                  ReportStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("MFRTestStatus").ToString()) ? code.Field<int?>("MFRTestStatus").ToString() : "0"),

                                              }).ToList<MicrositeInvitationDetailsModel>();

                    }
                    foreach (var item in InvitationDetailsM)
                    {

                        if (!string.IsNullOrEmpty(item.TestStatus))
                        {
                            int days = (DateTime.UtcNow - Convert.ToDateTime(item.AttemptedOnString)).Days;
                            if (item.TestStatus.ToUpper() == "COMPLETE")
                            {
                                item.TestStatus = "Completed";

                            }
                            else if (item.TestStatus.ToUpper() == "TERMINATED")
                            {
                                item.TestStatus = "Terminated";
                            }
                            else if (item.TestStatus.ToUpper() == "INCOMPLETE" && item.MFRTestStatus != null)
                            {
                                if (item.TestStatus.ToUpper() == "INCOMPLETE" && (item.MFRTestStatus.ToString() == "8" || item.MFRTestStatus.ToString() == "6" || item.MFRTestStatus.ToString() == "10"))
                                {
                                    item.TestStatus = "Test Left";
                                }
                                else
                                {

                                    if (item.TestStatus.ToUpper() == "INCOMPLETE" && (item.MFRTestStatus.ToString() == "0" && days >= 3))
                                    {
                                        item.TestStatus = "Suspended";
                                    }
                                    else
                                    {
                                        item.TestStatus = "In Progress";
                                    }
                                }
                            }

                        }
                        else
                        {
                            if (item.TestStatusId == 4)
                            {
                                item.TestStatus = "Cancelled";
                            }
                            else
                            {
                                TimeSpan ts = new TimeSpan();
                                DateTime dt = DateTime.UtcNow;
                                ts = dt.TimeOfDay;
                                var s = DateTime.UtcNow.Date;
                                item.TestStatus = "Pending";
                                //if (item. != null)
                                //{
                                //    if (s > Convert.ToDateTime(item.EndDate).Date ? true : s == Convert.ToDateTime(item.EndDate) ? ts > item.EndTime ? true : false : false)
                                //    {
                                //        item.TestStatus = "Expired";
                                //    }
                                //}

                            }

                        }
                    }
                    InvitationDetailsWrapperM.MicrositeInvitationDetails = InvitationDetailsM;
                    InvitationDetailsWrapperM.TotalRecords = totalRecords;
                    return InvitationDetailsWrapperM;

                }
                catch (Exception ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeInvitationDetailsModel.cs/IM_GetMicrositeInvitationDetails.Exception- UserId = " + UserSession.UserId + " : " + ex.ToString());
                }
                return new MicrositeInvitationDetailsWrapperModel();

            }

            public MicrositeInvitationDetailsTabDataWrapperModel IM_GetDataForMicrositeInvitationDetailsTab()
            {
                try
                {
                    List<Tuple<Guid?, Guid?, string>> MicrositeTabFiltersData = new List<Tuple<Guid?, Guid?, string>>();
                    List<Tuple<long, string, int?>> TestsDetailsByCustomerId = new List<Tuple<long, string, int?>>();
                    var collegeid = new Guid("7da53afe-8e82-ed11-a84f-000d3a1532b7");
                    var discipline = new Guid("70d7606f-3380-ed11-a84f-000d3a1532b7");

                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        MicrositeTabFiltersData = (from mlv in db.MicrositeListValues join mlt in db.MicrositeListTypes on mlv.fk_micrositeListTypeId equals mlt.micrositeListTypeId where mlt.micrositeListTypeId == collegeid || mlt.micrositeListTypeId == discipline select new { mlv.fk_micrositeListTypeId, mlv.micrositeListValueId, mlv.listValue }).AsEnumerable().Select(c => new Tuple<Guid?, Guid?, string>(c.fk_micrositeListTypeId, c.micrositeListValueId, c.listValue.ToString())).ToList();
                        TestsDetailsByCustomerId = (from ti in db.CustTests where ti.CustomerId == UserSession.CustomerId && ti.Status == 1 && ti.TestMode == 1 select new { ti.TestId, ti.TestName, ti.Duration }).AsEnumerable().Select(c => new Tuple<long, string, int?>(c.TestId, c.TestName, c.Duration)).ToList();//need to confirm whether to take customerid test or userid
                    }
                    MicrositeInvitationDetailsTabDataWrapperModel mcdtfdwm = new MicrositeInvitationDetailsTabDataWrapperModel();
                    mcdtfdwm.TestsInfo = TestsDetailsByCustomerId;
                    mcdtfdwm.CollegeFilterData = new List<Tuple<Guid?, Guid?, string>>();
                    mcdtfdwm.DisciplineFilterData = new List<Tuple<Guid?, Guid?, string>>();
                    foreach (var ele in MicrositeTabFiltersData)
                    {

                        if (ele.Item1.ToString() == "7da53afe-8e82-ed11-a84f-000d3a1532b7")
                        {
                            mcdtfdwm.CollegeFilterData.Add(ele);
                        }
                        else
                        {
                            mcdtfdwm.DisciplineFilterData.Add(ele);
                        }
                    }

                    return mcdtfdwm;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web/MicrositeModel-MicrositeInvitationDetailsModel.cs/IM_GetDataForMicrositeInvitationDetailsTab.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }
                return new MicrositeInvitationDetailsTabDataWrapperModel();
            }
            public class MicrositeInvitationDetailsWrapperModel
            {
                public List<MicrositeInvitationDetailsModel> MicrositeInvitationDetails { get; set; }

                public int TotalRecords { get; set; }
                public int PageSize { get; set; }
                public int OffSet { get; set; }

                public string SearchValue { get; set; }
            }
            public class MicrositeInvitationDetailsTabDataWrapperModel
            {
                public List<Tuple<Guid?, Guid?, string>> CollegeFilterData { get; set; }
                public List<Tuple<Guid?, Guid?, string>> DisciplineFilterData { get; set; }

                public List<Tuple<long, string, int?>> TestsInfo { get; set; }
            }
        }

        public class MicrositeTestReportsDetailsModel
        {
            public long TestInvitationId { get; set; }
            public string CandidateName { get; set; }
            public string CandidateEmail { get; set; }
            public string CampusName { get; set; }
            public string BachelorCampus { get; set; }
            public string BachelorDiscipline { get; set; }
            public long TestId { get; set; }
            public string TestName { get; set; }

            public decimal TestScoreInPercent { get; set; }

            public decimal ActualScore { get; set; }

            public decimal TotalScore { get; set; }

            public int MarksObtainedInTest { get; set; }

            public string TestStatus { get; set; }
            public int MFRTestStatus { get; set; }

            public int TestStatusId { get; set; }

            public string TestStatusWithDateTime { get; set; }

            public string CandidateStatus { get; set; }

            public int CandidateStatusId { get; set; }

            public DateTime TestAppearedOn { get; set; }
            public string TestAppearedOnString { get; set; }

            public DateTime CompletedOn { get; set; }
            public string CompletedOnString { get; set; }

            public MasterReportPerformanceCategory PerformanceCategories { get; set; }
            
            public string PerformanceCategoryColour { get; set; }
            public string ImageProctoringColorFlag { get; set; }
            public int ImageProctoring { get; set; }
            public int ViolatedProctoringImages { get; set; }
            public int WindowViolation { get; set; }
            public int TimeViolation { get; set; }
            public string ReportStatus { get; set; }
            public decimal CandidateScore { get; set; }
            public string MicrositeListId { get; set; }

            public string SectionScoreList { get; set; }

            public string SectionIdList { get; set; }

            public MicrositeTestReportsDetailsWrapperModel IM_GetMicrositeTestReportsDetails(int Offset, int PageSize, string SearchValue, string CampusName, string BachelorCampus, string BachelorDiscipline, long? CandidateStatusId, long TestId, string TestStatus, decimal TestScore, string SectionIdList,string SectionScoreList)
            {
                int totalRecords = 0;
                try
                {
                    MicrositeTestReportsDetailsWrapperModel InvitationDetailsWrapperM = new MicrositeTestReportsDetailsWrapperModel();
                    List<MicrositeTestReportsDetailsModel> TestReportsDetailsM = new List<MicrositeTestReportsDetailsModel>();
                    MochaLiveModel model = new MochaLiveModel();
                    List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
                    performancelist = model.MasterPerformanceCategoryList();
                    MicrositeDCL Mdcl = new MicrositeDCL();

                    if (TestStatus == "Test Status (All)")
                    {
                        TestStatus = "-1";
                        MFRTestStatus = -1;
                    }
                    if (TestStatus == "Completed")
                    {
                        TestStatus = "Complete";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Test Left")
                    {
                        TestStatus = "Incomplete";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Terminated")
                    {
                        TestStatus = "Terminated";
                        MFRTestStatus = 8;
                    }
                    if (TestStatus == "Suspended")
                    {
                        TestStatus = "Incomplete";
                        MFRTestStatus = 0;
                    }

                    var TestReportsDetails = Mdcl.IM_GetMicrositeTestReportsDetailsByCustomerId(MFRTestStatus, UserSession.CustomerId, Offset, PageSize, SearchValue, CampusName, BachelorCampus, BachelorDiscipline, CandidateStatusId, TestId, TestStatus, TestScore, SectionIdList, SectionScoreList, out totalRecords);

                    if (TestReportsDetails.Rows.Count > 0)
                    {

                        TestReportsDetailsM = (from code in TestReportsDetails.AsEnumerable()
                                               select new MicrositeTestReportsDetailsModel()
                                               {
                                                   TestInvitationId = code.Field<long>("TestInvitationID"),
                                                   //InvitedOnString = (!string.IsNullOrEmpty(code.Field<DateTime?>("SentOn").ToString()) ? DateTime.Parse(code.Field<DateTime?>("SentOn").ToString()).ToString("dd-MMM-yyyy hh:mm tt") : "-"),
                                                   CandidateName = (code.Field<string>("CandidateName") != null ? code.Field<string>("CandidateName") : "-"),
                                                   CandidateEmail = (code.Field<string>("emailId") != null ? code.Field<string>("emailId") : "-"),
                                                   CampusName = (code.Field<string>("campus") != null ? code.Field<string>("campus") : "-"),
                                                   BachelorCampus = (code.Field<string>("BachelorCampus") != null ? code.Field<string>("BachelorCampus") : "-"),
                                                   BachelorDiscipline = (code.Field<string>("BachelorDiscipline") != null ? code.Field<string>("BachelorDiscipline") : "-"),
                                                   TestId = code.Field<long>("TestId"),
                                                   TestName = (code.Field<string>("TestName") != null ? code.Field<string>("TestName") : "-"),
                                                   TotalScore = code.Field<decimal>("TotalScore"),


                                                   TestStatus = ((code.Field<string>("TestStatus") ?? "Completed").ToUpper() == "INCOMPLETE" && code.Field<int>("MFRTestStatus").ToString() != "8" && code.Field<int>("MFRTestStatus").ToString() != "0") ? "In Progress"
                                                   : (code.Field<string>("TestStatus").ToUpper() == "INCOMPLETE" && code.Field<int>("MFRTestStatus").ToString() == "8") ? "Test Left"
                                                   : (code.Field<string>("TestStatus").ToUpper() == "COMPLETE" && code.Field<int>("MFRTestStatus").ToString() == "8") ? "Completed"
                                                   : (code.Field<string>("TestStatus").ToUpper() == "TERMINATED" && code.Field<int>("MFRTestStatus").ToString() == "8") ? "Terminated"
                                                   : code.Field<string>("TestStatus"),

                                                   ReportStatus = code.Field<int>("MFRTestStatus").ToString(),
                                                   CandidateScore = code.Field<decimal>("CandidateTestResult"),

                                                   CandidateStatusId = code.Field<int>("CandidateStatusId"),
                                                   CandidateStatus = CandidateStatusEnum.CandidateStatus[code.Field<int>("CandidateStatusId")],
                                                   MicrositeListId = (code.Field<Guid>("micrositeListId")).ToString(),

                                                   ImageProctoringColorFlag = code.Field<string>("ImageProctoringColorFlag"),
                                                   ImageProctoring = code.Field<int>("ImageProctoring"),
                                                   ViolatedProctoringImages = code.Field<int>("ViolatedProctoringImages"),
                                                   WindowViolation = code.Field<int>("WindowViolation"),
                                                   TimeViolation = code.Field<int>("TimeViolation"),

                                                   TestAppearedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("AttemptedOn"))),
                                                   TestAppearedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("AttemptedOn")))),
                                                   //TestAppearedOnString = (!string.IsNullOrEmpty(code.Field<DateTime?>("AttemptedOn").ToString()) ? DateTime.Parse(code.Field<DateTime?>("AttemptedOn").ToString()).ToString("dd MMM,yyyy hh:mm tt") : "-"),

                                                   CompletedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("CompletedOn"))),
                                                   CompletedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("CompletedOn")))),

                                               }).ToList();

                    }
                    foreach (var percentage in TestReportsDetailsM)
                    {
                        if (percentage.CandidateScore < 0)
                        {
                            percentage.TestScoreInPercent = 0;
                        }
                        else
                        {
                            percentage.TestScoreInPercent = Math.Round(percentage.TotalScore != 0 ? (percentage.CandidateScore * 100) / percentage.TotalScore : 0);
                        }

                        //if (percentage.ActualScore > 0)
                        //{
                        //    percentage.TestScoreInPercent = Math.Round((decimal)((percentage.ActualScore * 100) / (percentage.TotalScore)), 0, MidpointRounding.AwayFromZero);
                        //}
                        //else
                        //{
                        //    percentage.TestScoreInPercent = 0;
                        //}
                        percentage.PerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.TestScoreInPercent > 100 ? 100 : percentage.TestScoreInPercent) && x.MaxPercentage >= (percentage.TestScoreInPercent > 100 ? 100 : percentage.TestScoreInPercent));
                        
                    }
                    InvitationDetailsWrapperM.MicrositeTestReportsDetails = TestReportsDetailsM;
                    InvitationDetailsWrapperM.TotalRecords = totalRecords;
                    InvitationDetailsWrapperM.HighestTotalScore = TestReportsDetailsM.Max(x => x.TotalScore);
                    
                    return InvitationDetailsWrapperM;

                }
                catch (Exception ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeTestReportsDetailsModel.cs/IM_GetMicrositeTestReportsDetails.Exception- UserId = " + UserSession.UserId + " : " + ex.ToString());
                }
                return new MicrositeTestReportsDetailsWrapperModel();

            }

            public MicrositeTestReportsDetailsTabDataWrapperModel IM_GetDataForMicrositeTestReportsDetailsTab()
            {
                try
                {
                    List<Tuple<Guid?, Guid?, string>> MicrositeTabFiltersData = new List<Tuple<Guid?, Guid?, string>>();
                    List<Tuple<long, string, int?>> TestsDetailsByCustomerId = new List<Tuple<long, string, int?>>();
                    var collegeid = new Guid("7da53afe-8e82-ed11-a84f-000d3a1532b7");
                    var discipline = new Guid("70d7606f-3380-ed11-a84f-000d3a1532b7");

                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        MicrositeTabFiltersData = (from mlv in db.MicrositeListValues join mlt in db.MicrositeListTypes on mlv.fk_micrositeListTypeId equals mlt.micrositeListTypeId where mlt.micrositeListTypeId == collegeid || mlt.micrositeListTypeId == discipline select new { mlv.fk_micrositeListTypeId, mlv.micrositeListValueId, mlv.listValue }).AsEnumerable().Select(c => new Tuple<Guid?, Guid?, string>(c.fk_micrositeListTypeId, c.micrositeListValueId, c.listValue.ToString())).ToList();
                        TestsDetailsByCustomerId = (from ti in db.CustTests where ti.CustomerId == UserSession.CustomerId && ti.Status == 1 && ti.TestMode == 1 select new { ti.TestId, ti.TestName, ti.Duration }).AsEnumerable().Select(c => new Tuple<long, string, int?>(c.TestId, c.TestName, c.Duration)).ToList();//need to confirm whether to take customerid test or userid
                    }
                    MicrositeTestReportsDetailsTabDataWrapperModel mcdtfdwm = new MicrositeTestReportsDetailsTabDataWrapperModel();
                    mcdtfdwm.TestsInfo = TestsDetailsByCustomerId;
                    mcdtfdwm.CollegeFilterData = new List<Tuple<Guid?, Guid?, string>>();
                    mcdtfdwm.DisciplineFilterData = new List<Tuple<Guid?, Guid?, string>>();
                    foreach (var ele in MicrositeTabFiltersData)
                    {

                        if (ele.Item1.ToString() == "7da53afe-8e82-ed11-a84f-000d3a1532b7")
                        {
                            mcdtfdwm.CollegeFilterData.Add(ele);
                        }
                        else
                        {
                            mcdtfdwm.DisciplineFilterData.Add(ele);
                        }
                    }

                    mcdtfdwm.MicrositeCandidateStatuses = CandidateStatusEnum.CandidateStatus.Where(x => x.Key > 5 && x.Key != 7 && x.Key != 8).ToDictionary(x => x.Key, x => x.Value);

                    return mcdtfdwm;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeTestReportsDetailsModel.cs/IM_GetDataForMicrositeTestReportsDetailsTab.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }
                return new MicrositeTestReportsDetailsTabDataWrapperModel();
            }

            public List<SectionDetail> IM_GetTestSectionDetailsForTestId(long testId)
            {
                try
                {
                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        var sectiondetails = (from mss in db.MicrositeSectionScores join cts in db.CustTestSections
                                              on mss.sectionId equals cts.SectionID                                              
                                              where mss.testId == testId
                                              select new SectionDetail
                                              {
                                               SectionId = cts.SectionID,
                                               SectionName = cts.SectionName
                                              }).Distinct().ToList();

                        return sectiondetails;
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web.Models/MicrositeModel- MicrositeTestReportsDetailsModel.cs/IM_GetTestSectionDetailsForTestId.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }
                return new List<SectionDetail>();
            }

            public class SectionDetail
            {
                public long SectionId { get; set; }

                public string SectionName { get; set; }
            }
            public class MicrositeTestReportsDetailsWrapperModel
            {
                public List<MicrositeTestReportsDetailsModel> MicrositeTestReportsDetails { get; set; }

                public int TotalRecords { get; set; }
                public int PageSize { get; set; }
                public int OffSet { get; set; }

                public string SearchValue { get; set; }
                public decimal HighestTotalScore { get; set; }

            }
            public class MicrositeTestReportsDetailsTabDataWrapperModel
            {
                public List<Tuple<Guid?, Guid?, string>> CollegeFilterData { get; set; }
                public List<Tuple<Guid?, Guid?, string>> DisciplineFilterData { get; set; }

                public List<Tuple<long, string, int?>> TestsInfo { get; set; }

                public Dictionary<int, string> MicrositeCandidateStatuses { get; set; }
            }
        }

        public class MicrositeInterviewsDetailsModel
        {
            public long TestInvitationId { get; set; }

            public long RemoteInterviewId { get; set; }
            public Guid? MicrositeListId { get; set; }
            public string CandidateName { get; set; }

            public string CandidateEmail { get; set; }

            public string CampusName { get; set; }

            public string BachelorCollege { get; set; }

            public string BachelorDiscipline { get; set; }

            public string CandidateStatus { get; set; }
            public int CandidateStatusId { get; set; }
            public decimal TestScore { get; set; }
            public string InterviewTopic { get; set; }

            public string InterviewStatus { get; set; }

            public string InterviewDate { get; set; }

            public string InterviewTime { get; set; }

            public string InterviewersEmail { get; set; }

            public decimal InterviewActualScore { get; set; }

            public decimal InterviewTotalScore { get; set; }

            public decimal InterviewScoreInPercent { get; set; }

            public MasterReportPerformanceCategory InterviewScorePerformanceCategory { get; set; }

            public string InterviewCode { get; set; }

            public int ReportStatus { get; set; }

            public int EvaluateReportManually { get; set; }

            public int ReportReviewStatus { get; set; }

            public MicrositeInterviewsDetailsWrapperModel IM_GetMicrositeInterviewsDetails(int Offset, int PageSize, string SearchValue,string CampusName,string BachelorCollege, string BachelorDiscipline, int CandidateStatusId,decimal TestScore,string InterviewStatus,decimal InterviewScore)
            {
                int totalRecords = 0;
                try
                {
                    MicrositeInterviewsDetailsWrapperModel CandidateDetailsWrapperM = new MicrositeInterviewsDetailsWrapperModel();
                    List<MicrositeInterviewsDetailsModel> InterviewsDetailsM = new List<MicrositeInterviewsDetailsModel>();
                    MochaLiveModel model = new MochaLiveModel();
                    List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
                    performancelist = model.MasterPerformanceCategoryList();
                    MicrositeDCL Mdcl = new MicrositeDCL();

                    var InterviewsDetails = Mdcl.IM_GetMicrositeInterviewsDetailsByCustomerId(UserSession.CustomerId,Offset, PageSize, SearchValue, CampusName, BachelorCollege, BachelorDiscipline, CandidateStatusId, TestScore, InterviewStatus, InterviewScore, out totalRecords);

                    if (InterviewsDetails.Rows.Count > 0)
                    {

                        InterviewsDetailsM = (from code in InterviewsDetails.AsEnumerable()
                                             select new MicrositeInterviewsDetailsModel()
                                             {
                                                 MicrositeListId = code.Field<Guid?>("micrositeListId"),
                                                 CandidateName = (code.Field<string>("CandidateName") != null ? code.Field<string>("CandidateName") : "-"),
                                                 CandidateEmail = (code.Field<string>("emailId") != null ? code.Field<string>("emailId") : "-"),
                                                 CampusName= (code.Field<string>("campusName") != null ? code.Field<string>("campusName") : "-"),
                                                 BachelorCollege = (code.Field<string>("bachelorsCollege") != null ? code.Field<string>("bachelorsCollege") : "-"),
                                                 BachelorDiscipline = (code.Field<string>("bachelorsStream") != null ? code.Field<string>("bachelorsStream") : "-"),
                                                 CandidateStatus = CandidateStatusEnum.CandidateStatus[code.Field<int>("candidateStatus")],
                                                 TestScore= Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("CandidateTestResult").ToString()) ? code.Field<decimal?>("CandidateTestResult").ToString() : "-1"),
                                                 InterviewTopic = (code.Field<string>("interviewTopic") != null ? code.Field<string>("interviewTopic") : "-"),
                                                 InterviewStatus= (code.Field<string>("InterviewStatus") != null ? code.Field<string>("InterviewStatus") : "-"),
                                                 InterviewDate = code.Field<DateTime?>("InterviewStatusDate")!=null ? DateTime.Parse(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("InterviewStatusDate"))).ToString()).ToString("dd MMM,yyyy") : "-",
                                                 InterviewTime = code.Field<DateTime?>("InterviewStatusDate")!=null ? DateTime.Parse(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("InterviewStatusDate"))).ToString()).ToString("hh:mm tt") : "-",
                                                 InterviewersEmail = (code.Field<string>("interviewPanel") != null ? code.Field<string>("interviewPanel") : "-"),
                                                 InterviewActualScore = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("interviewScore").ToString()) ? code.Field<decimal?>("interviewScore").ToString() : "-1"),
                                                 InterviewTotalScore = Convert.ToDecimal(!string.IsNullOrEmpty(code.Field<decimal?>("interviewTotalScore").ToString()) ? code.Field<decimal?>("interviewTotalScore").ToString() : "-1"),
                                                 TestInvitationId = Convert.ToInt64(!string.IsNullOrEmpty(code.Field<long?>("TestInvitationID").ToString()) ? code.Field<long?>("TestInvitationID").ToString() : "-1"),
                                                 InterviewCode= (code.Field<string>("interviewLink") != null ? code.Field<string>("interviewLink") : "-"),
                                                 ReportStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("MFRTestStatus").ToString()) ? code.Field<int?>("MFRTestStatus").ToString() : "-1"),
                                                 EvaluateReportManually = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("EvaluateReportManually").ToString()) ? code.Field<int?>("EvaluateReportManually").ToString() : "-1"),
                                                 ReportReviewStatus = Convert.ToInt32(!string.IsNullOrEmpty(code.Field<int?>("ReportReviewStatus").ToString()) ? code.Field<int?>("ReportReviewStatus").ToString() : "-1"),
                                                 RemoteInterviewId= Convert.ToInt64(!string.IsNullOrEmpty(code.Field<long?>("RemoteInterviewId").ToString()) ? code.Field<long?>("RemoteInterviewId").ToString() : "-1"),
                                             }).ToList<MicrositeInterviewsDetailsModel>();

                    }

                    foreach (var percentage in InterviewsDetailsM)
                    {
                        if (percentage.InterviewActualScore < 0)
                        {
                            percentage.InterviewScoreInPercent = 0;
                        }
                        else
                        {
                            percentage.InterviewScoreInPercent = Math.Round(percentage.InterviewTotalScore != 0 ? (percentage.InterviewActualScore * 100) / percentage.InterviewTotalScore : 0);
                        }

                        
                        percentage.InterviewScorePerformanceCategory = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.InterviewScoreInPercent > 100 ? 100 : percentage.InterviewScoreInPercent) && x.MaxPercentage >= (percentage.InterviewScoreInPercent > 100 ? 100 : percentage.InterviewScoreInPercent));

                    }
                    CandidateDetailsWrapperM.MicrositeInterviewsDetails = InterviewsDetailsM;
                    CandidateDetailsWrapperM.TotalRecords = totalRecords;
                    return CandidateDetailsWrapperM;

                }
                catch (Exception ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeInterviewsDetailsModel.cs/IM_GetMicrositeInterviewsDetails.Exception- UserId = " + UserSession.UserId + " : " + ex.ToString());
                }
                return new MicrositeInterviewsDetailsWrapperModel();

            }

            public MicrositeInterviewsDetailsTabDataWrapperModel IM_GetDataForMicrositeInterviewsDetailsTab()
            {
                try
                {
                    List<Tuple<Guid?, string, Guid?>> MicrositeTabFiltersData = new List<Tuple<Guid?, string, Guid?>>();
                    //List<Tuple<long, string, int?>> TestsDetailsByCustomerId = new List<Tuple<long, string, int?>>();
                    var backlogid = new Guid("75d7606f-3380-ed11-a84f-000d3a1532b7");
                    var collegeid = new Guid("7da53afe-8e82-ed11-a84f-000d3a1532b7");
                    var discipline = new Guid("70d7606f-3380-ed11-a84f-000d3a1532b7");

                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        MicrositeTabFiltersData = (from mlv in db.MicrositeListValues join mlt in db.MicrositeListTypes on mlv.fk_micrositeListTypeId equals mlt.micrositeListTypeId where (mlt.micrositeListTypeId == backlogid && mlv.micrositeListValueId != new Guid("4c9dd8d9-3780-ed11-a84f-000d3a1532b7")) || mlt.micrositeListTypeId == collegeid || mlt.micrositeListTypeId == discipline select new { mlv.fk_micrositeListTypeId, mlv.listValue, mlv.micrositeListValueId }).AsEnumerable().Select(c => new Tuple<Guid?, string, Guid?>(c.fk_micrositeListTypeId, c.listValue.ToString(), c.micrositeListValueId)).ToList();
                        //TestsDetailsByCustomerId = (from ti in db.CustTests where ti.CustomerId == UserSession.CustomerId && ti.Status == 1 && ti.TestMode == 1 select new { ti.TestId, ti.TestName, ti.Duration }).AsEnumerable().Select(c => new Tuple<long, string, int?>(c.TestId, c.TestName, c.Duration)).ToList();//need to confirm whether to take customerid test or userid
                    }
                    MicrositeInterviewsDetailsTabDataWrapperModel midtfdwm = new MicrositeInterviewsDetailsTabDataWrapperModel();
                    //midtfdwm.TestsInfo = TestsDetailsByCustomerId;
                    midtfdwm.BackLogFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    midtfdwm.CollegeFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    midtfdwm.DisciplineFilterData = new List<Tuple<Guid?, string, Guid?>>();
                    midtfdwm.CandidateStatusData = CandidateStatusEnum.CandidateStatus.Where(c=>c.Key>8).ToDictionary(x=>x.Key,x=>x.Value);
                    foreach (var ele in MicrositeTabFiltersData)
                    {
                        if (ele.Item1.ToString() == "75d7606f-3380-ed11-a84f-000d3a1532b7")
                        {
                            midtfdwm.BackLogFilterData.Add(ele);
                        }
                        else if (ele.Item1.ToString() == "7da53afe-8e82-ed11-a84f-000d3a1532b7")
                        {
                            midtfdwm.CollegeFilterData.Add(ele);
                        }
                        else
                        {
                            midtfdwm.DisciplineFilterData.Add(ele);
                        }
                    }

                    return midtfdwm;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web/Models/MicrositeModel-MicrositeInterviewsDetailsModel.cs/IM_GetDataForMicrositeInterviewsDetailsTab.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }
                return new MicrositeInterviewsDetailsTabDataWrapperModel();
            }

            public int SaveCandidateStatusForShortlistingForLOI(long CustomerId,List<string> micrositeListIds)
            {
                try
                {
                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        foreach(var mlId in micrositeListIds)
                        {
                            var micrositeListIdGuid = new Guid(mlId);
                            var Candidate = db.MicrositeLists.FirstOrDefault(x => x.micrositeListId == micrositeListIdGuid && x.customerId == CustomerId);

                            if (Candidate != null)
                            {
                                Candidate.candidateStatus = 14;
                            }
                            db.SaveChanges();
                        }
                    }
                    return 1;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.Web.Models/MicrositeModel-MicrositeInterviewsDetailsModel.cs/SaveCandidateStatusForShortlistingForLOI.Exception- CustomerId = " + CustomerId + " : " + Ex.ToString());
                }
                return 0;
            }
            //will require in future when download excel for Microsite-interviews tab requirement will come
            //public int IM_GetDownloadExcelForMicrositeInterviews(int OffSet, int PageSize, string SearchValue, string CampusName, string BachelorCollege, string BachelorDiscipline, int CandidateStatusId, decimal TestScore, string InterviewStatus, decimal InterviewScore)
            //{
            //    try
            //    {
            //        ExportToXlsModel exportxlsmodel = new ExportToXlsModel();
            //        var MicrositeInterviewsData = IM_GetMicrositeInterviewsDetails(OffSet, PageSize, SearchValue, CampusName, BachelorCollege, BachelorDiscipline, CandidateStatusId, TestScore, InterviewStatus, InterviewScore);
            //        var MicrositeInterviews = MicrositeInterviewsData.MicrositeInterviewsDetails;
            //        var exceldownloadstatus = exportxlsmodel.IM_ExportToExcelForMicrositeInterviews(MicrositeInterviews);

            //        return exceldownloadstatus;
            //    }
            //    catch (Exception ex)
            //    {
            //        General.ErrorLog("iMocha.Web/MicrositeModel.cs/IM_GetDownloadExcelForMicrositeInterviews.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            //    }
            //    return 0;
            //}
            //will require in future when download excel for Microsite-interviews tab requirement will come
            public class MicrositeInterviewsDetailsWrapperModel
            {
                public List<MicrositeInterviewsDetailsModel> MicrositeInterviewsDetails { get; set; }

                public int TotalRecords { get; set; }
                public int PageSize { get; set; }
                public int OffSet { get; set; }

                public string SearchValue { get; set; }
            }
            public class MicrositeInterviewsDetailsTabDataWrapperModel
            {
                public List<Tuple<Guid?, string, Guid?>> BackLogFilterData { get; set; }
                public List<Tuple<Guid?, string, Guid?>> CollegeFilterData { get; set; }
                public List<Tuple<Guid?, string, Guid?>> DisciplineFilterData { get; set; }

                public Dictionary<int, string> CandidateStatusData;

                //need to add list for storing InterviewStatus
            }

        }
        public class CandidateStatusEnum
        {
            public static Dictionary<int, string> CandidateStatus;

            static CandidateStatusEnum()
            {
                CandidateStatus = new Dictionary<int, string>();

                CandidateStatus.Add(0, "Data Uploaded");
                CandidateStatus.Add(1, "Registration Completed");
                CandidateStatus.Add(2, "Test Sent");
                CandidateStatus.Add(3, "Test Expired");
                CandidateStatus.Add(4, "Test Cancelled");
                CandidateStatus.Add(5, "Test In Progress");
                CandidateStatus.Add(6, "Test Completed");
                CandidateStatus.Add(7, "Test Terminated");
                CandidateStatus.Add(8, "Test Left");
                CandidateStatus.Add(9, "Shortlisted for Interview");
                CandidateStatus.Add(10, "Interview Scheduled");
                CandidateStatus.Add(11, "Interview Cancelled");
                CandidateStatus.Add(12, "Interview Inprogress");
                CandidateStatus.Add(13, "Interview Completed");
                CandidateStatus.Add(14, "Shortlisted For LOI");
                CandidateStatus.Add(15, "LOI Sent");
                CandidateStatus.Add(16, "LOI Accepted");
                CandidateStatus.Add(17, "LOI Rejected");

            }
        }
    }

    public class MicrositeCandidateStatus
    {
        public List<string> MicrositeListIds { get; set; }
        public string MicrositeListId { get; set; }
        public int? CandidateStatusId { get; set; }
        public string CandidateStatus { get; set; }

        public int SaveCandidateStatusForBulkUpdate(long UserId, long CustomerId, MicrositeCandidateStatus Model)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    foreach (var micrositeListId in Model.MicrositeListIds)
                    {
                        var micrositeListIdGuid = new Guid(micrositeListId);
                        var Candidate = db.MicrositeLists.FirstOrDefault(x => x.micrositeListId == micrositeListIdGuid && x.customerId == CustomerId);

                        if (Candidate != null)
                        {
                            Candidate.candidateStatus = 9;
                        }
                        db.SaveChanges();

                    }
                }
                return 1;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/ReportModel.cs/SaveCandidateStatusForBulkUpdate.Exception- UserId = " + UserId + " : " + Ex.ToString());
            }
            return 0;
        }

        

        }

}