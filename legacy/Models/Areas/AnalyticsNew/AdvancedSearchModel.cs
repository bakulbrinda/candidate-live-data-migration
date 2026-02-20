using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using iMocha.Web.Models;
using iMocha.Web.Models.AzureEntity;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Web;

namespace iMocha.Web.Areas.Analytics.Models
{
	public class AdvancedSearchModel
	{
		static CloudStorageAccount storageAccount;
		static CloudTableClient tableClient;
		static CloudTable table;
		List<TestPerformanCategoryList> TestListWithCategoriesList = new List<TestPerformanCategoryList>(); //added by Rohit on 15-1-2019, to have performance categories list as for global use
		long testId = 0;
		bool successTestId;
		private static void AzureConnInit()
		{
			// storageAccount = CloudStorageAccount.Parse(ConfigurationManager.ConnectionStrings["StorageConnectionString"].ToString());
			storageAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["IMAzureStorage"]);

			tableClient = storageAccount.CreateCloudTableClient();

			table = tableClient.GetTableReference("rptsectionsdetails");
		}

		//initialising only once in constructor
		public AdvancedSearchModel()
		{
			AzureConnInit();
		}

		//filling "Tests" dropdowns modified by vijay on 19/7/2019
		public List<TestDropdownDataModel> GetAllCreatedUserTest(int IsRequestForSharedTest)
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{
					if (IsRequestForSharedTest == 2) // 2 for subuser test to get test of customer level
					{
						var Tests = (from ct in db.CustTests
									 where (ct.CustomerId == UserSession.CustomerId) && ct.TestTypeId != 8
									 select new TestDropdownDataModel
									 {
										 TestName = ct.TestName,
										 TestId = ct.TestId,
										 Status = ct.Status

									 }).OrderBy(x => x.TestName).ToList();
						var TestsWithCount = (from c in db.CandidateTests
											  join t in db.TestInvitaions on c.TestInvitationID equals t.TestInvitationID
											  join ct in db.CustTests on t.TestID equals ct.TestId
											  where (ct.CustomerId == UserSession.CustomerId)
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
					if (IsRequestForSharedTest == 0)
					{
						var Tests = (from ct in db.CustTests
										 //where (ct.UserID == UserSession.UserId && ct.Status == 1)
									 where (ct.UserID == UserSession.UserId) && ct.TestTypeId != 8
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
									 where (ta.UserId == UserSession.UserId && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports == 1 && ct.TestTypeId != 8)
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
			}
			return new List<TestDropdownDataModel>();
		}
		public List<TestDropdownDataModel> GetSelectedUserTest(long UserId)
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{
					var Tests = (from ct in db.CustTests
								 where (ct.UserID == UserId) && ct.TestTypeId != 8
								 select new TestDropdownDataModel
								 {
									 TestName = ct.TestName,
									 TestId = ct.TestId,
									 Status = ct.Status
								 }).OrderBy(x => x.TestName).ToList();
					var TestsWithCount = (from c in db.CandidateTests
										  join t in db.TestInvitaions on c.TestInvitationID equals t.TestInvitationID
										  join ct in db.CustTests on t.TestID equals ct.TestId
										  where (ct.CustomerId == UserSession.CustomerId)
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
			catch (Exception Ex)
			{
				// General.ErrorLog("iMocha.Web/Models/AdvancedSearchModel.cs/GetAllTestsForUser.Exception - UserId= " + userId+ " : " + ex.ToString());
				//return new Dictionary<long,string>();
			}
			return new List<TestDropdownDataModel>();
		}

		//filling testLinks and testScore absolute
		public MaxScoreResponseModel GetMaxScoresForTestId(long testId, long userId) //modified by Rohit on 6-11-2018
		{
			MaxScoreResponseModel asResponse;
			MaxScoreResponseModel returnResponse = new MaxScoreResponseModel();
			try
			{
				//added by Rohit on 6-11-2018, to get max TestScore & sections with their max SectionScore
				string callUrl = "test/reports/maxscore/" + testId;
				AdavancedSearchApiCall apiCall = new AdavancedSearchApiCall();
				asResponse = apiCall.GetMaxScore(callUrl, userId);

				using (SEOVellyEntities db = new SEOVellyEntities())
				{
					db.Configuration.AutoDetectChangesEnabled = false;
					returnResponse.SWMSS = (from ct in db.CustTests
											join cts in db.CustTestSections on ct.TestId equals cts.TestId
											where cts.TestId == testId
												&& cts.Status == 1
											orderby cts.Sequence ascending
											select new Sections
											{
												SectionID = cts.SectionID,
												SectionName = cts.SectionName,
												MSS = 0 //setting default 0 , incase we don't get anything returned from Elasticsearch, but we update it later with actual max section score returned from maxscore Api resposne                                                             
											}).ToList();

					if (returnResponse.SWMSS.Any())// added on 23-11-2018
					{
						foreach (Sections section in returnResponse.SWMSS)//modified by Rohit on 26-11-2018 to fix .MSS on null issue
						{
							Sections mss = null;
							//if (asResponse != null)
							if (asResponse != null && asResponse.SWMSS != null && asResponse.SWMSS.Any())
							{
								mss = asResponse.SWMSS.FirstOrDefault(x => x.SectionID == section.SectionID);
							}
							if (mss != null)
							{
								section.MSS = asResponse.SWMSS.FirstOrDefault(x => x.SectionID == section.SectionID).MSS;
							}
							else
							{
								section.MSS = 0;
							}
						}
					}
					//setting asResponse to actual return response
					if (asResponse != null)
					{
						returnResponse.DC = asResponse.DC;
						returnResponse.MTS = asResponse.MTS;
						returnResponse.SC = asResponse.SC;
					}
					return returnResponse;
				}

			}
			catch (Exception ex)
			{
				General.ErrorLog("iMocha.Web/Models/ReadyToUseTestModel.cs/GetMaxScoresForTestId.Exception - TestId= " + testId + " : " + ex.ToString());
				asResponse = new MaxScoreResponseModel();
				asResponse.SC = 500;
				asResponse.DC = "5";
				return asResponse;
			}
		}

		//Test Links and SectionScore
		public TestLinksAndTestScore GetTestLinksForTest(long testId)
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{
					db.Configuration.AutoDetectChangesEnabled = false;
					TestLinksAndTestScore testLinks = new TestLinksAndTestScore();

					//test Links
					testLinks.TestLinks = (from cstl in db.CustTestLinks
										   where cstl.TestId == testId && cstl.Status == 1 //added 'status==1' by Rohit on 21-11-2018, so we can have only active testlinks visible in "TestLinks" dropdown
										   select new TestLinks
										   {
											   TestLinkId = cstl.TestLinkId,
											   TestLinkName = cstl.TestLinkName ?? ""
										   }).ToList();

					return testLinks;
				}
			}
			catch (Exception ex)
			{
				return new TestLinksAndTestScore();
			}
		}
        //below function added by jaikrishna on 08/09/2025
        public List<TestLabelDto> GetTestLabels(long? testId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;

                    IQueryable<TestLabelDto> query;

                    if (testId == -1)
                    {
                        // Case 1: Get all labels for this customer
                        query = from tl in db.TestLabelMasters
                                where tl.Status == 1
                                      && tl.CustomerId == UserSession.CustomerId
                                orderby tl.TestLabelName
                                select new TestLabelDto
                                {
                                    TestLabelId = tl.TestLabelID,
                                    TestLabelName = tl.TestLabelName ?? ""
                                };
                    }
                    else
                    {
                        // Case 2: Get labels mapped to this test (join with TestLabelMasters)
                        query = from tl in db.TestLabelMasters
                                join map in db.TestLabelMappings
                                    on tl.TestLabelID equals map.TestLabelID
                                where tl.Status == 1
                                      && map.TestID == testId
                                      && map.Status == 1
                                      && tl.CustomerId == UserSession.CustomerId
                                orderby tl.TestLabelName
                                select new TestLabelDto
                                {
                                    TestLabelId = tl.TestLabelID,
                                    TestLabelName = tl.TestLabelName ?? ""
                                };
                    }

                    return query.ToList();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/TestLabelMappingModel.cs/GetTestLabels.Exception - UserId = "
                                  + UserSession.UserId + " :" + ex.ToString());
                return new List<TestLabelDto>();
            }
        }




        //added on 4-12-2018 by rohit for getting Performance categories
        public PerformanceCategories GetPerformanceCategoriesForTest(long testId)
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{
					db.Configuration.AutoDetectChangesEnabled = false;


					PerformanceCategories performanceCategories = new PerformanceCategories();

					var pCategoryIsSet = db.TestSettings.FirstOrDefault(x => x.TestId == testId);

					int pf = pCategoryIsSet == null ? 0 : pCategoryIsSet.PerformanceCategory ?? 0;


					//new
					switch (pf)
					{
						case 0:
							performanceCategories = new PerformanceCategories();
							performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -2, PerformanceCategory = "Beginner", Color = "f86771", MinMaxRange = "0,25" });
							performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -3, PerformanceCategory = "Intermediate", Color = "ffc067", MinMaxRange = "26,50" });
							performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -4, PerformanceCategory = "Experienced", Color = "28c8f1", MinMaxRange = "51,75" });
							performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -5, PerformanceCategory = "Proficient", Color = "9fd290", MinMaxRange = "76,100" });
							break;
						case 1:
							performanceCategories.Categories = (from rpc in db.ReportPerformanceCategories
																where rpc.TestId == testId && rpc.Status == 1
																select new PCategory
																{
																	PerformanceCategoryId = rpc.PerformanceCategoryId,
																	PerformanceCategory = rpc.PerformanceCategory,
																	Color = rpc.Color,
																	MinMaxRange = rpc.MinPercentage.ToString() + "," + rpc.MaxPercentage.ToString()
																}).ToList();
							break;
						case 2:
							var testData = db.CustTests.FirstOrDefault(x => x.TestId == testId);

							var cutOff = testData == null ? 40 : testData.CutOff ?? 40;

							performanceCategories.Categories.Add(new PCategory() { PerformanceCategoryId = -6, PerformanceCategory = "Pass", Color = "9fd290", MinMaxRange = cutOff.ToString() + ",100" });
							performanceCategories.Categories.Add(new PCategory() { PerformanceCategoryId = -7, PerformanceCategory = "Fail", Color = "f86771", MinMaxRange = "0," + (cutOff - 1) });
							break;
					}


					return performanceCategories;
				}
			}
			catch (Exception ex)
			{
				PerformanceCategories performanceCategories = new PerformanceCategories();
				performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -2, PerformanceCategory = "Beginner", Color = "f86771", MinMaxRange = "0,25" });
				performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -3, PerformanceCategory = "Intermediate", Color = "ffc067", MinMaxRange = "26,50" });
				performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -4, PerformanceCategory = "Experienced", Color = "28c8f1", MinMaxRange = "51,75" });
				performanceCategories.Categories.Add(new PCategory { PerformanceCategoryId = -5, PerformanceCategory = "Proficient", Color = "9fd290", MinMaxRange = "76,100" }); ;

				return performanceCategories;
			}
		}
		public long GetAverageCandidateTestTime(long? testId)
		{
			if (testId == null || testId == -1)
			{
				return 0; // Return default value if testId is null
			}

			using (SEOVellyEntities db = new SEOVellyEntities())
			{
				db.Configuration.AutoDetectChangesEnabled = false;

				var test = db.CustTests.FirstOrDefault(x => x.TestId == testId);
				return test?.AvgTestTime ?? 0; 
			}
		}

		//search box/ apply button/ pagination clicks
		//public dynamic GetTestsGridData(long userId, AdvancedSearchApiRequestModel model)
		//{
		//    string callUrl = "test/report/";
		//    dynamic postObject = PrepareRequestObject(userId, ref callUrl, model);

		//    //making api call & Api Response
		//    AdavancedSearchApiCall apiCall = new AdavancedSearchApiCall();
		//    AdvancedSearchApiResponseModel apiResponse = apiCall.Post(callUrl, postObject);

		//    if (!model.IsForExportToExcel)
		//    {
		//        model.ExportToExcelFormat = 0;
		//    }
		//    //preparing response object
		//    PrepareReturnObject(ref apiResponse, model.ExportToExcelFormat);

		//    if (model.IsForExportToExcel)//specific Export to excel logic
		//    {
		//        DownloadAsExcel downloadExcel = new DownloadAsExcel();

		//        //added on 11-12-2018 by Rohit, to properly have file name as Test Name
		//        using (SEOVellyEntities db = new SEOVellyEntities())
		//        {
		//            var entity = db.CustTests.FirstOrDefault(x => x.TestId == model.TestId);
		//            if (entity != null)
		//            {
		//                if (model.SectionExcel == 0)
		//                {
		//                    downloadExcel.TestName = entity.TestName + "_Section" ?? "";//"All_Tests_Section";
		//                }
		//                else
		//                {
		//                    downloadExcel.TestName = entity.TestName ?? "";
		//                }

		//            }
		//            else
		//            {
		//                if (model.SectionExcel == 0)
		//                {
		//                    downloadExcel.TestName = "All_Tests_Section";
		//                }
		//                else
		//                {
		//                    downloadExcel.TestName = "All_Tests";
		//                }
		//            }
		//        }

		//        if (model.ExportToExcelFormat == 0)
		//        {

		//            downloadExcel.TempFileFromServer = SectionLevelFile(apiResponse.Reports, Convert.ToInt64(model.TestId ?? -1));
		//        }
		//        else
		//        {
		//            downloadExcel.TempFileFromServer = TestLevelFile(apiResponse.Reports, Convert.ToInt64(model.TestId ?? -1));
		//        }


		//        //added on 11-12-2018 by Rohit for specific Pcategry name for Excel!
		//        if (!string.IsNullOrEmpty(model.PCategory))
		//        {
		//            downloadExcel.PCategoryName = model.PCategory;
		//        }
		//        return downloadExcel;
		//    }
		//    else
		//    {
		//        //returning response
		//        return apiResponse;
		//    }
		//}

		public dynamic GetTestsGridDataFromAPI(long userId, ESSearchApiRequestModel model)
		{

			if (!model.IsForExportToExcel)
			{
				string callUrl = "test/report/";
			
				dynamic postObject = PrepareRequestObject(userId, ref callUrl, model);

				//making api call & Api Response
				AdavancedSearchApiCall apiCall = new AdavancedSearchApiCall();

				AdvancedSearchApiResponseModel apiResponse = apiCall.Post(callUrl, postObject);

				if (!model.IsForExportToExcel)
				{
					model.ExportToExcelFormat = 0;
				}
				//preparing response object
				PrepareReturnObject(ref apiResponse, model.ExportToExcelFormat);

				return apiResponse;
			}
			else
			{
				//preparing message for queue in json Format
				string message = JsonConvert.SerializeObject(new
				{
					Data = model,
					RequestedUserId = userId,
					CustomerId = UserSession.CustomerId,
					SupportEmailId = UserSession.WhiteLabelSupportEmailId,
					TimeZone = UserSession.TimeZone
				});

				//storing message to the queue.
				string QueueName = "";
                QueueName = ConfigurationManager.AppSettings["DownloadExcelQueue"];
                IMAzureQueue.AddMessageToQueue(QueueName, message);
				

				return model.IsForExportToExcel;
			}
		}

		/// <summary>
		/// Get my test, all test, all user test report data from analytics.
		/// </summary>
		/// <param name="model">required filters are as a request</param>
		/// <returns>return dynamic response after binding data from two diffrent sources.</returns>
		public dynamic GetTestGridData(AdvancedSearchApiRequestModel model)
		{
            var requestobject = new ESSearchApiRequestModel(model);
            dynamic response = GetTestsGridDataFromAPI(UserSession.UserId, requestobject);
			if (model.IsForExportToExcel)
			{
				return response;
			}
			else if (model.TestId != -1)
			{
				long avgTestTime = GetAverageCandidateTestTime(model.TestId);
				response.AvgTestTime = avgTestTime;
				return response;
			}
			else if (model.TestId == -1 && response?.Reports != null && response.Reports.Count > 0)
			{
				List<int> testInvitationIds = ((IEnumerable<dynamic>)response.Reports) // Extracting from report list
								  .Select(x => (int)x.TestInvitationId)
								  .ToList();

				if (testInvitationIds != null && testInvitationIds.Any()) // Ensure the list is not empty
				{
					CandidateModel candidateModel = new CandidateModel();
					List<TestAverageTimeModel> avgTestTimeData = candidateModel.GetAverageTestTimeByInvitationIds(testInvitationIds);

					foreach (var report in response.Reports)
					{
						if (avgTestTimeData != null)
						{
							var match = avgTestTimeData.FirstOrDefault(x => x.testinvitationid == (int)report.TestInvitationId);
							if (match != null)
							{
								report.EarlyFinishTime = match.lowerBound;
								report.LateFinishTime = match.upperBound;
							}
							else
							{
								report.EarlyFinishTime = -1; // Set null if no match found
								report.LateFinishTime = -1;
							}
						}
						else
						{
							report.EarlyFinishTime = -1; // Set null if no match found
							report.LateFinishTime = -1;
						}
					}
				}
			}

			return response;
		}

        public string IM_GetTestIDfromLabel(string labelIdsCommaSeparated, int IsRequestForSharedTest)
        {
            if (string.IsNullOrWhiteSpace(labelIdsCommaSeparated))
                return string.Empty;

            // Parse comma-separated label IDs to a list of longs
            var labelIdList = labelIdsCommaSeparated
                .Split(',')
                .Select(id => {
                    long val;
                    return long.TryParse(id.Trim(), out val) ? val : (long?)null;
                })
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();

            using (var db = new SEOVellyEntities())
            {

                
                var testIds = db.TestLabelMappings
                    .Where(tlm => labelIdList.Contains(tlm.TestLabelID ?? 0) && tlm.Status == 1)
                    .OrderBy(tlm => tlm.TestLabelMappingID)
                    .Select(tlm => tlm.TestID)
                    .Distinct()
                    .ToList();
                List<TestDropdownDataModel> tests;
                if (IsRequestForSharedTest == 2) // 2 for subuser test to get test of customer level
				{
					 tests = (from ct in db.CustTests
								 where (ct.CustomerId == UserSession.CustomerId) && ct.TestTypeId != 8
								 select new TestDropdownDataModel
								 {
									 
									 TestId = ct.TestId,
									 Status = ct.Status

								 }).OrderBy(x => x.TestId).ToList();
				}
				else if (IsRequestForSharedTest == 1) // 2 for subuser test to get test of customer level
				{
					tests = (from ta in db.TestAccesses
							join tapm in db.TestAccessPermissionMappings on ta.TestAccessId equals tapm.TestAccessId
							join ct in db.CustTests on ta.TestId equals ct.TestId
							//where (ta.UserId == UserSession.UserId && ct.Status == 1 && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports==1)
							where (ta.UserId == UserSession.UserId && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports == 1 && ct.TestTypeId != 8)
							select new TestDropdownDataModel
							{

								TestId = ct.TestId,
								Status = ct.Status
							}).OrderBy(x => x.TestId).ToList();
				}
				else
				{
                    tests = (from ct in db.CustTests
                                     //where (ct.UserID == UserSession.UserId && ct.Status == 1)
                                 where (ct.UserID == UserSession.UserId) && ct.TestTypeId != 8
                                 select new TestDropdownDataModel
                                 {
                                     
                                     TestId = ct.TestId,
                                     Status = ct.Status

                                 }).OrderBy(x => x.TestId).ToList();
                }
                tests = tests
        .Where(t => testIds.Contains(t.TestId))
        .ToList();
				if (tests.Count > 0)
				{
					return string.Join(",", tests.Select(t => t.TestId));
				}
				else
				{
					return "0";
				}
            }
        }
        public ExpandoObject PrepareRequestObject(long userId, ref string callUrl, ESSearchApiRequestModel model)
		{
			//callUrl = callUrl + model.TestId;
			//setting userId
			//model.UserId = userId; //

			dynamic postObject = new ExpandoObject();


			if (model.TestId == "-1" && model.IsRequestForSharedReport == 1)
			{
				//------Shared test reports -------
				postObject.CustomerId = UserSession.CustomerId;
				postObject.TestIds = GetListOfAllSharedTestId();
				postObject.IsRequestForSharedReport = 1;
                postObject.TestId = model.TestId;
            }
			else if (model.IsRequestForAllUsersReport == 1)
			{
				postObject.CustomerId = UserSession.CustomerId;
				postObject.UserId = model.UserId;
                postObject.TestId = model.TestId;

            }
			else
			{
				if (model.IsRequestForSharedReport == 1 || model.TestId != "-1")
				{
					postObject.CustomerId = UserSession.CustomerId;
				}
				else
				{
					postObject.UserId = userId;
				}

				//postObject.UserId = model.UserId;
				postObject.TestId = model.TestId;
			}
			postObject.DepartmentId = model.DepartmentId;
			postObject.JobRoleId = model.JobRoleId;
			////-----start/end date time utc conversion added by vijay insted of doing it on client side ------
			model.AttemptedOnStartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, model.AttemptedOnStartDate ?? DateTime.UtcNow);
			model.AttemptedOnEndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, model.AttemptedOnEndDate ?? DateTime.UtcNow);
			postObject.AttemptedOnStartDate = model.AttemptedOnStartDate;
			postObject.AttemptedOnEndDate = model.AttemptedOnEndDate;
			postObject.TestLabelIds = model.TestLabelIds;

            postObject.PageNo = model.PageNo;
			postObject.PageSize = model.PageSize;
			postObject.OrderDirection = model.OrderDirection;
			postObject.Order = model.Order;
			postObject.EarlyFinishTime = model.EarlyFinishTime;
			postObject.LateFinishTime = model.LateFinishTime;
			postObject.IsForExportToExcel = model.IsForExportToExcel;//added newly

			//testStatus
			if ((!string.IsNullOrEmpty(model.TestStatus.ToString())))//it its "all"->  -1, exclude from filters
			{
				if (model.TestStatus == 0)
				{
					postObject.TestStatus = "Complete";
					postObject.MfrReportStatus = 8;
				}
				else if (model.TestStatus == 1)
				{
					postObject.TestStatus = "Incomplete";
					postObject.MfrReportStatus = 8;
				}
				else if (model.TestStatus == 2)
				{
					postObject.TestStatus = "Terminated";
					postObject.MfrReportStatus = 8;
				}
				else if (model.TestStatus == 3)
				{
					postObject.TestStatus = "Incomplete";
					postObject.MfrReportStatus = 0;
				}
			}

			if ((!string.IsNullOrEmpty(model.Search)) && (!string.IsNullOrWhiteSpace(model.Search)))
			{
				postObject.Search = model.Search;
			}

			postObject.WVFlagRange = model.WVFlagRange;
			//postObject.IPFlagRange = model.IPFlagRange;
			//postObject.ImageProctoringColorFlag = model.IPFlagColor;
			postObject.IPFlagColor = model.IPFlagColor;

			if (model.TestLinkId != -1)         //if its -1 -> all TestLinks, we exclude it from filters
			{
				postObject.TestLinkId = model.TestLinkId;
			}

			//----added by vijay for candidate status on 4/7/2019---
			postObject.CandidateStatusId = model.CandidateStatusId;

			if ((!string.IsNullOrEmpty(model.CandidateScore)) && (!string.IsNullOrWhiteSpace(model.CandidateScore)))
			{
				postObject.CandidateScore = model.CandidateScore;
			}

			if ((!string.IsNullOrEmpty(model.Percentage)) && (!string.IsNullOrWhiteSpace(model.Percentage)))
			{
				postObject.Percentage = model.Percentage;
			}

			if (model.Sections != null && model.Sections.Count > 0)
			{
				postObject.Sections = model.Sections;
			}

			if ((!string.IsNullOrEmpty(model.Search)) && (!string.IsNullOrWhiteSpace(model.Search)))
			{
				postObject.Search = model.Search;
			}
			return postObject;
		}

		public List<long> GetListOfAllSharedTestId()
		{
			try
			{
				using (SEOVellyEntities db = new SEOVellyEntities())
				{


					List<long> TestIds = (from ta in db.TestAccesses
										  join tapm in db.TestAccessPermissionMappings on ta.TestAccessId equals tapm.TestAccessId
										  join ct in db.CustTests on ta.TestId equals ct.TestId
										  where (ta.UserId == UserSession.UserId && ct.Status == 1 && ta.Owner == 0 && ta.Status == 1 && tapm.ViewReports == 1)
										  select ct.TestId).ToList();

					return TestIds;



				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("iMocha.Web.Models/AdvancedSearchModel.cs/GetListOfAllSharedTestId.Exception");
				return new List<long>();
			}
			return new List<long>();
		}

		public void PrepareReturnObject(ref AdvancedSearchApiResponseModel apiResponse, int ExcelFormat)//whatever modifications needs to be done bfore sending response back, we do it here
		{
			if (apiResponse == null)
			{
				apiResponse = new AdvancedSearchApiResponseModel();
				apiResponse.SC = 204;
				apiResponse.DC = "4";
			}
			else
			{
				if (apiResponse.Reports != null)
				{
					List<TestPerformanCategoryList> TestListWithCategoriesList = new List<TestPerformanCategoryList>();

					List<PerformanceCategory> MasterCat = new List<PerformanceCategory>();

					if (ExcelFormat == 1)
					{
						MasterCat = GetMasterPerformanceCategory(UserSession.CustomerId);
					}

					foreach (AdvancedSearchGridData asDoc in apiResponse.Reports)
					{

						long testid = asDoc.TestId ?? 0;
						List<PerformanceCategory> da = new List<PerformanceCategory>();



						if (ExcelFormat != 1)
						{
							var testcat = TestListWithCategoriesList.FirstOrDefault(x => x.TestId == testid);

							if (testcat == null)
							{
								TestPerformanCategoryList obj = new TestPerformanCategoryList();
								//-----------Added by vijay 
								PerformanceCategoryModel model = new PerformanceCategoryModel();
								int CategoryType = model.CheckPerformanceCategoryType(testid);

								//-----------Added by vijay type 1 

								da = model.GetAllPerformanceCategoryList(testid, CategoryType);
								obj.TestId = testid;
								obj.TestReportCategories = da;
								TestListWithCategoriesList.Add(obj);
							}
							else
							{
								da = testcat.TestReportCategories;
							}
						}

						if (asDoc.TestStatus.Equals("Complete") && asDoc.ReportStatus == 8)
						{
							asDoc.TestStatus = "Completed";
						}
						else if (asDoc.TestStatus.Equals("Incomplete") && asDoc.ReportStatus == 8)
						{
							asDoc.TestStatus = "Test Left";
						}
						else if (asDoc.TestStatus.Equals("Terminated") && asDoc.ReportStatus == 8)
						{
							asDoc.TestStatus = "Terminated";
						}
						else if (asDoc.TestStatus.Equals("Incomplete") && asDoc.ReportStatus != 8 && ((DateTime.UtcNow - asDoc.AppearedOnUTC).TotalDays < 3))//checking on the fly if test status is suspended
						{
							asDoc.TestStatus = "In Progress";
						}
						else if (asDoc.TestStatus.Equals("Incomplete") && asDoc.ReportStatus != 8 && ((DateTime.UtcNow - asDoc.AppearedOnUTC).TotalDays >= 3))//checking on the fly if test status is suspended
						{
							asDoc.TestStatus = "Suspended";
						}

						//local date conversion

						asDoc.AppearedOnUTC = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, asDoc.AppearedOnUTC);

						asDoc.AppearedOnString = IMTimeZone.ConvertToIMFormat(asDoc.AppearedOnUTC);


						//added following 2 lines by Rohit on 26-11-2018 to have differentiated date & time at UI displaying
						asDoc.AppearedOnOnlyDate = asDoc.AppearedOnUTC.ToString("dd-MMM-yyyy");
						asDoc.AppearedOnOnlyTime = asDoc.AppearedOnUTC.ToString("hh:mm tt");

						asDoc.CompletedOnUTC = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, asDoc.CompletedOnUTC);

						asDoc.CompletedOnOnlyDate = asDoc.CompletedOnUTC.ToString("dd-MMM-yyyy");
						asDoc.CompletedOnOnlyTime = asDoc.CompletedOnUTC.ToString("hh:mm tt");
						if (asDoc.TestName == null)
							asDoc.TestName = "";


						//added on 1-11-2018 for rounding off percentage
						asDoc.Percentage = Math.Round(Convert.ToDouble(asDoc.Percentage ?? 0), MidpointRounding.AwayFromZero);
						//asDoc.Percentage = Math.Round(Convert.ToDouble(asDoc.Percentage??0), 2);

						//added if()..else  by Rohit on 20-11-2018, to fix negative marking issue,(percentage < 0 or percentage > 100 case)
						if (asDoc.Percentage < 0)
						{
							asDoc.Percentage = 0;
						}
						else if (asDoc.Percentage > 100)
						{
							asDoc.Percentage = 100;
						}
						if (ExcelFormat == 1)
						{
							asDoc.PerformanceCategories = MasterCat.FirstOrDefault(x => x.minpercentage <= asDoc.Percentage && x.maxpercentage >= asDoc.Percentage);
						}
						else
						{
							asDoc.PerformanceCategories = da.FirstOrDefault(x => x.minpercentage <= asDoc.Percentage && x.maxpercentage >= asDoc.Percentage);
						}
						if (asDoc.WV == 0)
						{
							asDoc.TV = 0;
						}

					}
				}
			}
		}

		//added by Rohit on 26-11-2018 to add differentiating line on AppearedOn date between date and time
		public string getDateAndTimeOnNextLine(DateTime appearedOnDate)
		{
			return appearedOnDate.ToString("dd-MMM-yyyy") + "\n" + appearedOnDate.ToString("hh:mm tt");
		}

		public string SectionLevelFile(List<AdvancedSearchGridData> reports, long testId)
		{
			try
			{
				string tempFile = Guid.NewGuid().ToString();
				tempFile = tempFile.Substring(0, 8);
				string FileName = tempFile;
				//so what we do now is, create a path mapping for temp file in Assets/Temp/ and them copy blank SampleExcel.xlsx into temp file to actually create temp file
				tempFile = HttpContext.Current.Server.MapPath(@"~\Areas\AnalyticsNew\Assets\Temp") + "\\" + tempFile + ".xlsx";
				File.Copy(HttpContext.Current.Server.MapPath(@"~\Areas\AnalyticsNew\Assets\Temp\Sample") + "\\SampleExcel.xlsx", tempFile, true);
				FileInfo newFile = new FileInfo(tempFile);
				ExcelPackage excel = new ExcelPackage(newFile);
				ExcelWorksheet workSheet = excel.Workbook.Worksheets[1];
				int ch = 1;
				workSheet.Cells[1, ch].Value = "Invited_By_Email_Address";
				workSheet.Column(1).Width = 20;
				workSheet.Cells[1, ++ch].Value = "Appeared_On";
				workSheet.Column(2).Width = 25;
				workSheet.Cells[1, ++ch].Value = "Candidate_ID";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Name ";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Email_Address";
				workSheet.Cells[1, ch].AutoFitColumns();
				if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
				{
					workSheet.Cells[1, ++ch].Value = "Competency";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Job_Role";
					workSheet.Cells[1, ch].AutoFitColumns();
				}
				workSheet.Cells[1, ++ch].Value = "Candidate_Status";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Id";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Name";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Status";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Link_Name";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Score";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Score";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Percentage";
				workSheet.Cells[1, ch].AutoFitColumns();
				//if (testId != -1)
				//{
				//    workSheet.Cells[1, ++ch].Value = "Performance_Category";
				//    workSheet.Cells[1, ch].AutoFitColumns();
				//}

				workSheet.Cells[1, ++ch].Value = "Performance_Category";
				workSheet.Cells[1, ch].AutoFitColumns();

				workSheet.Cells[1, ++ch].Value = "Total_Questions";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Duration(minutes)";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Time_Taken(minutes)";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Feedback";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Proctoring_Flag";
				workSheet.Cells[1, ch].AutoFitColumns();
				//workSheet.Cells[1, ++ch].Value = "Image_Violation";
				//workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Window_Violation";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Time_Violation(seconds)";
				workSheet.Cells[1, ch].AutoFitColumns();

				workSheet.Cells[1, ++ch].Value = "Applicant_ID";
				workSheet.Cells[1, ch].AutoFitColumns();
				int colCount = 0;

				if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
				{
					colCount = 24; //----Modifird by vijay for candidate status on 4/7/2019-----
				}
				else
				{
					colCount = 22;
				}

				List<CandidateDetailTableEntityNew> CandidateData = new List<CandidateDetailTableEntityNew>();
				List<ExcelColumnName> CandInfo = new List<ExcelColumnName>();
				List<SectionExcelIndexModel> SectionExcelIndexM = new List<SectionExcelIndexModel>();

				if (testId != -1)
				{
					if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
					{
						colCount = 25;
					}
					else
					{
						colCount = 23;
					}

					AzureTableReader TableReader = new AzureTableReader();
					CandidateData = TableReader.GetCandidateDetailsByTestId(testId);
					CandInfo = new List<ExcelColumnName>();

					foreach (var Candidate in CandidateData)
					{
						foreach (KeyValuePair<string, string> dataItem in Candidate.DataItems)
						{
							if (dataItem.Key == "Email_Id" || dataItem.Key == "Full_Name" || dataItem.Key == "Resume")
							{
								continue;
							}
							var isAdded = CandInfo.FirstOrDefault(x => x.propertyName == dataItem.Key);
							if (isAdded == null)
							{
								ExcelColumnName colInExcel = new ExcelColumnName();
								workSheet.Cells[1, ++ch].Value = dataItem.Key;
								workSheet.Cells[1, ch].AutoFitColumns();
								colInExcel.indexValue = colCount;
								colCount = colCount + 1;
								colInExcel.propertyName = dataItem.Key;
								CandInfo.Add(colInExcel);
							}


						}
					}

					foreach (AdvancedSearchGridData record in reports)
					{
						foreach (var section in record.Sections)
						{
							if (!SectionExcelIndexM.Any(x => x.SectionID == section.SectionID))
							{
								SectionExcelIndexModel obj = new SectionExcelIndexModel();
								obj.SectionID = section.SectionID;
								obj.SectionName = section.SectionName;
								SectionExcelIndexM.Add(obj);
							}
						}
					}

				}
				int secIndex = 0;
				if (testId != -1)
				{
					secIndex = colCount - 1;
				}
				else
				{
					secIndex = colCount;
				}

				if (testId != -1)
				{
					foreach (var section in SectionExcelIndexM)
					{
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Total_Score";
						workSheet.Cells[1, ch].AutoFitColumns();
						section.Index = ch;
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Candidate_Score";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Section_Percentage";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Questions";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Not_Answered";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Answered";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Correct";
						workSheet.Cells[1, ch].AutoFitColumns();
						workSheet.Cells[1, ++ch].Value = section.SectionName + "_Wrong";
						workSheet.Cells[1, ch].AutoFitColumns();
					}
				}
				else
				{
					//added section details on 27-12-2018 by Rohit for excel file to be downloaded
					workSheet.Cells[1, ++ch].Value = "Section_Name";
					workSheet.Column(colCount).Width = 25; //so, for all tests, SectionName column=14, for specific test,SectionName column=15

					workSheet.Cells[1, ++ch].Value = "Section_Score";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Candidate_Section_Score";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Questions";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Not_Answered";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Answered";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Correct";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Wrong";
					workSheet.Cells[1, ch].AutoFitColumns();
				}



				workSheet.Row(1).Style.Font.Bold = true;
				int rowIndex = 2, colIndex;

				workSheet.View.FreezePanes(2, 1);

				foreach (AdvancedSearchGridData record in reports)
				{

					if (testId != -1)
					{
						colIndex = 1;

						workSheet.Cells[rowIndex, colIndex].Value = record.InvitedByEmailId;

						workSheet.Cells[rowIndex, colIndex += 1].Value = (record.AppearedOnUTC).ToOADate();

						workSheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = "dd-MMM-yyyy hh:mm AM/PM;@";
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestInvitationId ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.FullName ?? "";
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.EmailId ?? "";
						if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.Department ?? "";
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.JobRole ?? "";
						}
						var candStatus = UserSession.CandidateStatus.FirstOrDefault(x => x.CandidateStatusId == record.CandidateStatusId);
						if (candStatus != null)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = candStatus.CandidateStatus ?? "";
						}
						else
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "";
						}
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestId ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestName ?? "";
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestStatus ?? "";
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestLinkName ?? "";
						if (record.TestScore == 0)
						{

							workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
							workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
							workSheet.Cells[rowIndex, colIndex += 1].Value = "-";

							workSheet.Cells[rowIndex, colIndex += 1].Value = "-";
						}
						else
						{

							workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestScore ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.CandidateScore ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.Percentage ?? 0;

							workSheet.Cells[rowIndex, colIndex += 1].Value = record.PerformanceCategories.name;
						}

						workSheet.Cells[rowIndex, colIndex += 1].Value = record.Questions ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
						double timeTakenInMinutes = (double)record.TimeTaken / 60;
						timeTakenInMinutes = Math.Ceiling(timeTakenInMinutes);// Ceiling() it, instead of Rounding it, so suppose if candidate had taken even 1-2 seconds,in minutes, it should Count as 1Min, not 0 Min with rounding                      
						if (timeTakenInMinutes > record.TestDuration)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
						}
						else
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = Convert.ToInt32(timeTakenInMinutes);
						}
						if (record.CandidateExperience == 0)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "";
						}
						else if (record.CandidateExperience == 3)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "Great";
						}
						else if (record.CandidateExperience == 2)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "Neutral";
						}
						else if (record.CandidateExperience == 1)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "Not Good";
						}

						if (record.Proctoring == 1 && record.ImageProctoringFlag > 0)
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = record.ImageProctoringFlag <= 2 ? "Green" : record.ImageProctoringFlag > 5 ? "red" : "Yellow";
						}
						else
						{
							workSheet.Cells[rowIndex, colIndex += 1].Value = "";
						}

						//workSheet.Cells[rowIndex, colIndex += 1].Value = record.ViolatedProctoringImages;

						workSheet.Cells[rowIndex, colIndex += 1].Value = record.WV ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TV ?? 0;

						using (SEOVellyEntities db = new SEOVellyEntities())
						{
							var applicantId = db.TestInvitaions.FirstOrDefault(x => x.TestInvitationID == record.TestInvitationId).ApplicantId;
							workSheet.Cells[rowIndex, colIndex += 1].Value = applicantId != null && applicantId != "" ? applicantId : "";
						}

						workSheet.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

						if (testId != -1)
						{

							//cadidate details
							CandidateDetailTableEntityNew Candidate = CandidateData.FirstOrDefault(x => x.RowKey == record.TestInvitationId.ToString());
							if (Candidate != null)
							{
								foreach (KeyValuePair<string, string> dataItem in Candidate.DataItems)
								{

									if (dataItem.Key == "Email_Id" || dataItem.Key == "Full_Name" || dataItem.Key == "Resume") continue;
									var isAdded = CandInfo.FirstOrDefault(x => x.propertyName == dataItem.Key);
									if (dataItem.Key == "Gender")
									{
										if (dataItem.Value == "1")
										{
											workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Male";
										}
										else
										{
											workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Female";
										}
									}
									else
									{
										workSheet.Cells[rowIndex, isAdded.indexValue].Value = dataItem.Value;
									}

								}

							}
						}

						foreach (ASApiTestSectionsResponseModel section in record.Sections)
						{

							colIndex = SectionExcelIndexM.FirstOrDefault(x => x.SectionID == section.SectionID).Index;
							if (section.SectionScore == 0)
							{
								workSheet.Cells[rowIndex, colIndex].Value = "Unscored";
								workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
								workSheet.Cells[rowIndex, colIndex += 1].Value = "-";
							}
							else
							{
								workSheet.Cells[rowIndex, colIndex].Value = section.SectionScore ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.CandidateScore ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.Percentage;
							}
							workSheet.Cells[rowIndex, colIndex += 1].Value = section.NoOfQue ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = section.NotAnsweredQuestions ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = section.AnsweredQuestions ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = section.CorrectQuestions ?? 0;
							workSheet.Cells[rowIndex, colIndex += 1].Value = section.WrongQuestions ?? 0;
							workSheet.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

						}

						//rowIndex++;

					}
					else
					{
						if (record.Sections != null && record.Sections.Any())
						{
							//colIndex = secIndex;
							foreach (ASApiTestSectionsResponseModel section in record.Sections)
							{
								colIndex = 1;
								workSheet.Cells[rowIndex, colIndex].Value = record.InvitedByEmailId;
								//workSheet.Cells[rowIndex, colIndex += 1].Value = record.AppearedOnString ?? "";
								workSheet.Cells[rowIndex, colIndex += 1].Value = (record.AppearedOnUTC).ToOADate();
								//20 - Feb - 2020 03:24 PM
								workSheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = "dd-MMM-yyyy hh:mm AM/PM;@";
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestInvitationId ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.FullName ?? "";
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.EmailId ?? "";
								if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.Department ?? "";
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.JobRole ?? "";
								}
								var candStatus = UserSession.CandidateStatus.FirstOrDefault(x => x.CandidateStatusId == record.CandidateStatusId);
								if (candStatus != null)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = candStatus.CandidateStatus ?? "";
								}
								else
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "";
								}
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestId ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestName ?? "";
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestStatus ?? "";
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestLinkName ?? "";
								if (record.TestScore == 0)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
									workSheet.Cells[rowIndex, colIndex += 1].Value = "-";

									workSheet.Cells[rowIndex, colIndex += 1].Value = "-";

								}
								else
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestScore ?? 0;
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.CandidateScore ?? 0;
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.Percentage ?? 0;
									//if (testId != -1)
									//{
									//PerformanceCategory pCategory = GetPerformanceCategory(record);
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.PerformanceCategories.name;
									//}
								}
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.Questions ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
								double timeTakenInMinutes = (double)record.TimeTaken / 60;
								timeTakenInMinutes = Math.Ceiling(timeTakenInMinutes);// Ceiling() it, instead of Rounding it, so suppose if candidate had taken even 1-2 seconds,in minutes, it should Count as 1Min, not 0 Min with rounding                      
								if (timeTakenInMinutes > record.TestDuration)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
								}
								else
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = Convert.ToInt32(timeTakenInMinutes);
								}
								if (record.CandidateExperience == 0)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "";
								}
								else if (record.CandidateExperience == 3)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Great";
								}
								else if (record.CandidateExperience == 2)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Neutral";
								}
								else if (record.CandidateExperience == 1)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Not Good";
								}

								if (record.Proctoring == 1 && record.ImageProctoringFlag > 0)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = record.ImageProctoringFlag <= 2 ? "Green" : record.ImageProctoringFlag > 5 ? "red" : "Yellow";
								}
								else
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "";
								}



								//workSheet.Cells[rowIndex, colIndex += 1].Value = record.ViolatedProctoringImages;

								workSheet.Cells[rowIndex, colIndex += 1].Value = record.WV ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = record.TV ?? 0;

								workSheet.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

								if (testId != -1)
								{

									//cadidate details
									CandidateDetailTableEntityNew Candidate = CandidateData.FirstOrDefault(x => x.RowKey == record.TestInvitationId.ToString());
									if (Candidate != null)
									{
										foreach (KeyValuePair<string, string> dataItem in Candidate.DataItems)
										{

											if (dataItem.Key == "Email_Id" || dataItem.Key == "Full_Name" || dataItem.Key == "Resume") continue;
											var isAdded = CandInfo.FirstOrDefault(x => x.propertyName == dataItem.Key);
											if (dataItem.Key == "Gender")
											{
												if (dataItem.Value == "1")
												{
													workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Male";
												}
												else
												{
													workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Female";
												}
											}
											else
											{
												workSheet.Cells[rowIndex, isAdded.indexValue].Value = dataItem.Value;
											}

										}

									}
								}

								colIndex = secIndex;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.SectionName ?? "";

								if (section.SectionScore == 0)
								{
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
									workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
								}
								else
								{

									workSheet.Cells[rowIndex, colIndex += 1].Value = section.SectionScore ?? 0;
									workSheet.Cells[rowIndex, colIndex += 1].Value = section.CandidateScore ?? 0;
								}
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.NoOfQue ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.NotAnsweredQuestions ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.AnsweredQuestions ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.CorrectQuestions ?? 0;
								workSheet.Cells[rowIndex, colIndex += 1].Value = section.WrongQuestions ?? 0;
								workSheet.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
								rowIndex++;
							}
							rowIndex--;
						}

					}



					rowIndex++;
				}
				excel.Save();
				return FileName;
			}
			catch (Exception ex)
			{
				General.ErrorLog("InterviewMocha.WebRole.Models/AdvancedSearchModel.cs/createTempFile.Exception");
				return null;
			}
		}

		//Added by vijay on 31/12/2019
		public string TestLevelFile(List<AdvancedSearchGridData> reports, long testId)
		{
			try
			{

				string tempFile = Guid.NewGuid().ToString();

				tempFile = tempFile.Substring(0, 8);
				string FileName = tempFile;
				//so what we do now is, create a path mapping for temp file in Assets/Temp/ and them copy blank SampleExcel.xlsx into temp file to actually create temp file
				tempFile = HttpContext.Current.Server.MapPath(@"~\Areas\AnalyticsNew\Assets\Temp") + "\\" + tempFile + ".xlsx";
				File.Copy(HttpContext.Current.Server.MapPath(@"~\Areas\AnalyticsNew\Assets\Temp\Sample") + "\\SampleExcel.xlsx", tempFile, true);

				//string tempFile1 = HttpContext.Current.Server.MapPath(@"~\Areas\AnalyticsNew\Assets\Temp\") + "\\TestLevelSampleExcel.xlsx";
				FileInfo newFile = new FileInfo(tempFile);
				ExcelPackage excel = new ExcelPackage(newFile);
				ExcelWorksheet workSheet = excel.Workbook.Worksheets[1];



				int ch = 1;
				workSheet.Cells[1, ch].Value = "Invited_By_Email";
				workSheet.Column(1).Width = 20;

				workSheet.Cells[1, ++ch].Value = "Appeared_On";
				workSheet.Column(2).Width = 20;
				workSheet.Cells[1, ++ch].Value = "Candidate_ID";
				workSheet.Cells[1, ch].AutoFitColumns();
				//workSheet.Cells[1, ++ch].Value = "Appeared_On";
				//workSheet.Column(3).Width = 20;


				workSheet.Cells[1, ++ch].Value = "Candidate_Name";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Email_Address";
				workSheet.Cells[1, ch].AutoFitColumns();
				if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
				{

					workSheet.Cells[1, ++ch].Value = "Competency";
					workSheet.Cells[1, ch].AutoFitColumns();
					workSheet.Cells[1, ++ch].Value = "Job_Role";
					workSheet.Cells[1, ch].AutoFitColumns();
				}
				workSheet.Cells[1, ++ch].Value = "Candidate_Status";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Id";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Name";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Status";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Link_Name";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Score";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Score";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Percentage";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Performance_Category";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Total_Questions ";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Test_Duration(minutes)";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Time_Taken(minutes)";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Candidate_Feedback";
				workSheet.Cells[1, ch].AutoFitColumns();

				workSheet.Cells[1, ++ch].Value = "Proctoring_Flag";
				workSheet.Cells[1, ch].AutoFitColumns();

				workSheet.Cells[1, ++ch].Value = "Window_Violation";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Time_Violation";
				workSheet.Cells[1, ch].AutoFitColumns();
				workSheet.Cells[1, ++ch].Value = "Applicant_ID";
				workSheet.Cells[1, ch].AutoFitColumns();
				int colCount = 0;
				if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
				{
					colCount = 24; //----Modifird by vijay for candidate status on 4/7/2019-----
				}
				else
				{
					colCount = 22;
				}
				//int colCount = 21;
				List<CandidateDetailTableEntityNew> CandidateData = new List<CandidateDetailTableEntityNew>();
				List<ExcelColumnName> CandInfo = new List<ExcelColumnName>();
				if (testId != -1)
				{
					if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
					{
						colCount = 25; //----Modifird by vijay for candidate status on 4/7/2019-----
					}
					else
					{
						colCount = 23;
					}
					//colCount = 22; //----Modified by vijay for candidate status on 4/7/2019-----

					//added by vijay to get candidate details from azure table
					AzureTableReader TableReader = new AzureTableReader();
					CandidateData = TableReader.GetCandidateDetailsByTestId(testId);
					CandInfo = new List<ExcelColumnName>();

					foreach (var Candidate in CandidateData)
					{
						foreach (KeyValuePair<string, string> dataItem in Candidate.DataItems)
						{
							if (dataItem.Key == "Email_Id" || dataItem.Key == "Full_Name" || dataItem.Key == "Resume")
							{
								continue;
							}
							var isAdded = CandInfo.FirstOrDefault(x => x.propertyName == dataItem.Key);
							if (isAdded == null)
							{
								ExcelColumnName colInExcel = new ExcelColumnName();
								workSheet.Cells[1, ++ch].Value = dataItem.Key;
								workSheet.Cells[1, ch].AutoFitColumns();
								colInExcel.indexValue = colCount;
								colCount = colCount + 1;
								colInExcel.propertyName = dataItem.Key;
								CandInfo.Add(colInExcel);
							}


						}
					}
				}

				workSheet.Row(1).Style.Font.Bold = true;
				int rowIndex = 2, colIndex;
				workSheet.View.FreezePanes(2, 1);
				//workSheet.Cells[1, 2].Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss;@";

				foreach (AdvancedSearchGridData record in reports)
				{
					colIndex = 1;
					workSheet.Cells[rowIndex, colIndex].Value = record.InvitedByEmailId;
					//workSheet.Cells[rowIndex, colIndex += 1].Value =record.AppearedOnString;
					workSheet.Cells[rowIndex, colIndex += 1].Value = (record.AppearedOnUTC);
					//20 - Feb - 2020 03:24 PM
					workSheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = "dd-MMM-yyyy hh:mm AM/PM;@";
					//workSheet.Cells[rowIndex, colIndex += 1].Value=" " & Format(Date.Parse(frmReportWizard.dgvData.Item(l, i).Value.ToString), "dd/MM/yyyy hh:mm:ss")
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestInvitationId ?? 0;
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.FullName ?? "";
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.EmailId ?? "";
					if (UserSession.AccountType == 2 && UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
					{

						workSheet.Cells[rowIndex, colIndex += 1].Value = record.Department ?? "";
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.JobRole ?? "";
					}
					var candStatus = UserSession.CandidateStatus.FirstOrDefault(x => x.CandidateStatusId == record.CandidateStatusId);

					if (candStatus != null)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = candStatus.CandidateStatus ?? "";
					}
					else
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "";
					}

					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestId ?? 0;
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestName ?? "";
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestStatus ?? "";
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestLinkName ?? "";
					if (record.TestScore == 0)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
						workSheet.Cells[rowIndex, colIndex += 1].Value = "Unscored";
						workSheet.Cells[rowIndex, colIndex += 1].Value = "-";

						workSheet.Cells[rowIndex, colIndex += 1].Value = "-";
					}
					else
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestScore ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.CandidateScore ?? 0;
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.Percentage ?? 0;
						PerformanceCategory pCategory = GetPerformanceCategory(record);
						workSheet.Cells[rowIndex, colIndex += 1].Value = pCategory.name;
					}
					//workSheet.Cells[rowIndex, colIndex += 1].Value = record.PerformanceCategories.name;
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.Questions ?? 0;
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
					double timeTakenInMinutes = (double)record.TimeTaken / 60;
					timeTakenInMinutes = Math.Ceiling(timeTakenInMinutes);

					if (timeTakenInMinutes > record.TestDuration)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.TestDuration ?? 0;
					}
					else
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = Convert.ToInt32(timeTakenInMinutes);
					}
					if (record.CandidateExperience == 0)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "";
					}
					if (record.CandidateExperience == 3)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "Great";
					}
					if (record.CandidateExperience == 2)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "Neutral";
					}
					if (record.CandidateExperience == 1)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "Not Good";
					}

					if (record.Proctoring == 1 && record.ImageProctoringFlag > 0)
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = record.ImageProctoringFlag <= 2 ? "Green" : record.ImageProctoringFlag > 5 ? "red" : "Yellow";
					}
					else
					{
						workSheet.Cells[rowIndex, colIndex += 1].Value = "";
					}

					workSheet.Cells[rowIndex, colIndex += 1].Value = record.WV ?? 0;
					workSheet.Cells[rowIndex, colIndex += 1].Value = record.TV ?? 0;

					using (SEOVellyEntities db = new SEOVellyEntities())
					{
						var applicantId = db.TestInvitaions.FirstOrDefault(x => x.TestInvitationID == record.TestInvitationId).ApplicantId;
						workSheet.Cells[rowIndex, colIndex += 1].Value = applicantId != null && applicantId != "" ? applicantId : "";
					}

					//colIndex++;
					workSheet.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

					if (testId != -1)
					{
						//cadidate details
						CandidateDetailTableEntityNew Candidate = CandidateData.FirstOrDefault(x => x.RowKey == record.TestInvitationId.ToString());
						if (Candidate != null)
						{
							foreach (KeyValuePair<string, string> dataItem in Candidate.DataItems)
							{
								if (dataItem.Key == "Email_Id" || dataItem.Key == "Full_Name" || dataItem.Key == "Resume") continue;
								var isAdded = CandInfo.FirstOrDefault(x => x.propertyName == dataItem.Key);
								if (dataItem.Key == "Gender")
								{
									if (dataItem.Value == "1")
									{
										workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Male";
									}
									else
									{
										workSheet.Cells[rowIndex, isAdded.indexValue].Value = "Female";
									}
								}
								else
								{
									workSheet.Cells[rowIndex, isAdded.indexValue].Value = dataItem.Value;
								}
							}

						}
					}

					//workSheet.Cells[rowIndex, colIndex += 1].Value = record.CandidateExperience;

					rowIndex++;
				}

				excel.Save();
				return FileName;
			}
			catch (Exception ex)
			{
				General.ErrorLog("iMocha.Web.Models/AdvancedSearchModel.cs/createTempFile.Exception");
				return null;
			}
		}

		public PerformanceCategory GetPerformanceCategory(AdvancedSearchGridData record)
		{

			List<PerformanceCategory> pCategories = new List<PerformanceCategory>();

			var testcat = TestListWithCategoriesList.FirstOrDefault(x => x.TestId == record.TestId);

			if (testcat == null)
			{
				TestPerformanCategoryList obj = new TestPerformanCategoryList();
				//-----------Added by vijay 
				PerformanceCategoryModel model = new PerformanceCategoryModel();
				successTestId = Int64.TryParse(record.TestId.ToString(), out testId);
				int CategoryType = model.CheckPerformanceCategoryType(testId);

				//-----------Added by vijay type 1 

				successTestId = Int64.TryParse(record.TestId.ToString(), out testId);
				pCategories = model.GetAllPerformanceCategoryList(testId, CategoryType);
				obj.TestId = testId;
				obj.TestReportCategories = pCategories;
				TestListWithCategoriesList.Add(obj);
			}
			else
			{
				pCategories = testcat.TestReportCategories;
			}

			var pCat = pCategories.FirstOrDefault(x => record.Percentage >= x.minpercentage && record.Percentage <= x.maxpercentage);

			if (pCat != null)
			{
				return pCat;
			}
			return pCategories.First();
		}

		public List<PerformanceCategory> GetMasterPerformanceCategory(long CustomerId)
		{
			using (SEOVellyEntities db = new SEOVellyEntities())
			{
				List<PerformanceCategory> pCategories = new List<PerformanceCategory>();

				pCategories = db.MasterReportPerformanceCategories.Where(x => x.CustomerId == CustomerId && x.Status == 1).Select(x => new PerformanceCategory() { name = x.PerformanceCategory, color = x.Color, minpercentage = x.MinPercentage ?? 0, maxpercentage = x.MaxPercentage ?? 0 }).ToList();
				return pCategories;
			}
		}
	}


	public class Tests
	{
		public long? TestId { get; set; }
		public string TestName { get; set; }
	}

	public class TestLinks
	{
		public long TestLinkId { get; set; }
		public string TestLinkName { get; set; }
	}
    public class TestLabels
    {
        public long TestLabelId { get; set; }
        public string TestLabelName { get; set; }
    }
    public class TestLinksAndTestScore
	{
		public List<TestLinks> TestLinks { get; set; }
	}
    public class TestLabelsAndTestName
    {
        public List<TestLabels> TestLabels { get; set; }
    }

    //added on 4-12-2018 by Rohit, to get Performance Categories
    public class PerformanceCategories
	{
		public List<PCategory> Categories { get; set; }
		public PerformanceCategories()
		{
			Categories = new List<PCategory>();
		}
	}
	public class PCategory
	{
		public long PerformanceCategoryId { get; set; }
		public string PerformanceCategory { get; set; }
		public string Color { get; set; }
		public int MinPercentage { get; set; }
		public int MaxPercentage { get; set; }
		public string MinMaxRange { get; set; }

		public PCategory()
		{
			PerformanceCategory = string.Empty;
			Color = string.Empty;
			MinMaxRange = string.Empty;
		}
	}

	public class TestScoreAndSectionsScore//added by Rohit on 6-11-2018, making max TestScore & max sections with SectionScores in a single request
	{
		public double MaxTestScore { get; set; }
		public Dictionary<long, double> SWMSS { get; set; }//Sections with maximum SectionScore
		public TestScoreAndSectionsScore()
		{
			MaxTestScore = 0;
			SWMSS = new Dictionary<long, double>();//imp!
		}
	}
	public class MaxScoreResponseModel   //added on 6-11-2018 by Rohit, Api return model
	{
		public int SC { get; set; }   // -> SC : StatusCode
		public string DC { get; set; } // -> DC: DescriptionCode
		public double MTS { get; set; }//MTS- >Max TestScore
		public List<Sections> SWMSS { get; set; } //added on 6-11-2018

		public MaxScoreResponseModel()
		{
			MTS = 0; //MTS- >Max TestScore
			SWMSS = new List<Sections>();

		}
	}

	public class TestSections //commented on 6-11-2018 by Rohit
	{
		public List<Sections> Sections { get; set; }
	}

	public class Sections
	{
		public string SectionName { get; set; }

		//added on 6-11-2018
		public long SectionID { get; set; }
		public double MSS { get; set; } //MSS-> max sectionScore
		public Sections()
		{
			SectionName = string.Empty;
			MSS = 0;
		}
	}

	public class TestSectionsStorageTable : TableEntity
	{
		public long SectionID { get; set; }
		public double SectionScore { get; set; }
	}

	public class DownloadAsExcel
	{
		public string TempFileFromServer { get; set; }
		public string TestName { get; set; }
		public string PCategoryName { get; set; }//added on 11-12-2018
		public DownloadAsExcel()
		{
			TempFileFromServer = string.Empty;
			TestName = string.Empty;
			PCategoryName = string.Empty;
		}
	}
	public class ExcelColumnName
	{
		public string propertyName { get; set; }
		public int indexValue { get; set; }
	}


    public class TestLabelDto
    {
        public long TestLabelId { get; set; }
        public string TestLabelName { get; set; }
    }





}