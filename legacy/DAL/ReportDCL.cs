using iMocha.Common;
using iMocha.Entities;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Xml;
using System.Xml.Serialization;

using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

using iMocha.Common;
using iMocha.Entities;
using System.Diagnostics;

namespace iMocha.DAL
{
    public class ReportDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        #region Summary report

        public DataTable IM_GetSummaryReportForTestId(long TestId, out string TestName, out string Accesskey, out string TestURL, out int CutOff,out string Status)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetAllCandidateForTestId"))
            {
                try
                {
                    DataSet SummaryReportDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestId", DbType.Int64, TestId);
                    oDB.AddOutParameter(ObjCMD, "@TestName", DbType.String, 100);
                    oDB.AddOutParameter(ObjCMD, "@Accesskey", DbType.String, 50);
                    oDB.AddOutParameter(ObjCMD, "@TestURL", DbType.String, 50);
                    oDB.AddOutParameter(ObjCMD, "@CutOff", DbType.Int32, 50);
                    oDB.AddOutParameter(ObjCMD, "@TestStatus", DbType.String, 50);
                    ObjCMD.CommandTimeout = 120;
                    SummaryReportDataSet = oDB.ExecuteDataSet(ObjCMD);

                    TestName = oDB.GetParameterValue(ObjCMD, "@TestName").ToString();
                    Accesskey = oDB.GetParameterValue(ObjCMD, "@Accesskey").ToString();
                    TestURL = oDB.GetParameterValue(ObjCMD, "@TestURL").ToString();
                    CutOff = Convert.ToInt32(oDB.GetParameterValue(ObjCMD, "@CutOff"));
                    Status = oDB.GetParameterValue(ObjCMD, "@TestStatus").ToString();

                    if (SummaryReportDataSet.Tables.Count > 0 && SummaryReportDataSet.Tables[0].Rows.Count > 0)
                    {
                        return SummaryReportDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetSummaryReportForTestId.Exception - TestId = " + TestId + " :" + Ex.ToString());
                }

                TestName = "";
                Accesskey = "";
                TestURL = "";
                CutOff = 0;
                Status = "";
                return null;
            }
        }
        #endregion

        #region Detail Report

        public DataTable IM_GetTestdetailForTestInvitationId(long TestInvitationId)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetTestDetailForTestInvitationId"))
            {
                try
                {
                    DataSet TestDetailDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);

                    TestDetailDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (TestDetailDataSet.Tables.Count > 0 && TestDetailDataSet.Tables[0].Rows.Count > 0)
                    {
                        return TestDetailDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetTestdetailForTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }

                return null;
            }
        }

        public DataTable IM_GetSectiondetailForTestInvitationId(long TestInvitationId)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetSectionReportForTestInvitationId"))
            {
                try
                {
                    DataSet SectionDetailDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);

                    SectionDetailDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (SectionDetailDataSet.Tables.Count > 0 && SectionDetailDataSet.Tables[0].Rows.Count > 0)
                    {
                        return SectionDetailDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetSectiondetailForTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }

                return null;
            }
        }

        public DataTable IM_GetAttemptedSectionDetailByTestInvitationId(long TestInvitationId)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetAttemptedSectionDetaiolByTestInvitationId"))
            {
                try
                {
                    DataSet SectionDetailDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);

                    SectionDetailDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (SectionDetailDataSet.Tables.Count > 0 && SectionDetailDataSet.Tables[0].Rows.Count > 0)
                    {
                        return SectionDetailDataSet.Tables[0];
                    }

                    return new DataTable();
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetAttemptedSectionDetailByTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }

                return null;
            }
        }

        public DataTable IM_GetCandidateDetailForTestInvitationId(long TestInvitationId)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetCandidateDetailForTestInvitationId"))
            {
                try
                {
                    DataSet CandidateDetailDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);

                    CandidateDetailDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (CandidateDetailDataSet.Tables.Count > 0 && CandidateDetailDataSet.Tables[0].Rows.Count > 0)
                    {
                        return CandidateDetailDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetCandidateDetailForTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }

                return null;
            }
        }
        #endregion

        #region General questions
        public DataTable IM_GetAllGeneralQuesionsForTestInvitationId(long TestInvitationId)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetGeneralQuestionsForTestInvitationId"))
            {
                try
                {
                    DataSet GeneralQuestionDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);

                    GeneralQuestionDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (GeneralQuestionDataSet.Tables.Count > 0)
                    {
                        return GeneralQuestionDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetAllGeneralQuesionsForTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }
                return null;
            }
        }
        #endregion        

        #region Coding questions
        public bool IM_GetAllCodingQuesionsForTestInvitationId(long TestInvitationId, out CodingReportQuestionEntities CodingQuestion, out ExecutedTestCasesEntity TestCases)
        {
            CodingQuestion = new CodingReportQuestionEntities();
            TestCases = new ExecutedTestCasesEntity();

            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_rpt_GetCodingQuestionsForTestInvitationId"))
            {
                try
                {
                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, TestInvitationId);
                    oDB.AddOutParameter(ObjCMD, "@CodingQuestionXML", DbType.Xml, 1024);
                    oDB.AddOutParameter(ObjCMD, "@ExecutedTestCasesXML", DbType.Xml, 1024);

                    oDB.ExecuteNonQuery(ObjCMD);

                    string CodingXml = oDB.GetParameterValue(ObjCMD, "@CodingQuestionXML").ToString().Trim();
                    string TestCasesXML = oDB.GetParameterValue(ObjCMD, "@ExecutedTestCasesXML").ToString().Trim();

                    if (CodingXml != null && CodingXml != string.Empty)
                    {
                        XmlSerializer xmlSerializer = new XmlSerializer(typeof(CodingReportQuestionEntities));
                        CodingQuestion = (CodingReportQuestionEntities)xmlSerializer.Deserialize(General.GetXmlReader(CodingXml));
                    }

                    if (!string.IsNullOrEmpty(TestCasesXML))
                    {
                        XmlSerializer xmlSerializer = new XmlSerializer(typeof(ExecutedTestCasesEntity));
                        TestCases = (ExecutedTestCasesEntity)xmlSerializer.Deserialize(General.GetXmlReader(TestCasesXML));
                    }

                    return true;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_GetAllCodingQuesionsForTestInvitationId.Exception - TestInvitationId = " + TestInvitationId + " :" + Ex.ToString());
                }

                return false;
            }
        }
        #endregion

        #region Update Score
        public int IM_UpdateScoreForTestDetailId(UpdateScoreEntities UpdateScoreE)
        {
            int Result = 0;

            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_UpdateScoreForTestDetailId"))
            {
                try
                {
                    oDB.AddInParameter(ObjCMD, "@TestInvitationId", DbType.Int64, UpdateScoreE.TestInvitationId);
                    oDB.AddInParameter(ObjCMD, "@TotalScore", DbType.Int32, UpdateScoreE.Score);

                    Result = Convert.ToInt32(oDB.ExecuteScalar(ObjCMD));

                    return Result;
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_UpdateScoreForTestDetailId.Exception - TestInvitationId = " + UpdateScoreE.TestInvitationId + " :" + Ex.ToString());
                }

                return Result;
            }
        }
        #endregion

        //#region Export To Xls
        //public DataTable IM_CandidateDetailForXLsByTestId(long TestId, int Option, long SectionId, out int CutOff)
        //{
        //    using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_CandidateDetailsForXLSByTestId"))
        //    {
        //        try
        //        {
        //            ObjCMD.CommandTimeout = 120;

        //            oDB.AddInParameter(ObjCMD, "@TestID", DbType.Int64, TestId);
        //            oDB.AddInParameter(ObjCMD, "@Option", DbType.Int32, Option);
        //            oDB.AddInParameter(ObjCMD, "@SectionId", DbType.Int64, SectionId);
        //            oDB.AddOutParameter(ObjCMD, "@CutOff", DbType.Int32, 50);

        //            DataSet ExportToExcelRowData = new DataSet();

        //            ExportToExcelRowData = oDB.ExecuteDataSet(ObjCMD);

        //            if (oDB.GetParameterValue(ObjCMD, "@CutOff") != null)
        //            {
        //                CutOff = Convert.ToInt32(oDB.GetParameterValue(ObjCMD, "@CutOff"));
        //            }
        //            else
        //            {
        //                CutOff = 0;
        //            }

        //            return ExportToExcelRowData.Tables[0];
        //        }
        //        catch (Exception Ex)
        //        {
        //            General.ErrorLog("iMocha.DAL/ReportDCL.cs/IM_CandidateDetailForXLsByTestId.Exception - TestId = " + TestId + " :" + Ex.ToString());
        //        }
        //        CutOff = 0;
        //        return null;
        //    }
        //}
        //#endregion

        ////Method added by gaurav
        //public DataTable GetsectionId(long Testid)
        //{
        //    using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_GetSectionForTest"))
        //    {
        //        try
        //        {
        //            oDB.AddInParameter(ObjCMD, "@TestId", DbType.Int64, Testid);

        //            DataSet ds = new DataSet();
        //            ds = oDB.ExecuteDataSet(ObjCMD);

        //            return ds.Tables[0];
        //        }
        //        catch (Exception Ex)
        //        {
        //            General.ErrorLog("iMocha.DAL/ReportDCL.cs/GetsectionId.Exception - TestId = " + Testid + " :" + Ex.ToString());
        //        }

        //        return null;
        //    }

        //}
    }
}
