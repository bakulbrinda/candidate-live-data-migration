using iMocha.Common;
using iMocha.Web.Areas.Analytics.Models;
using iMocha.Web.EDCL;
using iMocha.Web.Models;
using iMocha.Web.Models.IMActionFilters;
using OpenAI_API.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using static iMocha.Web.Models.MicrositeModel;
using static iMocha.Web.Models.MicrositeModel.MicrositeCandidateDetailsModel;
using static iMocha.Web.Models.MicrositeModel.MicrositeInterviewsDetailsModel;
using static iMocha.Web.Models.MicrositeModel.MicrositeInvitationDetailsModel;
using static iMocha.Web.Models.MicrositeModel.MicrositeTestReportsDetailsModel;

namespace iMocha.Web.Controllers
{
	public class CandidatesController : Controller
	{
		long TestId = 0;
		bool successtestId;
		public ActionResult LiveData()
		{
			long TotalCandidate = 0;
			CandidateModel Candidate = new CandidateModel();
			try
			{
				DepartmentJobRoleListWrapperModel list = new DepartmentJobRoleListWrapperModel();
				if (@UserSession.AccountType == 2 && @UserSession.CustomerId != 254954 && @UserSession.CustomerId != 255128)
				{

					UpskillingEmployeeEnrollmentModel getAllDepartments = new UpskillingEmployeeEnrollmentModel();
					list.DeartmentList = getAllDepartments.GetAllDepartments();
					UpskillingEmployeeEnrollmentModel getAllJobRoles = new UpskillingEmployeeEnrollmentModel();
					list.JobRoleList = getAllJobRoles.GetAllJobRoles();

					ViewBag.TotalCandidate = TotalCandidate;
					//-------------------End---------------------------------------
					return View(list);
				}
				else
				{
					return View(list);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogging.SendErrorTomail(ex);
			}
			return View();
		}

		public JsonResult GetAllTestDropDownData()
		{
			CandidateModel candidate = new CandidateModel();
			try
			{
				var Tests = candidate.GetAllUserTest();
				return Json(Tests);
			}
			catch (Exception Ex)
			{
				General.ErrorLog(Ex.ToString());
			}
			return Json(0);

		}
		[HttpPost]
		public JsonResult dt(int start, int length, long TestId, string order, string orderDirction, DateTime StartDate, DateTime EndDate, long candidateStatus, long DepartmentId, long JobRoleId, long TimeFlag, string TestStatus = "", int draw = 0, string search = "")
		{

			CandidateModel Analystics = new CandidateModel();
			CandidateStatisticsModel Model = Analystics.GetMyTestsReportData(draw, TestId, TestStatus, start, StartDate, EndDate, length, search, order, orderDirction, candidateStatus, DepartmentId, JobRoleId, TimeFlag);
			return Json(Model);
		}

		public List<TestDropdownDataModel> GetAllCreatedUserTest(int IsRequestForSharedTest)
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{

					if (IsRequestForSharedTest == 0)
					{
						var Tests = (from ct in db.CustTests
										 //where (ct.UserID == UserSession.UserId && ct.Status == 1)
									 where (ct.UserID == UserSession.UserId)
									 select new TestDropdownDataModel
									 {
										 TestName = ct.TestName,
										 TestId = ct.TestId,
										 Status = ct.Status

									 }).OrderBy(x => x.TestName).ToList();

						var TestsWithCount = (from c in db.CandidateTests
											  join t in db.TestInvitaions on c.TestInvitationID equals t.TestInvitationID
											  join ct in db.CustTests on t.TestID equals ct.TestId
											  where (ct.UserID == UserSession.UserId)
											  group c by ct.TestId into g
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
					else
					{
						var Tests = (from ta in db.TestAccesses
									 join tapm in db.TestAccessPermissionMappings on ta.TestAccessId equals tapm.TestAccessId
									 join ct in db.CustTests on ta.TestId equals ct.TestId
									 //where (ta.UserId == UserSession.UserId && ct.Status == 1 && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports==1)
									 where (ta.UserId == UserSession.UserId && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports == 1)
									 select new TestDropdownDataModel
									 {
										 TestName = ct.TestName,
										 TestId = ct.TestId,
										 Status = ct.Status
									 }).OrderBy(x => x.TestName).ToList();

						var TestsWithCount = (from c in db.CandidateTests
											  join t in db.TestInvitaions on c.TestInvitationID equals t.TestInvitationID
											  join ct in db.TestAccesses on t.TestID equals ct.TestId
											  where (ct.UserId == UserSession.UserId && ct.Owner == 0)
											  group c by ct.TestId into g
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
			}
			catch (Exception Ex)
			{
				General.ErrorLog(Ex.ToString());

			}
			return new List<TestDropdownDataModel>();
		}

		#region Shared Reports
		[SingleSessionActionFilter()]
		public ActionResult SharedReports()
		{
			Dictionary<long, string> users = CandidateModel.ReportsSharedByUsers();
			return View(users);
		}

		public JsonResult srdt(int start, int length, long TestId, long user, string order, string orderDirction, long DepartmentId, long JobRoleId, long TimeFlag, string search = "", int draw = 0)
		{

			CandidateModel Candidate = new CandidateModel();
			CandidateStatisticsModel Model = Candidate.GetSharedReportsData(draw, TestId, user, start, length, search, order, orderDirction, DepartmentId, JobRoleId, TimeFlag);

			return Json(Model);
		}

		#endregion

		#region All Reports Tab - My Test Reports
		public ActionResult AllReports()
		{
			ComparativeReportsDataModel Model = new ComparativeReportsDataModel();

			ViewBag.ContactEmail = !(string.IsNullOrEmpty(Model.GetContactEmailId())) ? Model.GetContactEmailId() : UserSession.LoginEmailId;

			return View(Model);
		}

		[HttpPost]
		public ActionResult GetGridData(AdvancedSearchApiRequestModel model)
		{
			AdvancedSearchModel advancedSearchReq = new AdvancedSearchModel();
			dynamic response = advancedSearchReq.GetTestGridData(model);
			return Json(response);
		}

        [HttpPost]
        public JsonResult GetTestIDfromLabel(string Labelstr, string id)
        {
            AdvancedSearchModel advancedSearchReq = new AdvancedSearchModel();
            dynamic response = advancedSearchReq.IM_GetTestIDfromLabel(Labelstr, Convert.ToInt32(id));

            return Json(response, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTestDropDownData(string id)
		{
			AdvancedSearchModel Model = new AdvancedSearchModel();
			try
			{
				var Tests = Model.GetAllCreatedUserTest(Convert.ToInt32(id));
				return Json(Tests);
			}
			catch (Exception Ex)
			{
			}
			return Json(0);
		}

		public JsonResult GetSeletedUserTestsDropDownData(long userId)
		{
			AdvancedSearchModel Model = new AdvancedSearchModel();
			try
			{
				var Tests = Model.GetSelectedUserTest(userId);
				return Json(Tests);
			}
			catch (Exception Ex)
			{
			}
			return Json(0);
		}
		[HttpGet]
        public JsonResult GetTestLabelsNames(long? testId)
        {
            AdvancedSearchModel asDbAzureQueries = new AdvancedSearchModel();
            var testLabels = asDbAzureQueries.GetTestLabels(testId);
            return Json(testLabels, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
		public JsonResult GetTestLinks(string testId)
		{

			if (!string.IsNullOrEmpty(testId.Trim()))
			{
				AdvancedSearchModel asDbAzureQueries = new AdvancedSearchModel();
				successtestId = Int64.TryParse(testId.Trim(), out TestId);
				TestLinksAndTestScore testLinksAndTestScore = asDbAzureQueries.GetTestLinksForTest(TestId);

				return Json(testLinksAndTestScore);
			}
			return Json(-1);
		}

		[HttpPost]
		public JsonResult GetMaxScores(string testId)  //old: GetSectionsDetails, new :GetMaxScores
		{
			if (!string.IsNullOrEmpty(testId.Trim()))
			{
				AdvancedSearchModel asDbQueries = new AdvancedSearchModel();
				successtestId = Int64.TryParse(testId, out TestId);
				MaxScoreResponseModel maxScores = asDbQueries.GetMaxScoresForTestId(TestId, UserSession.UserId);
				return Json(maxScores);
			}
			return Json(-1);
		}
		[HttpPost]
		public JsonResult GetPerformanceCategories(string testId)
		{
			if (!string.IsNullOrEmpty(testId.Trim()))
			{
				AdvancedSearchModel asDbAzureQueries = new AdvancedSearchModel();
				successtestId = Int64.TryParse(testId.Trim(), out TestId);
				PerformanceCategories performanceCategories = asDbAzureQueries.GetPerformanceCategoriesForTest(TestId);
				return Json(performanceCategories);
			}
			return Json(-1);
		}
		[HttpPost]
		public JsonResult GetAverageCandidateTestTime(string testId)
		{

			if (!string.IsNullOrWhiteSpace(testId))
			{
				AdvancedSearchModel asDbAzureQueries = new AdvancedSearchModel();
				successtestId = Int64.TryParse(testId.Trim(), out TestId);
				var testLinksAndTestScore = asDbAzureQueries.GetAverageCandidateTestTime(TestId);

				return Json(testLinksAndTestScore);
			}
			return Json(-1);
		}
		#endregion

		#region All Reports Tab - Shared Test Reports

		[SingleSessionActionFilter()]
		public ActionResult SharedTestsReports()
		{
			ComparativeReportsDataModel Model = new ComparativeReportsDataModel();

			ViewBag.ContactEmail = !(string.IsNullOrEmpty(Model.GetContactEmailId())) ? Model.GetContactEmailId() : UserSession.LoginEmailId;

			return View(Model);

		}
		#region Sub User Repots
		[SingleSessionActionFilter()]
		public ActionResult SubUserReports()
		{
			ComparativeReportsDataModel Model = new ComparativeReportsDataModel();
			ViewBag.ContactEmail = !(string.IsNullOrEmpty(Model.GetContactEmailId())) ? Model.GetContactEmailId() : UserSession.LoginEmailId;
			return View(Model);
		}
		#endregion

		public JsonResult sdt(int start, int length, long TestId, long user, string order, string orderDirction, string search = "", int draw = 0)
		{
			AnalyticsModel Analystics = new AnalyticsModel();
			CandidateStatisticsModel Model = Analystics.GetSharedTestsReportsData(draw, TestId, user, start, length, search, order, orderDirction);

			return Json(Model);
		}

		[HttpPost]
		public JsonResult SharedTestByUserId(long userId)
		{
			long a;

			var result = AnalyticsModel.GetActiveTestsForSharedTestsReports(UserSession.UserId, userId, out a);

			return Json(result);
		}

		#endregion

		#region Microsite Section

		public ActionResult MicrositeCandidateDetails()
		{
			MicrositeCandidateDetailsModel mcdm = new MicrositeCandidateDetailsModel();
			var micrositeCandidateDetailsTabData = mcdm.IM_GetDataForMicrositeCandidateDetailsTab();

			return View(micrositeCandidateDetailsTabData);

		}
		public JsonResult GetMicrositeCandidateDetails(MicrositeCandidateDetailsWrapperModel candidiatesDetailsByFilterModel)
		{
			MicrositeCandidateDetailsModel mcdm = new MicrositeCandidateDetailsModel();
			if (candidiatesDetailsByFilterModel.SearchValue == null)
			{
				candidiatesDetailsByFilterModel.SearchValue = "";
			}
			var candidateDetailsForGrid = mcdm.IM_GetMicrositeCandidateDetails(candidiatesDetailsByFilterModel.OffSet, candidiatesDetailsByFilterModel.PageSize, candidiatesDetailsByFilterModel.SearchValue, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].TenthPercentage, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].TwelfthPercentage, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].DiplomaPercentage, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].BachelorCampus, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].BachelorDiscipline, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].BachelorPercentage, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].BachelorActiveBacklog, candidiatesDetailsByFilterModel.MicrositeCandidateDetails[0].CandidateStatus);
			return Json(candidateDetailsForGrid);
			//return Json(CandidiatesDetailsByFilterModel);
		}

		public JsonResult SendInvitationsForMicrosite(InviteModel InviteM)
		{
			if (InviteM.SelectedRecordForInvitationList.Split(',').Length > 1)
			{
				string[] resultarr = InviteM.SendInvitationsForMicrosite(UserSession.UserId, UserSession.CustomerId, UserSession.CompanyName, UserSession.CustomTestURL, UserSession.LoginEmailId);
				return Json(resultarr);
			}
			return Json(0);
		}
		public ActionResult MicrositeTestInvitations()
		{
			MicrositeInvitationDetailsModel midm = new MicrositeInvitationDetailsModel();
			var invitationDetailsTabData = midm.IM_GetDataForMicrositeInvitationDetailsTab();
			return View(invitationDetailsTabData);

		}
		public JsonResult GetMicrositeTestInvitationsDetails(MicrositeInvitationDetailsWrapperModel invitationDetailsByFilterModel)
		{
			MicrositeInvitationDetailsModel mcdm = new MicrositeInvitationDetailsModel();
			if (invitationDetailsByFilterModel.SearchValue == null)
			{
				invitationDetailsByFilterModel.SearchValue = "";
			}
			var candidateDetailsForGrid = mcdm.IM_GetMicrositeInvitationDetails(invitationDetailsByFilterModel.OffSet, invitationDetailsByFilterModel.PageSize, invitationDetailsByFilterModel.SearchValue, invitationDetailsByFilterModel.MicrositeInvitationDetails[0].CampusName, invitationDetailsByFilterModel.MicrositeInvitationDetails[0].BachelorCampus, invitationDetailsByFilterModel.MicrositeInvitationDetails[0].BachelorDiscipline, invitationDetailsByFilterModel.MicrositeInvitationDetails[0].TestId, invitationDetailsByFilterModel.MicrositeInvitationDetails[0].TestStatus);
			return Json(candidateDetailsForGrid);
			//return Json(CandidiatesDetailsByFilterModel);
		}
		public ActionResult MicrositeTestReports()
		{

			MicrositeTestReportsDetailsModel mtrdm = new MicrositeTestReportsDetailsModel();
			var testReportsDetailsTabData = mtrdm.IM_GetDataForMicrositeTestReportsDetailsTab();
			return View(testReportsDetailsTabData);

		}
		public JsonResult GetMicrositeTestReportsDetails(MicrositeTestReportsDetailsWrapperModel testReportsDetailsByFilterModel)
		{
			MicrositeTestReportsDetailsModel mcdm = new MicrositeTestReportsDetailsModel();
			if (testReportsDetailsByFilterModel.SearchValue == null)
			{
				testReportsDetailsByFilterModel.SearchValue = "";
			}
			if (testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionIdList == null)
			{
				testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionIdList = "";
			}
			if (testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionScoreList == null)
			{
				testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionScoreList = "";
			}
			var candidateDetailsForGrid = mcdm.IM_GetMicrositeTestReportsDetails(testReportsDetailsByFilterModel.OffSet, testReportsDetailsByFilterModel.PageSize, testReportsDetailsByFilterModel.SearchValue, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].CampusName, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].BachelorCampus, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].BachelorDiscipline, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].CandidateStatusId, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].TestId, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].TestStatus, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].TestScoreInPercent, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionIdList, testReportsDetailsByFilterModel.MicrositeTestReportsDetails[0].SectionScoreList);
			return Json(candidateDetailsForGrid);
			//return Json(CandidiatesDetailsByFilterModel);
		}
		public JsonResult GetTestSectionNameDetails(long testId)
		{
			if (testId != 0)
			{
				MicrositeTestReportsDetailsModel mcdm = new MicrositeTestReportsDetailsModel();
				var TestSectionDetails = mcdm.IM_GetTestSectionDetailsForTestId(testId);
				return Json(TestSectionDetails);
			}
			return Json(0);

		}
		[HttpPost]
		public JsonResult SaveMicrositeCandidateStatusForBulkUpdate(MicrositeCandidateStatus data)
		{
			MicrositeCandidateStatus Model = new MicrositeCandidateStatus();
			var IsSaved = Model.SaveCandidateStatusForBulkUpdate(UserSession.UserId, UserSession.CustomerId, data);
			return Json(IsSaved);
		}

		public ActionResult MicrositeInterviews()
		{

			MicrositeInterviewsDetailsModel mtrdm = new MicrositeInterviewsDetailsModel();
			var InterviewsDetailsTabData = mtrdm.IM_GetDataForMicrositeInterviewsDetailsTab();
			return View(InterviewsDetailsTabData);

		}
		public JsonResult GetMicrositeInterviewsDetails(MicrositeInterviewsDetailsWrapperModel InterviewsDetailsByFilterModel)
		{
			MicrositeInterviewsDetailsModel mcdm = new MicrositeInterviewsDetailsModel();
			if (InterviewsDetailsByFilterModel.SearchValue == null)
			{
				InterviewsDetailsByFilterModel.SearchValue = "";
			}
			var InterviewDetailsForGrid = mcdm.IM_GetMicrositeInterviewsDetails(InterviewsDetailsByFilterModel.OffSet, InterviewsDetailsByFilterModel.PageSize, InterviewsDetailsByFilterModel.SearchValue, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].CampusName, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].BachelorCollege, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].BachelorDiscipline, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].CandidateStatusId, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].TestScore, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].InterviewStatus, InterviewsDetailsByFilterModel.MicrositeInterviewsDetails[0].InterviewScoreInPercent);
			return Json(InterviewDetailsForGrid);
			//return Json(CandidiatesDetailsByFilterModel);
		}
		//will require in future when download excel for Microsite-interviews tab requirement will come
		//public JsonResult GetDownloadExcelForMicrositeInterviews(int OffSet, int PageSize,string SearchValue,string CampusName,string BachelorCollege,string BachelorDiscipline,int CandidateStatusId,decimal TestScore,string InterviewStatus,decimal InterviewScore)
		//{
		//    MicrositeInterviewsDetailsModel Model = new MicrositeInterviewsDetailsModel();
		//    var exceldownloadstatus = Model.IM_GetDownloadExcelForMicrositeInterviews(OffSet, PageSize, SearchValue, CampusName, BachelorCollege, BachelorDiscipline, CandidateStatusId, TestScore, InterviewStatus, InterviewScore);
		//    if (exceldownloadstatus == 1)
		//    {
		//        return Json(1);
		//    }
		//    return Json(0);

		//}
		//will require in future when download excel for Microsite-interviews tab requirement will come

		public JsonResult InterviewsShortlistForLoi(string[] selectedRecordForLOI)
		{

			if (selectedRecordForLOI.Length > 0)
			{

				List<string> RecordsToUpdateForLoiList = selectedRecordForLOI.ToList<string>();
				RecordsToUpdateForLoiList.RemoveAll(p => string.IsNullOrEmpty(p));
				MicrositeInterviewsDetailsModel micrositeIDM = new MicrositeInterviewsDetailsModel();
				int result = micrositeIDM.SaveCandidateStatusForShortlistingForLOI(UserSession.CustomerId, RecordsToUpdateForLoiList);
				return Json(result);

			}
			return Json(0);
		}

		#region Bulk Interview
		public JsonResult BulkInterviewSchedule(MochaLiveModel MochaLiveM, string eventId)
		{
			try
			{
				eventId = eventId ?? string.Empty;
				MochaLiveModel model = new MochaLiveModel();
				var result = model.IM_BulkInterviewSchedule(MochaLiveM, eventId);
				return Json(result);
			}
			catch (Exception ex)
			{
				General.ErrorLog("iMocha.Web/Controller/Candidates.cs/BulkInterviewSchedule.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
			}
			return Json(null);
		}

		public JsonResult BulkInterviewDetails(long id)
		{
			try
			{
				MochaLiveModel model = new MochaLiveModel();
				var result = model.IM_BulkInterviewDetails(id);

				return Json(result);
			}
			catch (Exception ex)
			{
				General.ErrorLog("iMocha.Web/Controller/Candidates.cs/BulkInterviewDetails.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
			}
			return Json(null);
		}

		#endregion

		#endregion
	}
}