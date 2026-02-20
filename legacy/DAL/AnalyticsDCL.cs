using iMocha.Common;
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
    public class AnalyticsDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");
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

        #region All Reports - Shared Test Report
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

        #endregion
    }
}
