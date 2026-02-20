using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace iMocha.Web.Models
{
	public class CandidateModel
    {
        public long TestId { get; set; }
        public long TestInvitationId { get; set; }
        public string TestName { get; set; }
        public string AppearedOnString { get; set; }
        public DateTime AppearedOn { get; set; }
        public string FullName { get; set; }
        public string EmailId { get; set; }
        public long DepartmentId { get; set; }
        public long JobRoleId { get; set; }
        public string TestStatus { get; set; }
        public decimal CandidateScore { get; set; }
        public decimal TestScore { get; set; }
        public string Score { get; set; }
        public decimal Percentage { get; set; }
        public decimal Percentile { get; set; }
        public string ResultStatus { get; set; }
        public string ReportStatus { get; set; }
        public int CutOff { get; set; }
        public int IsRead { get; set; }
        public int WV { get; set; }
        public int TV { get; set; }
        public int FinisherFlag {  get; set; }
		public int TimeTaken { get; set; }

		public int IsReattemptAllowed { get; set; }
        public int ProctoringImages { get; set; }
        public int ViolatedProctoringImages { get; set; }
        public string SharedBy { get; set; }
        public PerformanceCategory PerformanceCategories { get; set; }
        public long CandidateStatusId { get; set; }
        public int EvaluateReportManually { get; set; }
        public int ReportReviewStatus { get; set; }
        public int ImageProctoringFlag { get; set; }
        public int VideoProctoring { get; set; }    //Added by Viveka on 07/04/22 for Video Proctoring Analysis
        public int ImageProctoring { get; set; }    //Added by Viveka on 07/04/22 for Video Proctoring Analysis
        public string ImageProctoringColorFlag { get; set; }    //Added by Viveka on 23/08/22 for IP New Logic
        public int? EarlyFinishTime {  get; set; }
		public int? LateFinishTime { get; set; }

		public class TestPerformanCategoryList
        {
            public long TestId { get; set; }
            public List<PerformanceCategory> TestReportCategories { get; set; }

            public TestPerformanCategoryList()
            {
                TestReportCategories = new List<PerformanceCategory>();
            }
        }
        public class TestsForDropDown
        {
            public long TestId { get; set; }
            public string TestName { get; set; }
            public int Status { get; set; }
        }

        public class TestStatusCount
        {
            public long ActiveCount { get; set; }
            public long InactiveCount { get; set; }
        }
        int MFRTestStatus = -1;
        //My Tests - Reports
        public Dictionary<long, string> AllTestCount()
        {
            Dictionary<long, string> TempTests = new Dictionary<long, string>();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                db.Configuration.AutoDetectChangesEnabled = false;

                TempTests = db.CustTests
                        .Where(x => x.UserID == UserSession.UserId)
                        .OrderBy(x => x.TestName)
                        .ToDictionary(t => t.TestId, t => t.TestName);
            }
            return TempTests;
        }
        public List<TestDropdownDataModel> GetAllUserTest()
        {

            List<TestDropdownDataModel> Tests = new List<TestDropdownDataModel>();
            DataTable dataTable = new DataTable();
            TimeSpan days = UserSession.ExpireDate.Subtract(DateTime.Now);

            if (HttpContext.Current.Session["IsShowExpiryPopUp"] == null)
            {
                if ((UserSession.RemainTests != "Unlimited" && Convert.ToInt32(UserSession.RemainTests) <= 5) || Math.Truncate(days.TotalDays) < 5)
                {
                    HttpContext.Current.Session["IsShowExpiryPopUp"] = true;
                }
                else
                {
                    HttpContext.Current.Session["IsShowExpiryPopUp"] = false;
                }
            }

            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    long CustomerId = 0;
                    var dcl = new CandidateDCL();
                    dataTable = dcl.IM_GetTestByUserId(UserSession.UserId, CustomerId);
                    if (dataTable.Rows.Count > 0)
                    {
                        Tests = (from items in dataTable.AsEnumerable()
                                 select new TestDropdownDataModel()
                                 {
                                     TestId = items.Field<long>("TestId"),
                                     TestName = items.Field<string>("TestName"),
                                     IsSharedTest = items.Field<int>("Owner")
                                 }).ToList<TestDropdownDataModel>();
                    }


                    return Tests;

                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/AnalyticsModel.cs/GetAllUserTest.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return new List<TestDropdownDataModel>();
        }
        public CandidateStatisticsModel GetMyTestsReportData(int draw, long test, string TestStatus, int start, DateTime StartDate, DateTime EndDate, int length, string search, string order, string orderDirction, long candidateStatus, long DepartmentId, long JobRoleId,long TimeFlag)
        {
            List<CandidateModel> d = new List<CandidateModel>();
            CandidateModel temp;
            CandidateStatisticsModel Model = new CandidateStatisticsModel();
            int totalRecords = 0;
            var dcl = new CandidateDCL();

			if (test == -1)
			{
				TimeFlag = -1;
			}
			if (TestStatus == "Test Status (All)")
            {
                TestStatus = "-1";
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
            StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);

            var data = dcl.IM_GetMyTestsReportData(MFRTestStatus, UserSession.UserId, test, TestStatus, search, StartDate, EndDate, start, length, order, orderDirction, candidateStatus, DepartmentId, JobRoleId, TimeFlag, out totalRecords);
            List<TestPerformanCategoryList> TestListWithCategoriesList = new List<TestPerformanCategoryList>();
            foreach (DataRow r in data.Rows)
            {
                temp = new CandidateModel();
                long testid = Convert.ToInt64(r["TestId"]);
                List<PerformanceCategory> da = new List<PerformanceCategory>();

                var testcat = TestListWithCategoriesList.FirstOrDefault(x => x.TestId == testid);

                if (testcat == null)
                {
                    TestPerformanCategoryList obj = new TestPerformanCategoryList();
                    PerformanceCategoryModel model = new PerformanceCategoryModel();
                    int CategoryType = model.CheckPerformanceCategoryType(testid);

                    da = model.GetAllPerformanceCategoryList(testid, CategoryType);
                    obj.TestId = testid;
                    obj.TestReportCategories = da;
                    TestListWithCategoriesList.Add(obj);
                }
                else
                {
                    da = testcat.TestReportCategories;
                }
                temp.TestId = Convert.ToInt64(r["TestId"]);
                temp.TestInvitationId = Convert.ToInt64(r["TestInvitationID"]);
                temp.CandidateStatusId = Convert.ToInt64(r["CandidateStatusId"]);
                temp.TestName = r["TestName"].ToString();
                temp.FullName = r["FullName"].ToString();
                temp.EmailId = r["CandidateEmail"].ToString();
                temp.DepartmentId = Convert.ToInt64(r["DepartmentID"]);
                temp.JobRoleId = Convert.ToInt64(r["JobRoleID"]);
                temp.CandidateScore = Convert.ToDecimal(r["CandidateTestResult"]);
                temp.TestScore = Convert.ToDecimal(r["TotalScore"]);
                temp.ReportStatus = r["MFRTestStatus"].ToString();
                temp.CutOff = Convert.ToInt32(r["CutOff"]);
                temp.IsRead = Convert.ToInt32(r["IsRead"]);
                temp.WV = Convert.ToInt32(r["WindowViolation"]);
                temp.TV = temp.WV == 0 ? 0 : Convert.ToInt32(r["TimeViolation"]);
                temp.IsReattemptAllowed = Convert.ToInt32(r["IsReattemptAllowed"]);
                temp.ProctoringImages = Convert.ToInt32(r["ProctoringImages"]);
                temp.ViolatedProctoringImages = Convert.ToInt32(r["ViolatedProctoringImages"]);
                temp.FinisherFlag = Convert.ToInt32(r["FinisherFlag"]);

				temp.AppearedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(r["AttemptedOn"]));
                temp.AppearedOnString = IMTimeZone.ConvertToIMFormat(temp.AppearedOn);
                temp.TestStatus =
                    ((r["TestStatus"].ToString() ?? "Complete").ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() != "8" && r["MFRTestStatus"].ToString() != "0") ? "In Progress"
                    :
                    (r["TestStatus"].ToString().ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Test Left"
                    : (r["TestStatus"].ToString().ToUpper() == "COMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Completed"
                    : (r["TestStatus"].ToString().ToUpper() == "TERMINATED" && r["MFRTestStatus"].ToString() == "8") ? "Terminated"
                    : r["TestStatus"].ToString();

                temp.Score = temp.CandidateScore + "/ " + temp.TestScore;
                if (temp.CandidateScore < 0)
                {
                    temp.Percentage = 0;
                }
                else
                {
                    temp.Percentage = Math.Round(temp.TestScore != 0 ? (temp.CandidateScore * 100) / temp.TestScore : 0);
                }
                temp.Percentile = 0;
                temp.ResultStatus = temp.Percentage >= temp.CutOff ? "PASS" : "FAIL";
                TimeSpan time = new TimeSpan(0, 0, 2, 0);
                int days = (DateTime.UtcNow - Convert.ToDateTime(r["AttemptedOn"])).Days;
                if (temp.TestStatus.ToUpper() == "INCOMPLETE" && days < 3)
                {
                    temp.TestStatus = "In Progress";
                }

                else if (temp.TestStatus == "Incomplete" && temp.ReportStatus == "0" && days >= 3)
                {
                    temp.TestStatus = "Suspended";
                }

                temp.PerformanceCategories = da.FirstOrDefault(x => x.minpercentage <= temp.Percentage && x.maxpercentage >= temp.Percentage);

                temp.EvaluateReportManually = Convert.ToInt32(r["EvaluateReportManually"]);
                temp.ReportReviewStatus = Convert.ToInt32(r["ReportReviewStatus"]);

                //Commented by Viveka on 25/08/22 as new column 'ImageProctoringColorFlag' is created for IP new logic
                //temp.ImageProctoringFlag = Convert.ToInt32(r["ImageProctoringFlag"]);
                
                temp.ImageProctoring = Convert.ToInt32(r["ImageProctoring"]);
                temp.VideoProctoring = Convert.ToInt32(r["VideoProctoring"]);

                temp.ImageProctoringColorFlag = r["ImageProctoringColorFlag"].ToString();
				temp.TimeTaken = Convert.ToInt32(r["TimeTaken"]);

				d.Add(temp);
            }
			if (d != null && d.Count > 0 && test == -1)
			{
				List<int> testInvitationIds = ((IEnumerable<dynamic>)d) // Extracting from report list
								  .Select(x => (int)x.TestInvitationId)
								  .ToList();

				if (testInvitationIds != null && testInvitationIds.Any()) // Ensure the list is not empty
				{
					CandidateModel candidateModel = new CandidateModel();
					List<TestAverageTimeModel> avgTestTimeData = candidateModel.GetAverageTestTimeByInvitationIds(testInvitationIds);

					foreach (var avgTestTime in d)
					{
						if (avgTestTimeData != null)
						{
							var match = avgTestTimeData.FirstOrDefault(x => x.testinvitationid == (int)avgTestTime.TestInvitationId);
							if (match != null)
							{
								avgTestTime.EarlyFinishTime = match.lowerBound;
								avgTestTime.LateFinishTime = match.upperBound;
							}
							else
							{
								avgTestTime.EarlyFinishTime = -1; // Set null if no match found
								avgTestTime.LateFinishTime = -1;
							}
						}
						else
						{
							avgTestTime.EarlyFinishTime = -1; // Set null if no match found
							avgTestTime.LateFinishTime = -1;
						}
					}
				}
			}
			Model.draw = draw;
            Model.recordsTotal = totalRecords;
            Model.recordsFiltered = totalRecords;
            Model.data = d;
            Model.error = "";
            return Model;
        }
        public CandidateStatisticsModel GetSharedTestsReportsData(int draw, long test, long user, int start, int length, string search, string order, string orderDirction)
        {
            List<CandidateModel> d = new List<CandidateModel>();

            int totalCount = 0;

            var dcl = new CandidateDCL();
            var table = dcl.IM_GetSharedTestDataUserId(UserSession.UserId, test, user, search, start, length, orderDirction, out totalCount);
            List<TestPerformanCategoryList> TestListWithCategoriesList = new List<TestPerformanCategoryList>();

            foreach (DataRow r in table.Rows)
            {
                var temp = new CandidateModel();

                long testid = Convert.ToInt64(r["TestId"]);
                List<PerformanceCategory> da = new List<PerformanceCategory>();

                var testcat = TestListWithCategoriesList.FirstOrDefault(x => x.TestId == testid);

                if (testcat == null)
                {
                    TestPerformanCategoryList obj = new TestPerformanCategoryList();
                    PerformanceCategoryModel model = new PerformanceCategoryModel();
                    int CategoryType = model.CheckPerformanceCategoryType(testid);

                    da = model.GetAllPerformanceCategoryList(testid, CategoryType);
                    obj.TestId = testid;
                    obj.TestReportCategories = da;
                    TestListWithCategoriesList.Add(obj);
                }
                else
                {
                    da = testcat.TestReportCategories;
                }

                temp.TestInvitationId = Convert.ToInt64(r["TestInvitationID"]);
                temp.TestName = r["TestName"].ToString();
                temp.FullName = r["FullName"].ToString();
                temp.EmailId = r["CandidateEmail"].ToString();

                temp.CandidateScore = Convert.ToDecimal(r["CandidateTestResult"]);
                temp.TestScore = Convert.ToDecimal(r["TotalScore"]);
                temp.ReportStatus = r["MFRTestStatus"].ToString();
                temp.CutOff = Convert.ToInt32(r["CutOff"]);
                temp.IsRead = Convert.ToInt32(r["IsRead"]);
                temp.WV = Convert.ToInt32(r["WindowViolation"]);
                temp.TV = temp.WV == 0 ? 0 : Convert.ToInt32(r["TimeViolation"]);
                temp.IsReattemptAllowed = Convert.ToInt32(r["IsReattemptAllowed"]);
                temp.ProctoringImages = Convert.ToInt32(r["ProctoringImages"]);
                temp.ViolatedProctoringImages = Convert.ToInt32(r["ViolatedProctoringImages"]);

                temp.AppearedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(r["AttemptedOn"]));
                temp.AppearedOnString = IMTimeZone.ConvertToIMFormat(temp.AppearedOn);
                temp.TestStatus = ((r["TestStatus"].ToString() ?? "Complete").ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() != "8" && r["MFRTestStatus"].ToString() != "0") ? "In Progress"
                    : (r["TestStatus"].ToString().ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Test Left"
                    : (r["TestStatus"].ToString().ToUpper() == "COMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Completed"
                                        : (r["TestStatus"].ToString().ToUpper() == "TERMINATED" && r["MFRTestStatus"].ToString() == "8") ? "Terminated"
                    : r["TestStatus"].ToString();
                temp.Score = temp.CandidateScore + "/ " + temp.TestScore;
                if (temp.CandidateScore < 0)
                {
                    temp.Percentage = 0;
                }
                else
                {
                    temp.Percentage = Math.Round(temp.TestScore != 0 ? (temp.CandidateScore * 100) / temp.TestScore : 0);
                }

                temp.Percentile = 0;
                temp.ResultStatus = temp.Percentage >= temp.CutOff ? "PASS" : "FAIL";

                temp.SharedBy = r["SharedBy"].ToString();

                TimeSpan time = new TimeSpan(0, 0, 2, 0);
                int days = (DateTime.UtcNow - Convert.ToDateTime(r["AttemptedOn"])).Days;
                if (temp.TestStatus.ToUpper() == "INCOMPLETE" && days < 3)
                {
                    temp.TestStatus = "In Progress";
                }
                else if (temp.TestStatus == "Incomplete" && temp.ReportStatus == "0" && days >= 3)
                {
                    temp.TestStatus = "Suspended";
                }

                temp.PerformanceCategories = da.FirstOrDefault(x => x.minpercentage <= temp.Percentage && x.maxpercentage >= temp.Percentage);

                d.Add(temp);
            }

            foreach (var item in d)
            {
                item.TestName = ProcessStringModel.TruncateTestName(item.TestName);
            }

            CandidateStatisticsModel Model = new CandidateStatisticsModel();
            Model.draw = draw;
            Model.recordsTotal = totalCount;
            Model.recordsFiltered = totalCount;
            Model.data = d;
            Model.error = "";
            return Model;
        }

        public static List<TestsForDropDown> GetActiveTestsForSharedTestsReports(long shareTestWithUserId, long userId, out long TotalCandidates)
        {
            TotalCandidates = 0;

            List<TestsForDropDown> Tests = new List<TestsForDropDown>();

            try
            {
                var dcl = new CandidateDCL();
                var data = dcl.IM_GetSharedTestCountForUserId(shareTestWithUserId, userId);

                foreach (DataRow row in data.Rows)
                {
                    TotalCandidates += Convert.ToInt32(row["TestTaken"]);

                    Tests.Add(new TestsForDropDown()
                    {
                        TestId = Convert.ToInt64(row["TestId"]),
                        TestName = row["TestName"].ToString() + " (" + row["TestTaken"].ToString() + ")",
                        Status = Convert.ToInt32(row["Status"])
                    });
                }

                return Tests;
            }
            catch (Exception Ex)
            {
                TotalCandidates = 0;
                return new List<TestsForDropDown>();
            }
        }

        public static Dictionary<long, string> ReportsSharedByUsers()
        {
            var model = new CandidateDCL();
            var dt = model.IM_GetSharedReportsUserForUserId(UserSession.UserId);

            var result = new Dictionary<long, string>();

            foreach (DataRow r in dt.Rows)
            {
                result.Add(Convert.ToInt64(r["UserId"]), r["Email"].ToString() + " (" + r["TestTaken"].ToString() + ")");
            }

            return result;
        }

        public CandidateStatisticsModel GetSharedReportsData(int draw, long test, long user, int start, int length, string search, string order, string orderDirction, long DepartmentId, long JobRoleId,long TimeFlag)
        {
            List<CandidateModel> d = new List<CandidateModel>();
            CandidateModel temp;

            int totalRecords = 0;
            var dcl = new CandidateDCL();
            var data = dcl.IM_GetSharedReportData(UserSession.UserId, test, user, search, start, length, orderDirction, DepartmentId, JobRoleId, TimeFlag, out totalRecords);

            List<TestPerformanCategoryList> TestListWithCategoriesList = new List<TestPerformanCategoryList>();

            foreach (DataRow r in data.Rows)
            {
                temp = new CandidateModel();

                long testid = Convert.ToInt64(r["TestId"]);
                List<PerformanceCategory> da = new List<PerformanceCategory>();

                var testcat = TestListWithCategoriesList.FirstOrDefault(x => x.TestId == testid);

                if (testcat == null)
                {
                    TestPerformanCategoryList obj = new TestPerformanCategoryList();
                    PerformanceCategoryModel model = new PerformanceCategoryModel();
                    int CategoryType = model.CheckPerformanceCategoryType(testid);

                    da = model.GetAllPerformanceCategoryList(testid, CategoryType);
                    obj.TestId = testid;
                    obj.TestReportCategories = da;
                    TestListWithCategoriesList.Add(obj);
                }
                else
                {
                    da = testcat.TestReportCategories;
                }

                temp.TestInvitationId = Convert.ToInt64(r["TestInvitationID"]);
                temp.CandidateStatusId = Convert.ToInt64(r["CandidateStatusId"]);
                temp.TestName = r["TestName"].ToString();
                temp.FullName = r["FullName"].ToString();
                temp.EmailId = r["CandidateEmail"].ToString();
                temp.DepartmentId = Convert.ToInt64(r["DepartmentID"]);
                temp.JobRoleId = Convert.ToInt64(r["JobRoleID"]);
                temp.CandidateScore = Convert.ToDecimal(r["CandidateTestResult"]);
                temp.TestScore = Convert.ToDecimal(r["TotalScore"]);
                temp.ReportStatus = r["MFRTestStatus"].ToString();
                temp.CutOff = Convert.ToInt32(r["CutOff"]);
                temp.IsRead = Convert.ToInt32(r["IsRead"]);
                temp.WV = Convert.ToInt32(r["WindowViolation"]);
                temp.TV = temp.WV == 0 ? 0 : Convert.ToInt32(r["TimeViolation"]);
                temp.IsReattemptAllowed = Convert.ToInt32(r["IsReattemptAllowed"]);
                temp.ProctoringImages = Convert.ToInt32(r["ProctoringImages"]);
                temp.ViolatedProctoringImages = Convert.ToInt32(r["ViolatedProctoringImages"]);
                temp.SharedBy = r["SharedBy"].ToString();
                temp.AppearedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(r["AttemptedOn"]));
                temp.AppearedOnString = IMTimeZone.ConvertToIMFormat(temp.AppearedOn);
                temp.TestStatus = ((r["TestStatus"].ToString() ?? "Complete").ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() != "8" && r["MFRTestStatus"].ToString() != "0") ? "In Progress"
                    : (r["TestStatus"].ToString().ToUpper() == "INCOMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Test Left"
                    : (r["TestStatus"].ToString().ToUpper() == "COMPLETE" && r["MFRTestStatus"].ToString() == "8") ? "Completed"
                    : (r["TestStatus"].ToString().ToUpper() == "TERMINATED" && r["MFRTestStatus"].ToString() == "8") ? "Terminated"
                    : r["TestStatus"].ToString();
                temp.Score = temp.CandidateScore + "/ " + temp.TestScore;
                if (temp.CandidateScore < 0)
                {
                    temp.Percentage = 0;
                }
                else
                {
                    temp.Percentage = Math.Round(temp.TestScore != 0 ? (temp.CandidateScore * 100) / temp.TestScore : 0);
                }

                temp.Percentile = 0;
                temp.ResultStatus = temp.Percentage >= temp.CutOff ? "PASS" : "FAIL";
                TimeSpan time = new TimeSpan(0, 0, 2, 0);
                int days = (DateTime.UtcNow - Convert.ToDateTime(r["AttemptedOn"])).Days;
                if (temp.TestStatus.ToUpper() == "INCOMPLETE" && days < 3)
                {
                    temp.TestStatus = "In Progress";
                }

                else if (temp.TestStatus == "Incomplete" && temp.ReportStatus == "0" && days >= 3)
                {
                    temp.TestStatus = "Suspended";
                }

                temp.PerformanceCategories = da.FirstOrDefault(x => x.minpercentage <= temp.Percentage && x.maxpercentage >= temp.Percentage);
                temp.EvaluateReportManually = Convert.ToInt32(r["EvaluateReportManually"]);
                temp.ReportReviewStatus = Convert.ToInt32(r["ReportReviewStatus"]);

                //Commented by Viveka on 25/08/22 as new column 'ImageProctoringColorFlag' is created for IP new logic
                //temp.ImageProctoringFlag = Convert.ToInt32(r["ImageProctoringFlag"]);
                temp.ImageProctoring = Convert.ToInt32(r["ImageProctoring"]);
                temp.VideoProctoring = Convert.ToInt32(r["VideoProctoring"]);

                temp.ImageProctoringColorFlag = r["ImageProctoringColorFlag"].ToString();
				temp.FinisherFlag = Convert.ToInt32(r["FinisherFlag"]);
				temp.TimeTaken = Convert.ToInt32(r["TimeTaken"]);

				d.Add(temp);
            }

		    if (d != null && d.Count > 0 && test == -1)
			{
				List<int> testInvitationIds = ((IEnumerable<dynamic>)d) // Extracting from report list
								  .Select(x => (int)x.TestInvitationId)
								  .ToList();

				if (testInvitationIds != null && testInvitationIds.Any()) // Ensure the list is not empty
				{
					CandidateModel candidateModel = new CandidateModel();
					List<TestAverageTimeModel> avgTestTimeData = candidateModel.GetAverageTestTimeByInvitationIds(testInvitationIds);

					foreach (var avgTestTime in d)
					{
						if (avgTestTimeData != null)
						{
							var match = avgTestTimeData.FirstOrDefault(x => x.testinvitationid == (int)avgTestTime.TestInvitationId);
							if (match != null)
							{
								avgTestTime.EarlyFinishTime = match.lowerBound;
								avgTestTime.LateFinishTime = match.upperBound;
							}
							else
							{
								avgTestTime.EarlyFinishTime = -1; // Set null if no match found
								avgTestTime.LateFinishTime = -1;
							}
						}
						else
						{
							avgTestTime.EarlyFinishTime = -1; // Set null if no match found
							avgTestTime.LateFinishTime = -1;
						}
					}
				}
			}
			foreach (var item in d)
            {
                item.TestName = ProcessStringModel.TruncateTestName(item.TestName);
            }

            CandidateStatisticsModel Model = new CandidateStatisticsModel();
            Model.draw = draw;
            Model.recordsTotal = totalRecords;
            Model.recordsFiltered = totalRecords;
            Model.data = d;
            Model.error = "";

            return Model;
        }

        public List<TestAverageTimeModel> GetAverageTestTimeByInvitationIds(List<int> testInvitationId)
        {
			string outputJson = new CandidateDCL().GetAverageTestTimeByInvitationIds(string.Join(",", testInvitationId)); 
            return string.IsNullOrWhiteSpace(outputJson) ? new List<TestAverageTimeModel>() : JsonConvert.DeserializeObject<List<TestAverageTimeModel>>(outputJson);
		}

	}

	public class TestAverageTimeModel
	{
		public long testinvitationid { get; set; }
		public long testid { get; set; }
		public int AvgTestTime { get; set; }
        public int? lowerBound {  get; set; }
        public int? upperBound { get; set; }
	}
	public class CandidateStatisticsModel
    {
        public int draw { get; set; }
        public int recordsTotal { get; set; }
        public int recordsFiltered { get; set; }
        public List<CandidateModel> data { get; set; }
        public string error { get; set; }
    }

   
        public class TestPerformanCategoryList
        {
            public long TestId { get; set; }
            public List<PerformanceCategory> TestReportCategories { get; set; }

            public TestPerformanCategoryList()
            {
                TestReportCategories = new List<PerformanceCategory>();
            }
        }
        public class TestsForDropDown
        {
            public long TestId { get; set; }
            public string TestName { get; set; }
            public int Status { get; set; }
        }


}