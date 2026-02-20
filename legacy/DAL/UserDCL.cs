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
using System.Data;
using System.Data.Common;

using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

using iMocha.Common;
using iMocha.Entities;

namespace iMocha.DAL
{
    public class UserDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        public DataTable IM_GetAllUserByCustomerId(long CustomerId, int RoleId,int BusinessUnitId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllUserByCustomerId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@RoleId", DbType.Int64, RoleId);
                    oDB.AddInParameter(objCMD, "@BusinessUnitId", DbType.Int64, BusinessUnitId);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    if (TempDataSet.Tables.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_GetAllUserByCustomerId.Exception- CustomerId = " + CustomerId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_Get_UserDetails(long UserId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetUserDetailsByUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);

                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);

                    if (TempDataSet.Tables.Count > 0)
                    {
                        return TempDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_Get_UserDetails.Exception- UserId = " + UserId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public long IM_Ins_UserDetails(UserEntity User)
        {
            long UserId = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_Ins_UserDetailsByCustomerId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, User.CustomerId);
                    oDB.AddInParameter(objCMD, "@EmailId", DbType.String, User.EmailId);
                    oDB.AddInParameter(objCMD, "@FullName", DbType.String, User.Name);
                    oDB.AddInParameter(objCMD, "@Password", DbType.String, User.PassWord);
                    oDB.AddInParameter(objCMD, "@UserRoleId", DbType.Int32, User.UserRoleId);
                    oDB.AddInParameter(objCMD, "@UserType", DbType.Int32, User.UserRoleId);
                    oDB.AddInParameter(objCMD, "@TimeZoneId", DbType.Int32, User.TimeZoneId);
                    oDB.AddInParameter(objCMD, "@CreatedBy", DbType.Int64, User.CreatedBy);
                    long userId = 0;
                    bool successUserId = Int64.TryParse(oDB.ExecuteScalar(objCMD).ToString(), out userId);
                    UserId = userId;

                    return UserId;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_Ins_UserDetails.Exception- CustomerId = " + User.CustomerId + " & EmailId = " + User.EmailId + " : " + Ex.ToString());
                }

                return 0;
            }
        }

        public long IM_Upd_UserDetails(UserEntity User)
        {
            long UserId = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_Upd_UserDetailsByUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, User.CustomerId);
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, User.UserId);
                    oDB.AddInParameter(objCMD, "@FullName", DbType.String, User.Name);
                    oDB.AddInParameter(objCMD, "@UserRoleId", DbType.Int32, User.UserRoleId);
                    oDB.AddInParameter(objCMD, "@ModifiedBy", DbType.Int64, User.ModifieddBy);
                    long userId = 0;
                    bool successUserId = Int64.TryParse(oDB.ExecuteScalar(objCMD).ToString(), out userId);
                    UserId = userId;
                    return UserId;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_Upd_UserDetails.Exception- CustomerId = " + User.CustomerId + " & UserId = " + User.UserId + " : " + Ex.ToString());
                }

                return 0;
            }
        }

        public int IM_Delete_UserDetails(long UserId)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_Delete_UserDetailsByUserId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@UserId", DbType.Int64, UserId);

                    return oDB.ExecuteNonQuery(objCMD);
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/UserDCL.cs/IM_Delete_CandidateDetails.Exception- UserId = " + UserId + " : " + Ex.ToString());
                }

                return 0;
            }
        }
    }
}
