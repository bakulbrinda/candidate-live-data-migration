using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using iMocha.Web.Models;
using iMocha.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static iMocha.Web.Models.CandidateModel;

namespace iMocha.Web.Models
{
    public class AnalyticsModel
    {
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
                    var dcl = new AnalyticsDCL();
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

        #region All Reports - Shared Test Reports
        public CandidateStatisticsModel GetSharedTestsReportsData(int draw, long test, long user, int start, int length, string search, string order, string orderDirction)
        {
            List<CandidateModel> d = new List<CandidateModel>();

            int totalCount = 0;

            var dcl = new AnalyticsDCL();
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
                var dcl = new AnalyticsDCL();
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

        #endregion

        public TestStatusCount IM_GetTestStatusCount(string analytics, long UserId)
        {
            try
            {
                TestStatusCount tsCount = new TestStatusCount();
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;

                    switch (analytics)
                    {
                        case "TestPerformance":
                            if (UserId == 0)
                            {
                                var tests = (from t in db.CustTests
                                                 //join st in db.TestAccesses on t.TestId equals st.TestId    //db.TestAccesses => For Shared Tests
                                             join ti in db.TestInvitaions on t.TestId equals ti.TestID  //db.TestInvitations => so that only invited tests are shown
                                             where t.CustomerId == UserSession.CustomerId //st.CustomerId == UserSession.CustomerId && (st.Owner == 1 || st.Status == 1) && st.Owner == 1
                                             select new
                                             {
                                                 t.TestId,
                                                 t.TestName,
                                                 t.Status
                                             }).Distinct().ToList();

                                tsCount.InactiveCount = tests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = tests.Where(s => s.Status == 1).Count();
                            }
                            else
                            {
                                var tests = (from t in db.CustTests
                                             join st in db.TestAccesses on t.TestId equals st.TestId
                                             join ti in db.TestInvitaions on t.TestId equals ti.TestID
                                             where st.UserId == UserId && (st.Owner == 1 || st.Status == 1) && st.Owner == 1
                                             select new
                                             {
                                                 t.TestId,
                                                 t.TestName,
                                                 t.Status
                                             }).Distinct().ToList();

                                tsCount.InactiveCount = tests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = tests.Where(s => s.Status == 1).Count();

                            }
                            break;

                        case "InviteCandidates":

                            if (!(UserSession.RoleId == 3 || UserSession.SuperAdmin == 1))
                            {
                                UserId = UserSession.UserId;
                            }

                            if (UserId == 0)
                            {
                                var invTests = (from t in db.CustTests
                                                where t.CustomerId == UserSession.CustomerId
                                                select new
                                                {
                                                    t.TestId,
                                                    t.TestName,
                                                    t.Status
                                                }).Distinct().ToList();

                                tsCount.InactiveCount = invTests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = invTests.Where(s => s.Status == 1).Count();
                            }
                            else
                            {
                                var invTests = (from t in db.CustTests
                                                join st in db.TestAccesses on t.TestId equals st.TestId
                                                //join ti in db.TestInvitaions on t.TestId equals ti.TestID
                                                //join tp in db.TestAccessPermissionMappings on st.TestAccessId equals tp.TestAccessId    //For invite Permission
                                                where st.UserId == UserId && st.Status == 1 //(st.Owner == 1 || st.Status == 1) && st.Owner == 1
                                                select new
                                                {
                                                    t.TestId,
                                                    t.TestName,
                                                    t.Status
                                                }).Distinct().ToList();

                                tsCount.InactiveCount = invTests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = invTests.Where(s => s.Status == 1).Count();
                            }

                            break;

                        case "RecruiterPerformance":
                            if (UserId == 0)
                            {
                                var recruiterTests = (from t in db.CustTests
                                                      join ti in db.TestInvitaions on t.TestId equals ti.TestID
                                                      where t.CustomerId == UserSession.CustomerId
                                                      select new
                                                      {
                                                          t.TestId,
                                                          t.TestName,
                                                          t.Status
                                                      }).Distinct().ToList();

                                tsCount.InactiveCount = recruiterTests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = recruiterTests.Where(s => s.Status == 1).Count();
                            }
                            else
                            {
                                var recruiterTests = (from t in db.CustTests
                                                      join ti in db.TestInvitaions on t.TestId equals ti.TestID
                                                      join ctl in db.CustTestLinks on t.TestId equals ctl.TestId
                                                      where t.CustomerId == UserSession.CustomerId && ti.StatusId != 4 && ((ti.InvitedBy == 0 || ti.InvitedBy == null) ? ctl.UserId == UserId : ti.InvitedBy == UserId)
                                                      select new
                                                      {
                                                          t.TestId,
                                                          t.TestName,
                                                          t.Status
                                                      }).Distinct().ToList();


                                tsCount.InactiveCount = recruiterTests.Where(s => s.Status != 1).Count();
                                tsCount.ActiveCount = recruiterTests.Where(s => s.Status == 1).Count();

                            }
                            break;
                    }
                }

                return tsCount;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/AnalyticsModel.cs/IM_GetTestStatusCount().Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return null;
        }
    }
    public class TestStatusCount
    {
        public long ActiveCount { get; set; }
        public long InactiveCount { get; set; }
    }
}