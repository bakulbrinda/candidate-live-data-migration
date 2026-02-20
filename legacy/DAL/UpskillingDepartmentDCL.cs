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

    public class UpskillingDepartmentDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");
        #region Get all depertment
        public DataTable IM_GetAllDepartment(long CustomerId, int PageSize, int Offset, out int totalRecords, string Search = "")
        {
            totalRecords = 0;
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllDepartmentByCustomerId"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@CustomerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int64, PageSize);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int64, Offset);
                    oDB.AddInParameter(objCMD, "@Search", DbType.String, Search);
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
                    General.ErrorLog("iMocha.DAL/UpskillingDepartmentDCL.cs/IM_GetAllDepartment.Exception- CustomerId = " + CustomerId + " : " + Ex.ToString());
                }

                return new DataTable();
            }
        }
        #endregion 

    }
}
