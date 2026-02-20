using iMocha.Common;
using iMocha.Web.EDCL;
using iMocha.Web.Models.AzureEntity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace iMocha.Web.Models
{
    public class ComparativeReportsDataModel
    {
        public long TestId { get; set; }
        public string TestName { get; set; }
        public string ShareWithEmailId { get; set; }
        public List<TestDropdownDataModel> Tests { get; set; }
        public List<CandidateData> Candidates { get; set; }
        public List<CandidateDropdownDataModel> DropdownCandidates { get; set; }


        public ComparativeReportsDataModel()
        {
            Tests = new List<TestDropdownDataModel>();
            Candidates = new List<CandidateData>();
            DropdownCandidates = new List<CandidateDropdownDataModel>();
        }
        public string GetTestNameByTestID(long testId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var TestData = db.CustTests.FirstOrDefault(x => x.TestId == testId && x.UserID == UserSession.UserId);
                    return TestData == null ? "" : TestData.TestName;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/ComparativeReportsDataModel.cs/GetTestNameByTestID.Exception - TestId = " + testId + " : " + Ex.ToString());
            }
            return "";
        }

        public List<CandidateDropdownDataModel> GetAllCandidateAppearedForTest(long testId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {

                    var ValidTestId = db.CustTests.FirstOrDefault(x => x.TestId == testId && x.CustomerId == UserSession.CustomerId);
                    if (ValidTestId == null)
                    {
                        return new List<CandidateDropdownDataModel>();
                    }
                    var Candidates = (from ti in db.TestInvitaions
                                      join ct in db.CandidateTests on ti.TestInvitationID equals ct.TestInvitationID
                                      where (ti.TestID == testId && ct.MFRTestStatus == 8)
                                      select new CandidateDropdownDataModel
                                      {
                                          CandidateName = ti.FullName,
                                          EmailId = ti.CandidateEmail,
                                          TestInvitationId = ti.TestInvitationID
                                      }).ToList();
                    return Candidates;

                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/ComparativeReportsDataModel.cs/GetAllCandidateAppearedForTest.Exception - TestId = " + testId + " : " + Ex.ToString());
            }
            return new List<CandidateDropdownDataModel>();
        }
        public CandidateData GetCandidateData(long testInvitationId, long testId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var Data = (from dd in db.TestInvitaions where (dd.TestInvitationID == testInvitationId && dd.TestID==testId) select dd).FirstOrDefault();
                    if (Data!=null) { 
                    var Candidate = (from ti in db.TestInvitaions
                                     join ct in db.CandidateTests on ti.TestInvitationID equals ct.TestInvitationID
                                     //join c in db.CustTests on ti.TestID equals c.TestId
                                     where (ti.TestInvitationID == testInvitationId && ct.MFRTestStatus == 8)
                                     select new CandidateData
                                     {
                                         TestId = ti.TestID,
                                         CandidateName = ti.FullName,
                                         EmailId = ti.CandidateEmail,
                                         TestInvitationId = ti.TestInvitationID,
                                         CandidateScore = ct.CandidateTestResult ?? 0,
                                         TestScore = ct.TotalScore ?? 0,
                                         TimeViolation = ct.TimeViolation ?? 0,
                                         WindowViolation = ct.WindowViolation ?? 0,
                                         TestTime = ct.TestDuration ?? 0,
                                         TimeTaken = ct.TotalTime ?? 0,
                                         ViolatedImages = ct.ViolatedProctoringImages ?? 0

                                     }).FirstOrDefault();


                    PerformanceCategoryModel model = new PerformanceCategoryModel();
                    int CategoryType = model.CheckPerformanceCategoryType(Candidate.TestId);

                    var PerformanceCategoryList = model.GetAllPerformanceCategoryList(Candidate.TestId, CategoryType);
                    int Percentage = 0;
                    if (Candidate.TestScore != 0)
                    {
                        Percentage = (int)Math.Round(Convert.ToDouble((Candidate.CandidateScore / Candidate.TestScore) * 100));
                    }

                    if (Percentage < 0)
                    {
                        Percentage = 0;
                    }

                    Candidate.PerformanceCategory = PerformanceCategoryList.FirstOrDefault(x => x.minpercentage <= Percentage && x.maxpercentage >= Percentage);

                    List<SectionDetailsTableEntity> SectionDetailsE = new List<SectionDetailsTableEntity>();

                    SectionDetailsE = SectionDetailsTableEntity.GetSectionDetails(testInvitationId.ToString());

                    foreach (var obj in SectionDetailsE)
                    {
                        var secObj = new SectionData();

                        secObj.SectionName = obj.SectionName;
                        secObj.SectionScore = obj.SectionScore;
                        secObj.SectionCandidateScore = obj.CandidateScore;

                        int SecPercentage = (int)Math.Round(Convert.ToDouble((secObj.SectionCandidateScore / secObj.SectionScore) * 100));
                        if (SecPercentage < 0)
                        {
                            SecPercentage = 0;
                        }
                        secObj.SectionPerformanceCategory = PerformanceCategoryList.FirstOrDefault(x => x.minpercentage <= SecPercentage && x.maxpercentage >= SecPercentage);
                        Candidate.Sections.Add(secObj);
                    }

                    return Candidate;

                }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/ComparativeReportsDataModel.cs/GetCandidateData.Exception");
            }
            return new CandidateData();
        }
        public List<TestDropdownDataModel> GetAllUserTest()
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {


                    var Tests = (from ct in db.CustTests
                                 join ta in db.TestAccesses on ct.TestId equals ta.TestId
                                 join tapm in db.TestAccessPermissionMappings on ta.TestAccessId equals tapm.TestAccessId
                                 where (ta.UserId == UserSession.UserId && tapm.ViewReports == 1)
                                 select new TestDropdownDataModel
                                 {
                                     TestName = ct.TestName,
                                     TestId = ct.TestId,
                                     IsSharedTest = ta.Owner ?? 1,
                                     Status = ct.Status
                                     //ReportCount=0
                                 }).OrderBy(x => x.TestName).ToList();

                    var TestsWithCount = (from c in db.CandidateTests
                                          join t in db.TestInvitaions on c.TestInvitationID equals t.TestInvitationID
                                          join ta in db.TestAccesses on t.TestID equals ta.TestId
                                          // where (ta.UserId == UserSession.UserId && c.MFRTestStatus == 8 && ta.Status == 1) 
                                          where (ta.UserId == UserSession.UserId && ta.Status == 1)
                                          group c by ta.TestId into g
                                          select new
                                          {
                                              TestId = g.Key,   
                                              TestTaken = g.Count()
                                          }).ToList();

                    foreach (var testobj in Tests)
                    {
                        var ReportCount = TestsWithCount.FirstOrDefault(x => x.TestId == testobj.TestId);
                        if (ReportCount != null)
                        {
                            testobj.ReportCount = ReportCount.TestTaken;
                        }

                    }

                    return Tests;

                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/ComparativeReportsDataModel.cs/GetAllUserTest.Exception");
            }
            return new List<TestDropdownDataModel>();
        }

        // Added by Viveka on 06/08/2021 for Offline Excel Dwnld to get the Contact Email Id
        public string GetContactEmailId()
        {
            try
            {
                var contactEmailId = "";
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    contactEmailId = db.UserMasters.FirstOrDefault(x => x.UserId == UserSession.UserId).OriginalEmail;
                }

                contactEmailId = !(string.IsNullOrEmpty(contactEmailId)) ? contactEmailId : UserSession.LoginEmailId;

                return contactEmailId;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Model/ComparativeReportsDataModel.cs/GetContactEmailId.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }

            return "";
        }
    }

    public class TestDropdownDataModel
    {
        public long TestId { get; set; }
        public string TestName { get; set; }
        public int IsSharedTest { get; set; }
        public int ReportCount { get; set; }
        public int Status { get; set; }

    }
    public class CandidateDropdownDataModel
    {
        public string CandidateName { get; set; }
        public string EmailId { get; set; }
        public long TestInvitationId { get; set; }
    }

    public class CandidateData
    {
        public long TestId { get; set; }
        public long TestInvitationId { get; set; }
        public string CandidateName { get; set; }
        public string EmailId { get; set; }
        public decimal TestScore { get; set; }
        public decimal CandidateScore { get; set; }
        public int TestTime { get; set; }
        public int TimeTaken { get; set; }
        public int TimeViolation { get; set; }
        public int WindowViolation { get; set; }
        public int ViolatedImages { get; set; }
        public PerformanceCategory PerformanceCategory { get; set; }
        public List<SectionData> Sections { get; set; }

        public CandidateData()
        {
            Sections = new List<SectionData>();
        }
    }
    public class SectionData
    {
        public string SectionName { get; set; }
        public double SectionScore { get; set; }
        public double SectionCandidateScore { get; set; }
        public PerformanceCategory SectionPerformanceCategory { get; set; }

    }
}