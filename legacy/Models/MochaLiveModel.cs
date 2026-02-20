using im.events;
using iMocha.Common;
using iMocha.DAL;
using iMocha.Entities;
using iMocha.Web.EDCL;
using Newtonsoft.Json;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace iMocha.Web.Models
{
    public class MochaLiveModel
    {
        public long RemoteInterviewId { get; set; }
        public string Topic { get; set; }
        public string Description { get; set; }
        public DateTime? InterviewStartDateTime { get; set; }
        public string StringStartDateTime { get; set; }
        public int? Duration { get; set; }
        public long? SelectedTestdropdown { get; set; }


        public List<SelectListItem> Alltestdopdown { get; set; }
        public int? MinDuration { get; set; }
        public int? SecDuration { get; set; }
        public string TimeZone { get; set; }
        public string CandidateEmailID { get; set; }
        public string HostEmailID { get; set; }
        public List<string> SecondaryEmailID { get; set; }
        public List<string> HostEmailIDList { get; set; }
        public List<string> CandidateEmailIDList { get; set; }

        public string SecondaryEmail { get; set; }
        public string StringSecondaryEmaillist { get; set; }
        public string InterviewCode { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedOnString { get; set; }
        public string StartDateTimeString { get; set; }
        public string EndDateTimeString { get; set; }
        public string CreatedByEmail { get; set; }
        public long? ParticipantRoleId { get; set; }
        public List<SelectListItem> SecondaryEmailIdGroups { get; set; }
        public string StringSessionStatus { get; set; }
        public int SessionStatus { get; set; }
        public string AppearedOnString { get; set; }
        public long TimeDuration { get; set; }
        public DateTime StartDateUTC { get; set; }
        public DateTime EndDateUTC { get; set; }
        public string StartDateUTCString { get; set; }
        public string EndDateUTCString { get; set; }

        public decimal? CandidateScore { get; set; }
        public int? WV { get; set; }
        public int? TV { get; set; }
        public decimal? TotalScore { get; set; }
        public decimal? Percentage { get; set; }

        public decimal? AssessmentCandidateScore { get; set; }
        public decimal? AssessmentTotalScore { get; set; }
        public decimal? AssessmentPercentage { get; set; }
        public MasterReportPerformanceCategory AssessmentPerformanceCategories { get; set; }
        public MasterReportPerformanceCategory PerformanceCategories { get; set; }
        public PerformanceCategory PCategories { get; set; }
        public string FullName { get; set; }

        //=== Added by Viveka on 19/05/22 for LCI-Candidate's PDF Report in Mail===
        public int AttachPDF { get; set; }
        public long TestInvitationId { get; set; }

        public long? CandidateStatusId { get; set; }//added by dewanshu for saving candidate status

        //=== Added by Viveka on 11/07/2022 for LCI Dyte
        public string RoomId { get; set; }
        public string MeetingId { get; set; }
        public string TestName { get; set; }

        //=== Added by Divya on 31/10/2023 for Bulk interview mode
        public int InterviewMode { get; set; }
        public string InterviewDescription { get; set; }

        string GenerateInterviewCode = "";
        string GenerateMailCode = "";

        //Added by Viveka on 18/04/2022 for Calender Link
        private string outlookCalenderLink = "https://outlook.office.com/calendar/0/deeplink/compose?";

        private string googleCalenderLink = "https://calendar.google.com/calendar/render?action=TEMPLATE";

        public long TimeZoneId { get; set; }//added by dewanshu for getting time zone
        public string OrganizerEmailId { get; set; }//added by dewanshu for add/remove from calender

        public string TimeZoneDisplayName { get; set; }//added by dewanshu for time zone details

        public int IsInterviewerDetailInCalender { get; set; }//added by dewanshu to know whether interviewer details should be included in add/remove from calender or not

        public long TestId { get; set; }
        public int? Interviewtype { get; set; }
        public string CandidateLink { get; set; }
        public string HostLink { get; set; }

        //== Added by Viveka on 15/02/23 for Open Invite
        public long RemoteInterviewParentId { get; set; }
        public string ParentTopic { get; set; }
        public long ParentTestId { get; set; }
        public int ParentInterviewType { get; set; }
        public int ParentIsEditable { get; set; }
        public int ParentStatus { get; set; }

        //===Added by Viveka on 14/03/2023 for Bulk Interview
        public string ScoreParameterData { get; set; }
        public string DyteMeetingId { get; set; }
        public string DyteRoomId { get; set; }
        public DateTime? InterviewEndDateTime { get; set; }
        public MicrositeCandidateStatus CandidateStatus { get; set; }
        public List<TimeSlotDetails> TimeSlots { get; set; }
        public bool IsBulkInvite { get; set; }

        public int? RemoteInterviewIdVerification { get; set; }
        public int? ShowWindowViolationPopup { get; set; }

        public string TestStatus { get; set; }

        string CandidateLciUrl = System.Configuration.ConfigurationManager.AppSettings["CandidateLciUrl"].ToString();
        string HostLciUrl = System.Configuration.ConfigurationManager.AppSettings["HostLciUrl"].ToString();

        /// <summary>
        /// Used in TalentFlow for restricting schedule interview functionality for next workflow stages.
        /// </summary>
        public int chkflg { get; set; }

        public MochaLiveModel()
        {
            SecondaryEmailID = new List<string>();
            HostEmailIDList = new List<string>();
            TimeDuration = 0;
        }
        public MochaLiveWrapperModel IM_GetAllMyInterviews(int PageSize, int Offset, string CandidateSearch, int InterviewStatus, int Duration, string StartDate, string EndDate, string PerformanceCategory, long CandidateStatus, long RemoteInterviewParentId)
        {
            int totalRecords = 0;
            MochaLiveWrapperModel Model = new MochaLiveWrapperModel();
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            MochaLiveModel model = new MochaLiveModel();
            model.TimeDuration = Duration;
            model.StartDateUTCString = StartDate;
            model.EndDateUTCString = EndDate;
            DateTimeProcessing(model);
            List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
            performancelist = model.MasterPerformanceCategoryList();
            int? minpercentage, maxpercentge;
            if (PerformanceCategory != "Select Performance Category")
            {
                minpercentage = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MinPercentage;
                maxpercentge = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MaxPercentage;
            }
            else
            {
                minpercentage = 0;
                maxpercentge = 100;
            }

            int isOnlyInterviewLeft = 0;
            string interviewStatusString = "";
            if (InterviewStatus == -1)
                interviewStatusString = "-1";
            else if (InterviewStatus == 1)
                interviewStatusString = "1,7";
            else if (InterviewStatus == 8)
                interviewStatusString = "3,8";
            else if (InterviewStatus == 9)////For interview left
            {
                InterviewStatus = 8;
                interviewStatusString = "3,8";
                isOnlyInterviewLeft = 1;
            }
            else interviewStatusString = InterviewStatus.ToString();

            DataTable MyInterviewsDataTable = MochaLiveDCL.IM_GetLiveCodingInterviewDetail(UserSession.UserId, UserSession.CustomerId, UserSession.LoginEmailId, PageSize, Offset, CandidateSearch, InterviewStatus, interviewStatusString, model.StartDateUTC, model.EndDateUTC, PerformanceCategory, minpercentage, maxpercentge, CandidateStatus, RemoteInterviewParentId, isOnlyInterviewLeft, out totalRecords);
            List<MochaLiveModel> MyInterviewsList = new List<MochaLiveModel>();
            if (MyInterviewsDataTable.Rows.Count > 0)
            {

                MyInterviewsList = (from code in MyInterviewsDataTable.AsEnumerable()
                                    select new MochaLiveModel()
                                    {
                                        RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                        TimeZoneId = Convert.ToInt64(code.Field<long>("TimeZoneId")),
                                        Duration = Convert.ToInt16(code.Field<int>("Duration")),
                                        CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn")))) ?? "",
                                        Topic = code.Field<string>("InterviewName").ToString(),
                                        HostEmailID = code.Field<string>("HostOrGuestEmailAddress").ToString(),
                                        StringSessionStatus = (Convert.ToInt16(code.Field<int>("SessionStatus")) == 0 ? "Scheduled"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 1 ? "In progress"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 7 ? "In progress"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 3 ? "Completed"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 8 ? code.Field<DateTime?>("CompletedOn") == null ? "Interview Left" : "Completed"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 4 ? "Cancelled"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 5 ? "No Show"
                                                    : Convert.ToInt16(code.Field<int>("SessionStatus")) == 6 ? "No Show(Rescheduled)"
                                                    : "-"),
                                        AppearedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("CompletedOn")))) ?? "",
                                        StartDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("StartDateTime")))) ?? "",
                                        CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                        CandidateStatusId = Convert.ToInt64(code.Field<long>("CandidateStatusId")),
                                        TotalScore = Convert.ToDecimal(code.Field<decimal>("TotalScore")),
                                        CandidateScore = Convert.ToDecimal(code.Field<decimal>("CandidateScore")),
                                        WV = Convert.ToInt16(code.Field<int>("WV")),
                                        TV = Convert.ToInt16(code.Field<int>("TV")),
                                        //InterviewCode = code.Field<string>("InterviewCode").ToString(),
                                        Percentage = 0,
                                        AssessmentTotalScore = Convert.ToDecimal(code.Field<decimal>("AssessmentTotalScore")),
                                        AssessmentCandidateScore = Convert.ToDecimal(code.Field<decimal>("AssessmentActualScore")),
                                        AssessmentPercentage = 0,
                                        FullName = (code.Field<string>("FullName") == null ? "" : code.Field<string>("FullName").ToString()),
                                        CandidateLink = (code.Field<string>("CandidateCode") == null ? "" : code.Field<string>("CandidateCode").ToString()),
                                        HostLink = code.Field<string>("InterviewCode").ToString(),
                                        TestStatus = code.Field<string>("TestStatus") == null ? "" : code.Field<string>("TestStatus").ToString(),
                                        TestId = Convert.ToInt64(code.Field<long?>("TestId")),
                                        chkflg = Convert.ToInt16(code.Field<int>("chkflg"))
                                    }).ToList();

            }
            foreach (var percentage in MyInterviewsList)
            {
                if (percentage.CandidateScore > 0)
                {
                    percentage.Percentage = Math.Round((decimal)((percentage.CandidateScore * 100) / (percentage.TotalScore)), 0, MidpointRounding.AwayFromZero);

                }
                else
                {
                    percentage.Percentage = 0;
                }

                if (percentage.AssessmentCandidateScore > 0)
                {
                    percentage.AssessmentPercentage = Math.Round((decimal)((percentage.AssessmentCandidateScore * 100) / (percentage.AssessmentTotalScore)), 0, MidpointRounding.AwayFromZero);

                }
                else
                {
                    percentage.AssessmentPercentage = 0;
                }
                percentage.PerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.Percentage > 100 ? 100 : percentage.Percentage) && x.MaxPercentage >= (percentage.Percentage > 100 ? 100 : percentage.Percentage));

                percentage.AssessmentPerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage) && x.MaxPercentage >= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage));

            }

            Model.MochaLiveModel = MyInterviewsList;
            Model.recordsTotal = totalRecords;
            return Model;
        }

        public MochaLiveWrapperModel IM_GetAllUsersInterviews(int PageSize, int Offset, string CandidateSearch, int InterviewStatus, int Duration, string StartDate, string EndDate, string PerformanceCategory, long CandidateStatus, string interviewdatastr)
        {
            int totalRecords = 0;
            MochaLiveWrapperModel Model = new MochaLiveWrapperModel();
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            MochaLiveModel model = new MochaLiveModel();
            model.TimeDuration = Duration;
            model.StartDateUTCString = StartDate;
            model.EndDateUTCString = EndDate;
            DateTimeProcessing(model);
            List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
            performancelist = model.MasterPerformanceCategoryList();
            int? minpercentage, maxpercentge;
            if (PerformanceCategory != "Select Performance Category")
            {
                minpercentage = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MinPercentage;
                maxpercentge = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MaxPercentage;
            }
            else
            {
                minpercentage = 0;
                maxpercentge = 100;
            }
            DataTable MyInterviewsDataTable = MochaLiveDCL.IM_GetAllUserLiveCodingInterviewDetails(UserSession.CustomerId, PageSize, Offset, CandidateSearch, InterviewStatus, model.StartDateUTC, model.EndDateUTC, PerformanceCategory, minpercentage, maxpercentge, CandidateStatus, out totalRecords);
            List<MochaLiveModel> MyInterviewsList = new List<MochaLiveModel>();
            if (MyInterviewsDataTable.Rows.Count > 0)
            {

                MyInterviewsList = (from code in MyInterviewsDataTable.AsEnumerable()
                                    select new MochaLiveModel()
                                    {
                                        RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                        TimeZoneId = Convert.ToInt64(code.Field<long>("TimeZoneId")),
                                        Duration = Convert.ToInt16(code.Field<int>("Duration")),
                                        CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn")))) ?? "",
                                        Topic = code.Field<string>("InterviewName").ToString(),
                                        HostEmailID = code.Field<string>("HostOrGuestEmailAddress").ToString(),
                                        StringSessionStatus = (Convert.ToInt16(code.Field<int>("SessionStatus")) == 0 ? "Scheduled"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 1 ? "In progress"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 7 ? "In progress"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 3 ? "Completed"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 8 ? "Completed"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 4 ? "Cancelled"
                                        : "-"),
                                        AppearedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("CompletedOn")))) ?? "",
                                        StartDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("StartDateTime")))) ?? "",
                                        CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                        CandidateStatusId = Convert.ToInt64(code.Field<long>("CandidateStatusId")),
                                        TotalScore = Convert.ToDecimal(code.Field<decimal>("TotalScore")),
                                        CandidateScore = Convert.ToDecimal(code.Field<decimal>("CandidateScore")),
                                        InterviewCode = code.Field<string>("InterviewCode").ToString(),
                                        Percentage = 0,
                                        AssessmentTotalScore = Convert.ToDecimal(code.Field<decimal>("AssessmentTotalScore")),
                                        AssessmentCandidateScore = Convert.ToDecimal(code.Field<decimal>("AssessmentActualScore")),
                                        AssessmentPercentage = 0,
                                        FullName = (code.Field<string>("FullName") == null ? "" : code.Field<string>("FullName").ToString()),
                                    }).ToList<MochaLiveModel>();

            }
            foreach (var percentage in MyInterviewsList)
            {
                if (percentage.CandidateScore > 0)
                {
                    percentage.Percentage = Math.Round((decimal)((percentage.CandidateScore * 100) / (percentage.TotalScore)), 0, MidpointRounding.AwayFromZero);
                }
                else
                {
                    percentage.Percentage = 0;
                }
                percentage.PerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.Percentage > 100 ? 100 : percentage.Percentage) && x.MaxPercentage >= (percentage.Percentage > 100 ? 100 : percentage.Percentage));

                if (percentage.AssessmentCandidateScore > 0)
                {
                    percentage.AssessmentPercentage = Math.Round((decimal)((percentage.AssessmentCandidateScore * 100) / (percentage.AssessmentTotalScore)), 0, MidpointRounding.AwayFromZero);

                }
                else
                {
                    percentage.AssessmentPercentage = 0;
                }
                percentage.AssessmentPerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage) && x.MaxPercentage >= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage));

            }

            List<MochaLiveModel> MyInterviews = new List<MochaLiveModel>();
            var distinctRemoteInterId = MyInterviewsList.Select(x => x.RemoteInterviewId).Distinct().ToList();
            var hostemailids_remoteintid = "";
            foreach (var disremintid in distinctRemoteInterId)
            {
                hostemailids_remoteintid = "";
                var hostemailidsarr_remoteinterid = MyInterviewsList.Where(x => x.RemoteInterviewId == disremintid).Select(c => c.HostEmailID).ToList();
                foreach (var hostemailid in hostemailidsarr_remoteinterid)
                {
                    hostemailids_remoteintid = hostemailids_remoteintid + hostemailid + ",";
                }

                var schintrecord_per_remintid = MyInterviewsList.FirstOrDefault(x => x.RemoteInterviewId == disremintid);
                schintrecord_per_remintid.HostEmailID = hostemailids_remoteintid;
                MyInterviews.Add(schintrecord_per_remintid);
            }
            Model.MochaLiveModel = MyInterviews;
            Model.recordsTotal = totalRecords;
            return Model;
        }

        public MochaLiveWrapperModel IM_GetAllScheduledInterviewM(int PageSize, int Offset, string Search, int Status, int Duration, string StartDate, string EndDate)
        {

            var usid = UserSession.UserId;
            var cid = UserSession.CustomerId;
            int totalRecords = 0;
            MochaLiveWrapperModel Model = new MochaLiveWrapperModel();
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            MochaLiveModel model = new MochaLiveModel();
            model.TimeDuration = Duration;
            model.StartDateUTCString = StartDate;
            model.EndDateUTCString = EndDate;
            DateTimeProcessing(model);
            DataTable AllScheduleInterviewDataTable = MochaLiveDCL.IM_GetAllScheduledInterview(PageSize, Offset, Search, UserSession.UserId, Status, model.StartDateUTC, model.EndDateUTC, out totalRecords);
            List<MochaLiveModel> ScheduleInterviewList = new List<MochaLiveModel>();
            if (AllScheduleInterviewDataTable.Rows.Count > 0)
            {

                ScheduleInterviewList = (from code in AllScheduleInterviewDataTable.AsEnumerable()
                                         select new MochaLiveModel()
                                         {
                                             CreatedOn = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn"))),
                                             TimeZoneId = Convert.ToInt64(code.Field<long>("TimeZoneId")),
                                             Duration = Convert.ToInt16(code.Field<int>("Duration")),
                                             //CreatedOnString = IMTimeZone.ConvertToIMFormat(Convert.ToDateTime(code.Field<DateTime>("CreatedOn"))) ?? "",
                                             CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn")))) ?? "",
                                             // CreatedOnString = Convert.ToDateTime(code.Field<DateTime>("CreatedOn")),
                                             Topic = code.Field<string>("InterviewName").ToString(),
                                             CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                             HostEmailID = code.Field<string>("HostEmailAddress").ToString(),
                                             InterviewStartDateTime = Convert.ToDateTime(code.Field<DateTime>("StartDateTime")),
                                             //StartDateTimeString = IMTimeZone.ConvertToIMFormat(Convert.ToDateTime(code.Field<DateTime>("StartDateTime"))) ?? "",
                                             StartDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("StartDateTime")))) ?? "",
                                             InterviewCode = code.Field<string>("InterviewCode").ToString(),
                                             RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                             SessionStatus = Convert.ToInt16(code.Field<int>("SessionStatus")),
                                             StringSessionStatus = (Convert.ToInt16(code.Field<int>("SessionStatus")) == 0 ? "Scheduled"
                                             : Convert.ToInt16(code.Field<int>("SessionStatus")) == 1 ? "In progress"
                                             : Convert.ToInt16(code.Field<int>("SessionStatus")) == 3 ? "Completed"
                                             : Convert.ToInt16(code.Field<int>("SessionStatus")) == 8 ? "Completed"
                                             : Convert.ToInt16(code.Field<int>("SessionStatus")) == 4 ? "Cancelled"
                                             : "-"),
                                         }).ToList<MochaLiveModel>();

            }

            List<MochaLiveModel> ScheduledInterviews = new List<MochaLiveModel>();
            var distinctRemoteInterId = ScheduleInterviewList.Select(x => x.RemoteInterviewId).Distinct().ToList();
            var hostemailids_remoteintid = "";
            foreach (var disremintid in distinctRemoteInterId)
            {
                hostemailids_remoteintid = "";
                var hostemailidsarr_remoteinterid = ScheduleInterviewList.Where(x => x.RemoteInterviewId == disremintid).Select(c => c.HostEmailID).ToList();
                foreach (var hostemailid in hostemailidsarr_remoteinterid)
                {
                    hostemailids_remoteintid = hostemailids_remoteintid + hostemailid + ",";
                }

                var schintrecord_per_remintid = ScheduleInterviewList.FirstOrDefault(x => x.RemoteInterviewId == disremintid);
                schintrecord_per_remintid.HostEmailID = hostemailids_remoteintid;
                ScheduledInterviews.Add(schintrecord_per_remintid);
            }
            Model.MochaLiveModel = ScheduledInterviews;
            //Model.MochaLiveModel = ScheduleInterviewList;
            Model.recordsTotal = totalRecords;
            return Model;
        }

        public InterviewResultWrapperModel IM_GetAllInterviewResultM(int PageSize, int Offset, string Search, int Duration, string StartDate, string EndDate, string Category, long CandidateStatus)
        {
            int totalRecords = 0;
            InterviewResultWrapperModel Model = new InterviewResultWrapperModel();
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            MochaLiveModel model = new MochaLiveModel();
            model.TimeDuration = Duration;
            model.StartDateUTCString = StartDate;
            model.EndDateUTCString = EndDate;
            DateTimeProcessing(model);
            List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
            performancelist = model.MasterPerformanceCategoryList();
            int? minpercentage, maxpercentge;
            if (Category != "Select Performance Category")
            {
                minpercentage = performancelist.FirstOrDefault(c => c.PerformanceCategory == Category).MinPercentage;
                maxpercentge = performancelist.FirstOrDefault(c => c.PerformanceCategory == Category).MaxPercentage;
            }
            else
            {
                minpercentage = 0;
                maxpercentge = 100;
            }
            DataTable AllInterviewResultDataTable = MochaLiveDCL.IM_GetAllInterviewResult(PageSize, Offset, Search, UserSession.UserId, model.StartDateUTC, model.EndDateUTC, CandidateStatus, out totalRecords, minpercentage, maxpercentge);
            List<MochaLiveModel> InterviewResultList = new List<MochaLiveModel>();

            if (AllInterviewResultDataTable.Rows.Count > 0)
            {

                InterviewResultList = (from code in AllInterviewResultDataTable.AsEnumerable()
                                       select new MochaLiveModel()
                                       {
                                           RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                           AppearedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CompletedOn")))),
                                           Topic = code.Field<string>("InterviewName").ToString(),
                                           CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                           HostEmailID = code.Field<string>("HostEmailAddress").ToString(),
                                           Duration = Convert.ToInt16(code.Field<int>("SessionDuration").ToString()),
                                           SessionStatus = Convert.ToInt16(code.Field<int>("SessionStatus")),
                                           TotalScore = Convert.ToDecimal(code.Field<decimal>("TotalScore")),
                                           CandidateScore = Convert.ToDecimal(code.Field<decimal>("CandidateScore")),
                                           Percentage = 0,
                                           CandidateStatusId = Convert.ToInt64(code.Field<long>("CandidateStatusId")),
                                       }).ToList<MochaLiveModel>();

            }
            foreach (var percentage in InterviewResultList)
            {
                if (percentage.CandidateScore > 0)
                {
                    percentage.Percentage = Math.Round((decimal)((percentage.CandidateScore * 100) / (percentage.TotalScore)), 0, MidpointRounding.AwayFromZero);
                }
                else
                {
                    percentage.Percentage = 0;
                }
                percentage.PerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.Percentage > 100 ? 100 : percentage.Percentage) && x.MaxPercentage >= (percentage.Percentage > 100 ? 100 : percentage.Percentage));

            }
            //change done for perfoemance category issue
            //if (Category != "Select Performance Category")
            //{
            //    InterviewResultList = InterviewResultList.Where(x => x.PerformanceCategories.PerformanceCategory == Category).ToList();
            //}
            //change done for perfoemance category issue
            List<MochaLiveModel> InterviewsResult = new List<MochaLiveModel>();
            var distinctRemoteInterId = InterviewResultList.Select(x => x.RemoteInterviewId).Distinct().ToList();
            var hostemailids_remoteintid = "";
            foreach (var disremintid in distinctRemoteInterId)
            {
                hostemailids_remoteintid = "";
                var hostemailidsarr_remoteinterid = InterviewResultList.Where(x => x.RemoteInterviewId == disremintid).Select(c => c.HostEmailID).ToList();
                foreach (var hostemailid in hostemailidsarr_remoteinterid)
                {
                    hostemailids_remoteintid = hostemailids_remoteintid + hostemailid + ",";
                }

                var schintrecord_per_remintid = InterviewResultList.FirstOrDefault(x => x.RemoteInterviewId == disremintid);
                schintrecord_per_remintid.HostEmailID = hostemailids_remoteintid;
                InterviewsResult.Add(schintrecord_per_remintid);
            }
            Model.InterveiwResultModel = InterviewsResult;
            Model.recordsTotal = totalRecords;
            return Model;
        }
        public int IM_SaveScheduleInterviewM(MochaLiveModel MochaLiveM)
        {
            var hostemailidsarr = MochaLiveM.HostEmailID.Split(',');
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var TimeZoneDetails = db.TimeZoneMasters.FirstOrDefault(x => x.TimeZoneName == MochaLiveM.TimeZone);
                MochaLiveM.TimeZoneId = TimeZoneDetails.TimeZoneId ?? 0;
                MochaLiveM.TimeZoneDisplayName = TimeZoneDetails.DisplayName;
            }

            // check if interview status is no show or not
            bool IsInterviewStatusNoShow = false;
            if (MochaLiveM.RemoteInterviewId > 0)
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var interviewSessionsNoShow = db.RemoteInterviewSessions
                        .FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.SessionStatus == 5);
                    if (interviewSessionsNoShow != null)
                    {
                        IsInterviewStatusNoShow = true;
                        interviewSessionsNoShow.SessionStatus = 6;
                        db.SaveChanges();
                    }
                }
            }

            // update Schedule Interview
            if (MochaLiveM.RemoteInterviewId > 0 && !IsInterviewStatusNoShow)
            {
                UpdateRemoteInterviewTables(MochaLiveM);
            }
            //Add Schedule Interview
            else
            {
                DyteApiCall apiCall = new DyteApiCall();
                var result = apiCall.GetDyteApiDetails(MochaLiveM.Topic);
                MochaLiveM.DyteMeetingId = result.data.meeting.id;
                MochaLiveM.DyteRoomId = result.data.meeting.roomName;

                InsertInRemoteInterviewTables(MochaLiveM);
            }

            if (MochaLiveM.SecondaryEmailID.Count > 0)
            {
                MochaLiveM.SecondaryEmail = string.Join(",", MochaLiveM.SecondaryEmailID);
                MochaLiveM.StringSecondaryEmaillist = string.Join(",", MochaLiveM.SecondaryEmailID);
            }
            //Mail send to HostEmail and secondary emailid
            MochaLiveM.SecondaryEmailID.Add(MochaLiveM.HostEmailID);
            MochaLiveM.OrganizerEmailId = UserSession.LoginEmailId;
            MochaLiveM.IsBulkInvite = false;

            List<long> RILcustomerIds = new List<long>() { 255130, 176639, 257643 };
            if (RILcustomerIds.IndexOf(UserSession.CustomerId) == -1)
            {
                SendHostMail(MochaLiveM);
            }
            SendCandidateMail(MochaLiveM);
            LCIEvents.Scheduled(MochaLiveM.RemoteInterviewId, ApplState.AppEventEnvironment);

            return 1;
        }

        public int IM_CancelScheduledInterviewM(MochaLiveModel CancelInterviewDataM)
        {
            string TimeZone, TimeZoneDisplayName, OrganizerEmailId;
            int IsInterviewerDetailInCalender;
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            DataTable detailsOfCancelledInterview = MochaLiveDCL.IM_UpdateAndGetDetailsOfCancelledInterview(UserSession.UserId, UserSession.CustomerId, CancelInterviewDataM.RemoteInterviewId, 3, CancelInterviewDataM.TimeZoneId, out TimeZone, out TimeZoneDisplayName, out OrganizerEmailId, out IsInterviewerDetailInCalender);
            CancelInterviewDataM.TimeZone = TimeZone;
            CancelInterviewDataM.TimeZoneDisplayName = TimeZoneDisplayName;
            CancelInterviewDataM.OrganizerEmailId = OrganizerEmailId;
            CancelInterviewDataM.IsInterviewerDetailInCalender = IsInterviewerDetailInCalender;
            if (detailsOfCancelledInterview.Rows.Count > 0)
            {
                CancelInterviewDataM.SecondaryEmailID = (from record in detailsOfCancelledInterview.AsEnumerable()
                                                         select record.Field<string>("EmailAddress").ToString()).ToList();
            }
            SendCancelInterviewMailToAllParticipant(CancelInterviewDataM);
            LCIEvents.Cancelled(CancelInterviewDataM.RemoteInterviewId, ApplState.AppEventEnvironment);
            return 1;
        }
        public MochaLiveModel IM_EditScheduledAnInterveiwM(long RemoteInterviewId)
        {
            MochaLiveModel model = new MochaLiveModel();
            List<MochaLiveModel> EditScheduleInterview = new List<MochaLiveModel>();
            List<MochaLiveModel> newlist = new List<MochaLiveModel>();

            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                if (RemoteInterviewId > 0)
                {
                    EditScheduleInterview = (from rm in db.RemoteInterviewMasters
                                             join rp in db.RemoteInterviewParticipants on rm.RemoteInterviewId equals rp.RemoteInterviewId
                                             join tm in db.TimeZoneMasters on rm.TimeZoneId equals tm.TimeZoneId
                                             where rm.RemoteInterviewId == RemoteInterviewId && rp.Status == 1
                                             select new MochaLiveModel()
                                             {
                                                 Topic = rm.InterviewName,
                                                 Description = rm.Description,
                                                 InterviewStartDateTime = rm.StartDateTime,
                                                 Duration = rm.Duration,
                                                 Interviewtype = rm.RemoteInterviewTypeId,
                                                 TimeZone = tm.TimeZoneName,
                                                 InterviewCode = rm.InterviewCode,
                                                 RemoteInterviewId = rm.RemoteInterviewId,
                                                 ParticipantRoleId = rp.ParticipantRoleId,
                                                 CandidateEmailID = rp.EmailAddress,
                                                 HostEmailID = rp.EmailAddress,
                                                 RemoteInterviewParentId = (long)rm.RemoteInterviewParentId
                                             }).ToList();


                    newlist.Add(EditScheduleInterview.FirstOrDefault(x => x.RemoteInterviewId == RemoteInterviewId));
                    var SecondaryEmaillist = EditScheduleInterview.Where(x => x.RemoteInterviewId == RemoteInterviewId && x.ParticipantRoleId == 3).ToList();
                    model.SecondaryEmailID = new List<string>();
                    foreach (var email in SecondaryEmaillist.Select(x => x.CandidateEmailID))
                    {
                        model.SecondaryEmailID.Add(email);
                    }
                    SecondaryEmail = string.Join(",", model.SecondaryEmailID);
                    //newlist[0].SecondaryEmailID = SecondaryEmailID;
                    //var HostEmail = EditScheduleInterview.FirstOrDefault(x => x.RemoteInterviewId == RemoteInterviewId && x.ParticipantRoleId == 1);
                    var HostEmailids = EditScheduleInterview.Where(x => x.RemoteInterviewId == RemoteInterviewId && x.ParticipantRoleId == 1).ToList();
                    model.HostEmailID = "";
                    int i = 0;
                    foreach (var hostemail in HostEmailids)
                    {
                        if (HostEmailids.Count == 1 && i == 0)
                        {
                            model.HostEmailID = model.HostEmailID + hostemail.HostEmailID;
                        }
                        else if (HostEmailids.Count > 1 && i == 0)
                        {
                            model.HostEmailID = model.HostEmailID + hostemail.HostEmailID + ",";
                        }
                        else if (HostEmailids.Count - 1 == i)
                        {
                            model.HostEmailID = model.HostEmailID + hostemail.HostEmailID;
                        }
                        else
                        {
                            model.HostEmailID = model.HostEmailID + hostemail.HostEmailID + ",";
                        }

                        i++;
                    }
                    //model.HostEmailID = HostEmail.CandidateEmailID;
                    var candidateEmail = EditScheduleInterview.FirstOrDefault(x => x.RemoteInterviewId == RemoteInterviewId && x.ParticipantRoleId == 2);
                    if (candidateEmail != null)
                    {
                        model.CandidateEmailID = candidateEmail.CandidateEmailID;
                    }
                    model.Topic = newlist[0].Topic;
                    model.Interviewtype = newlist[0].Interviewtype;
                    model.Description = newlist[0].Description;
                    //model.StringStartDateTime = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, (Convert.ToDateTime(newlist[0].InterviewStartDateTime))).ToString("dd-MMM-yyyy HH:mm:ss").ToString();
                    model.StringStartDateTime = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(newlist[0].InterviewStartDateTime)));


                    model.Duration = newlist[0].Duration;
                    if (model.Duration > 60)
                    {
                        model.MinDuration = (model.Duration / 60);
                        model.SecDuration = (model.Duration % 60);
                    }
                    else
                    {
                        model.MinDuration = 0;
                        model.SecDuration = model.Duration;
                    }
                    model.TimeZone = newlist[0].TimeZone;
                    model.InterviewCode = newlist[0].InterviewCode;
                    model.RemoteInterviewId = newlist[0].RemoteInterviewId;



                    model.SelectedTestdropdown = (from rm in db.RemoteInterviewMasters
                                                  join ct in
                                                  db.CustTests on rm.UserId equals ct.UserID
                                                  where (ct.UserID == UserSession.UserId && ct.TestTypeId == 8
                                                  && rm.RemoteInterviewId == RemoteInterviewId)
                                                  select rm.TestId
                                               ).FirstOrDefault();



                    model.Alltestdopdown = db.CustTests.Where(x => x.UserID == UserSession.UserId
                    && x.TestTypeId == 8 && x.TestMode == 1).OrderByDescending(x => x.CreatedOn).Select(x =>

                                           new SelectListItem
                                           {
                                               Value = x.TestId.ToString(),
                                               Text = x.TestName
                                           }).ToList<SelectListItem>();

                }

                model.SecondaryEmailIdGroups = db.UserMasters.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).Select(x =>
                  new SelectListItem
                  {
                      Value = x.UserId.ToString(),
                      Text = x.Email
                  }).ToList<SelectListItem>();
                return model;
            }

        }

        #region Host EmailID

        public List<HostEmailList> IM_GetHostEmail()
        {
            List<HostEmailList> listHostEmail = new List<HostEmailList>();

            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                listHostEmail = (from RP in db.RemoteInterviewParticipants
                                 join RM in db.RemoteInterviewMasters on RP.RemoteInterviewId equals RM.RemoteInterviewId
                                 where RM.UserId == UserSession.UserId && RP.ParticipantRoleId == 1
                                 select new HostEmailList()
                                 {
                                     RemoteInterviewParticipantId = RP.RemoteInterviewParticipantId,
                                     EmailAddress = RP.EmailAddress
                                 }).ToList();
            }
            return listHostEmail;
        }
        #endregion

        public MochaLiveModel DateTimeProcessing(MochaLiveModel MochaLiveDurationM)
        {
            DateTime StartDate;
            DateTime EndDate;
            if (MochaLiveDurationM.TimeDuration == 7)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddDays(-6);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else if (MochaLiveDurationM.TimeDuration == 30)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddDays(-29);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else if (MochaLiveDurationM.TimeDuration == 90)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddMonths(-3);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else
            {
                if (String.IsNullOrEmpty(MochaLiveDurationM.StartDateUTCString))
                    StartDate = DateTime.UtcNow.AddYears(-8);
                else
                {
                    DateTime t = Convert.ToDateTime(MochaLiveDurationM.StartDateUTCString).Date;
                    DateTime td = new DateTime(t.Year, t.Month, t.Day, 0, 0, 0);
                    StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, td);
                }
                if (String.IsNullOrEmpty(MochaLiveDurationM.EndDateUTCString))
                {

                    DateTime tempDate = DateTime.UtcNow;
                    tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                    EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59).AddDays(1);
                    EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                }
                else
                {
                    DateTime d = Convert.ToDateTime(MochaLiveDurationM.EndDateUTCString).Date;
                    DateTime tempDate = new DateTime(d.Year, d.Month, d.Day, 23, 59, 59);
                    EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, tempDate);
                }
            }

            MochaLiveDurationM.StartDateUTC = StartDate;
            MochaLiveDurationM.EndDateUTC = EndDate;

            return MochaLiveDurationM;
        }

        public string TimeZoneOffset()
        {
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var timeZoneOffset = db.TimeZoneMasters.Where(x => x.TimeZoneName == UserSession.TimeZone).Select(x => x.TimeDiff).FirstOrDefault();

                timeZoneOffset = timeZoneOffset.Substring(4, 6);

                return timeZoneOffset;
            }
            return null;
        }

        public List<MasterReportPerformanceCategory> MasterPerformanceCategoryList()
        {
            List<MasterReportPerformanceCategory> PerformanceCategories = new List<MasterReportPerformanceCategory>();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                PerformanceCategories = db.MasterReportPerformanceCategories.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).ToList();


                return PerformanceCategories;
            }
            return new List<MasterReportPerformanceCategory>();
        }

        private int SendHostMail(MochaLiveModel Host)
        {
            try
            {
                SecondaryEmail = string.Join(",", Host.SecondaryEmailID);
                List<string> result = SecondaryEmail.Split(',').ToList();

                if (Host.InterviewCode == " - " || Host.InterviewCode == null)
                {
                    GenerateMailCode = GenerateInterviewCode;
                }
                else
                {
                    GenerateMailCode = Host.InterviewCode;
                }
                if (result.Count > 0)
                {
                    List<long> rilCustomerIdList = new List<long> { 257643, 255231, 255130 };
                    DateTime dtStart = Host.InterviewStartDateTime ?? DateTime.Now;
                    DateTime dtEnd = dtStart.AddMinutes(Convert.ToDouble(Host.Duration));

                    string invitedText = "";
                    string interviewDetailText = "";
                    string emailSubject = "";
                    StringBuilder interviewRoaster = new StringBuilder();

                    if (Host.IsBulkInvite)
                    {
                        // RIL Customer specific email template logic
                        if (rilCustomerIdList.Contains(UserSession.CustomerId))
                        {
                            emailSubject = "Reliance Industries Limited || GET 2024 Interview Process";
                            invitedText += "<tr><td><br>Thank you for lending your support towards GET 2024 hiring.</td></tr>";
                            invitedText += "<tr><td>You have been invited to conduct interviews for GET 2024 selection process. " +
                                "Please note the below for conducting the interviews smoothly:</td></tr>";
                            interviewRoaster.Append("<tr><td><br>You can access the candidate’s details through the links below:</td></tr>");
                            interviewRoaster.Append("<tr><td><br>1. Candidate Application Details: Link for candidate application details and Candidate’s CV</td></tr>");
                            interviewRoaster.Append("<tr><td>2. Online assessment score: Link for the online assessment score</td></tr>");
                            interviewRoaster.Append("<tr><td><br>There will be other interviewers joining the session, however you should fill in your feedback mandatorily post completion of the interview in the rating sheet provided.</td></tr>");
                        }
                        else
                        {
                            emailSubject = "Interview Schedule - " + Host.Topic + "";
                            invitedText = "<tr><td><br>You have been invited to conduct interviews as per the roster below.</td></tr>";
                        }
                        interviewDetailText = "<br>Interview Details";

                        interviewRoaster.Append("<tr><td><br>The interview roster is as below.:");
                        interviewRoaster.Append("<table cellspacing=\"0\" cellpadding=\"0\" style=\"width:550px;border-collapse:collapse;margin-bottom: 2rem; font-size: 16px;font-family:'GothamSSm-Book', Helvetica, Arial, Sans-Serif;\">");
                        interviewRoaster.Append("<thead><tr style=\"height: 17px;padding:0 5.4px;border:1px solid black;text-align: left\">");
                        interviewRoaster.Append("<th style=\"width:60px;\">Sr. No.</th>");
                        interviewRoaster.Append("<th style=\"width:90px;\">Start Time</th>");
                        interviewRoaster.Append("<th style=\"width:90px;\">End Time</th>");
                        interviewRoaster.Append("<th style=\"width:300px;\">Candidate Email</th>");
                        interviewRoaster.Append("<th style=\"width:300px;\">Candidate Profile</th>");
                        interviewRoaster.Append("<th style=\"width:300px;\">Assessment Report</th>");
                        interviewRoaster.Append("</tr></thead>");
                        interviewRoaster.Append("<tbody>");

                        var srNo = 1;
                        foreach (var item in Host.TimeSlots)
                        {
                            if (item.Break != 0)
                            {
                                interviewRoaster.Append("<tr style=\"height: 17px;padding:0 5.4px;border:1px solid black;color: red;\">");
                                interviewRoaster.Append("<td style=\"width:60px;\"></td>");
                                interviewRoaster.Append("<td style=\"width:90px;\">" + Host.TimeSlots[srNo - 2].TimeSlotTo + "</td>");
                                interviewRoaster.Append("<td style=\"width:90px;\">" + item.TimeSlotFrom + "</td>");
                                interviewRoaster.Append("<td style=\"width:300px;\">BREAK</td>");
                                interviewRoaster.Append("<td></td></tr>");
                            }

                            interviewRoaster.Append("<tr style=\"height: 17px;padding:0 5.4px;border:1px solid black;\">");
                            interviewRoaster.Append("<td style=\"width:60px;text-align: center;\">" + srNo + "</td>");
                            interviewRoaster.Append("<td style=\"width:90px;\">" + item.TimeSlotFrom + "</td>");
                            interviewRoaster.Append("<td style=\"width:90px;\">" + item.TimeSlotTo + "</td>");
                            interviewRoaster.Append("<td style=\"width:300px;\">" + item.CandidateEmail + "</td>");

                            string Url = System.Configuration.ConfigurationManager.AppSettings["appLink"].ToString();
                            string EncrypInterviewID = IMEncryptDecrypt.Encrypt(item.RemoteInterviewId.ToString());
                            string EncrypTestInvitationID = IMEncryptDecrypt.Encrypt(item.TestInvitationId.ToString());
                            var candidateProfilelink = Url + "/CandidateProfile?id=" + EncrypInterviewID;
                            var assessmentReportlink = Url + "/DownloadReportPDF/Index?testInvitationId=" + EncrypTestInvitationID;

                            interviewRoaster.Append("<td style=\"width:300px;\"><a href=\"" + candidateProfilelink + "\">Candidate Profile</a></td>");

                            interviewRoaster.Append("<td style=\"width:300px;\"><a href=\"" + assessmentReportlink + "\" target=\"_blank\">Assessment Report</a></td>");
                            interviewRoaster.Append("</tr>");

                            srNo++;
                            Host.TestInvitationId = item.TestInvitationId;
                        }
                        interviewRoaster.Append("</tbody></table>");


                        var startDate1 = Host.InterviewStartDateTime.ToString().Split(' ');
                        var startDate2 = startDate1[0] + " " + Host.TimeSlots[0].TimeSlotFrom;
                        Host.InterviewStartDateTime = Convert.ToDateTime(startDate2);

                        var endDate1 = Host.InterviewStartDateTime.ToString().Split(' ');
                        var endDate2 = endDate1[0] + " " + Host.TimeSlots[srNo - 2].TimeSlotTo;
                        Host.InterviewEndDateTime = Convert.ToDateTime(endDate2);
                    }
                    else
                    {
                        emailSubject = "You’ve been invited to interview " + Host.CandidateEmailID + " for " + Host.Topic + "";
                        invitedText = "<tr><td>" + UserSession.UserName + " has invited you to interview " + Host.CandidateEmailID + "</td></tr>";
                        interviewDetailText = "Live Interview details";
                    }



                    MailEnt oME = new MailEnt();
                    MailEngine oMEng = new MailEngine();
                    StringBuilder sb = new StringBuilder();
                    oME.EmailSubject = emailSubject;
                    oME.EmailFrom = UserSession.CompanyEmailId;

                    sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" style=\"background-color:#F8F8FA; overflow:auto;\" width=\"100%\">");
                    sb.Append("<tbody>");
                    sb.Append("<tr style=\"font-family:'GothamSSm-Book', Helvetica, Arial, Sans-Serif; line-height:30px;\">");
                    sb.Append("<td>");
                    sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" class=\"email-template-reuse-table-for-all\" style=\"margin:0 auto;\">");
                    sb.Append("<tbody><tr><td>");
                    sb.Append("<table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:16px; padding:25px; background-color:white; margin-top:10px; width:700px; padding-bottom:0px; color:#08165B\">");

                    sb.Append("<tbody>" +
                        "<td style=\"width:540px;height:76px;background:#F6F8FC;text-align: center;background-image: url('https://imdatastorage.blob.core.windows.net/customer/imocha/HeaderBackground.png'\"><div style=\"width:150px;height:60px;margin:0px auto;\"><img alt=\"company logo\" height=\"50\" src=\"" + ConfigurationManager.AppSettings["IMAzureStorageURL"] + "/imcompanylogo/" + UserSession.CompanyLogo + "\" style=\"max-width:150px;height:50px;width:100%;margin-top:5px;\" width=\"150\" /></div></td></tr></tbody>");
                    sb.Append("<tbody>");
                    sb.Append("<tr><td><br>Hi,</td></tr>");
                    sb.Append(invitedText);
                    if (!rilCustomerIdList.Contains(UserSession.CustomerId))
                    {
                        sb.Append("<tr><td>There might be other interviewers joining the session.</td></tr>");
                        sb.Append("<tr><td>" + Host.StringSecondaryEmaillist + "</td></tr>");
                    }
                    sb.Append("<tr><td><b> " + interviewDetailText + " </b></td></tr>");
                    sb.Append("<tr><td>Topic Name: " + Host.Topic + "</td></tr>");
                    sb.Append("<tr><td>Date and Time: " + Host.InterviewStartDateTime + " " + "(UTC+05:30) Chennai, Kolkata, Mumbai, New Delhi" + " </td></tr>");
                    sb.Append("<tr><td style=\"color:#ED6900\"><br>Interview Link: <a href=\"" + HostLciUrl + GenerateMailCode + "\"> " + HostLciUrl + GenerateMailCode + " </td></tr>");
                    sb.Append("<tr><td>Interview link ID: " + Host.RemoteInterviewId + "</td></tr>");

                    sb.Append(interviewRoaster);

                    sb.Append("</td></tr><tr>");
                    sb.Append("<td>Notes:<ul>");
                    sb.Append("<li>Please go through this <a style=\"color:#ED6900\" href='https://help.imocha.io/what-are-the-pre-requisites-for-conducting/joining-live-coding-interview' target=\"_blank\">help document</a> to ensure a stable environment for the interview prior to the actual session. </li>");
                    sb.Append("<li>Ensure that you access the link from a <b>laptop/desktop </b>with a functioning camera and mic.</li>");
                    sb.Append("<li>During the interview, if you get disconnected due to network or other issues, use the same link to re-join.</li>");
                    sb.Append("</ul></td>");
                    sb.Append("</tr>");


                    //---Added by Viveka on 18/04/2022 for Calender Link

                    StringBuilder calenderbody = new StringBuilder();

                    calenderbody.Append("Hi,");
                    calenderbody.Append("</br>" + UserSession.UserName + " has invited you to the interview.");
                    calenderbody.Append("</br></br>Details:");
                    calenderbody.Append("</br>Topic: " + Host.Topic);
                    calenderbody.Append("</br>When: " + Host.InterviewStartDateTime);
                    calenderbody.Append("</br>Link: <a style=\"color:#ED6900\" href=\"" + HostLciUrl + GenerateMailCode + "\">Click here to join the interview</a>");
                    calenderbody.Append("</br></br>Refer <a style=\"color:#ED6900\" href='https://help.imocha.io/what-are-the-pre-requisites-for-conducting/joining-live-coding-interview' target=\"_blank\">this</a> for help");

                    string meetingDescription = calenderbody.ToString();
                    string title = Host.Topic;
                    string location = "LCI Platform";
                    string outlookDateFormat = "yyyy-MM-ddTHH:mm:00+00:00";
                    string googleDateFormat = "yyyyMMddTHHmmssZ";
                    string icsFileDateFormat = "yyyyMMddTHHmmssZ";


                    System.Diagnostics.Debug.WriteLine(dtStart.ToString() + " | " + dtStart.ToString(outlookDateFormat));
                    System.Diagnostics.Debug.WriteLine(dtEnd.ToString() + " | " + dtEnd.ToString(outlookDateFormat));
                    System.Diagnostics.Debug.WriteLine("Google");
                    System.Diagnostics.Debug.WriteLine(dtStart.ToString() + " | " + dtStart.ToString(googleDateFormat));
                    System.Diagnostics.Debug.WriteLine(dtEnd.ToString() + " | " + dtEnd.ToString(googleDateFormat));

                    if (rilCustomerIdList.Contains(UserSession.CustomerId))
                    {
                        sb.Append("<tr><td><br>Best wishes,</td></tr>");
                        sb.Append("<tr><td>Campus Resourcing Team,</td></tr>");
                        sb.Append("<tr><td>Reliance Industries Limited</td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td> <br>" + UserSession.CompanyName + "</td></tr>");
                    }
                    sb.Append("</tbody></table></td></tr></tbody></table></td></tr></tbody></table> ");

                    oME.EmailContent = sb.ToString();

                    oME.EmailSMTP = "smtp.sendgrid.net";
                    oME.UserId = "iMocha";
                    oME.UserPassword = "interview1234";

                    var from = new EmailAddress(oME.EmailFrom);
                    var subject = oME.EmailSubject;
                    var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";
                    var htmlContent = oME.EmailContent;

                    oME.EmailFromAlias = UserSession.CompanyName;
                    EmailArgumentData emaildata = new EmailArgumentData();

                    emaildata.CustomerId = UserSession.CustomerId;
                    emaildata.UserId = UserSession.UserId;

                    foreach (var emailto in result)
                    {
                        // Send Email: Start
                        StringBuilder _emailTo = new StringBuilder(emailto.Trim());
                        oME.EmailTo = _emailTo;
                        var to = new EmailAddress(oME.EmailTo.ToString());
                        var localtimezone = TimeZoneEnum.TimeZone[UserSession.TimeZoneID];
                        dtStart = IMTimeZone.ConvertTimeZoneToUTC("India Standard Time", Host.InterviewStartDateTime ?? DateTime.Now);
                        dtEnd = IMTimeZone.ConvertTimeZoneToUTC("India Standard Time", Host.InterviewEndDateTime ?? DateTime.Now);
                        string DtStart = dtStart.ToString(icsFileDateFormat);
                        string DtEnd = dtEnd.ToString(icsFileDateFormat);
                        string TimeStamp = DateTime.Now.ToUniversalTime().ToString(icsFileDateFormat);

                        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                        var organizeremailid = Host.OrganizerEmailId;
                        var interviewTopic = Host.Topic;
                        var removefromcalenderstring = AddRemoveInterviewFromCalender(interviewTopic, meetingDescription, Host.InterviewCode, DtStart, DtEnd, TimeStamp, organizeremailid, _emailTo.ToString(), 1, 1);
                        var removecalendarBytes = Encoding.UTF8.GetBytes(removefromcalenderstring);
                        MemoryStream removecalenderms = new MemoryStream(removecalendarBytes);
                        msg.AddAttachmentAsync("Interview_" + dtStart.ToString("ddMMyyyy") + ".ics", removecalenderms, "text/calendar; method=REQUEST", "attachment");

                        msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);

                        if (Host.AttachPDF == 1)
                        {
                            string Url = System.Configuration.ConfigurationManager.AppSettings["pdfLink"].ToString();
                            Url = Url + "/Report/SharePDFApp?testInvitationId=" + Host.TestInvitationId;
                            if (UserSession.CustomerId == 257340 || UserSession.CustomerId == 258140)
                            {
                                Url = "https://cgpdf.imocha.io/Report/SharePDFApp?testInvitationId=" + Host.TestInvitationId;
                            }
                            ExportToPdfModel Model = new ExportToPdfModel();
                            Model.TestInvitationId = Host.TestInvitationId;
                            var details = Model.IM_ExportToPdfModel();
                            Model.ShowDescriptiveQuestion = 1;

                            HttpWebRequest httpWebRequest = WebRequest.CreateHttp(Url);
                            httpWebRequest.ContentType = "application/json; charset=utf-8";
                            httpWebRequest.Method = "POST";
                            var jsonObj = JsonConvert.SerializeObject(Host.TestInvitationId);
                            using (var stream = httpWebRequest.GetRequestStream())
                            {
                                var encoding = new UTF8Encoding();
                                var byteArray = encoding.GetBytes(jsonObj);
                                stream.Write(byteArray, 0, byteArray.Length);
                            }
                            var updateResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                            string jsondata = "";
                            using (var streamReader = new StreamReader(updateResponse.GetResponseStream()))
                            {
                                jsondata = streamReader.ReadToEnd();
                            }
                            if (!string.IsNullOrEmpty(jsondata))
                            {
                                byte[] pdfBytes = ShareReportModel.JsonStringToByteArray(jsondata);


                                string FileName = details.TestDetails != null && details.TestDetails.FullName == "*****" ? Host.TestInvitationId.ToString() : details.TestDetails.FullName.Trim();


                                Stream str = new MemoryStream(pdfBytes);
                                msg.AddAttachmentAsync(FileName + ".pdf", str);
                            }
                        }
                        emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                        var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.LIVE_INTERVIEW_HOST);

                        //oMEng.SendEMail(oME);
                    }
                    return 1;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }

        private int SendCandidateMail(MochaLiveModel Candidate)
        {
            try
            {
                if (Candidate.CandidateLink == " - " || Candidate.CandidateLink == null)
                {
                    GenerateMailCode = GenerateInterviewCode;
                }
                else
                {
                    GenerateMailCode = Candidate.CandidateLink;
                }
                MasterSettingsModel Model = new MasterSettingsModel();
                var isInterviewerDetailsInEmail = Model.IM_GetInterviewerDetailsSettingsForEmail();
                // Send Email: Start
                StringBuilder _emailTo = new StringBuilder(Candidate.CandidateEmailID.Trim());
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();
                StringBuilder sb = new StringBuilder();

                oME.EmailFrom = UserSession.CompanyEmailId;
                oME.EmailSubject = "You’ve been invited for a video interview for " + Candidate.Topic + "";
                sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" style=\"background-color:#F8F8FA; overflow:auto;\" width=\"100%\">");
                sb.Append("<tbody>");
                sb.Append("<tr style=\"font-family:'GothamSSm-Book', Helvetica, Arial, Sans-Serif; line-height:30px;\">");
                sb.Append("<td>");
                sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" class=\"email-template-reuse-table-for-all\" style=\"margin:0 auto;\">");
                sb.Append("<tbody><tr><td>");
                sb.Append("<table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:16px; padding:25px; background-color:white; margin-top:10px; width:700px; padding-bottom:0px; color:#08165B\">");
                sb.Append("<tbody>");
                sb.Append("<tr><td>Hi,</td></tr>");
                sb.Append("<tr><td>" + UserSession.UserName + " has invited you for a video interview for " + Candidate.Topic + "</td></tr>");
                sb.Append("<tr><td>You will be able to join the interview once the host starts the session.</td></tr>");
                sb.Append("<tr><td><b> Live Interview details </b></td></tr>");
                int isInterviewerDetailsInCalender = 1;
                if (isInterviewerDetailsInEmail != 0)
                {
                    sb.Append("<tr><td>Interviewer email: " + Candidate.HostEmailID + "</td></tr>");
                }
                else
                {
                    isInterviewerDetailsInCalender = 0;
                }
                sb.Append("<tr><td>Topic Name: " + Candidate.Topic + "</td></tr>");
                sb.Append("<tr><td>Date and Time: " + Candidate.InterviewStartDateTime + " " + Candidate.TimeZoneDisplayName + "</td></tr>");
                if (Candidate.InterviewMode == 1)
                {
                    sb.Append("<tr><td>Discription: " + Candidate.InterviewDescription + "</td></tr>");
                }
                if (Candidate.InterviewMode != 1)
                {
                    sb.Append("<tr><td style=\"color:#ED6900\">Interview Link: <a href=\"" + CandidateLciUrl + GenerateMailCode + "\"> " + CandidateLciUrl + GenerateMailCode + " </a></td></tr>");
                    sb.Append("<tr><td>Interview link ID: " + Candidate.RemoteInterviewId + "</td></tr>");
                }
                sb.Append("<tr>");
                sb.Append("<td>Notes<ul>");
                sb.Append("<li>Please go through this <a style=\"color:#ED6900\" href='https://help.imocha.io/how-does-live-coding-interview-work-for-candidates' target=\"_blank\">help document</a> to ensure a stable environment for the interview prior to the actual session.</li>");
                sb.Append("<li>Ensure that you access the link from a <b>laptop/desktop </b>with a functioning camera and mic.</li>");
                sb.Append("<li>During the interview, if you get disconnected due to network or other issues, use the same link to re-join.</li>");
                sb.Append("</ul></td>");
                sb.Append("</tr>");


                //---Added by Viveka on 18/04/2022 for Calender Link

                StringBuilder calenderbody = new StringBuilder();

                calenderbody.Append("Hi,");
                calenderbody.Append("</br>" + UserSession.UserName + " has invited you for a video interview");
                calenderbody.Append("</br></br>Details:");
                calenderbody.Append("</br>Topic: " + Candidate.Topic);
                calenderbody.Append("</br>When: " + Candidate.InterviewStartDateTime);
                calenderbody.Append("</br>Link: <a style=\"color:#ED6900\" href=\"" + CandidateLciUrl + GenerateMailCode + "\">Click here to join the interview</a>");
                calenderbody.Append("</br></br>Refer <a style=\"color:#ED6900\" href='https://help.imocha.io/what-are-the-pre-requisites-for-conducting/joining-live-coding-interview' target=\"_blank\">this</a> for help");

                string meetingDescription = calenderbody.ToString();
                string title = Candidate.Topic;
                string location = "LCI Platform";
                string outlookDateFormat = "yyyy-MM-ddTHH:mm:00+00:00";
                string googleDateFormat = "yyyyMMddTHHmmssZ";
                string icsFileDateFormat = "yyyyMMddTHHmmssZ";
                DateTime dtStart = IMTimeZone.ConvertTimeZoneToUTC(Candidate.TimeZone, Candidate.InterviewStartDateTime ?? DateTime.Now);
                DateTime dtEnd = dtStart.AddMinutes(Convert.ToDouble(Candidate.Duration));

                System.Diagnostics.Debug.WriteLine(dtStart.ToString() + " | " + dtStart.ToString(outlookDateFormat));
                System.Diagnostics.Debug.WriteLine(dtEnd.ToString() + " | " + dtEnd.ToString(outlookDateFormat));
                System.Diagnostics.Debug.WriteLine("Google");
                System.Diagnostics.Debug.WriteLine(dtStart.ToString() + " | " + dtStart.ToString(googleDateFormat));
                System.Diagnostics.Debug.WriteLine(dtEnd.ToString() + " | " + dtEnd.ToString(googleDateFormat));

                sb.Append("<tr><td> <br>" + UserSession.CompanyName + "</td></tr>");
                sb.Append("</tbody></table></td></tr></tbody></table></td></tr></tbody></table> ");

                oME.EmailContent = sb.ToString();

                oME.EmailSMTP = "smtp.sendgrid.net";
                oME.UserId = "iMocha";
                oME.UserPassword = "interview1234";

                oME.EmailTo = _emailTo;
                oME.EmailFromAlias = UserSession.CompanyName;
                var from = new EmailAddress(oME.EmailFrom);
                var subject = oME.EmailSubject;
                var to = new EmailAddress(oME.EmailTo.ToString());
                var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";
                var htmlContent = oME.EmailContent;
                EmailArgumentData emaildata = new EmailArgumentData();

                emaildata.CustomerId = UserSession.CustomerId;
                emaildata.UserId = UserSession.UserId;

                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var organizeremailid = Candidate.OrganizerEmailId;
                var interviewTopic = Candidate.Topic;
                var addtocalenderstring = AddRemoveInterviewFromCalender(interviewTopic, meetingDescription, Candidate.CandidateLink, dtStart.ToString(icsFileDateFormat), dtEnd.ToString(icsFileDateFormat), DateTime.Now.ToUniversalTime().ToString(icsFileDateFormat), organizeremailid, _emailTo.ToString(), 1, isInterviewerDetailsInCalender);
                var addcalendarBytes = Encoding.UTF8.GetBytes(addtocalenderstring);
                MemoryStream addcalenderms = new MemoryStream(addcalendarBytes);
                msg.AddAttachmentAsync("Interview_" + dtStart.ToString("ddMMyyyy") + ".ics", addcalenderms, "text/calendar; method=REQUEST", "attachment");//need to decide file name

                msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);
                emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.LIVE_INTERVIEW_CANDIDATE);
                //oMEng.SendEMail(oME);

                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }


        private int SendCancelInterviewMailToAllParticipant(MochaLiveModel CancelInterviewDataM)
        {
            try
            {
                string CandidateEmailId = string.Empty;
                if (CancelInterviewDataM.CandidateEmailID != null)
                {
                    CandidateEmailId = CancelInterviewDataM.CandidateEmailID.Trim();
                }
                var ParticipantEmailIdsstr = "";
                ParticipantEmailIdsstr = ParticipantEmailIdsstr + CandidateEmailId + ",";

                if (!CancelInterviewDataM.IsBulkInvite)
                {

                    if (CancelInterviewDataM.SecondaryEmailID.Count > 0)
                    {
                        ParticipantEmailIdsstr = ParticipantEmailIdsstr + CancelInterviewDataM.HostEmailID + ",";
                    }
                    else
                    {
                        ParticipantEmailIdsstr = ParticipantEmailIdsstr + CancelInterviewDataM.HostEmailID;
                    }
                    var i = 0;
                    foreach (var email in CancelInterviewDataM.SecondaryEmailID)
                    {
                        if (CancelInterviewDataM.SecondaryEmailID.Count == 1 && i == 0)
                        {
                            ParticipantEmailIdsstr = ParticipantEmailIdsstr + email;


                        }
                        else if (CancelInterviewDataM.SecondaryEmailID.Count > 1 && i == 0)
                        {
                            ParticipantEmailIdsstr = ParticipantEmailIdsstr + email + ",";

                        }
                        else if (CancelInterviewDataM.SecondaryEmailID.Count - 1 == i)
                        {
                            ParticipantEmailIdsstr = ParticipantEmailIdsstr + email;

                        }
                        else
                        {
                            ParticipantEmailIdsstr = ParticipantEmailIdsstr + email + ",";

                        }
                        i++;
                    }
                }
                List<string> ParticipantEmailIdsList = ParticipantEmailIdsstr.Split(',').ToList();

                if (ParticipantEmailIdsList.Count > 0)
                {
                    int loopcounter = 0;
                    foreach (var emailto in ParticipantEmailIdsList)
                    {
                        StringBuilder _emailTo = new StringBuilder(emailto.Trim());
                        MailEnt oME = new MailEnt();
                        MailEngine oMEng = new MailEngine();
                        StringBuilder sb = new StringBuilder();

                        oME.EmailFrom = UserSession.CompanyEmailId;
                        oME.EmailSubject = "Cancelled : Video interview for " + CancelInterviewDataM.Topic + "";
                        sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" style=\"background-color:#F8F8FA; overflow:auto;\" width=\"100%\">");
                        sb.Append("<tbody>");
                        sb.Append("<tr style=\"font-family:'GothamSSm-Book', Helvetica, Arial, Sans-Serif; line-height:30px;\">");
                        sb.Append("<td>");
                        sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" class=\"email-template-reuse-table-for-all\" style=\"margin:0 auto;\">");
                        sb.Append("<tbody><tr><td>");
                        sb.Append("<table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:16px; padding:25px; background-color:white; margin-top:10px; width:700px; padding-bottom:0px; color:#08165B\">");
                        sb.Append("<tbody>");
                        sb.Append("<tr><td>Hi,</td></tr>");
                        sb.Append("<tr><td>Your video interview for " + CancelInterviewDataM.Topic + " scheduled on " + CancelInterviewDataM.InterviewStartDateTime + " " + CancelInterviewDataM.TimeZoneDisplayName + " is cancelled.</td></tr>");
                        sb.Append("<tr><td>For any clarification, reach out to our support at <a href=\"mailto:noreply@imocha.io\">noreply@imocha.io</a></td></tr>");//need to add support mailid here                       
                        sb.Append("<tr><td> <br>Regards,</td></tr>");
                        sb.Append("<tr><td> Imocha</td></tr>");
                        sb.Append("</tbody></table></td></tr></tbody></table></td></tr></tbody></table> ");

                        StringBuilder calenderbody = new StringBuilder();

                        calenderbody.Append("Hi,");
                        calenderbody.Append("</br>" + UserSession.UserName + " has invited you to the interview.");
                        calenderbody.Append("</br></br>Details:");
                        calenderbody.Append("</br>Topic: " + CancelInterviewDataM.Topic);
                        calenderbody.Append("</br>When: " + CancelInterviewDataM.InterviewStartDateTime);
                        calenderbody.Append("</br>Link: <a style=\"color:#ED6900\" href=\"" + CandidateLciUrl + CancelInterviewDataM.InterviewCode + "\">Click here to join the interview</a>");
                        calenderbody.Append("</br></br>Refer <a style=\"color:#ED6900\" href='https://help.imocha.io/what-are-the-pre-requisites-for-conducting/joining-live-coding-interview' target=\"_blank\">this</a> for help");

                        string meetingDescription = calenderbody.ToString();


                        oME.EmailContent = sb.ToString();

                        oME.EmailSMTP = "smtp.sendgrid.net";
                        oME.UserId = "iMocha";
                        oME.UserPassword = "interview1234";

                        oME.EmailTo = _emailTo;
                        oME.EmailFromAlias = UserSession.CompanyName;
                        var from = new EmailAddress(oME.EmailFrom);
                        var subject = oME.EmailSubject;
                        var to = new EmailAddress(oME.EmailTo.ToString());
                        var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";
                        var htmlContent = oME.EmailContent;
                        string icsFileDateFormat = "yyyyMMddTHHmmssZ";
                        EmailArgumentData emaildata = new EmailArgumentData();

                        emaildata.CustomerId = UserSession.CustomerId;
                        emaildata.UserId = UserSession.UserId;
                        DateTime dtStart = IMTimeZone.ConvertTimeZoneToUTC(CancelInterviewDataM.TimeZone, CancelInterviewDataM.InterviewStartDateTime ?? DateTime.Now);
                        DateTime dtEnd = dtStart.AddMinutes(Convert.ToDouble(CancelInterviewDataM.Duration));

                        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                        var organizeremailid = CancelInterviewDataM.OrganizerEmailId;
                        var removefromcalenderstring = "";
                        var interviewTopic = CancelInterviewDataM.Topic;
                        if (loopcounter == 0)
                        {
                            removefromcalenderstring = AddRemoveInterviewFromCalender(interviewTopic, meetingDescription, CancelInterviewDataM.InterviewCode, dtStart.ToString(icsFileDateFormat), dtEnd.ToString(icsFileDateFormat), DateTime.Now.ToUniversalTime().ToString(icsFileDateFormat), organizeremailid, _emailTo.ToString(), 0, CancelInterviewDataM.IsInterviewerDetailInCalender);

                        }
                        else
                        {
                            removefromcalenderstring = AddRemoveInterviewFromCalender(interviewTopic, meetingDescription, CancelInterviewDataM.InterviewCode, dtStart.ToString(icsFileDateFormat), dtEnd.ToString(icsFileDateFormat), DateTime.Now.ToUniversalTime().ToString(icsFileDateFormat), organizeremailid, _emailTo.ToString(), 0, 1);

                        }
                        var removecalendarBytes = Encoding.UTF8.GetBytes(removefromcalenderstring);
                        MemoryStream removecalenderms = new MemoryStream(removecalendarBytes);
                        msg.AddAttachmentAsync("Interview_" + dtStart.ToString("ddMMyyyy") + ".ics", removecalenderms, "text/calendar; method=CANCEL", "attachment");//need to decide file name

                        msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);
                        emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                        var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.LIVE_INTERVIEW_CANDIDATE);
                        loopcounter++;
                    }
                }
                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/SendCancelInterviewMailToAllParticipant.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }
        /// <summary>
        /// Add and Remove Interview From Calender.
        /// </summary>
        /// <param name="interviewTopic">The interview Topic.</param>
        /// <param name="meetingDescription">The meeting Description which details want to add.</param>
        /// <param name="interviewcode">The intervie wcode which details want to add.>
        /// <param name="dtstart">The dt start which details want to add..</param>
        /// <param name="dtend">The dt end which details want to add..</param>
        /// <param name="dtstamp">The dt stamp which details want to add.</param>
        /// <param name="organizeremail">The organizer email which details want to add.</param>
        /// <param name="receiveremail">The receiver email which details want to add.</param>
        /// <param name="IsInviteOrCancelEmail">The Is Invite Or Cancel Email which details want to add.</param>
        /// <param name="IsInterviewerDetailInCalender">The Is Interviewer Detail In Calender which details want to add.</param>
        private string AddRemoveInterviewFromCalender(string interviewTopic, string meetingDescription, string interviewcode, string dtstart, string dtend, string dtstamp, string organizeremail, string receiveremail, int IsInviteOrCancelEmail, int IsInterviewerDetailInCalender)
        {
            try
            {

                string UniqueId = interviewcode;
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("BEGIN:VCALENDAR");
                sb.AppendLine("PRODID:Imocha, Imocha Calender");
                sb.AppendLine("VERSION:2.0");
                sb.AppendLine("CALSCALE:GREGORIAN");
                if (IsInviteOrCancelEmail == 1)
                {
                    sb.AppendLine(String.Format("METHOD:REQUEST"));
                }
                else
                {
                    sb.AppendLine(String.Format("METHOD:CANCEL"));
                }

                sb.AppendLine("BEGIN:VEVENT");
                sb.AppendLine($"DTSTART:{dtstart}");
                sb.AppendLine($"DTEND:{dtend}");
                sb.AppendLine($"DTSTAMP:{dtstamp}");
                sb.AppendLine($"UID:{UniqueId}");
                sb.AppendLine($"ATTENDEE;CUTYPE=INDIVIDUAL;ROLE=REQ-PARTICIPANT;PARTSTAT=NEEDS-ACTION;RSVP=TRUE" + $";CN={receiveremail};X-NUM-GUESTS=0:mailto:{receiveremail}");
                sb.AppendLine($"CREATED:{dtstamp}");
                sb.AppendLine($"DESCRIPTION;LANGUAGE=en-US:{meetingDescription}");
                sb.AppendLine($"LAST-MODIFIED:{dtstamp}");
                sb.AppendLine($"LOCATION:Online");
                if (IsInviteOrCancelEmail == 1)
                {
                    sb.AppendLine(String.Format("SEQUENCE:0"));
                    sb.AppendLine(String.Format("STATUS:CONFIRMED"));
                    sb.AppendLine($"SUMMARY:{interviewTopic}");
                }
                else
                {
                    sb.AppendLine(String.Format("SEQUENCE:1"));
                    sb.AppendLine(String.Format("STATUS:CANCELLED"));
                    sb.AppendLine($"SUMMARY:Interview Cancelled.");
                }


                sb.AppendLine($"TRANSP:OPAQUE");
                sb.AppendLine("BEGIN:VALARM");
                sb.AppendLine("ACTION:DISPLAY");
                sb.AppendLine("DESCRIPTION:This is an event reminder");
                sb.AppendLine("TRIGGER:-P0DT0H15M0S");
                sb.AppendLine("END:VALARM");
                sb.AppendLine($"END:VEVENT");
                sb.AppendLine($"END:VCALENDAR");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/AddRemoveInterviewFromCalender.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return "";
        }

        //Added by dewanshu for lci-export to excel
        public int IM_GetDownloadExcelForMyInterviews(int RecordCount, string CandidateSearch, int InterviewStatus, int Duration, string StartDate, string EndDate, string PerformanceCategory, long CandidateStatus, long RemoteInterviewParentId)
        {
            try
            {
                ExportToXlsModel exportxlsmodel = new ExportToXlsModel();
                var MyInterviewsData = IM_GetAllMyInterviews(RecordCount, 0, CandidateSearch, InterviewStatus, Duration, StartDate, EndDate, PerformanceCategory, CandidateStatus, RemoteInterviewParentId);
                var MyInterviews = MyInterviewsData.MochaLiveModel;
                var exceldownloadstatus = exportxlsmodel.IM_ExportToExcelForLiveCodingInterviews(MyInterviews);

                return exceldownloadstatus;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_GetDownloadExcelForMyInterviews.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 0;
        }
        public int IM_GetDownloadExcelForAllUsersInterviews(int RecordCount, string CandidateSearch, int InterviewStatus, int Duration, string StartDate, string EndDate, string PerformanceCategory, long CandidateStatus)
        {
            try
            {
                ExportToXlsModel exportxlsmodel = new ExportToXlsModel();
                var AllUsersInterviewsData = IM_GetAllUsersInterviews(RecordCount, 0, CandidateSearch, InterviewStatus, Duration, StartDate, EndDate, PerformanceCategory, CandidateStatus, "");
                var AllUsersInterviews = AllUsersInterviewsData.MochaLiveModel;
                var exceldownloadstatus = exportxlsmodel.IM_ExportToExcelForLiveCodingInterviews(AllUsersInterviews);

                return exceldownloadstatus;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_GetDownloadExcelForAllUsersInterviews.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 0;
        }

        //Added by dewanshu for lci-export to excel
        //Added by Viveka on 18/04/2022 for Calender Link
        private string getOutlookCalenderLink(string body, string startdt, string enddt, string location, string subject)
        {
            string link = outlookCalenderLink
             + "body=" + HttpUtility.UrlEncode(body)
             + "&startdt=" + HttpUtility.UrlEncode(startdt)
             + "&enddt=" + HttpUtility.UrlEncode(enddt)
             //+ "&location=" + HttpUtility.UrlEncode(location)
             + "&path=" + HttpUtility.UrlEncode("/calendar/action/compose") + "&rru=addevent"
             + "&subject=" + HttpUtility.UrlEncode(subject);
            Console.WriteLine(link);
            return link;
        }
        private string getGoogleCalenderLink(string details, string startdt, string enddt, string location, string text)
        {
            string link = googleCalenderLink
             + "&details=" + HttpUtility.UrlEncode(details)
             + "&dates=" + HttpUtility.UrlEncode(startdt + "/" + enddt)
             //+ "&location=" + HttpUtility.UrlEncode(location)
             + "&text=" + HttpUtility.UrlEncode(text);
            Console.WriteLine(link);
            return link;
        }
		public string RemoveSpecialChars(string input)
		{
			Regex reg = new Regex("['\\\"{}$<>]"); // remove these critical characters first

			input = reg.Replace(input, string.Empty);
			input = Regex.Replace(input, @"[^a-zA-Z0-9\-():_&+\[\]@#.,+: ]+", "").Trim();

			return input;
		}
		public long IM_CreateTestforInterviews()
        {
            try
            {
                MochaLiveDCL DCl = new MochaLiveDCL();

                MyTestEntities TestEntities = new MyTestEntities();

                TestEntities.TestName = this.TestName;
                TestEntities.AccessKey = System.Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, 10);
                SEOVellyEntities db = new SEOVellyEntities();
                TestEntities.TestName =  RemoveSpecialChars(TestEntities.TestName);

                long TestId = DCl.IM_CreateTestforInterview(TestEntities);
                TestEvents.CreateTest(TestId, ApplState.AppEventEnvironment);
                return TestId;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs.IM_CreateTestforInterviews.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return 0;
        }

        public List<MochaLiveModel> GetAllTestforInterviews()
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {

                    var test = (from dd in db.CustTests
                                where dd.CustomerId == UserSession.CustomerId && dd.TestTypeId == 8 && dd.TestMode == 1
                                orderby dd.CreatedOn descending
                                select new MochaLiveModel
                                {
                                    TestId = dd.TestId,
                                    TestName = dd.TestName

                                }).ToList();

                    return test;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/GetAllTestforInterviews.Exception  : " + Ex.ToString());

            }
            return new List<MochaLiveModel>();
        }

        public List<InterviewDetailModel> GetAllInterviewsData(long userId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var interviewsData = (from rim in db.RemoteInterviewParents where rim.UserId == userId && rim.Status == 1 select new InterviewDetailModel { RemoteInterviewParentId = rim.RemoteInterviewParentId, TopicName = rim.Topic }).ToList();

                    return interviewsData;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/GetAllInterviewsData.Exception  : " + Ex.ToString());
            }
            return new List<InterviewDetailModel>();
        }
        public List<ScoreParameterModel> GetSoreParametersData(long RemoteInterviewParentId, long? customerId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    if (RemoteInterviewParentId == 0)
                    {
                        var ScoreParametersData = (from risp in db.RemoteInterviewScoreParameters
                                                   where risp.CustomerId == customerId && risp.Status == 1
                                                   select new ScoreParameterModel
                                                   {
                                                       ParameterId = risp.ParameterId,
                                                       Points = risp.Points,
                                                       ParameterName = risp.CodingParameters
                                                   }).ToList();
                        return ScoreParametersData;
                    }
                    else
                    {
                        var ScoreParametersData = (from ripm in db.RemoteInterviewParameterMasters
                                                   where ripm.RemoteInterviewParentId == RemoteInterviewParentId && ripm.Status == 1
                                                   select new ScoreParameterModel
                                                   {
                                                       ParameterId = ripm.RemoteInterviewParameterId,
                                                       Points = (double)ripm.Points,
                                                       ParameterName = ripm.ParameterName
                                                   }).ToList();
                        return ScoreParametersData;
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/GetSoreParametersData.Exception  : " + Ex.ToString());

            }
            return new List<ScoreParameterModel>();
        }
        #region Get Test Count
        public static MochaLiveTestsCountModel getTestCount(long userId)
        {
            var getCount = new MochaLiveTestsCountModel();

            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;



                    //getCount.InactiveCount = db.CustTests.Where(s => s.UserID == userId && s.Status != 1).Count();


                    getCount.DraftTestsCount = (from t in db.CustTests
                                                where t.UserID == UserSession.UserId && t.Status == 1 && t.TestMode == 3 && t.TestTypeId == 8
                                                select new
                                                { }).Count();

                    getCount.PublishTestsCount = (from t in db.CustTests
                                                  where t.UserID == UserSession.UserId && t.Status == 1 && t.TestTypeId == 8
                                                 && t.TestMode == 1
                                                  select new
                                                  { }).Count();

                    getCount.AllTestCount = getCount.PublishTestsCount + getCount.DraftTestsCount;



                }

                return getCount;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/NewMyTestsModel.cs/getTestCount().Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return null;
        }
        #endregion

        #region Test for Interview tab
        public MochaLiveWrapperModel IM_GetInterviews(int PageSize, int Offset, string PerformanceCategory, string CandidateSearch, long TestId)
        {
            int totalRecords = 0;
            MochaLiveWrapperModel Model = new MochaLiveWrapperModel();
            MochaLiveDCL MochaLiveDCL = new MochaLiveDCL();
            MochaLiveModel model = new MochaLiveModel();
            List<MasterReportPerformanceCategory> performancelist = new List<MasterReportPerformanceCategory>();
            performancelist = model.MasterPerformanceCategoryList();
            int? minpercentage, maxpercentge;
            if (PerformanceCategory != "Select Performance Category")
            {
                minpercentage = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MinPercentage;
                maxpercentge = performancelist.FirstOrDefault(c => c.PerformanceCategory == PerformanceCategory).MaxPercentage;
            }
            else
            {
                minpercentage = 0;
                maxpercentge = 100;
            }
            DataTable MyInterviewsDataTable = MochaLiveDCL.IM_GetInterviewDetail(UserSession.UserId, PageSize, Offset, CandidateSearch, TestId, out totalRecords);
            List<MochaLiveModel> MyInterviewsList = new List<MochaLiveModel>();
            if (MyInterviewsDataTable.Rows.Count > 0)
            {

                MyInterviewsList = (from code in MyInterviewsDataTable.AsEnumerable()
                                    select new MochaLiveModel()
                                    {
                                        RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                        TimeZoneId = Convert.ToInt64(code.Field<long>("TimeZoneId")),
                                        Duration = Convert.ToInt16(code.Field<int>("Duration")),
                                        CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn")))) ?? "",
                                        Topic = code.Field<string>("InterviewName").ToString(),
                                        HostEmailID = code.Field<string>("HostOrGuestEmailAddress").ToString(),
                                        StringSessionStatus = (Convert.ToInt16(code.Field<int>("SessionStatus")) == 0 ? "Scheduled"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 1 ? "In progress"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 7 ? "In progress"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 3 ? "Completed"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 8 ? "Completed"
                                        : Convert.ToInt16(code.Field<int>("SessionStatus")) == 4 ? "Cancelled"
                                        : "-"),
                                        AppearedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime?>("CompletedOn")))) ?? "",
                                        StartDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("StartDateTime")))) ?? "",
                                        CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                        CandidateStatusId = Convert.ToInt64(code.Field<long>("CandidateStatusId")),
                                        TotalScore = Convert.ToDecimal(code.Field<decimal>("TotalScore")),
                                        CandidateScore = Convert.ToDecimal(code.Field<decimal>("CandidateScore")),
                                        InterviewCode = code.Field<string>("InterviewCode").ToString(),
                                        Percentage = 0,
                                        FullName = (code.Field<string>("FullName") == null ? "" : code.Field<string>("FullName").ToString()),
                                    }).ToList<MochaLiveModel>();

            }

            foreach (var percentage in MyInterviewsList)
            {
                if (percentage.CandidateScore > 0)
                {
                    percentage.Percentage = Math.Round((decimal)((percentage.CandidateScore * 100) / (percentage.TotalScore)), 0, MidpointRounding.AwayFromZero);

                }
                else
                {
                    percentage.Percentage = 0;
                }

                if (percentage.AssessmentCandidateScore > 0)
                {
                    percentage.AssessmentPercentage = Math.Round((decimal)((percentage.AssessmentCandidateScore * 100) / (percentage.AssessmentTotalScore)), 0, MidpointRounding.AwayFromZero);

                }
                else
                {
                    percentage.AssessmentPercentage = 0;
                }
                percentage.PerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.Percentage > 100 ? 100 : percentage.Percentage) && x.MaxPercentage >= (percentage.Percentage > 100 ? 100 : percentage.Percentage));

                percentage.AssessmentPerformanceCategories = performancelist.FirstOrDefault(x => x.MinPercentage <= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage) && x.MaxPercentage >= (percentage.AssessmentPercentage > 100 ? 100 : percentage.AssessmentPercentage));
            }


            List<MochaLiveModel> MyInterviews = new List<MochaLiveModel>();


            var distinctRemoteInterId = MyInterviewsList.Select(x => x.RemoteInterviewId).Distinct().ToList();
            var hostemailids_remoteintid = "";
            foreach (var disremintid in distinctRemoteInterId)
            {
                hostemailids_remoteintid = "";
                var hostemailidsarr_remoteinterid = MyInterviewsList.Where(x => x.RemoteInterviewId == disremintid).Select(c => c.HostEmailID).ToList();
                foreach (var hostemailid in hostemailidsarr_remoteinterid)
                {
                    hostemailids_remoteintid = hostemailids_remoteintid + hostemailid + ",";
                }

                var schintrecord_per_remintid = MyInterviewsList.FirstOrDefault(x => x.RemoteInterviewId == disremintid);
                schintrecord_per_remintid.HostEmailID = hostemailids_remoteintid;
                MyInterviews.Add(schintrecord_per_remintid);
            }
            Model.MochaLiveModel = MyInterviews;
            Model.recordsTotal = totalRecords;
            return Model;
        }

        #endregion

        #region Quick Interview
        public RemoteInterviewParentWrapperModel IM_GetInterviewDetails(int offset, string search, int status, int interviewType)
        {
            try
            {
                int totalRecords = 0;
                List<RemoteInterviewParentModel> model = new List<RemoteInterviewParentModel>();
                MochaLiveDCL modelDcl = new MochaLiveDCL();
                RemoteInterviewParentWrapperModel wrapperModel = new RemoteInterviewParentWrapperModel();

                DataTable result = modelDcl.IM_GetAllInterviewDetails(offset, out totalRecords, search, status, interviewType);
                if (result.Rows.Count > 0)
                {
                    model = (from interviews in result.AsEnumerable()
                             select new RemoteInterviewParentModel()
                             {
                                 RemoteInterviewParentId = interviews.Field<long>("RemoteInterviewParentId"),
                                 //RemoteInterviewId = interviews.Field<long>("RemoteInterviewId"),
                                 Topic = interviews.Field<string>("Topic"),
                                 Status = interviews.Field<int>("Status"),
                                 ModifiedOn = interviews.Field<DateTime?>("ModifiedOn"),
                                 ModifiedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(interviews.Field<DateTime?>("ModifiedOn")))) ?? "-",
                                 InvitationCount = interviews.Field<int>("InvitationCount"),
                                 ReportsCount = interviews.Field<int>("ReportsCount"),
                                 TestId = interviews.Field<long>("TestId"),
                                 InterviewType = interviews.Field<int>("InterviewType"),
                                 EmailId = "Me",
                                 IsEditable = interviews.Field<byte>("IsEditable"),
                                 IsBulkInvite = interviews.Field<bool>("IsBulkInvite"),
                                 TestName = interviews.Field<string>("TestName") == null ? string.Empty : interviews.Field<string>("TestName")
                             }).ToList();
                }
                wrapperModel.parentInterviewModel = model;
                wrapperModel.totalRecords = totalRecords;

                return wrapperModel;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_GetInterviewDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new RemoteInterviewParentWrapperModel();
        }

        /// <summary>
        /// Getall interview type count details
        /// </summary>
        /// <param name="isAllUserInterviewCount">Need to fetch All  user data</param>
        /// <returns>Retrun all interview type count details</returns>
        public RemoteInterviewParentWrapperModel IM_GetInterviewCounts(bool isAllUserInterviewCount)
        {
            try
            {
                MochaLiveDCL modelDcl = new MochaLiveDCL();
                RemoteInterviewParentWrapperModel countDetails = new RemoteInterviewParentWrapperModel();
                DataTable result = modelDcl.IM_GetInterviewCounts(isAllUserInterviewCount);
                if (result.Rows.Count > 0)
                {
                    DataRow interviews = result.Rows[0];
                    countDetails.CodingInterviewCount = interviews.Field<int>("CodingInterviewCount");
                    countDetails.WhiteboardingInterviewCount = interviews.Field<int>("WhiteboardingInterviewCount");
                    countDetails.AILogicboxInterviewCount = interviews.Field<int>("AILogicboxInterviewCount");
                    countDetails.CampusInterviewCount = interviews.Field<int>("CampusInterviewCount");
                    countDetails.ActiveInterviewCount = interviews.Field<int>("ActiveInterviewCount");
                    countDetails.InactiveInterviewCount = interviews.Field<int>("InactiveInterviewCount");
                    countDetails.AllInterviewCount = interviews.Field<int>("AllInterviewCount");
                }

                return countDetails;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_GetInterviewDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new RemoteInterviewParentWrapperModel();
        }
        public long IM_CreateInterview(RemoteInterviewParentModel RemoteInterviewParentM)
        {
            try
            {
                MasterSettingsModel msm = new MasterSettingsModel();
                var interviewsGlobalData = msm.IM_GetInterviewsGlobalSettingsData();
                RemoteInterviewParentM.RemoteInterviewIdVerification = interviewsGlobalData.IsIdVerificationEnabled ?? 0;
                RemoteInterviewParentM.ShowWindowViolationPopup = interviewsGlobalData.showWindowViolationPopup ?? 0;
                RemoteInterviewParent model = new RemoteInterviewParent();
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    if (RemoteInterviewParentM.RemoteInterviewParentId == 0)
                    {
                        model.Topic = RemoteInterviewParentM.Topic;
                        model.InterviewType = RemoteInterviewParentM.InterviewType;
                        model.TestId = RemoteInterviewParentM.TestId;
                        model.CustomerId = UserSession.CustomerId;
                        model.UserId = UserSession.UserId;
                        model.Status = 1;
                        model.CreatedBy = UserSession.UserId;
                        model.CreatedOn = DateTime.UtcNow;
                        model.IsEditable = 1;
                        model.IsBulkInvite = RemoteInterviewParentM.IsBulkInvite;     //Bulk Invite
                        model.RemoteInterviewIdVerification = RemoteInterviewParentM.RemoteInterviewIdVerification;
                        model.ShowWindowViolationPopup = RemoteInterviewParentM.ShowWindowViolationPopup;
                        model.InterviewMode = (byte)RemoteInterviewParentM.InterviewMode;
                        model.InterviewDescription = RemoteInterviewParentM.InterviewDescription;
                        db.RemoteInterviewParents.Add(model);
                        db.SaveChanges();

                        //added by dewanshu
                        if (!string.IsNullOrEmpty(RemoteInterviewParentM.ScoreParameterData))
                        {
                            var ScoreParameterInfoArr = RemoteInterviewParentM.ScoreParameterData.Split(',');
                            ScoreParameterInfoArr = ScoreParameterInfoArr.Where(bu => !string.IsNullOrEmpty(bu)).ToArray();
                            foreach (var sp in ScoreParameterInfoArr)
                            {
                                var dataSeparationArr = sp.Split(':');
                                var temp = Convert.ToInt64(dataSeparationArr[1]);
                                if (dataSeparationArr[0] == "A")
                                {
                                    RemoteInterviewParameterMaster parameterMaster = new RemoteInterviewParameterMaster();

                                    parameterMaster.RemoteInterviewParentId = model.RemoteInterviewParentId;
                                    parameterMaster.ParameterName = dataSeparationArr[2];
                                    parameterMaster.Points = Convert.ToDecimal(dataSeparationArr[3]);
                                    parameterMaster.Status = 1;
                                    parameterMaster.CreatedOn = DateTime.UtcNow;
                                    parameterMaster.CreatedBy = UserSession.UserId;

                                    db.RemoteInterviewParameterMasters.Add(parameterMaster);
                                    db.SaveChanges();
                                }
                            }
                        }

                        //added by dewanshu
                    }
                    else
                    {
                        model = db.RemoteInterviewParents.FirstOrDefault(x => x.RemoteInterviewParentId == RemoteInterviewParentM.RemoteInterviewParentId);

                        model.Topic = RemoteInterviewParentM.Topic;
                        model.ModifiedBy = UserSession.UserId;
                        model.ModifiedOn = DateTime.UtcNow;
                        model.RemoteInterviewIdVerification = RemoteInterviewParentM.RemoteInterviewIdVerification;
                        model.ShowWindowViolationPopup = RemoteInterviewParentM.ShowWindowViolationPopup;
                        db.SaveChanges();

                        //added by dewanshu
                        if (!string.IsNullOrEmpty(RemoteInterviewParentM.ScoreParameterData))
                        {
                            var ScoreParameterInfoArr = RemoteInterviewParentM.ScoreParameterData.Split(',');
                            ScoreParameterInfoArr = ScoreParameterInfoArr.Where(bu => !string.IsNullOrEmpty(bu)).ToArray();
                            foreach (var sp in ScoreParameterInfoArr)
                            {
                                var dataSeparationArr = sp.Split(':');
                                var temp = Convert.ToInt64(dataSeparationArr[1]);
                                if (dataSeparationArr[0] == "A")
                                {
                                    RemoteInterviewParameterMaster parameterMaster = new RemoteInterviewParameterMaster();

                                    parameterMaster.RemoteInterviewParentId = model.RemoteInterviewParentId;
                                    parameterMaster.ParameterName = dataSeparationArr[2];
                                    parameterMaster.Points = Convert.ToDecimal(dataSeparationArr[3]);
                                    parameterMaster.Status = 1;
                                    parameterMaster.CreatedOn = DateTime.UtcNow;
                                    parameterMaster.CreatedBy = UserSession.UserId;

                                    db.RemoteInterviewParameterMasters.Add(parameterMaster);
                                    db.SaveChanges();
                                }
                                else if (dataSeparationArr[0] == "U")
                                {

                                    var remoteinterviewparamid = Convert.ToInt64(dataSeparationArr[1]);
                                    var parameterMasterRecord = db.RemoteInterviewParameterMasters.FirstOrDefault(x => x.RemoteInterviewParameterId == remoteinterviewparamid);

                                    parameterMasterRecord.ParameterName = dataSeparationArr[2];
                                    parameterMasterRecord.Points = Convert.ToDecimal(dataSeparationArr[3]);
                                    parameterMasterRecord.ModifiedOn = DateTime.UtcNow;
                                    parameterMasterRecord.ModifiedBy = UserSession.UserId;

                                    db.SaveChanges();
                                }
                                else if (dataSeparationArr[0] == "D")
                                {
                                    var remoteinterviewparamid = Convert.ToInt64(dataSeparationArr[1]);
                                    var parameterMasterRecord = db.RemoteInterviewParameterMasters.FirstOrDefault(x => x.RemoteInterviewParameterId == remoteinterviewparamid);
                                    parameterMasterRecord.Status = 3;
                                    parameterMasterRecord.ModifiedOn = DateTime.UtcNow;
                                    parameterMasterRecord.ModifiedBy = UserSession.UserId;

                                    db.SaveChanges();
                                }
                            }
                        }
                        //added by dewanshu
                    }
                }
                return model.RemoteInterviewParentId;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_CreateInterview.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 0;
        }

        public int IM_ChangeInterviewStatus(long id, int state)
        {
            try
            {
                RemoteInterviewParent model = new RemoteInterviewParent();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    model = db.RemoteInterviewParents.FirstOrDefault(x => x.RemoteInterviewParentId == id);

                    model.Status = state;
                    model.ModifiedBy = UserSession.UserId;
                    model.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_ChangeInterviewStatus.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 0;
        }

        public string IM_MeetNow(MochaLiveModel MochaLiveM, out long RemoteInterviewId, out string CandidateInterviewLink)
        {
            RemoteInterviewId = 0;
            CandidateInterviewLink = "";
            try
            {
                RemoteInterviewMaster Interview = new RemoteInterviewMaster();
                DyteApiCall apiCall = new DyteApiCall();
                var result = apiCall.GetDyteApiDetails(MochaLiveM.Topic);

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    Interview.InterviewName = Regex.Replace(MochaLiveM.Topic, @"[^a-zA-Z0-9-():_&+ ]+ ", "").Trim();
                    Interview.TestId = MochaLiveM.TestId;

                    Interview.Duration = 30;
                    Interview.InterviewCode = "0";
                    Interview.CustomerId = UserSession.CustomerId;
                    Interview.UserId = UserSession.UserId;
                    Interview.RemoteInterviewTypeId = MochaLiveM.Interviewtype;
                    Interview.StartDateTime = DateTime.UtcNow;
                    Interview.EndDateTime = DateTime.UtcNow.AddMinutes(30);
                    Interview.TimeZoneId = UserSession.TimeZoneID;
                    Interview.CreatedOn = DateTime.UtcNow;
                    Interview.Status = 1;

                    Interview.AttachPdf = 0;
                    Interview.TestInvitationId = 0;
                    Interview.RemoteInterviewParentId = MochaLiveM.RemoteInterviewParentId;
                    Interview.CandidateCode = Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, 15);

                    Interview.DyteMeetingId = result.data.meeting.id;
                    Interview.DyteRoomId = result.data.meeting.roomName;

                    db.RemoteInterviewMasters.Add(Interview);
                    db.SaveChanges();

                    CandidateInterviewLink = Interview.CandidateCode;

                    RemoteInterviewId = Interview.RemoteInterviewId;
                    string EncrypInterviewID = IMEncryptDecrypt.Encrypt(RemoteInterviewId.ToString());
                    EncrypInterviewID = EncrypInterviewID.Remove(EncrypInterviewID.Length - 3, 3);

                    Interview.InterviewCode = EncrypInterviewID;
                    db.SaveChanges();

                    RemoteInterviewParticipant Host = new RemoteInterviewParticipant();
                    Host.RemoteInterviewId = RemoteInterviewId;
                    Host.EmailAddress = UserSession.LoginEmailId;
                    Host.InterviewCode = EncrypInterviewID;
                    Host.ParticipantRoleId = 1;
                    Host.InterviewJoinedAttempt = 0;
                    Host.AddedBy = UserSession.UserId;
                    Host.AddedOn = DateTime.UtcNow;
                    Host.Status = 1;
                    db.RemoteInterviewParticipants.Add(Host);
                    db.SaveChanges();


                    RemoteInterviewSession session = new RemoteInterviewSession();
                    session.CustomerId = UserSession.CustomerId;
                    session.UserId = UserSession.UserId;
                    session.RemoteInterviewId = RemoteInterviewId;
                    session.SessionStatus = 0;
                    session.SessionDuration = 0;
                    session.RestartCount = 0;
                    db.RemoteInterviewSessions.Add(session);
                    db.SaveChanges();

                    LCIEvents.Scheduled(RemoteInterviewId, ApplState.AppEventEnvironment);

                    return EncrypInterviewID;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_ChangeInterviewStatus.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return "";
        }

        public int IM_StartMeeting(MochaLiveModel MochaLiveM)
        {
            try
            {
                if (!string.IsNullOrEmpty(MochaLiveM.CandidateEmailID))
                {

                    ////=====Comment suggested by Ayan as only purpose of Start Meeting (If Candidate Email is there) should be to send mail to candidate
                    ////=====Candidate's entry in Participants table is btw handled in LCI, so no need to do it here also

                    //using (SEOVellyEntities db = new SEOVellyEntities())
                    //{
                    //    RemoteInterviewParticipant Candidate = new RemoteInterviewParticipant();
                    //    Candidate.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                    //    Candidate.EmailAddress = MochaLiveM.CandidateEmailID;
                    //    Candidate.InterviewCode = MochaLiveM.CandidateLink;
                    //    Candidate.ParticipantRoleId = 2;
                    //    Candidate.InterviewJoinedAttempt = 0;
                    //    Candidate.AddedBy = UserSession.UserId;
                    //    Candidate.AddedOn = DateTime.UtcNow;
                    //    Candidate.Status = 1;
                    //    db.RemoteInterviewParticipants.Add(Candidate);
                    //    db.SaveChanges();
                    //}

                    MochaLiveM.TimeZoneId = UserSession.TimeZoneID;
                    MochaLiveM.TimeZone = UserSession.TimeZone;
                    MochaLiveM.OrganizerEmailId = UserSession.LoginEmailId;
                    MochaLiveM.Duration = 30;
                    MochaLiveM.TimeZoneDisplayName = TimeZoneEnum.TimeZone[UserSession.TimeZoneID];
                    MochaLiveM.InterviewStartDateTime = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, DateTime.UtcNow);
                    MochaLiveM.HostEmailID = UserSession.LoginEmailId;

                    var isMailSent = SendCandidateMail(MochaLiveM);
                    return isMailSent;
                }
                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_ChangeInterviewStatus.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 0;
        }

        public RemoteInterviewParentWrapperModel IM_GetAllUserInterviewTopicDetails(int offset, string search, int status, int interviewType)
        {
            try
            {
                int totalRecords = 0;
                List<RemoteInterviewParentModel> model = new List<RemoteInterviewParentModel>();
                MochaLiveDCL modelDcl = new MochaLiveDCL();
                RemoteInterviewParentWrapperModel wrapperModel = new RemoteInterviewParentWrapperModel();

                DataTable result = modelDcl.IM_GetAllUserInterviewTopicDetails(offset, out totalRecords, search, status, interviewType);
                if (result.Rows.Count > 0)
                {
                    model = (from interviews in result.AsEnumerable()
                             select new RemoteInterviewParentModel()
                             {
                                 RemoteInterviewParentId = interviews.Field<long>("RemoteInterviewParentId"),
                                 Topic = interviews.Field<string>("Topic"),
                                 Status = interviews.Field<int>("Status"),
                                 ModifiedOn = interviews.Field<DateTime?>("ModifiedOn"),
                                 ModifiedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(interviews.Field<DateTime?>("ModifiedOn")))) ?? "-",
                                 InvitationCount = interviews.Field<int>("InvitationCount"),
                                 ReportsCount = interviews.Field<int>("ReportsCount"),
                                 TestId = interviews.Field<long>("TestId"),
                                 InterviewType = interviews.Field<int>("InterviewType"),
                                 EmailId = interviews.Field<string>("Email") == UserSession.LoginEmailId ? "Me" : interviews.Field<string>("Email") ?? "Super Admin",
                                 IsEditable = interviews.Field<byte>("IsEditable"),
                                 IsBulkInvite = interviews.Field<bool>("IsBulkInvite"),
                                 TestName = interviews.Field<string>("TestName") == null ? string.Empty : interviews.Field<string>("TestName")
                             }).ToList();
                }
                wrapperModel.parentInterviewModel = model;
                wrapperModel.totalRecords = totalRecords;

                return wrapperModel;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/IM_GetInterviewDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new RemoteInterviewParentWrapperModel();
        }

        public MochaLiveModel GetParentInterviewDetails(long id)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    MochaLiveModel model = new MochaLiveModel();
                    model = db.RemoteInterviewParents.Where(x => x.RemoteInterviewParentId == id)
                        .Select(x => new MochaLiveModel()
                        {
                            ParentInterviewType = x.InterviewType,
                            ParentTestId = x.TestId ?? 0,
                            ParentTopic = x.Topic,
                            ParentIsEditable = x.IsEditable,
                            ParentStatus = x.Status,
                            RemoteInterviewParentId = id,
                            IsBulkInvite = x.IsBulkInvite ?? false,
                            RemoteInterviewIdVerification = x.RemoteInterviewIdVerification,
                            ShowWindowViolationPopup = x.ShowWindowViolationPopup
                        }).FirstOrDefault();

                    return model;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/MochaLiveModel.cs/GetParentInterviewDetails.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new MochaLiveModel();
        }

        public int IM_SaveInterviewSettings(long RemoteInterviewParentId, int isIdVerification, int showWindowViolationPopup)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var recordToUpdateInDbTable = db.RemoteInterviewParents.FirstOrDefault(c => c.RemoteInterviewParentId == RemoteInterviewParentId);
                    if (recordToUpdateInDbTable != null)
                    {
                        recordToUpdateInDbTable.ModifiedBy = UserSession.UserId;
                        recordToUpdateInDbTable.ModifiedOn = DateTime.Now;
                        recordToUpdateInDbTable.RemoteInterviewIdVerification = isIdVerification;
                        recordToUpdateInDbTable.ShowWindowViolationPopup = showWindowViolationPopup;
                        db.SaveChanges();
                    }

                    return 1;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/MochaLiveModel.cs/IM_SaveInterviewSettings.Exception - CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
            }
            return 0;
        }
        #endregion

        #region Bulk Interview
        public MochaLiveModel IM_BulkInterviewSchedule(MochaLiveModel MochaLiveM, string eventId)
        {
            try
            {
                var isSaved = 1;
                if (MochaLiveM.RemoteInterviewParentId == 0)
                {
                    MicrositeCandidateStatus micrositeCandidateStatusM = new MicrositeCandidateStatus();
                    isSaved = micrositeCandidateStatusM.SaveCandidateStatusForBulkUpdate(UserSession.UserId, UserSession.CustomerId, MochaLiveM.CandidateStatus);
                }
                if (isSaved == 1)
                {
                    RemoteInterviewParentModel RemoteInterviewParentM = new RemoteInterviewParentModel();
                    RemoteInterviewParentM.RemoteInterviewParentId = MochaLiveM.RemoteInterviewParentId;
                    RemoteInterviewParentM.Topic = MochaLiveM.Topic;
                    RemoteInterviewParentM.InterviewType = MochaLiveM.Interviewtype ?? 0;
                    RemoteInterviewParentM.TestId = MochaLiveM.TestId;
                    RemoteInterviewParentM.ScoreParameterData = MochaLiveM.ScoreParameterData;
                    RemoteInterviewParentM.IsBulkInvite = true;
                    RemoteInterviewParentM.InterviewMode = MochaLiveM.InterviewMode;
                    RemoteInterviewParentM.InterviewDescription = MochaLiveM.InterviewDescription;


                    MochaLiveM.RemoteInterviewParentId = IM_CreateInterview(RemoteInterviewParentM);
                    if (RemoteInterviewParentM.InterviewMode != 1)
                    {
                        MochaLiveM.AttachPDF = MochaLiveM.AttachPDF;
                    }
                    MochaLiveM.OrganizerEmailId = UserSession.LoginEmailId;
                    MochaLiveM.IsBulkInvite = true;
                    MochaLiveM.TimeZone = UserSession.TimeZone;

                    List<HostEmailList> candidatesList = new List<HostEmailList>();
                    DyteApiCall apiCall = new DyteApiCall();

                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        var TimeZoneDetails = db.TimeZoneMasters.FirstOrDefault(x => x.TimeZoneName == MochaLiveM.TimeZone);
                        MochaLiveM.TimeZoneId = TimeZoneDetails.TimeZoneId ?? 0;
                        MochaLiveM.TimeZoneDisplayName = TimeZoneDetails.DisplayName;
                    }
                    if (RemoteInterviewParentM.InterviewMode != 1)
                    {
                        if (string.IsNullOrEmpty(MochaLiveM.DyteMeetingId))
                        {
                            var result = apiCall.GetDyteApiDetails(MochaLiveM.Topic);
                            MochaLiveM.DyteMeetingId = result.data.meeting.id;
                            MochaLiveM.DyteRoomId = result.data.meeting.roomName;
                        }
                        else
                        {
                            apiCall.UpdateDyteApiDetails(MochaLiveM.Topic, MochaLiveM.DyteMeetingId);

                            using (SEOVellyEntities db = new SEOVellyEntities())
                            {
                                candidatesList = (from rim in db.RemoteInterviewMasters
                                                  join rip in db.RemoteInterviewParticipants
                                                  on rim.RemoteInterviewId equals rip.RemoteInterviewId
                                                  where rip.ParticipantRoleId == 2
                                                  && rim.RemoteInterviewParentId == MochaLiveM.RemoteInterviewParentId
                                                  && rim.Status == 1
                                                  select new HostEmailList
                                                  {
                                                      RemoteInterviewId = rim.RemoteInterviewId,
                                                      EmailAddress = rip.EmailAddress
                                                  }).ToList();
                            }
                        }
                    }
                    foreach (var candidateData in MochaLiveM.TimeSlots)
                    {
                        if (candidatesList.Count > 0)
                            candidatesList.RemoveAll(x => x.RemoteInterviewId == candidateData.RemoteInterviewId);

                        MochaLiveM.CandidateEmailID = candidateData.CandidateEmail;
                        MochaLiveM.FullName = candidateData.CandidateName;
                        MochaLiveM.RemoteInterviewId = candidateData.RemoteInterviewId;
                        MochaLiveM.TestInvitationId = candidateData.TestInvitationId;

                        var startDate1 = MochaLiveM.InterviewStartDateTime.ToString().Split(' ');
                        var startDate2 = startDate1[0] + " " + candidateData.TimeSlotFrom;
                        MochaLiveM.InterviewStartDateTime = Convert.ToDateTime(startDate2);

                        var endDate1 = MochaLiveM.InterviewStartDateTime.ToString().Split(' ');
                        var ensDate2 = endDate1[0] + " " + candidateData.TimeSlotTo;
                        MochaLiveM.InterviewEndDateTime = Convert.ToDateTime(ensDate2);

                        var scheduleInterview = IM_ScheduleBulkInterview(MochaLiveM, eventId);
                        candidateData.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                    }



                    if (candidatesList != null && candidatesList.Any())
                    {
                        CancelBulkCandidates(candidatesList, MochaLiveM);

                        // Update interview status to cancelled for each candidate on mongodb database
                        _ = new TalentFlowInterviewModel().UpdateInterviewStatusToCancelled(candidatesList);
                    }
                }

                return MochaLiveM;

            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/IM_BulkInterviewSchedule.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new MochaLiveModel();
        }

        public int IM_ScheduleBulkInterview(MochaLiveModel MochaLiveM, string eventId)
        {
            try
            {
                var hostemailidsarr = MochaLiveM.HostEmailID.Split(',');

                // update Schedule Interview
                if (MochaLiveM.RemoteInterviewId > 0)
                {
                    UpdateRemoteInterviewTables(MochaLiveM);
                }
                //Add Schedule Interview
                else
                {
                    InsertInRemoteInterviewTables(MochaLiveM);
                }
                LCIEvents.Scheduled(MochaLiveM.RemoteInterviewId, ApplState.AppEventEnvironment);
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/IM_ScheduleBulkInterview.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 1;
        }

        public int InsertInRemoteInterviewTables(MochaLiveModel MochaLiveM)
        {
            try
            {
                var hostemailidsarr = MochaLiveM.HostEmailID.Split(',');
                var endDateTime = DateTime.Now;
                if (MochaLiveM.IsBulkInvite)
                {
                    endDateTime = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, Convert.ToDateTime(MochaLiveM.InterviewEndDateTime));
                }

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    RemoteInterviewMaster Interview = new RemoteInterviewMaster();
                    Interview.InterviewName = Regex.Replace(MochaLiveM.Topic, @"[^a-zA-Z0-9-():_&+ ]+ ", "").Trim();
                    Interview.TestId = MochaLiveM.TestId;

                    Interview.Description = MochaLiveM.Description;
                    Interview.Duration = MochaLiveM.Duration;
                    Interview.InterviewCode = string.IsNullOrEmpty(MochaLiveM.InterviewCode) ? "0" : MochaLiveM.InterviewCode;
                    Interview.CustomerId = UserSession.CustomerId;
                    Interview.UserId = UserSession.UserId;
                    Interview.RemoteInterviewTypeId = MochaLiveM.Interviewtype;
                    Interview.StartDateTime = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, Convert.ToDateTime(MochaLiveM.InterviewStartDateTime));
                    Interview.EndDateTime = endDateTime;
                    Interview.TimeZoneId = MochaLiveM.TimeZoneId;
                    Interview.CreatedOn = DateTime.UtcNow;
                    Interview.Status = 1;
                    Interview.AttachPdf = MochaLiveM.IsBulkInvite == true ? 1 : MochaLiveM.AttachPDF;
                    Interview.TestInvitationId = MochaLiveM.TestInvitationId;

                    Interview.DyteMeetingId = MochaLiveM.DyteMeetingId;
                    Interview.DyteRoomId = MochaLiveM.DyteRoomId;

                    Interview.RemoteInterviewParentId = MochaLiveM.RemoteInterviewParentId;
                    Interview.CandidateCode = Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, 15);

                    db.RemoteInterviewMasters.Add(Interview);
                    db.SaveChanges();

                    if (string.IsNullOrEmpty(MochaLiveM.InterviewCode))
                    {
                        string EncrypInterviewID = IMEncryptDecrypt.Encrypt(Interview.RemoteInterviewId.ToString());
                        EncrypInterviewID = EncrypInterviewID.Remove(EncrypInterviewID.Length - 3, 3);

                        Interview.InterviewCode = EncrypInterviewID;
                        db.SaveChanges();

                        MochaLiveM.InterviewCode = EncrypInterviewID;
                    }
                    GenerateInterviewCode = MochaLiveM.InterviewCode;

                    MochaLiveM.CandidateLink = Interview.CandidateCode;

                    MochaLiveM.RemoteInterviewId = Interview.RemoteInterviewId;

                    if (hostemailidsarr.Length > 0 && hostemailidsarr != null)
                    {
                        foreach (var email in hostemailidsarr)
                        {
                            RemoteInterviewParticipant Host = new RemoteInterviewParticipant();
                            Host.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                            Host.EmailAddress = email;
                            Host.InterviewCode = MochaLiveM.InterviewCode;
                            Host.ParticipantRoleId = 1;
                            Host.InterviewJoinedAttempt = 0;
                            Host.AddedBy = UserSession.UserId;
                            Host.AddedOn = DateTime.UtcNow;
                            Host.Status = 1;
                            db.RemoteInterviewParticipants.Add(Host);
                            db.SaveChanges();
                        }
                    }
                    RemoteInterviewParticipant Candidate = new RemoteInterviewParticipant();
                    Candidate.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                    Candidate.EmailAddress = MochaLiveM.CandidateEmailID;
                    Candidate.FullName = MochaLiveM.FullName;
                    Candidate.InterviewCode = MochaLiveM.CandidateLink;
                    Candidate.ParticipantRoleId = 2;
                    Candidate.InterviewJoinedAttempt = 0;
                    Candidate.AddedBy = UserSession.UserId;
                    Candidate.AddedOn = DateTime.UtcNow;
                    Candidate.Status = 1;
                    db.RemoteInterviewParticipants.Add(Candidate);
                    db.SaveChanges();


                    if (MochaLiveM.SecondaryEmailID.Count > 0 && MochaLiveM.SecondaryEmailID != null)
                    {
                        foreach (var email in MochaLiveM.SecondaryEmailID)
                        {
                            RemoteInterviewParticipant SecondaryEmail = new RemoteInterviewParticipant();
                            SecondaryEmail.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                            SecondaryEmail.EmailAddress = email;
                            SecondaryEmail.InterviewCode = MochaLiveM.InterviewCode;
                            SecondaryEmail.ParticipantRoleId = 3;
                            SecondaryEmail.InterviewJoinedAttempt = 0;
                            SecondaryEmail.AddedBy = UserSession.UserId;
                            SecondaryEmail.AddedOn = DateTime.UtcNow;
                            SecondaryEmail.Status = 1;
                            db.RemoteInterviewParticipants.Add(SecondaryEmail);
                            db.SaveChanges();
                        }
                    }
                    RemoteInterviewSession session = new RemoteInterviewSession();
                    session.CustomerId = UserSession.CustomerId;
                    session.UserId = UserSession.UserId;
                    session.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                    session.SessionStatus = 0;
                    session.SessionDuration = 0;
                    session.RestartCount = 0;
                    db.RemoteInterviewSessions.Add(session);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/InsertDataInMasterTable.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 1;
        }

        public int UpdateRemoteInterviewTables(MochaLiveModel MochaLiveM)
        {
            try
            {
                var hostemailidsarr = MochaLiveM.HostEmailID.Split(',');
                var endDateTime = DateTime.Now;

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var InterviewMaster = db.RemoteInterviewMasters.FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId);

                    if (!MochaLiveM.IsBulkInvite)
                    {
                        DyteApiCall apiCall = new DyteApiCall();
                        apiCall.UpdateDyteApiDetails(MochaLiveM.Topic, InterviewMaster.DyteMeetingId);
                    }
                    else
                    {
                        endDateTime = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, Convert.ToDateTime(MochaLiveM.InterviewEndDateTime));
                    }

                    InterviewMaster.InterviewName = Regex.Replace(MochaLiveM.Topic, @"[^a-zA-Z0-9-():_&+ ]+ ", "").Trim();
                    InterviewMaster.TestId = MochaLiveM.TestId;
                    InterviewMaster.RemoteInterviewTypeId = MochaLiveM.Interviewtype;
                    InterviewMaster.Duration = MochaLiveM.Duration;
                    InterviewMaster.StartDateTime = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, Convert.ToDateTime(MochaLiveM.InterviewStartDateTime));
                    InterviewMaster.EndDateTime = endDateTime;
                    InterviewMaster.TimeZoneId = MochaLiveM.TimeZoneId;
                    InterviewMaster.ModifiedBy = UserSession.UserId;
                    InterviewMaster.ModifiedOn = DateTime.UtcNow;

                    //===Do not update MeetingId and RoomId after Update
                    //InterviewMaster.DyteMeetingId = result.data.meeting.id;
                    //InterviewMaster.DyteRoomId = result.data.meeting.roomName;
                    db.SaveChanges();

                    var InterviewSession = db.RemoteInterviewSessions.FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId);
                    InterviewSession.SessionStatus = 0;
                    InterviewSession.SessionDuration = 0;
                    InterviewSession.RestartCount = 0;
                    InterviewSession.StartedOn = null;
                    InterviewSession.RestaredOn = null;
                    InterviewSession.CompletedOn = null;
                    db.SaveChanges();

                    MochaLiveM.InterviewCode = InterviewMaster.InterviewCode;
                    MochaLiveM.CandidateLink = InterviewMaster.CandidateCode;

                    var HostEmailIds = db.RemoteInterviewParticipants.Where(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.ParticipantRoleId == 1 && x.Status == 1).ToList();
                    if (HostEmailIds.Count > 0 && HostEmailIds != null)
                    {
                        foreach (var email in HostEmailIds)
                        {
                            email.Status = 3;
                            db.SaveChanges();
                        }
                    }
                    if (hostemailidsarr.Length > 0 && hostemailidsarr != null)
                    {
                        foreach (var email in hostemailidsarr)
                        {
                            var ExistEmail = db.RemoteInterviewParticipants.FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.ParticipantRoleId == 1 && x.EmailAddress == email);
                            if (ExistEmail != null)
                            {
                                ExistEmail.EmailAddress = email;
                                ExistEmail.ModifiedBy = UserSession.UserId;
                                ExistEmail.ModifiedOn = DateTime.UtcNow;
                                ExistEmail.Status = 1;
                                db.SaveChanges();
                            }
                            else
                            {
                                RemoteInterviewParticipant updateHostEmails = new RemoteInterviewParticipant();
                                updateHostEmails.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                                updateHostEmails.EmailAddress = email;
                                updateHostEmails.InterviewCode = MochaLiveM.InterviewCode;
                                updateHostEmails.ParticipantRoleId = 1;
                                updateHostEmails.InterviewJoinedAttempt = 0;
                                updateHostEmails.AddedBy = UserSession.UserId;
                                updateHostEmails.AddedOn = DateTime.UtcNow;
                                updateHostEmails.Status = 1;
                                db.RemoteInterviewParticipants.Add(updateHostEmails);
                                db.SaveChanges();

                            }
                        }
                    }

                    var CandidateHost = db.RemoteInterviewParticipants.FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.ParticipantRoleId == 2);
                    CandidateHost.EmailAddress = MochaLiveM.CandidateEmailID;
                    CandidateHost.FullName = MochaLiveM.FullName;
                    CandidateHost.ModifiedBy = UserSession.UserId;
                    CandidateHost.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();

                    //Inactive Secondary email 
                    var SecondaryEmail = db.RemoteInterviewParticipants.Where(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.ParticipantRoleId == 3 && x.Status == 1).ToList();
                    if (SecondaryEmail.Count > 0 && SecondaryEmail != null)
                    {
                        foreach (var email in SecondaryEmail)
                        {
                            email.Status = 3;
                            db.SaveChanges();
                        }
                    }
                    if (MochaLiveM.SecondaryEmailID.Count > 0)
                    {
                        if (SecondaryEmail.Count > 0 && SecondaryEmail != null)
                        {
                            foreach (var email in MochaLiveM.SecondaryEmailID)
                            {
                                var ExistEmail = db.RemoteInterviewParticipants.FirstOrDefault(x => x.RemoteInterviewId == MochaLiveM.RemoteInterviewId && x.ParticipantRoleId == 3 && x.EmailAddress == email);
                                if (ExistEmail != null)
                                {
                                    ExistEmail.EmailAddress = email;
                                    ExistEmail.ModifiedBy = UserSession.UserId;
                                    ExistEmail.ModifiedOn = DateTime.UtcNow;
                                    ExistEmail.Status = 1;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    RemoteInterviewParticipant updateSecondaryEmail = new RemoteInterviewParticipant();
                                    updateSecondaryEmail.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                                    updateSecondaryEmail.EmailAddress = email;
                                    updateSecondaryEmail.InterviewCode = MochaLiveM.InterviewCode;
                                    updateSecondaryEmail.ParticipantRoleId = 3;
                                    updateSecondaryEmail.InterviewJoinedAttempt = 0;
                                    updateSecondaryEmail.AddedBy = UserSession.UserId;
                                    updateSecondaryEmail.AddedOn = DateTime.UtcNow;
                                    updateSecondaryEmail.Status = 1;
                                    db.RemoteInterviewParticipants.Add(updateSecondaryEmail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            foreach (var email in MochaLiveM.SecondaryEmailID)
                            {
                                RemoteInterviewParticipant updateSecondaryEmail = new RemoteInterviewParticipant();
                                updateSecondaryEmail.RemoteInterviewId = MochaLiveM.RemoteInterviewId;
                                updateSecondaryEmail.EmailAddress = email;
                                updateSecondaryEmail.InterviewCode = MochaLiveM.InterviewCode;
                                updateSecondaryEmail.ParticipantRoleId = 3;
                                updateSecondaryEmail.InterviewJoinedAttempt = 0;
                                updateSecondaryEmail.AddedBy = UserSession.UserId;
                                updateSecondaryEmail.AddedOn = DateTime.UtcNow;
                                updateSecondaryEmail.Status = 1;
                                db.RemoteInterviewParticipants.Add(updateSecondaryEmail);
                                db.SaveChanges();
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/MochaLiveModel.cs/UpdateRemoteInterviewTables.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return 1;
        }

        public List<MochaLiveModel> IM_BulkInterviewDetails(long id)
        {
            try
            {
                List<MochaLiveModel> interviewDetails = new List<MochaLiveModel>();
                List<long> remoteInterviewIds = new List<long>();
                MochaLiveDCL dcl = new MochaLiveDCL();

                DataTable MyInterviewsDataTable = dcl.IM_GetBulkInterviewDetails(id);
                if (MyInterviewsDataTable.Rows.Count > 0)
                {
                    interviewDetails = (from code in MyInterviewsDataTable.AsEnumerable()
                                        select new MochaLiveModel()
                                        {
                                            RemoteInterviewParentId = Convert.ToInt64(code.Field<long>("RemoteInterviewParentId")),
                                            RemoteInterviewId = Convert.ToInt64(code.Field<long>("RemoteInterviewId")),
                                            Duration = Convert.ToInt16(code.Field<int>("Duration")),
                                            CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("CreatedOn")))) ?? "",
                                            Topic = code.Field<string>("InterviewName").ToString(),
                                            HostEmailID = code.Field<string>("HostEmailAddress").ToString(),
                                            SecondaryEmail = code.Field<string>("GuestEmailAddress").ToString(),
                                            StartDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("StartDateTime")))) ?? "",
                                            EndDateTimeString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(code.Field<DateTime>("EndDateTime")))) ?? "",
                                            CandidateEmailID = code.Field<string>("CandidateEmailAddress").ToString(),
                                            DyteMeetingId = code.Field<string>("DyteMeetingId").ToString(),
                                            TimeZoneId = Convert.ToInt64(code.Field<long>("TimeZoneId")),
                                            InterviewMode = Convert.ToInt32(code.Field<byte>("InterviewMode")),
                                            InterviewDescription = code.Field<string>("InterviewDescription") != null ? code.Field<string>("InterviewDescription").ToString() : string.Empty,
                                            FullName = code.Field<string>("FullName")
                                        }).ToList();
                }
                return interviewDetails;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Model/MochaLiveModel.cs/IM_BulkInterviewDetails.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new List<MochaLiveModel>();
        }

        public int CancelBulkCandidates(List<HostEmailList> candidates, MochaLiveModel MochaLiveM)
        {
            var sendCancelMail = 0;
            try
            {
                foreach (var item in candidates)
                {
                    MochaLiveM.RemoteInterviewId = item.RemoteInterviewId;
                    MochaLiveM.CandidateEmailID = item.EmailAddress;

                    MochaLiveM = UpdateCancelStatus(MochaLiveM);

                    sendCancelMail = SendCancelInterviewMailToAllParticipant(MochaLiveM);

                    LCIEvents.Cancelled(item.RemoteInterviewId, ApplState.AppEventEnvironment);
                }
                return sendCancelMail;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Model/MochaLiveModel.cs/CancelBulkCandidates.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return sendCancelMail;
        }

        public MochaLiveModel UpdateCancelStatus(MochaLiveModel candidates)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var remoteMaster = db.RemoteInterviewMasters.FirstOrDefault(x => x.RemoteInterviewId == candidates.RemoteInterviewId);
                    remoteMaster.Status = 3;
                    remoteMaster.ModifiedBy = UserSession.UserId;
                    remoteMaster.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();

                    //db.RemoteInterviewParticipants.Where(x => x.RemoteInterviewId == candidates.RemoteInterviewId && x.Status == 1).ToList()
                    //    .ForEach(x =>
                    //    {
                    //        x.Status = 3;
                    //        x.ModifiedBy = UserSession.UserId;
                    //        x.ModifiedOn = DateTime.UtcNow;
                    //    });
                    //db.SaveChanges();

                    var remoteSession = db.RemoteInterviewSessions.FirstOrDefault(x => x.RemoteInterviewId == candidates.RemoteInterviewId);
                    remoteSession.SessionStatus = 4;
                    db.SaveChanges();

                    candidates.InterviewStartDateTime = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(remoteMaster.StartDateTime));
                }
                return candidates;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Model/MochaLiveModel.cs/UpdateCancelStatus.Exception-UserId = " + UserSession.UserId + " : " + ex.ToString());
            }
            return new MochaLiveModel();
        }
        #endregion
    }
    public class MochaLiveTestsCountModel
    {
        public int AllTestCount { get; set; }

        public int InactiveCount { get; set; }

        public int PublishTestsCount { get; set; }
        public int DraftTestsCount { get; set; }
    }
    public class MochaLiveWrapperModel
    {
        public int recordsTotal { get; set; }
        public List<MochaLiveModel> MochaLiveModel { get; set; }

    }

    public class InterviewResultWrapperModel
    {
        public int recordsTotal { get; set; }
        public List<MochaLiveModel> InterveiwResultModel { get; set; }

    }

    public class HostEmailList
    {
        public long RemoteInterviewParticipantId { get; set; }
        public string EmailAddress { get; set; }
        public long RemoteInterviewId { get; set; }
    }

    //Added by viveka on 14/02/2023 for Quick Interview
    public partial class RemoteInterviewParentModel
    {
        public long RemoteInterviewParentId { get; set; }
        public long RemoteInterviewId { get; set; }
        public string Topic { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedOnString { get; set; }
        public int Status { get; set; }
        public int InvitationCount { get; set; }
        public int ReportsCount { get; set; }
        public int InterviewType { get; set; }
        public long TestId { get; set; }
        public string EmailId { get; set; }
        public string ScoreParameterData { get; set; }
        public byte IsEditable { get; set; }
        public bool IsBulkInvite { get; set; }

        public int RemoteInterviewIdVerification { get; set; }

        public int ShowWindowViolationPopup { get; set; }
        /// <summary>
        /// Get and sets test name for AI-Logicbox if any otherwise returns empty
        /// </summary>
        public string TestName { get; set; }

        //Added by Divya on 31/10/2023 for bulk interview mode
        public int InterviewMode { get; set; }
        public string InterviewDescription { get; set; }
    }
    public class RemoteInterviewParentWrapperModel
    {
        public List<RemoteInterviewParentModel> parentInterviewModel { get; set; }
        public int totalRecords { get; set; }

        public int AllInterviewCount { get; set; }
        public int CodingInterviewCount { get; set; }
        public int WhiteboardingInterviewCount { get; set; }
        public int AILogicboxInterviewCount { get; set; }
        public int CampusInterviewCount { get; set; }
        public int ActiveInterviewCount { get; set; }
        public int InactiveInterviewCount { get; set; }
    }
    public class InterviewDetailModel
    {
        public long RemoteInterviewParentId { get; set; }
        public string TopicName { get; set; }
    }
    public class ScoreParameterModel
    {
        public long RemoteInterviewParameterId { get; set; }
        public long RemoteInterviewParentId { get; set; }

        public long ParameterId { get; set; }
        public string ParameterName { get; set; }

        public double? Points { get; set; }

        //public decimal InterviewPoints { get; set; }

        public int Status { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

        public long CreatedBy { get; set; }
        public long ModifiedBy { get; set; }
    }

    //Added by Viveka on 15/03/2023 for Bulk Interview
    public class TimeSlotDetails
    {
        public string TimeSlotFrom { get; set; }
        public string TimeSlotTo { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public long RemoteInterviewId { get; set; }
        public long TestInvitationId { get; set; }
        public int Break { get; set; }
    }
}