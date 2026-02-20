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
    public class MicrositeDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        public DataTable IM_GetMicrositeCandidateDetailsByCustomerId(int Offset,int PageSize,string SearchNameOrEmail, decimal? TenthPercentage, decimal? TwelfthPercentage,decimal? DiplomaPercentage,string BachelorCampus,string BachelorDiscipline, decimal? BachelorPercentage,string BachelorActiveBacklog,string CandidateStatus,out int TotalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllMicrositeList"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@customerId", DbType.Int64, UserSession.CustomerId);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, PageSize);
                    oDB.AddInParameter(objCMD, "@searchCriteria", DbType.String, SearchNameOrEmail);
                    oDB.AddInParameter(objCMD, "@percent10", DbType.Decimal, TenthPercentage);
                    oDB.AddInParameter(objCMD, "@percent12", DbType.Decimal, TwelfthPercentage);
                    oDB.AddInParameter(objCMD, "@pdiplomaAgg", DbType.Decimal, DiplomaPercentage);
                    oDB.AddInParameter(objCMD, "@bcollege", DbType.String, BachelorCampus);
                    oDB.AddInParameter(objCMD, "@bstream", DbType.String, BachelorDiscipline);
                    oDB.AddInParameter(objCMD, "@bachelorAgg", DbType.Double, BachelorPercentage);
                    oDB.AddInParameter(objCMD, "@activeback", DbType.String, BachelorActiveBacklog);
                    oDB.AddInParameter(objCMD, "@draftMode", DbType.Int32, CandidateStatus);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);//need to find about third value to pass
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    TotalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_GetMicrositeCandidateDetailsByCustomerId.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
                }
                TotalRecords = 0;
                return new DataTable();
            }
        }

        public DataTable IM_InsUpd_MsTestInvitationForTestIdEmailId(
            string StakeHolderEmailId,
            Guid CampusId,
            int ProctoringType,
            long CustomerId,
            long TestId,
            string EmailXML,
            bool IsRemind,
            int ReminderFrequency,
            int NoOfReminders,
            int AccessTimeInDays,
            string TimeZone,
            string Tag,
            long TagId,
            long TestLinkId,
            DateTime StartDateTimeForInvitation,
            DateTime EndDateTimeForInvitation,
            out DateTime? StartDate,
            out DateTime? EndDate,
            out DateTime? StartTime,
            out DateTime? EndTime,
            out string Flag,
            out string MailBody,
            out string MailSubject,
            out string TestAliasName,

            out int AccessTime, out string Accesskey, out long TimeZoneId, out int Duration)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_InsUpd_MsTestInvitationForTestIdEmailId"))
            {
                try
                {

                    DataSet InvitationDataSet = new DataSet();
                    oDB.AddInParameter(ObjCMD, "@campusId", DbType.Guid, CampusId);
                    oDB.AddInParameter(ObjCMD, "@StakeHolderEmailId", DbType.String, StakeHolderEmailId);
                    oDB.AddInParameter(ObjCMD, "@EmailXML", DbType.String, EmailXML);
                    oDB.AddInParameter(ObjCMD, "@TestId", DbType.Int64, TestId);
                    //extra paramter not required but for sp need to pass
                    oDB.AddInParameter(ObjCMD, "@EvaluatorId", DbType.Int64, 0);
                    //extra paramter not required but for sp need to pass
                    oDB.AddInParameter(ObjCMD, "@IsRemind", DbType.Boolean, IsRemind);
                    oDB.AddInParameter(ObjCMD, "@ReminderFrequency", DbType.Int16, ReminderFrequency);
                    oDB.AddInParameter(ObjCMD, "@NoOfReminders", DbType.Int32, NoOfReminders); 
                    oDB.AddInParameter(ObjCMD, "@AccessTimeInDays", DbType.Int32, AccessTimeInDays);
                    oDB.AddInParameter(ObjCMD, "@TimeZone", DbType.String, TimeZone);
                    oDB.AddInParameter(ObjCMD, "@InvitedBy", DbType.Int64, UserSession.UserId);
                    oDB.AddInParameter(ObjCMD, "@CustomerId", DbType.Int32, CustomerId);
                    oDB.AddInParameter(ObjCMD, "@isProctoring", DbType.Int32, ProctoringType);
                    oDB.AddInParameter(ObjCMD, "@Tag", DbType.String, Tag);
                    oDB.AddInParameter(ObjCMD, "@TagId", DbType.Int64, 0);
                    oDB.AddInParameter(ObjCMD, "@MultipleLinkInvite", DbType.Int64, UserSession.MultipleLinkInvite);
                    if (AccessTimeInDays == 0)
                    {
                        oDB.AddInParameter(ObjCMD, "@StartDateForInvitation", DbType.Date, StartDateTimeForInvitation);
                        oDB.AddInParameter(ObjCMD, "@EndDateForInvitation", DbType.Date, EndDateTimeForInvitation);
                        
                    }
                    else
                    {
                        oDB.AddInParameter(ObjCMD, "@StartDateForInvitation", DbType.Date, DateTime.UtcNow);
                        oDB.AddInParameter(ObjCMD, "@EndDateForInvitation", DbType.Date, DateTime.UtcNow);
                    }
                                       
                    oDB.AddOutParameter(ObjCMD, "@StartDate", DbType.Date, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@EndDate", DbType.Date, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@StartTime", DbType.Time, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@EndTime", DbType.Time, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@Flag", DbType.String, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@Subject", DbType.String, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@MailTemplate", DbType.String, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@TestAliasName", DbType.String, 10240000);                   
                    oDB.AddOutParameter(ObjCMD, "@AccessTime", DbType.Int32, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@AccessKey", DbType.String, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@TimeZoneId", DbType.Int64, 10240000);
                    oDB.AddOutParameter(ObjCMD, "@Duration", DbType.Int32, 10240000);
                    //oDB.AddInParameter(ObjCMD, "@TestLinkId", DbType.Int64, TestLinkId);

                    ObjCMD.CommandTimeout = 120;

                    InvitationDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (InvitationDataSet.Tables.Count > 0 && InvitationDataSet.Tables[0].Rows.Count > 0)
                    {
                        MailBody = oDB.GetParameterValue(ObjCMD, "@MailTemplate").ToString();
                        MailSubject = oDB.GetParameterValue(ObjCMD, "@Subject").ToString();
                        Flag = oDB.GetParameterValue(ObjCMD, "@Flag").ToString();
                        TestAliasName = oDB.GetParameterValue(ObjCMD, "@TestAliasName").ToString();


                        StartDate = oDB.GetParameterValue(ObjCMD, "@StartDate") == DBNull.Value ? null : (DateTime?)oDB.GetParameterValue(ObjCMD, "@StartDate");
                        EndDate = oDB.GetParameterValue(ObjCMD, "@EndDate") == DBNull.Value ? null : (DateTime?)oDB.GetParameterValue(ObjCMD, "@EndDate");
                        StartTime = oDB.GetParameterValue(ObjCMD, "@StartTime") == DBNull.Value ? null : (DateTime?)(oDB.GetParameterValue(ObjCMD, "@StartTime"));
                        EndTime = oDB.GetParameterValue(ObjCMD, "@EndTime") == DBNull.Value ? null : (DateTime?)oDB.GetParameterValue(ObjCMD, "@EndTime");
                        AccessTime = (int)oDB.GetParameterValue(ObjCMD, "@AccessTime");
                        Accesskey = oDB.GetParameterValue(ObjCMD, "@AccessKey").ToString();
                        TimeZoneId = (long)oDB.GetParameterValue(ObjCMD, "@TimeZoneId");
                        Duration = (int)oDB.GetParameterValue(ObjCMD, "@Duration");

                        return InvitationDataSet.Tables[0];
                    }

                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_InsUpd_MsTestInvitationForTestIdEmailId.Exception- TestId = " + TestId + " : " + Ex.ToString());
                }

                MailBody = "";
                MailSubject = "";
                Flag = "";
                TestAliasName = "";
                StartDate = null;
                EndDate = null;
                EndTime = null;
                StartTime = null;
                Accesskey = "";
                TimeZoneId = 0;
                Duration = 0;
                AccessTime = -1;

                return null;
            }
        }

        public DataTable IM_GetMicrositeInvitationDetailsByCustomerId(long CustomerId,int Offset, int PageSize, string SearchValue,string CampusName, string BachelorCampus, string BachelorDiscipline, long TestId, int? TestStatusId,int MFRTestStatus,string TestStatus, out int TotalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllMicrositeInvite_RptList"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@InviteReport", DbType.Int32, 0);
                    oDB.AddInParameter(objCMD, "@customerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@searchCriteria", DbType.String, SearchValue);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, PageSize);
                    oDB.AddInParameter(objCMD, "@campus", DbType.String, CampusName);
                    oDB.AddInParameter(objCMD, "@bcollege", DbType.String, BachelorCampus);
                    oDB.AddInParameter(objCMD, "@bstream", DbType.String, BachelorDiscipline);
                    oDB.AddInParameter(objCMD, "@testid", DbType.Int64, TestId);
                    oDB.AddInParameter(objCMD, "@statusId", DbType.Int32, TestStatusId);
                    oDB.AddInParameter(objCMD, "@teststatus", DbType.String, TestStatus);//
                    oDB.AddInParameter(objCMD, "@MFRTestStatus", DbType.Int32, MFRTestStatus);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);//need to find about third value to pass
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    TotalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_GetMicrositeInvitationDetailsByCustomerId.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
                }
                TotalRecords = 0;
                return new DataTable();
            }
        }

        public DataTable IM_GetMicrositeTestReportsDetailsByCustomerId(int MFRTestStatus, long CustomerId, int Offset, int PageSize, string SearchValue, string CampusName, string BachelorCampus, string BachelorDiscipline, long? CandidateStatusId, long TestId, string TestStatus, decimal TestScore, string SectionIdList, string SectionScoreList, out int TotalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllMicrositeInvite_RptList"))
            {
                try
                {
                    oDB.AddInParameter(objCMD, "@InviteReport", DbType.Int32, 1);
                    oDB.AddInParameter(objCMD, "@customerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@candidateStatus", DbType.Int64, CandidateStatusId);
                    oDB.AddInParameter(objCMD, "@candidateScore", DbType.Decimal, TestScore);
                    oDB.AddInParameter(objCMD, "@searchCriteria", DbType.String, SearchValue);
                    oDB.AddInParameter(objCMD, "@campus", DbType.String, CampusName);
                    oDB.AddInParameter(objCMD, "@bcollege", DbType.String, BachelorCampus);
                    oDB.AddInParameter(objCMD, "@bstream", DbType.String, BachelorDiscipline);
                    oDB.AddInParameter(objCMD, "@testid", DbType.Int64, TestId);
                    oDB.AddInParameter(objCMD, "@statusId", DbType.Int32, 0);
                    oDB.AddInParameter(objCMD, "@teststatus", DbType.String, TestStatus);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, PageSize); 
                    oDB.AddInParameter(objCMD, "@MFRTestStatus", DbType.Int32, MFRTestStatus);
                    oDB.AddInParameter(objCMD, "@sectionId", DbType.String, SectionIdList);
                    oDB.AddInParameter(objCMD, "@sectionScore", DbType.String, SectionScoreList);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);//need to find about third value to pass
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    TotalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_GetMicrositeTestReportsDetailsByCustomerId.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
                }
                TotalRecords = 0;
                return new DataTable();
            }
        }


        public DataTable IM_GetMicrositeInterviewsDetailsByCustomerId(long CustomerId, int Offset, int PageSize, string SearchValue, string CampusName, string BachelorCollege, string BachelorDiscipline, int CandidateStatusId, decimal TestScore,string InterviewStatus,decimal InterviewScore, out int TotalRecords)
        {
            using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllMicrositeInterviews"))
            {
                try
                {
                    
                    oDB.AddInParameter(objCMD, "@customerId", DbType.Int64, CustomerId);
                    oDB.AddInParameter(objCMD, "@searchCriteria", DbType.String, SearchValue);
                    oDB.AddInParameter(objCMD, "@testscore", DbType.Decimal, TestScore);
                    oDB.AddInParameter(objCMD, "@interviewscore", DbType.Decimal, InterviewScore);
                    oDB.AddInParameter(objCMD, "@campus", DbType.String, CampusName);
                    oDB.AddInParameter(objCMD, "@bcollege", DbType.String, BachelorCollege);
                    oDB.AddInParameter(objCMD, "@bstream", DbType.String, BachelorDiscipline);
                    oDB.AddInParameter(objCMD, "@candidateStatus", DbType.Int32, CandidateStatusId);
                    oDB.AddInParameter(objCMD, "@interviewstatus", DbType.Int32, InterviewStatus);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, Offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, PageSize);                   
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, 10);
                    DataSet TempDataSet = new DataSet();
                    TempDataSet = oDB.ExecuteDataSet(objCMD);
                    
                    TotalRecords = Convert.ToInt32(oDB.GetParameterValue(objCMD, "@TotalRecords"));
                    return TempDataSet.Tables[0];
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_GetMicrositeInterviewsDetailsByCustomerId.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
                }
                TotalRecords = 0;
                return new DataTable();
            }
        }


        #region LOI
        public DataTable IM_GetCandidateDetails(string searchCriteria, string campus, string bcollege, string bstream, string candidateStatusString, int offset, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            try
            {
                using (DbCommand objCMD = oDB.GetStoredProcCommand("IMMVC_GetAllMicrositeLOIList"))
                {
                    oDB.AddInParameter(objCMD, "@customerId", DbType.Int64, UserSession.CustomerId);
                    //oDB.AddInParameter(objCMD, "@loIstatus", DbType.Int32, loiStatus);
                    oDB.AddInParameter(objCMD, "@searchCriteria", DbType.String, searchCriteria);
                    oDB.AddInParameter(objCMD, "@campus", DbType.String, campus);
                    oDB.AddInParameter(objCMD, "@bcollege", DbType.String, bcollege);
                    oDB.AddInParameter(objCMD, "@bstream", DbType.String, bstream);
                    oDB.AddInParameter(objCMD, "@candidatestatus", DbType.String, candidateStatusString);
                    oDB.AddInParameter(objCMD, "@Offset", DbType.Int32, offset);
                    oDB.AddInParameter(objCMD, "@PageSize", DbType.Int32, pageSize);
                    oDB.AddOutParameter(objCMD, "@TotalRecords", DbType.Int32, totalRecords);

                    DataSet ds = new DataSet();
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
                General.ErrorLog("iMocha.DAL/MicrositeDCL.cs/IM_GetCandidateDetails.Exception- UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new DataTable();
        }
        #endregion
    }



}
