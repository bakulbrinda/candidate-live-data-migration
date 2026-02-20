using iMocha.Common;
using iMocha.Entities;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iMocha.DAL
{
    public class MochaLiveDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        #region Get All Users interview details
        public DataTable IM_GetAllUserLiveCodingInterviewDetails(long CustomerId, int PageSize, int Offset, string CandidateSearch, int InterviewStatus, DateTime StartDate, DateTime EndDate, string PerformanceCategory, int? minpercentage, int? maxpercentage, long CandidateStatus, out int totalRecords)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IM_MVC_GetAllUserLiveCodingInterviewDetails"))
            {
                try
                {
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@StartDate", DbType.DateTime, StartDate);
                    oDB.AddInParameter(objCMD, "@EndDate", DbType.DateTime, EndDate);
                    oDB.AddInParameter(objCMD, "@InterviewStatus", DbType.Int32, InterviewStatus);
                    oDB.AddInParameter(objCMD, "@MinPercentage", DbType.Int32, minpercentage);
                    oDB.AddInParameter(objCMD, "@MaxPercentage", DbType.Int32, maxpercentage);
                    oDB.AddInParameter(objCMD, "@CandidateStatus", DbType.Int64, CandidateStatus);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, CandidateSearch);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);
                    if (PerformanceCategory == "Select Performance Category")
                    {
                        oDB.AddInParameter(objCMD, "@IsCandidateScore", DbType.Int32, -1);
                    }
                    else
                    {
                        oDB.AddInParameter(objCMD, "@IsCandidateScore", DbType.Int32, 1);
                    }
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + CustomerId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion 

        #region Specific Users interview details
        public DataTable IM_GetLiveCodingInterviewDetail(long UserId, long CustomerId, string LoginEmailId, int PageSize, int Offset, string CandidateSearch, int InterviewStatus, string interviewStatusString, DateTime StartDate, DateTime EndDate, string PerformanceCategory, int? minpercentage, int? maxpercentage, long CandidateStatus, long RemoteInterviewParentId,int IsOnlyInterviewLeft, out int totalRecords)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IM_MVC_GetLiveCodingInterviewDetail"))
            {
                try
                {
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);
                    oDB.AddInParameter(objCMD, "@StartDate", DbType.DateTime, StartDate);
                    oDB.AddInParameter(objCMD, "@EndDate", DbType.DateTime, EndDate);
                    oDB.AddInParameter(objCMD, "@InterviewStatus", DbType.Int32, InterviewStatus);
                    oDB.AddInParameter(objCMD, "@InterviewStatusString", DbType.String, interviewStatusString);
                    oDB.AddInParameter(objCMD, "@MinPercentage", DbType.Int32, minpercentage);
                    oDB.AddInParameter(objCMD, "@MaxPercentage", DbType.Int32, maxpercentage);
                    oDB.AddInParameter(objCMD, "@CandidateStatus", DbType.Int64, CandidateStatus);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, CandidateSearch);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);
                    oDB.AddInParameter(objCMD, "@UserEmail", DbType.String, LoginEmailId);
                    oDB.AddInParameter(objCMD, "@RemoteInterviewParentId ", DbType.String, RemoteInterviewParentId);                   
                    if (PerformanceCategory == "Select Performance Category")
                    {
                        oDB.AddInParameter(objCMD, "@IsCandidateScore", DbType.Int32, -1);
                    }
                    else
                    {
                        oDB.AddInParameter(objCMD, "@IsCandidateScore", DbType.Int32, 1);
                    }
                    oDB.AddInParameter(objCMD, "@IsOnlyInterviewLeft", DbType.Int32, IsOnlyInterviewLeft);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion 

        #region Get all schedule interview
        public DataTable IM_GetAllScheduledInterview(int PageSize, int Offset, string Search, long UserId, int Status, DateTime StartDate, DateTime Enddate, out int totalRecords)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("GetAllUsersLciData"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, Search);
                    oDB.AddInParameter(objCMD, "@Status", DbType.String, Status);
                    oDB.AddInParameter(objCMD, "@StartDate", DbType.String, StartDate);
                    oDB.AddInParameter(objCMD, "@EndDate", DbType.String, Enddate);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion 

        #region Get all Interview result
        public DataTable IM_GetAllInterviewResult(int PageSize, int Offset, string Search, long UserId, DateTime StartDate, DateTime Enddate, long CandidateStatus, out int totalRecords, int? MinPercentage, int? MaxPercentage)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllInterviewResultByUserID"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, Search);
                    oDB.AddInParameter(objCMD, "@StartDate", DbType.String, StartDate);
                    oDB.AddInParameter(objCMD, "@EndDate", DbType.String, Enddate);
                    oDB.AddInParameter(objCMD, "@CandidateStatus", DbType.Int64, CandidateStatus);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    oDB.AddInParameter(objCMD, "@MinPercentage", DbType.Int64, MinPercentage);
                    oDB.AddInParameter(objCMD, "@MaxPercentage", DbType.Int64, MaxPercentage);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion 

        #region Update and Get Details of Lci cancelled interview
        public DataTable IM_UpdateAndGetDetailsOfCancelledInterview(long UserId, long CustomerId, long RemoteInterviewId, int ParticipantRoleId, long TimeZoneId, out string TimeZone, out string TimeZoneDisplayName, out string OrganizerEmailId, out int IsInterviewerDetailInCalender)
        {

            using (DbCommand objCMD = oDB.GetStoredProcCommand("UpdateAndGetDetailsForLciCancelledInterview"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@RemoteInterviewId", DbType.Int64, RemoteInterviewId);
                    oDB.AddInParameter(objCMD, "@ParticipantRoleId", DbType.Int32, ParticipantRoleId);
                    oDB.AddInParameter(objCMD, "@TimeZoneId", DbType.Int32, TimeZoneId);
                    oDB.AddOutParameter(objCMD, "@TimeZone", DbType.String, 100);
                    oDB.AddOutParameter(objCMD, "@TimeZoneDisplayName", DbType.String, 100);
                    oDB.AddOutParameter(objCMD, "@OrganizerEmailId", DbType.String, 100);
                    oDB.AddOutParameter(objCMD, "@IsInterviewerEmail", DbType.Int32, 10);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    TimeZone = Convert.ToString(oDB.GetParameterValue(objCMD, "@TimeZone"));
                    TimeZoneDisplayName = Convert.ToString(oDB.GetParameterValue(objCMD, "@TimeZoneDisplayName"));
                    OrganizerEmailId = Convert.ToString(oDB.GetParameterValue(objCMD, "@OrganizerEmailId"));
                    var outputParam = oDB.GetParameterValue(objCMD, "@IsInterviewerEmail");
                    if (!(outputParam is DBNull))
                    {
                        IsInterviewerDetailInCalender = Convert.ToInt32(outputParam);
                    }
                    else
                    {
                        IsInterviewerDetailInCalender = 1;
                    }
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MochaLiveDCL.cs/IM_UpdateAndGetDetailsOfCancelledInterview.Exception- CustomerId = " + UserId + " : " + Ex.ToString());
                }
                TimeZone = "";
                TimeZoneDisplayName = "";
                OrganizerEmailId = "";
                IsInterviewerDetailInCalender = 1;
                return new DataTable();
            }
        }
        #endregion

        #region Create Test for Interview
        public long IM_CreateTestforInterview(MyTestEntities MyTest)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_CreateTestforInterviews"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserSession.UserId);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, UserSession.CustomerId);
                    oDB.AddInParameter(objCMD, "@TestName", DbType.String, MyTest.TestName);
                    oDB.AddInParameter(objCMD, "@AccessKey", DbType.String, MyTest.AccessKey);
                    long testId = 0;
                    bool successTestId = Int64.TryParse(oDB.ExecuteScalar(objCMD).ToString(), out testId);
                    long TestId = testId;

                    return TestId;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MochaLiveDCL.cs/IM_CreateTestforInterview.Exception- TestName = " + MyTest.TestName + " : " + Ex.ToString());
                }
            }
            return 0;
        }

        #endregion

        #region Get all Test for Interviews
        public DataTable IM_getAllActiveTestsforInterviews(long userId, string search, int pageNo, int pageSize, int offset, out int totalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllActiveTestsforInterviews"))
            {
                try
                {
                    DataSet ActiveTestDataSet = new DataSet();

                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    ActiveTestDataSet = oDB.ExecuteDataSet(objCMD);

                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    if (ActiveTestDataSet.Tables.Count > 0 && ActiveTestDataSet.Tables[0].Rows.Count > 0)
                    {
                        return ActiveTestDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/TestDCL.cs/IM_getAllCreatedByMeActiveTests.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                return new DataTable();
            }
        }


        public DataTable IM_GetAllPublishedTestsforInterviews(long userId, string search, int pageNo, int pageSize, int offset, out int totalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllPublishedTestsforInterviews"))
            {
                try
                {
                    DataSet ActiveTestDataSet = new DataSet();


                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    ActiveTestDataSet = oDB.ExecuteDataSet(objCMD);

                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    if (ActiveTestDataSet.Tables.Count > 0 && ActiveTestDataSet.Tables[0].Rows.Count > 0)
                    {
                        return ActiveTestDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/TestDCL.cs/IM_getAllCreatedByMeActiveTests.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                return new DataTable();
            }
        }

        public DataTable IM_GetAllDraftTestsforInterviews(long userId, string search, int pageNo, int pageSize, int offset, out int totalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllDraftTestsforInterviews"))
            {
                try
                {
                    DataSet ActiveTestDataSet = new DataSet();

                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    ActiveTestDataSet = oDB.ExecuteDataSet(objCMD);

                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    if (ActiveTestDataSet.Tables.Count > 0 && ActiveTestDataSet.Tables[0].Rows.Count > 0)
                    {
                        return ActiveTestDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/TestDCL.cs/IM_getAllCreatedByMeActiveTests.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                return new DataTable();
            }
        }

        #endregion

        #region Test For interview details tab
        public DataTable IM_GetInterviewDetail(long UserId, int PageSize, int Offset, string CandidateSearch, long TestId, out int totalRecords)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IM_MVC_GetInterviewDetail"))
            {
                try
                {
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);
                    oDB.AddInParameter(objCMD, "@TestID", DbType.Int64, TestId);

                    oDB.AddInParameter(objCMD, "@Search", DbType.String, CandidateSearch);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);


                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion

        #region Quick Interview
        public DataTable IM_GetAllInterviewDetails(int offset, out int totalRecords, string search = "", int status = -1, int interviewType = -1)
        {
            totalRecords = 0;
            try
            {
                using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllInterviewsParent"))
                {
                    DataSet ds = new DataSet();

                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserSession.UserId);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, UserSession.CustomerId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Status", DbType.Int32, status);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, 50);
                    oDB.AddInParameter(objCMD, "@InterviewType", DbType.Int32, interviewType);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 100);
                    ds = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        return ds.Tables[0];
                    }

                    return new DataTable();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveDCL.cs/IM_GetAllInterviewDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new DataTable();
        }

        public DataTable IM_GetAllUserInterviewTopicDetails(int offset, out int totalRecords, string search = "", int status = -1, int interviewType = -1)
        {
            totalRecords = 0;
            try
            {
                using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllUserInterviewsParent"))
                {
                    DataSet ds = new DataSet();

                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, UserSession.CustomerId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Status", DbType.Int32, status);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, 50);
                    oDB.AddInParameter(objCMD, "@InterviewType", DbType.Int32, interviewType);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 100);
                    ds = oDB.ExecuteDataSet(objCMD);
                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        return ds.Tables[0];
                    }

                    return new DataTable();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveDCL.cs/IM_GetAllUserInterviewTopicDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new DataTable();
        } 
       
        /// <summary>
        /// Getall interview type count details
        /// <param name="isAllUserInterviewCount">Need to fetch All  user data</param>
        /// <returns>Retrun all interview type count details</returns>
        public DataTable IM_GetInterviewCounts(bool isAllUserInterviewCount)
        {
            try
            {
                using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllInterviewsParentCount"))
                {
                    DataSet ds = new DataSet();

                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, UserSession.CustomerId);
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, (isAllUserInterviewCount ? -1 : UserSession.UserId));
                    ds = oDB.ExecuteDataSet(objCMD);
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        return ds.Tables[0];
                    }

                    return new DataTable();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveDCL.cs/IM_GetInterviewCounts.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new DataTable();
        }

        #endregion

        #region Bulk Interview

        public DataTable IM_GetBulkInterviewDetails(long RemoteInterviewParentId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IM_BulkInterviewDetails"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@RemoteInterviewParentId ", DbType.String, RemoteInterviewParentId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    if (TempDataSet.Tables.Count > 0 && TempDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MochaLiveDCL.cs/IM_GetBulkInterviewDetails.Exception- CustomerId = " + UserSession.UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        #endregion
    }
}
