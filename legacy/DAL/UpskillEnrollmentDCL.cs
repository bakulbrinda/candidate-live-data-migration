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
    public class UpskillEnrollmentDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");
        #region Method
        public DataTable IM_GetAllUpskillEnrollByCustomerId(long CustomerId, DateTime StartDateUTC, DateTime EndDateUTC, string EmailSearch, int Status, long DepartmentId, long JobRoleId, long EnrollId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IM_Upskilling_EnrolledUserByCustomerId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@Email", DbType.String, EmailSearch);
                    oDB.AddInParameter(objCMD, "@Status", DbType.Int32, Status);
                    oDB.AddInParameter(objCMD, "@DepartmentId", DbType.Int64, DepartmentId);
                    oDB.AddInParameter(objCMD, "@JobRoleId", DbType.Int64, JobRoleId);
                    oDB.AddInParameter(objCMD, "@EnrollId", DbType.Int64, EnrollId);
                    oDB.AddInParameter(objCMD, "@EndDateUTC", DbType.DateTime, EndDateUTC);
                    oDB.AddInParameter(objCMD, "@StartDateUTC", DbType.DateTime, StartDateUTC);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    if (TempDataSet.Tables.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_GetAllUpskillEnrollByCustomerId.Exception- CustomerId = " + CustomerId + " : " + Ex.ToString());
                }
                return new DataTable();
            }
        }

        public int IM_Inactivate_UserDetails(long EmployeeId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_Inactivate_UserForUpskilling"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@EmployeeId", DbType.Int64, EmployeeId);

                    return oDB.ExecuteNonQuery(objCMD);
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MasterSettingsDCL.cs/IM_Inactivate_UserDetails.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
                }

                return 0;
            }
        }

        #endregion
    }
}
