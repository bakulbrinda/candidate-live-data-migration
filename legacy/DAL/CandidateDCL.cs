using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using iMocha.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace iMocha.DAL
{
    public class CandidateDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        public DataTable IM_GetSharedReportsTestCountForUserId(long shareReportsWithUserId, long shareReportsByUserId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_SharedReportTestsCountForUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@ShareReportsWithUserId", DbType.Int64, shareReportsWithUserId);
                    oDB.AddInParameter(objCMD, "@ShareReportsByUserId", DbType.Int64, shareReportsByUserId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedTestCountForUserId.Exception- shareReportsWithUserId = " + shareReportsWithUserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_GetSharedTestUserCountForUserId(long shareTestWithUserId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_SharedTestUserCountForUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@ShareTestWithUserId", DbType.Int64, shareTestWithUserId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedTestUserCountForUserId.Exception- shareTestWithUserId = " + shareTestWithUserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_GetSharedTestCountForUserId(long shareTestWithUserId, long userId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_SharedTestCountForUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@ShareTestWithUserId", DbType.Int64, shareTestWithUserId);
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedTestCountForUserId.Exception- UserId = " + userId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_GetSharedReportsUserForUserId(long userId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_SharedReportsUserForUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedReportsUserForUserId.Exception- userId = " + userId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_GetMyTestsReportData(int MFRTestStatus, long userId, long testId, string TestStatus, string search, DateTime StartDate, DateTime EndDate, int offset, int pageSize, string order, string orderDirction, long candidateStatus, long DepartmentId, long JobRoleId,long TimeFlag, out int totalRecords)
        {
            totalRecords = 0;

            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_Report"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@TestId", DbType.Int64, testId);
                    oDB.AddInParameter(objCMD, "@TestStatus", DbType.String, TestStatus);
                    oDB.AddInParameter(objCMD, "@candidateStatus", DbType.Int64, candidateStatus);
                    oDB.AddInParameter(objCMD, "@MFRTestStatus", DbType.Int32, MFRTestStatus);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddInParameter(objCMD, "@Order", DbType.String, order);
                    oDB.AddInParameter(objCMD, "@OrderDirction", DbType.String, orderDirction);
                    oDB.AddInParameter(objCMD, "@DepartmentId", DbType.Int64, DepartmentId);
                    oDB.AddInParameter(objCMD, "@JobRoleId", DbType.Int64, JobRoleId);
                    oDB.AddInParameter(objCMD, "@StartDate", DbType.DateTime, StartDate);
                    oDB.AddInParameter(objCMD, "@EndDate", DbType.DateTime, EndDate);
					oDB.AddInParameter(objCMD, "@TimeFlag", DbType.Int64, TimeFlag);
					oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);

                    
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);


                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetMyTestsReportData.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                return new DataTable();
            }
        }


        public DataTable IM_GetTestByUserId(long userId, long customerId)
        {

            using (DbCommand objCMD = oDB.GetStoredProcCommand("Get_TestByUserId"))
            {

                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, customerId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetMyTestsReportData.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                return new DataTable();
            }
        }

        public DataTable IM_GetSharedTestDataUserId(long userId, long testId, long sharedByUserId, string search, int offset, int pageSize, string orderDirction, out int totalRecords)
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_ShareTestsReports"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@SharedByUserId", DbType.Int64, sharedByUserId);
                    oDB.AddInParameter(objCMD, "@TestId", DbType.Int64, testId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddInParameter(objCMD, "@OrderDirction", DbType.String, orderDirction);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedTestDataUserId.Exception- UserId = " + userId + " : " + Ex.ToString());
                }
                return new DataTable();
            }
        }

        public DataTable IM_GetSharedReportData(long userId, long testId, long sharedByUserId, string search, int offset, int pageSize, string orderDirction, long DepartmentId, long JobRoleId,long TimeFlag, out int totalRecords)
        {
            totalRecords = 0;

            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_SharedReports"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);
                    oDB.AddInParameter(objCMD, "@TestId", DbType.Int64, testId);
                    oDB.AddInParameter(objCMD, "@SharedByUserId", DbType.Int64, sharedByUserId);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, search);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddInParameter(objCMD, "@OrderDirction", DbType.String, orderDirction);
                    oDB.AddInParameter(objCMD, "@DepartmentId", DbType.Int64, DepartmentId);
                    oDB.AddInParameter(objCMD, "@JobRoleId", DbType.Int64, JobRoleId);
					oDB.AddInParameter(objCMD, "@TimeFlag", DbType.Int64, TimeFlag);
					oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    totalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetMyTestsReportData.Exception- UserId = " + userId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_GetOwnandSharedTestCount(long userId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_LiveData_OwnAndShareTest"))
            {
                try
                {

                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, userId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/Analytics.cs/IM_GetSharedTestCountForUserId.Exception- UserId = " + userId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

		public string GetAverageTestTimeByInvitationIds(string testInvitationIds)
		{
			using (DbCommand dbCommand = oDB.GetStoredProcCommand("IMMVC_TimeFlagreturn"))
			{
				try
				{
					// Pass the comma-separated testInvitationIds as an input parameter
					oDB.AddInParameter(dbCommand, "@testinvitationId", DbType.String, testInvitationIds);

					StringBuilder outputJson = new StringBuilder();
					using (IDataReader reader = oDB.ExecuteReader(dbCommand))
					{
						while (reader.Read())
						{
							// Append the JSON data to the StringBuilder
							outputJson.Append(reader.GetString(0));
						}
					}
                    return outputJson.ToString();

				}
				catch (Exception exception)
				{
					General.ErrorLog("Exception in GetAverageTestTimeByInvitationIds - testInvitationIds = "
						+ testInvitationIds + " : " + exception.ToString());
				}
			}

			return string.Empty;
		}

	}
}
