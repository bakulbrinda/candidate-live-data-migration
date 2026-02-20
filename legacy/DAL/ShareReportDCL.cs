using iMocha.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;

namespace iMocha.DAL
{
    public class ShareReportDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");
        #region Methods
        public DataTable IM_GetDescriptiveQuestionDetailsByTestinvitationId(long TestInvitationId, out int ContainsCodingQue)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetDescriptiveQuestionsByTestInvitationId"))
            {
                try
                {
                    DataSet DescriptiveQuestionsDataSet = new DataSet();

                    oDB.AddInParameter(objCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);
                    oDB.AddOutParameter(objCMD, "@ContainsCodingQue", DbType.Int32, 10);

                    DescriptiveQuestionsDataSet = oDB.ExecuteDataSet(objCMD);
                    ContainsCodingQue = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@ContainsCodingQue"));

                    if (DescriptiveQuestionsDataSet.Tables.Count > 0 && DescriptiveQuestionsDataSet.Tables[0].Rows.Count > 0)
                    {
                        return DescriptiveQuestionsDataSet.Tables[0];
                    }

                    // Result with empty records                   
                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ShareReportDCL.cs/IM_GetDescriptiveQuestionDetailsByTestinvitationId.Exception- TestInvitationId = " + TestInvitationId + " : " + Ex.ToString());
                }
                ContainsCodingQue = 0;
                return null;
            }
        }
        public int IM_InsUpdateSharingReport(string SharedToEmailId, string TestInvitationId, long TestTypeId, long SharedBy, int IsShowContactDetails, int IsShowQuestions)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_InsUpd_SharedRepoprtByTestinvitationId"))
            {
                try
                {
                    DataSet DescriptiveQuestionsDataSet = new DataSet();

                    oDB.AddInParameter(objCMD, "@SharedToEmailId", DbType.String, SharedToEmailId);
                    oDB.AddInParameter(objCMD, "@TestInvitationId", DbType.String, TestInvitationId);
                    oDB.AddInParameter(objCMD, "@TestTypeId", DbType.Int64, TestTypeId);
                    oDB.AddInParameter(objCMD, "@SharedBy", DbType.Int64, SharedBy);
                    oDB.AddInParameter(objCMD, "@IsShowContactDetails", DbType.Boolean, IsShowContactDetails);
                    oDB.AddInParameter(objCMD, "@IsShowQuestions", DbType.Boolean, IsShowQuestions);
                    
                   return oDB.ExecuteNonQuery(objCMD);
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ShareReportDCL.cs/IM_InsUpdateSharingReport.Exception- TestInvitationId = " + TestInvitationId + " : " + Ex.ToString());
                }
                return 0;
            }
        }
        #endregion
    }
}
