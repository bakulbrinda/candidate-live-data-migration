using ExcelDataReader;
using im.events;
using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.Areas.InviteCandidateLink.Models;
using iMocha.Web.EDCL;
using OfficeOpenXml;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using System.Configuration;
using System.Xml.Linq;

namespace iMocha.Web.Models
{
    public class InviteModel
    {
        StringBuilder MailFormat;

        string testAssessmentEmailTemplateFooter = "%3Ctable%20cellpadding%3D%220%22%20cellspacing%3D%220%22%20style%3D%22background-position%3A%20initial%3B%20background-size%3A%20initial%3B%20background-repeat%3A%20initial%3B%20background-attachment%3A%20initial%3B%20background-origin%3A%20initial%3B%20background-clip%3A%20initial%3B%20background-color%3A%20rgba%28248%2C%20248%2C%20250%2C%201%29%3B%20width%3A%20100%25%3B%20border-collapse%3A%20collapse%22%3E%0A%3Ctbody%3E%0A%3Ctr%3E%0A%3Ctd%3E%0A%3Ctable%20align%3D%22center%22%20cellpadding%3D%220%22%20cellspacing%3D%220%22%20style%3D%22width%3A%20100%25%3B%20max-width%3A%20600px%3B%20border%3A%20none%3B%20border-spacing%3A%200%3B%20margin%3A%200%20auto%2030px%3B%20background-position%3A%20initial%3B%20background-size%3A%20initial%3B%20background-repeat%3A%20initial%3B%20background-attachment%3A%20initial%3B%20background-origin%3A%20initial%3B%20background-clip%3A%20initial%3B%20background-color%3A%20rgba%28255%2C%20255%2C%20255%2C%201%29%22%3E%0A%3Ctbody%3E%0A%3Ctr%3E%0A%3Ctd%20style%3D%22width%3A%20100%25%3B%20padding%3A%200%2030px%2030px%22%3E%0A%3Ctable%20cellpadding%3D%220%22%20cellspacing%3D%220%22%20style%3D%22width%3A%20100%25%22%3E%0A%3Ctbody%3E%0A%3Ctr%3E%0A%3Ctd%3E%0A%3Cp%20style%3D%22margin%3A24px%200px%200px%200px%3Bfont-size%3A16px%3Bfont-family%3A%20Helvetica%2CVerdana%2C%20Arial%2Csans-serif%3B%20color%3A%20%23444%3B%20line-height%3A%2028.8px%3B%22%3EFollow%20the%20steps%20to%20complete%20your%20assessment%3C%2Fp%3E%0A%3Cp%20style%3D%22margin%3A16px%200px%200px%200px%3Bfont-size%3A16px%3Bfont-family%3AHelvetica%2CVerdana%2C%20Arial%2Csans-serif%3B%20%20color%3A%20%23444%3B%20line-height%3A25.2px%3B%22%3E1.%20Log%20in%20to%20the%20Talent%20Portal%20-%20%3Ca%20href%3D%22%7BTALENTPORTALURL%7D%22%20style%3D%22font-family%3AHelvetica%2CVerdana%2C%20Arial%2Csans-serif%3Bcolor%3A%230800FF%3Btext-decoration%3Anone%3B%22%20target%3D%22_blank%22%3E%7BTALENTPORTALURL%7D%3C%2Fa%3E%3Cbr%20%2F%3E%0A2.%20Navigate%20to%20the%20%26quot%3BMy%20Assessment%26quot%3B%20tab%3Cbr%20%2F%3E%0A3.%20Please%20take%20the%20assigned%20assessment%20%3A%20%3Cspan%20style%3D%22margin%3A16px%200px%200px%200px%3Bfont-size%3A16px%3Bfont-family%3AHelvetica%2CVerdana%2C%20Arial%2Csans-serif%3B%20color%3A%20%23444%3B%20line-height%3A%2025.2px%3Bfont-weight%3Abold%22%3E%7BTEST_ALIAS_NAME%7D%3C%2Fspan%3E%3C%2Fp%3E%0A%3C%2Ftd%3E%0A%3C%2Ftr%3E%0A%3C%2Ftbody%3E%0A%3C%2Ftable%3E%0A%3C%2Ftd%3E%0A%3C%2Ftr%3E%0A%3C%2Ftbody%3E%0A%3C%2Ftable%3E%0A%3C%2Ftd%3E%0A%3C%2Ftr%3E%0A%3C%2Ftbody%3E%0A%3C%2Ftable%3E";
        #region Properties
        public DateTime StartDateForInvitation { get; set; }
        public DateTime EndDateForInvitation { get; set; }
        public int isProctoring { get; set; }
        public string StakeHolderEmailId { get; set; }
        public List<string> CandidateId { get; set; }
        public long TestLinkId { get; set; }
        public long TestId { get; set; }
        public string TestName { get; set; }
        public int Duration { get; set; }
        public string AccessKey { get; set; }
        public int IsInviteCandidate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public DateTime StartDateForMicrosite { get; set; }
        public DateTime EndDateForMicrosite { get; set; }

        public DateTime StartTimeForMicrosite { get; set; }
        public DateTime EndTimeForMicrosite { get; set; }

        public string TimeZone { get; set; }
        public List<string> EmailId { get; set; }
        public string CandidateEmail { get; set; }
        public DateTime InvitedOn { get; set; }
        public string TestStatus { get; set; }
        public int AllCount { get; set; }
        public int PassCount { get; set; }
        public bool IsRemind { get; set; }
        public int ReminderFrequency { get; set; }
        public int NoOfReminders { get; set; }
        public int TestLink { get; set; }
        public DateTime InvStartDateTime { get; set; }
        public DateTime InvEndDateTime { get; set; }
        public string TestURL { get; set; }
        public long TestInvitationId { get; set; }
        public string InvitationMailTemplate { get; set; }
        public string Tag { get; set; }
        public int AccessTime { get; set; }
        public int PauseStatus { get; set; }
        public string LinkName { get; set; }
        public string StartDateString { get; set; }
        public string EndDateString { get; set; }
        public string StartTimeString { get; set; }
        public DateTime? ReminderDate { get; set; }
        public string ReminderDateString { get; set; }
        public string EndTimeString { get; set; }
        public string AccessTimeString { get; set; }
        public int IdVerification { get; set; }    //Added By Viveka on 2/05/22 for Veriff ID Verification
        public int SafeAssessmentBrowser { get; set; }    //Added By Viveka on 25/05/22 for Safe Assessment Browser

        public Guid CampusId { get; set; }//added by dewanshu for Microsite Invitation

        public string SelectedRecordForInvitationList { get; set; }//added by dewanshu for Microsite Invitation

        public int ProctoringType { get; set; }//added by dewanshu for Microsite Invitation

        public string SendEmailToStakeHolder { get; set; }//added by dewanshu for Microsite Invitation

        public int AccessTimeInDays { get; set; }//added by dewanshu for Microsite Invitation
        public List<string> CandidatePhoto { get; set; } = new List<string>(); //added by Divya for Microsite Candidate Photo

        public int ImageProctoring { get; set; }
        public int VideoProctoring { get; set; }
        public int ScreenRecordingProctoring { get; set; }

        //Added by viveka on 14/10/2021 for bulk invite
        DataTable firstTable;
        DataTable logDT;
        public string sheetName = string.Empty;
        public int IsBulkInvite { get; set; }
        //CloudBlockBlob BlobReference = null;
        //CloudBlockBlob BlobFileReference = null;

        
        #endregion

        #region Constructor

        public InviteModel()
        {
            TestName = "";
            AccessKey = "";
            List<string> EmailId = new List<string>();
            CandidateEmail = "";
            TestStatus = "";
            InvitationMailTemplate = "";

            MailFormat = new StringBuilder();

            MailFormat.Append("<?xml version='1.0' encoding='utf-8' ?>");
            MailFormat.Append("<Mail>");
            MailFormat.Append("<Content>");
            MailFormat.Append("&lt;table cellpadding=&quot;0&quot; cellspacing=&quot;0&quot; style=&quot;background:#f8f8fa;width:100%;border-collapse:collapse;&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;table cellpadding=&quot;0&quot; cellspacing=&quot;0&quot; style=&quot;width:100%;max-width:600px;border:none;border-spacing:0;margin:30px auto;background:#fff;margin-top:0px;&quot;align=&quot;center&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;width:100%;padding:0px 30px 30px 30px;&quot;&gt;");
            MailFormat.Append("&lt;table cellpadding=&quot;0&quot; cellspacing=&quot;0&quot; style=&quot;width:100%;&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;width:100%;&quot;&gt;");
            MailFormat.Append("&lt;div style=&quot;width:100%;font-size: 18px;font-weight:600;margin:0px 0px 4px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;&quot;&gt;");
            MailFormat.Append("Assessment Details");
            MailFormat.Append("&lt;/div&gt;");

            //need to hide and show this part
            MailFormat.Append("&lt;IdVerificationBlock&gt;");//this is added here as a flag by using which we will hide/show idverification block and this will not impact ui because this is removed dynamically
            MailFormat.Append("&lt;div style=&quot;width:100%;line-height:25.2px;margin-top:10px;&quot;&gt;");
            MailFormat.Append("&lt;span style=&quot;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;font-size:16px;&quot;&gt;");
            MailFormat.Append("This test requires ID verification. Remember to keep handy an original copy of any one government issued photo ID - Driver’s License/ Passport/ ID Card, etc.");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/div&gt;");
            MailFormat.Append("&lt;/IdVerificationBlock&gt;");//this is added here as a flag by using which we will hide/show idverification block and this will not impact ui because this is removed dynamically
            //need to hide and show this part

            //need to hide and show this part
            MailFormat.Append("&lt;SystemCheckBlock&gt;");//this is added here as a flag by using which we will hide/show system-check block and this will not impact ui because this is removed dynamically
            MailFormat.Append("&lt;div style=&quot;width:100%;line-height:28.8px;margin-top:10px;&quot;&gt;");
            MailFormat.Append("&lt;span class=&quot;display: inline-block&quot; style=&quot;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;font-size:16px;&quot;&gt;");
            MailFormat.Append("We recommend you to perform a quick system check for a seamless test experience. ");
            MailFormat.Append("&lt;img src=&quot;https://imdatastorage.blob.core.windows.net/customer/imocha/videoicon.png&quot; style=&quot;vertical-align:middle;display: inline-block;&quot; alt=&quot;video-icon&quot;&gt;&#160;");
            MailFormat.Append("&lt;a href=&quot;{12}&quot; style=&quot;font-weight:600;color: #1084C6;font-size:16px;&quot; target=&quot;_blank&quot;&gt;");

            MailFormat.Append("check system now.");
            MailFormat.Append("&lt;/a&gt;");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/div&gt;");
            MailFormat.Append("&lt;/SystemCheckBlock&gt;");//this is added here as a flag by using which we will hide/show system-check block and this will not impact ui because this is removed dynamically
            //need to hide and show this part

            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;p style=&quot;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("Assessment name: &lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;{0}&lt;/span&gt;");
            MailFormat.Append("&lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;p style=&quot;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("Duration: &lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;{1} minutes&lt;/span&gt;");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;table cellpadding=&quot;0&quot; cellspacing=&quot;0&quot; style=&quot;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;min-width:77px;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;vertical-align:top&quot;&gt;");
            MailFormat.Append("Test start:");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;td style=&quot;vertical-align:bottom&quot;&gt;");
            MailFormat.Append("&lt;span style=&quot;float: left;margin-right:5px;font-weight: 600;opacity:1!important;color: #444;font-family:Helvetica,Verdana, Arial,sans-serif;font-size:16px;margin: 0px 8px 0px 0px;&quot;&gt;");
            MailFormat.Append("{7}, {8}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;span style=&quot;float: left;font-size:14px;color: #444;font-family: Helvetica,Verdana, Arial,sans-serif;margin-top:2px;&quot;&gt; ");
            MailFormat.Append("{11}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;table cellpadding=&quot;0&quot; cellspacing=&quot;0&quot; style=&quot;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");

            MailFormat.Append("&lt;td style=&quot;min-width:79px;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;vertical-align:top&quot;&gt;");
            MailFormat.Append("Test ends:");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;td style=&quot;vertical-align:bottom&quot;&gt;");
            MailFormat.Append("&lt;span style=&quot;float: left;margin-right:5px;font-weight: 600;opacity:1!important;float: left;color: #444;font-family: Helvetica,Verdana, Arial,sans-serif;font-size:16px;margin: 0px 8px 0px 0px;&quot;&gt;");
            MailFormat.Append("{9}, {10}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;span style=&quot;float: left;font-size:14px;color: #444;font-family: Helvetica,Verdana, Arial,sans-serif;float: left;margin-top:2px;&quot;&gt; ");
            MailFormat.Append("{11}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;hr style=&quot;border:0.5px solid #f0f2f3;margin:24px 0px;&quot;&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;table border=&quot;0&quot; cellspacing=&quot;0&quot; cellpadding=&quot;0&quot; align=&quot;center&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td align=&quot;center&quot; style=&quot;border-radius: 4px; background-color:#55B40B;&quot;&gt;");
            MailFormat.Append("&lt;a href=&quot;{2}&quot; target=&quot;_blank&quot; style=&quot;font-size: 18px; font-family:Helvetica,Verdana, Arial,sans-serif;color: #ffffff; font-weight: bold; text-decoration: none;border-radius: 4px; padding: 10px 95px; border: 1px solid #55B40B; display: inline-block;&quot;&gt;");
            MailFormat.Append("Take test");
            MailFormat.Append("&lt;/a&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;table border=&quot;0&quot; cellspacing=&quot;0&quot; cellpadding=&quot;0&quot; align=&quot;center&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;text-align: center;&quot;&gt;");
            MailFormat.Append("&lt;p style=&quot;margin:12px 0px;font-size: 16px; font-family:Helvetica,Verdana, Arial,sans-serif; line-height: 28.8px;margin:14px 0px;color: #444;&quot;&gt;");
            MailFormat.Append("or");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;a href=&quot;{2}&quot; style=&quot;font-weight:600;color:#1084C6;font-size:14px; font-family:Helvetica,Verdana, Arial,sans-serif&quot;&gt;");
            MailFormat.Append("{2}");
            MailFormat.Append("&lt;/a&gt;&lt;/td&gt;&lt;/tr&gt;&lt;/table&gt;");
            MailFormat.Append("&lt;/td&gt;&lt;/tr&gt;&lt;/table&gt;");
            MailFormat.Append("&lt;/td&gt;&lt;/tr&gt;&lt;/table&gt;");
            MailFormat.Append("</Content>");
            MailFormat.Append("<smtp>smtp.sendgrid.net</smtp>");
            MailFormat.Append("<id>iMocha</id>");
            MailFormat.Append("<password>interview1234</password>");
            MailFormat.Append("</Mail>");
        }

        #endregion

        #region Methods

        public InviteModelList IM_GetInvitationListForTestId(long UserId, string CustomTestURL)
        {
            try
            {
                if (this.TestId > 0)
                {


                    DataTable InvitationListDataTable = new DataTable();
                    InviteDCL InviteDC = new InviteDCL();
                    string TestName = "", Accesskey = "", TestURL = "";
                    int AllCount = 0, PassCount = 0;

                    InvitationListDataTable = InviteDC.IM_GetCandidateListForTestId(this.TestId, out TestName, out Accesskey, out AllCount, out PassCount, out TestURL);

                    if (InvitationListDataTable != null)
                    {
                        InviteModelList Model = new InviteModelList();

                        Model.TestId = TestId;
                        Model.TestName = TestName;
                        Model.Accessskey = Accesskey;
                        Model.AllCount = AllCount;
                        Model.PassCount = PassCount;
                        Model.TestURL = TestURL;

                        if (string.IsNullOrEmpty(Model.TestURL)) Model.TestURL = CustomTestURL;

                        //Validation: if test url dose not contains http then add it.
                        if (!Model.TestURL.Contains("http")) Model.TestURL = "http://" + Model.TestURL;

                        if (Model.TestURL.LastIndexOf('/') == (Model.TestURL.Count() - 1)) Model.TestURL = Model.TestURL.Remove(Model.TestURL.LastIndexOf('/'), 1);


                        List<InviteModel> CandidateList = new List<InviteModel>();

                        if (InvitationListDataTable.Rows.Count > 0)
                        {
                            InviteModel m;
                            foreach (DataRow dr in InvitationListDataTable.Rows)
                            {
                                m = new InviteModel();
                                m.CandidateEmail = dr["CandidateEmail"].ToString();
                                m.InvitedOn = Convert.ToDateTime(dr["SentOn"]);// Candidate.Field<DateTime>("SentOn"),
                                m.TestStatus = dr["TestStatus"].ToString();// Candidate.Field<string>("TestStatus"),
                                m.TimeZone = dr["TimezoneName"].ToString();//Candidate.Field<string>("TimezoneName"),
                                m.AccessTime = Convert.ToInt16(dr["AccessTime"]);
                                m.PauseStatus = Convert.ToInt16(dr["PauseStatus"]);
                                m.LinkName = dr["LinkName"].ToString();
                                m.ReminderDate = dr["ReminderDate"] == DBNull.Value ? null : (DateTime?)(dr["ReminderDate"]);



                                string TimeZoneName = dr["TimezoneName"].ToString();
                                m.ReminderDateString = (m.ReminderDate == null ? "" : IMTimeZone.ConvertUTCToTimeZone(m.TimeZone, m.ReminderDate ?? new DateTime()).ToString("dd-MMM-yyyy hh:mm tt"));

                                DateTime SDate;
                                DateTime EDate;
                                TimeSpan? Stime;
                                TimeSpan? ETime;

                                if (m.AccessTime == 0)
                                {
                                    m.AccessTimeString = "AnyTime";
                                }

                                if (m.AccessTime == 1 || m.AccessTime == 2)
                                {
                                    if (dr["StartDate"] != DBNull.Value && dr["StartTime"] != null)
                                    {
                                        SDate = Convert.ToDateTime(dr["StartDate"]);
                                        Stime = InviteCandidateModel.StringToTimeSpan(dr["StartTime"].ToString(), UserId);

                                        SDate = SDate.Date + (TimeSpan)Stime;

                                        m.StartDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, SDate);
                                        m.StartDateString = m.StartDate.ToString("dd-MMM-yyyy");
                                        m.StartTimeString = m.StartDate.ToString("hh:mm tt");
                                    }
                                    if (dr["EndDate"] != DBNull.Value && dr["EndTime"] != DBNull.Value)
                                    {
                                        EDate = Convert.ToDateTime(dr["EndDate"]);
                                        ETime = InviteCandidateModel.StringToTimeSpan(dr["EndTime"].ToString(), UserId);

                                        EDate = EDate.Date + (TimeSpan)ETime;
                                        m.EndDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, EDate);
                                        m.EndDateString = m.EndDate.ToString("dd-MMM-yyyy");
                                        m.EndTimeString = m.EndDate.ToString("hh:mm tt");

                                    }
                                }

                                if (m.AccessTime == 1)
                                {
                                    m.AccessTimeString = m.StartDateString + " " + m.StartTimeString + " to " + m.EndDateString + " " + m.EndTimeString + " (" + m.TimeZone + ")";
                                }
                                else if (m.AccessTime == 2)
                                {

                                    m.AccessTimeString = m.StartDateString + " to " + m.EndDateString + " between " + m.StartTimeString + " - " + m.EndTimeString + " (" + m.TimeZone + ")";
                                }

                                if (m.PauseStatus == 3)
                                {
                                    m.AccessTimeString = "Inactive Test Link";
                                }

                                m.TestInvitationId = Convert.ToInt64(dr["TestInvitationId"]);
                                CandidateList.Add(m);

                            }
                        }
                        Model.InviteList = CandidateList;
                        return Model;
                    }



                }

            }

            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_GetInvitationListForTestId.Exception- TestId = " + TestId + " : " + Ex.ToString());
            }

            return null;
        }

        public InviteModel IM_GetInvitationDetailForTestId()
        {
            try
            {
                DataTable InvitationDetailDataTable = new DataTable();
                InviteDCL InviteDC = new InviteDCL();

                if (this.TestId > 0)
                {
                    SharedTest ShareTst = new SharedTest();
                    ShareTst.TestId = this.TestId;
                    ShareTst.AssignTestAcessToSession();

                    int AllCount = 0, PassCount = 0;
                    InvitationDetailDataTable = InviteDC.IM_GetInvitationDetailForTestId(this.TestId, out AllCount, out PassCount);

                    if (InvitationDetailDataTable != null)
                    {
                        InviteModel InviteM = new InviteModel();

                        InviteM.TestId = Convert.ToInt64(InvitationDetailDataTable.Rows[0]["TestId"]);
                        InviteM.TestName = InvitationDetailDataTable.Rows[0]["TestName"].ToString();
                        InviteM.Duration = Convert.ToInt32(InvitationDetailDataTable.Rows[0]["Duration"]);
                        InviteM.AccessKey = InvitationDetailDataTable.Rows[0]["AccessKey"].ToString();
                        InviteM.AllCount = AllCount;
                        InviteM.PassCount = PassCount;
                        InviteM.IsInviteCandidate = Convert.ToInt32(InvitationDetailDataTable.Rows[0]["InvitesCandidate"]);
                        if (InvitationDetailDataTable.Rows[0]["StartDateTime"] != null && InvitationDetailDataTable.Rows[0]["StartDateTime"].ToString().Trim() != "")
                        {
                            InviteM.StartDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(InvitationDetailDataTable.Rows[0]["StartDateTime"]));
                        }

                        if (InvitationDetailDataTable.Rows[0]["EndDateTime"] != null && InvitationDetailDataTable.Rows[0]["EndDateTime"].ToString().Trim() != "")
                        {
                            InviteM.EndDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(InvitationDetailDataTable.Rows[0]["EndDateTime"]));
                        }

                        InviteM.TestURL = InvitationDetailDataTable.Rows[0]["CustomURL"].ToString().Trim();

                        if (string.IsNullOrEmpty(InviteM.TestURL)) InviteM.TestURL = UserSession.CustomTestURL;

                        //Validation: if test url dose not contains http then add it.
                        if (!InviteM.TestURL.Contains("http")) InviteM.TestURL = "http://" + InviteM.TestURL;

                        if (InviteM.TestURL.LastIndexOf('/') == (InviteM.TestURL.Count() - 1)) InviteM.TestURL = InviteM.TestURL.Remove(InviteM.TestURL.LastIndexOf('/'), 1);

                        return InviteM;
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_GetInvitationDetailForTestId.Exception- TestId = " + TestId + " : " + Ex.ToString());
            }

            return null;
        }

        public int IM_InsUp_InvitationDetailsForTestid(int Option)
        {
            try
            {
                if (this.TestId > 0)
                {

                    InviteDCL InviteDC = new InviteDCL();

                    StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
                    EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);

                    int Result = InviteDC.IM_InsUp_InvitationDetailsForTestid(StartDate, EndDate, TestId, IsInviteCandidate, Option);

                    return Result;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_InsUp_InvitationDetailsForTestid.Exception- TestId = " + TestId + " : " + Ex.ToString());
                return -1; // Exception
            }
            return -2; // If TestId is less tahn 0
        }

        public string[] IM_SendInvitations(long UserId, long CustomerId, string CompanyName, string CustomTestURL, string LoginEmailId)
        {
            string path = string.Empty;
            List<KeyValuePair<string, string>> Result = new List<KeyValuePair<string, string>>();
            string[] str = new string[4];
            try
            {
                Result = Mail(UserId, CustomerId, CompanyName, CustomTestURL, LoginEmailId);

                StringBuilder sb = new StringBuilder();
                if (Result.Count > 0)
                {
                    if (Result[0].Value != "")
                    {
                        str[0] = Result[0].Value.Replace(",", ", ");
                    }
                    if (Result[1].Value != "")
                    {
                        str[1] = Result[1].Value.Replace(",", "<br/>");
                    }
                    if (Result[2].Value != "")
                    {
                        str[2] = Result[2].Value.Replace(",", "<br/>");
                    }
                    if (Result[3].Value != "")
                    {
                        str[3] = Result[3].Value.Replace(",", "<br/>");
                    }
                }
                else
                {
                    str[0] = Result[0].Value.Replace("DB error", "<br/>");
                }

                return str;

            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_SendInvitations.exception = " + ex.ToString());
                return new string[] { };
            }
        }

        public string[] SendInvitationsForMicrosite(long UserId, long CustomerId, string CompanyName, string CustomTestURL, string LoginEmailId)
        {
            string path = string.Empty;
            List<KeyValuePair<string, string>> Result = new List<KeyValuePair<string, string>>();
            string[] str = new string[4];
            try
            {
                Result = MailForMicrosite(UserId, CustomerId, CompanyName, CustomTestURL, LoginEmailId);

                StringBuilder sb = new StringBuilder();
                if (Result.Count > 0)
                {
                    if (Result[0].Value != "")
                    {
                        str[0] = Result[0].Value.Replace(",", ", ");
                    }
                    if (Result[1].Value != "")
                    {
                        str[1] = Result[1].Value.Replace(",", "<br/>");
                    }
                    if (Result[2].Value != "")
                    {
                        str[2] = Result[2].Value.Replace(",", "<br/>");
                    }
                    if (Result[3].Value != "")
                    {
                        str[3] = Result[3].Value.Replace(",", "<br/>");
                    }
                }
                else
                {
                    str[0] = Result[0].Value.Replace("DB error", "<br/>");
                }

                return str;

            }

            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/SendInvitationsForMicrosite.exception = " + ex.ToString());
                return new string[] { };
            }

        }

        /// <summary>
        /// Create Xml From Emails
        /// </summary>
        /// <param name="emailIds">List email ids</param>
        /// <param name="invitationModeId">Invitation Mode Id</param>
        /// <param name="statusId">Status Id</param>
        /// <returns>Returns xml string doe emails</returns>
        private static string CreateXmlFromEmails(List<string> emailIds, int invitationModeId, int statusId)
        {
            string toEmails = string.Empty;
            if (emailIds != null && emailIds.Any())
            {
                var xmlInvitations = new XElement("Invitations",
                            from Id in emailIds
                            select new XElement("Inv",
                                    new XAttribute("EmailId", Id),
                                    new XAttribute("InvMode", invitationModeId),
                                    new XAttribute("StatusId", statusId)
                                           ));
                toEmails = xmlInvitations.ToString(SaveOptions.DisableFormatting);
            }
            return toEmails;
        }

        private List<KeyValuePair<string, string>> Mail(long UserId, long CustomerId, string CompanyName, string CustomTestURL, string LoginEmailId)
        {
            StringBuilder sb = new StringBuilder();
            string NotAppearedCandidate = "";

            try
            {
                string TestLink = "";
                string SupportMailId = "";
                //TODO : We can remove that
                if (CompanyName == "Nihilent")
                {
                    TestLink = "http://interviews.nihilent.com";
                    SupportMailId = "manish.bharade@nihilent.com";
                }
                else
                {
                    if (this.TestLink == 0)
                    {
                        TestLink = CustomTestURL + "AuthenticateKey?id=";
                        SupportMailId = "support@imocha.io";
                    }
                    else
                    {
                        if (CustomerId == 53078)  //FairCG
                        {
                            TestLink = "http://test.faircg.com/AuthenticateKey?id=";
                            SupportMailId = "support@imocha.io";
                        }
                    }
                }

                //Added by Viveka on 25 Jan 2023 for Mena HR Unique Link
                if (UserSession.UniqueTestLink == 1)
                    TestLink = TestLink.Replace("id", "uniqueId");


                string SuccessfulInsertedCand = "";
                string SuccessfulInsertedTestInvId = "";
                string MailSendingFail = "";


                List<string> emailIds = this.EmailId;
                int invitationModeId = 1, statusId = 1;

                bool isMailEnabledTestAssessment;
                isMailEnabledTestAssessment = UserSession.AccountType == 2 && IsMailEnabledTestAssessment(this.TestId);
                List<Upskilling_EmployeeMaster> employeesDetails = null;
                if (isMailEnabledTestAssessment)
                {
                    employeesDetails = GetEnrollEmployeeData(emailIds);
                    ////if (employeesDetails != null && employeesDetails.Any()){ emailIds = employeesDetails.Select(e => e.Email).ToList(); }
                    ////else { emailIds = new List<string>(); }
                }

                sb.Append(CreateXmlFromEmails(emailIds, invitationModeId, statusId));

                DataTable InvitationDatatTable = new DataTable();
                InviteDCL InviteDC = new InviteDCL();
                MicrositeDCL micrositeDCL = new MicrositeDCL();

                //  insert / update records in TestInvitaions table 
                string ContanstMailBody = "";
                string ConstanstMailSubject = "";

                string Flag = "";
                string TestAliasName = "";
                string InvitationId = "";
                DateTime? StartDate = null;
                DateTime? EndDate = null;
                DateTime? StartTime = null;
                DateTime? EndTime = null;                                        //added by gaurav
                int AccessTime = -1;
                string Accesskey = "";
                long TimeZoneId = 0;
                int TestDuration = 0;

                InvitationDatatTable = InviteDC.IM_InsUpd_InvitationForTestIdEmailId(CustomerId, this.TestId, sb.ToString(), IsRemind, ReminderFrequency, NoOfReminders,
                    TimeZone, Tag, 0, TestLinkId, out StartDate, out EndDate, out StartTime, out EndTime, out Flag, out ContanstMailBody,
                    out ConstanstMailSubject, out TestAliasName, out AccessTime, out Accesskey, out TimeZoneId, out TestDuration);

                string StartDateString = "";
                string EndDateString = "";
                string StartTimeString = "";
                string EndTimeString = "";

                ContanstMailBody = HttpUtility.UrlDecode(string.IsNullOrWhiteSpace(ContanstMailBody) ?
                    (isMailEnabledTestAssessment ? EmailTemplates.DefaultEmailTemplates.TestAssessmentAssignmentEmailTemplate.Body : EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Body)
                : ContanstMailBody.Trim());

                ConstanstMailSubject = HttpUtility.UrlDecode(string.IsNullOrWhiteSpace(ConstanstMailSubject) ?
                    (isMailEnabledTestAssessment ? EmailTemplates.DefaultEmailTemplates.TestAssessmentAssignmentEmailTemplate.Subject : EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Subject)
                    : ConstanstMailSubject.Trim());

                if (isMailEnabledTestAssessment)
                {
                    string url = string.Empty;
                    ContanstMailBody += HttpUtility.UrlDecode(testAssessmentEmailTemplateFooter);
                    url = UserSession.TalentPortalURL;
                    Regex rgx = new Regex("{TALENTPORTALURL}", RegexOptions.IgnoreCase);
                    ContanstMailBody = rgx.Replace(ContanstMailBody, url);
                }

                List<KeyValuePair<string, string>> lst = new List<KeyValuePair<string, string>>();

                if (InvitationDatatTable != null && InvitationDatatTable.Rows.Count > 0)
                {
                    // Send mail to candidate, whose records are succesfully inserted and we were not atteded the test
                    if (InvitationDatatTable.Rows[0]["InvitedCandidateList"].ToString() != "")
                    {
                        sb = new StringBuilder();
                        sb.Append("<Invitations>");

                        SuccessfulInsertedCand = InvitationDatatTable.Rows[0]["InvitedCandidateList"].ToString();

                        SuccessfulInsertedTestInvId = InvitationDatatTable.Rows[0]["InvitationIdList"].ToString();

                        string[] IndEmail = null;
                        string[] Invitations = null;
                        string[] IndTestInvId = null;
                        IndEmail = SuccessfulInsertedCand.Split(',');

                        IndTestInvId = SuccessfulInsertedTestInvId.Split('|');

                        var CompleteTestLink = "";

                        for (int i = 0; i < IndEmail.Length; i++)
                        {
                            string MailBody = ContanstMailBody;
                            string MailSubject = ConstanstMailSubject;

                            NotAppearedCandidate = "Y";

                            if (IndEmail[i].Trim() != string.Empty)
                            {
                                // Send Email: Start
                                StringBuilder _emailTo = new StringBuilder(IndEmail[i].Trim());
                                MailEnt oME = new MailEnt();
                                MailEngine oMEng = new MailEngine();
                                XmlDocument xml = new XmlDocument();
                                XmlNodeList xnList;
                                //removed the previous condition for MailFormat and MailFormat1 from here and replaced that with this code
                                xml.LoadXml(MailFormat.ToString());
                                xnList = xml.SelectNodes("/Mail");
                                //removed the previous condition for MailFormat and MailFormat1 from here and replaced that with this code
                                //TODO : Can remove foreach
                                foreach (XmlNode xn in xnList)
                                {
                                    var safeAssessmentBrowserLink = SafeAssessmentBrowser == 1 ? "&isb=1" : "";
                                    var practiceTestLink = CustomTestURL + "Test/practice?id=" + HttpUtility.UrlEncode(IMEncryptDecrypt.Encrypt(IndTestInvId[i]));
                                    var practiceTestAnchor = $"<a href='{practiceTestLink}' target='_blank'>{practiceTestLink}</a>";
                                    if (UserSession.UniqueTestLink == 0)
                                        CompleteTestLink = TestLink + Accesskey + safeAssessmentBrowserLink;
                                    else
                                        CompleteTestLink = TestLink + HttpUtility.UrlEncode(IMEncryptDecrypt.Encrypt(IndTestInvId[i])) + safeAssessmentBrowserLink;
                                    //CompleteTestLink = TestLink + IMEncryptDecrypt.Encrypt(IndTestInvId[i]) + safeAssessmentBrowserLink;

                                    oME.EmailFrom = UserSession.CompanyEmailId;

                                    Regex rgx = new Regex("{COMPANY_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, LoginEmailId);

                                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, CompanyName);

                                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, CompanyName);

                                    rgx = new Regex("{TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, CompleteTestLink);

                                    rgx = new Regex("{TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, CompleteTestLink);

                                    rgx = new Regex("{PRACTICE_TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, practiceTestAnchor);

                                    rgx = new Regex("{PRACTICE_TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, practiceTestAnchor);

                                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, IndEmail[i]);


                                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, IndEmail[i]);


                                    rgx = new Regex("{TEST_DURATION}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, TestDuration.ToString());

                                    rgx = new Regex("{TEST_DURATION}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, TestDuration.ToString());

                                    rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, TestAliasName);

                                    rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, TestAliasName);

                                    rgx = new Regex("{TEST_INVITATION_EMAILID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, "<a href=\"mailto:" + UserSession.CommunicationEmailId + "\">" + UserSession.CommunicationEmailId + "</a>");

                                    oME.EmailSubject = MailSubject;
                                    string content = xn["Content"].InnerText;// +mailFormat;

                                    string Con = "";

                                    string mailFormatString = "";

                                    string candidateName = string.Empty;
                                    if (isMailEnabledTestAssessment && employeesDetails != null && employeesDetails.Any())
                                    {
                                        candidateName = employeesDetails.SingleOrDefault(e => e.Email.ToLower() == Convert.ToString(_emailTo).ToLower())?.FullName ?? string.Empty;
                                    }

                                    rgx = new Regex("{CANDIDATE_NAME}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, candidateName);
                                    MailSubject = rgx.Replace(MailSubject, candidateName);

                                    string TimeZoneName = InviteCandidateModel.GetTimeZoneName(TimeZoneId, UserId);


                                    if (AccessTime == 1 || AccessTime == 2)
                                    {

                                        if (StartDate != null && StartTime != null)
                                        {
                                            string sTime = StartTime.ToString();
                                            TimeSpan? Stime = InviteCandidateModel.StringToTimeSpan(sTime, UserId);
                                            DateTime SDate = StartDate.Value.Date + (TimeSpan)Stime;

                                            SDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, SDate);
                                            StartDateString = SDate.ToString("dd-MMM-yyyy");
                                            StartTimeString = SDate.ToString("hh:mm tt");
                                        }
                                        if (EndDate != null && EndTime != null)
                                        {

                                            string eTime = EndTime.ToString();
                                            TimeSpan? Etime = InviteCandidateModel.StringToTimeSpan(eTime, UserId);
                                            DateTime EDate = EndDate.Value.Date + (TimeSpan)Etime;

                                            EDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, EDate);

                                            EndDateString = EDate.ToString("dd-MMM-yyyy");
                                            EndTimeString = EDate.ToString("hh:mm tt");
                                        }

                                    }

                                    string startTimeForTemplate = string.Empty;
                                    string endTimeForTemplate = string.Empty;

                                    if (AccessTime == 1 || AccessTime == 2)
                                    {
                                        if (StartDate != null && StartTime != null)
                                        {
                                            string sTimeLocal = StartTime.ToString();
                                            TimeSpan? startTs = InviteCandidateModel.StringToTimeSpan(sTimeLocal, UserId);
                                            DateTime startLocal = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, StartDate.Value.Date + (TimeSpan)startTs);
                                            startTimeForTemplate = IMTimeZone.ConvertToIMFormat(startLocal);
                                        }
                                        if (EndDate != null && EndTime != null)
                                        {
                                            string eTimeLocal = EndTime.ToString();
                                            TimeSpan? endTs = InviteCandidateModel.StringToTimeSpan(eTimeLocal, UserId);
                                            DateTime endLocal = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, EndDate.Value.Date + (TimeSpan)endTs);
                                            endTimeForTemplate = IMTimeZone.ConvertToIMFormat(endLocal);
                                        }
                                    }
                                    else
                                    {
                                        if (StartDate != null && StartDate != default(DateTime))
                                        {
                                            DateTime startLocal = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, StartDate.Value);
                                            startTimeForTemplate = IMTimeZone.ConvertToIMFormat(startLocal);
                                        }
                                        if (EndDate != null && EndDate != default(DateTime))
                                        {
                                            DateTime endLocal = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, EndDate.Value);
                                            endTimeForTemplate = IMTimeZone.ConvertToIMFormat(endLocal);
                                        }
                                    }

                                    if (!string.IsNullOrWhiteSpace(startTimeForTemplate))
                                    {
                                        rgx = new Regex("{START_TIME}", RegexOptions.IgnoreCase);
                                        MailBody = rgx.Replace(MailBody, startTimeForTemplate);
                                        MailSubject = rgx.Replace(MailSubject, startTimeForTemplate);
                                    }
                                    if (!string.IsNullOrWhiteSpace(endTimeForTemplate))
                                    {
                                        rgx = new Regex("{END_TIME}", RegexOptions.IgnoreCase);
                                        MailBody = rgx.Replace(MailBody, endTimeForTemplate);
                                        MailSubject = rgx.Replace(MailSubject, endTimeForTemplate);
                                    }

                                    string contactEmailId = "";
                                    string signature = "";

                                    switch (CustomerId)
                                    {

                                        //TODO : Can remove code 78415
                                        case 80:
                                            contactEmailId = "hr@fredolsen.co.uk";
                                            signature = "<p>Kind Regards <br /> On behalf of Fred. Olsen</p>";
                                            break;
                                        case 78415:
                                            contactEmailId = "hr@fredolsen.co.uk";
                                            signature = "<p>Kind Regards</p><p>On behalf of Fred. Olsen</p>";
                                            break;
                                        default:
                                            contactEmailId = LoginEmailId;
                                            signature = CustomerId != 70742 ? "-- <br />" + CompanyName : "";   //Remove company signature for the optiver account
                                            break;
                                    }


                                    var idVerification = IdVerification == 1 ? "<tr><td style='padding-top: 10px;'><b>This test requires ID verification.</b> Remember to keep handy an original copy of any one government issued photo ID - Driver’s License/ Passport/ ID Card, etc.</td></tr>" : "";

                                    var systemcheckurl = UserSession.CustomTestURL + "system-check";
                                    if (AccessTime == 1)
                                    {
                                        mailFormatString = string.Format(content,
                                        TestAliasName,
                                        TestDuration,
                                        CompleteTestLink,
                                        "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + " " + StartTimeString + " (" + TimeZoneName + ") </b>" + " to  <b>" + EndDateString + " " + EndTimeString + " (" + TimeZoneName + ")</b>. The assessment link will be active in mentioned time period only.</td></tr>",
                                        idVerification,
                                        contactEmailId,
                                        signature,
                                        StartDateString,
                                        StartTimeString,
                                        EndDateString,
                                        EndTimeString,
                                        TimeZoneName,
                                        systemcheckurl
                                        );
                                    }
                                    else if (AccessTime == 2)
                                    {
                                        mailFormatString = string.Format(content,
                                        TestAliasName,
                                        TestDuration,
                                        CompleteTestLink,
                                        "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + "</b> to <b>" + EndDateString + "</b>. This assessment will be active from <b>" + StartTimeString + "</b> to <b>" + EndTimeString + " (" + TimeZoneName + ")</b> time slot only.</td></tr>",
                                        idVerification,
                                        contactEmailId,
                                        signature,
                                        StartDateString,
                                        StartTimeString,
                                        EndDateString,
                                        EndTimeString,
                                        TimeZoneName,
                                        systemcheckurl
                                        );
                                    }
                                    else if (AccessTime == 0)
                                    {
                                        mailFormatString = string.Format(content,
                                        TestAliasName,
                                        TestDuration,
                                        CompleteTestLink,
                                        "",
                                        idVerification,
                                        contactEmailId,
                                        signature,
                                        StartDateString,
                                        StartTimeString,
                                        EndDateString,
                                        EndTimeString,
                                        TimeZoneName,
                                        systemcheckurl
                                        );

                                    }
                                    Con += MailBody;
                                    if (UserSession.AccountType == 1)
                                    {
                                        Con += mailFormatString;
                                    }
                                    oME.EmailContent = Con;
                                    oME.EmailSMTP = xn["smtp"].InnerText;
                                    oME.UserId = xn["id"].InnerText;
                                    oME.UserPassword = xn["password"].InnerText;

                                }
                                oME.EmailTo = _emailTo;
                                oME.EmailFromAlias = CompanyName;


                                string _strResult = string.Empty;
                                MailAddress mdFrom = new MailAddress(oME.EmailFrom, oME.EmailFromAlias);
                                string[] arrMdTo = oME.EmailTo.ToString().Split(new char[] { ',' });
                                string[] arrMdCC = oME.EmailCC.ToString().Split(new char[] { ',' });

                                if (arrMdTo.Length > 0)
                                {

                                    for (int j = 0; j < arrMdTo.Length; j++)
                                    {
                                        if (arrMdTo[j].Trim() != "")
                                        {
                                            InviteEmailArgumentData invite = new InviteEmailArgumentData();
                                            invite.CustomerId = UserSession.CustomerId;
                                            invite.UserId = UserSession.UserId;

                                            if (InvitationDatatTable.Columns.Contains("SendgridInvitationIdList"))
                                            {
                                                InvitationId = InvitationDatatTable.Rows[0]["SendgridInvitationIdList"].ToString();
                                                if (InvitationId != "")
                                                {
                                                    InvitationId = InvitationId.Remove(InvitationId.Length - 1);

                                                    Invitations = InvitationId.Split('|');

                                                    long Testinvitation = Convert.ToInt64(Invitations[i].Trim());
                                                    invite.TestInvitationId = Testinvitation;
                                                }

                                            }

                                            General.ErrorLog("Mail sent to: " + arrMdTo[j].Trim());
                                            General.ErrorLog("Mail sent from: " + oME.EmailFrom);
                                            General.ErrorLog("Mail Subject: " + oME.EmailSubject);

                                            var from = new EmailAddress(oME.EmailFrom);
                                            var subject = oME.EmailSubject;
                                            var to = new EmailAddress(arrMdTo[j].Trim());
                                            var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";

                                            //For hiding/showing Id verification and System check url
                                            var htmlContent = "";
                                            AdvanceSettingModel asm = new AdvanceSettingModel();
                                            var isSystemCheckTest = asm.IsSystemCheckRequiredInTest(invite.TestInvitationId);
                                            var IsVeriffInTest = asm.IsIdVerifyEnabledInTest(invite.TestInvitationId);

                                            var StartTagPosition_VerifBlock = oME.EmailContent.IndexOf("<IdVerificationBlock>");
                                            var EndTagPosition_VerifBlock = oME.EmailContent.IndexOf("</IdVerificationBlock>");
                                            var StartTaglength_VerifStr = "<IdVerificationBlock>".Length;
                                            var EndTaglength_VerifStr = "</IdVerificationBlock>".Length;
                                            var emailcontent = oME.EmailContent;
                                            if (IsVeriffInTest == 0)
                                            {
                                                if (StartTagPosition_VerifBlock != -1 && EndTagPosition_VerifBlock != -1)
                                                {
                                                    htmlContent = emailcontent.Substring(0, StartTagPosition_VerifBlock) + emailcontent.Substring(EndTagPosition_VerifBlock + EndTaglength_VerifStr, emailcontent.Length - EndTagPosition_VerifBlock - EndTaglength_VerifStr);
                                                }
                                            }
                                            else
                                            {
                                                if (StartTagPosition_VerifBlock != -1 && EndTagPosition_VerifBlock != -1)
                                                {
                                                    htmlContent = emailcontent.Substring(0, StartTagPosition_VerifBlock) + emailcontent.Substring(StartTagPosition_VerifBlock + StartTaglength_VerifStr, (EndTagPosition_VerifBlock - StartTagPosition_VerifBlock) - StartTaglength_VerifStr) + emailcontent.Substring(EndTagPosition_VerifBlock + EndTaglength_VerifStr, emailcontent.Length - EndTagPosition_VerifBlock - EndTaglength_VerifStr);
                                                }
                                            }

                                            //var safeAssessmentBrowserLink = SafeAssessmentBrowser == 1 ? "&isb=1" : "";

                                            var StartTagPosition_SystemBlock = htmlContent.IndexOf("<SystemCheckBlock>");
                                            var EndTagPosition_SystemBlock = htmlContent.IndexOf("</SystemCheckBlock>");
                                            var StartTaglength_SystemStr = "<SystemCheckBlock>".Length;
                                            var EndTaglength_SystemStr = "</SystemCheckBlock>".Length;

                                            var PositionOfParentOfProctoringElement = htmlContent.IndexOf("ParentProctoringTextElement");
                                            var StartTagPositionOfProctoringElement = 0;
                                            var EndTagPositionOfProctoringElement = 0;
                                            if (PositionOfParentOfProctoringElement != -1)
                                            {
                                                var htmlContentAfterProctoringFlag = htmlContent.Substring(PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length);
                                                StartTagPositionOfProctoringElement = PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length + htmlContentAfterProctoringFlag.IndexOf("<span");
                                                EndTagPositionOfProctoringElement = PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length + htmlContentAfterProctoringFlag.IndexOf("</span>") + "</span>".Length;

                                            }
                                            if (isSystemCheckTest == 0)
                                            {
                                                if (StartTagPosition_SystemBlock != -1 && EndTagPosition_SystemBlock != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPosition_SystemBlock) + htmlContent.Substring(EndTagPosition_SystemBlock + EndTaglength_SystemStr, htmlContent.Length - EndTagPosition_SystemBlock - EndTaglength_SystemStr);
                                                }
                                                if (PositionOfParentOfProctoringElement != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPositionOfProctoringElement) + htmlContent.Substring(EndTagPositionOfProctoringElement);
                                                }
                                            }
                                            else
                                            {
                                                if (StartTagPosition_SystemBlock != -1 && EndTagPosition_SystemBlock != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPosition_SystemBlock) + htmlContent.Substring(StartTagPosition_SystemBlock + StartTaglength_SystemStr, (EndTagPosition_SystemBlock - StartTagPosition_SystemBlock) - StartTaglength_SystemStr) + htmlContent.Substring(EndTagPosition_SystemBlock + EndTaglength_SystemStr, htmlContent.Length - EndTagPosition_SystemBlock - EndTaglength_SystemStr);
                                                }
                                            }
                                            //For hiding/showing Id verification and System check url
                                            if (isMailEnabledTestAssessment)
                                            {
                                                plainTextContent = string.Empty;
                                                htmlContent = emailcontent;
                                            }

                                            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                                            msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);



                                            //TODO : outside of loop


                                            invite.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                                            ////TODO: Send Emails TA and  TD only test isMailEnabledTestAssessment
                                            if (UserSession.AccountType == 1 || (UserSession.AccountType == 2 && isMailEnabledTestAssessment))
                                            {
                                                var sendingResult = SendGridMailSend.SendInviteMailAsync(msg, invite);

                                                if (sendingResult != "true")
                                                {
                                                    //collect failure records  
                                                    MailSendingFail += IndEmail[i].ToString().Trim() + ",";
                                                    ////sb.Append("<Inv EmailId='" + IndEmail[i].ToString().Trim() + "'  InvMode='" + 1 + "'  StatusId='" + 3 + "'/>");

                                                    sb.Append(new XElement("Inv",
                                                        new XAttribute("EmailId", IndEmail[i].ToString().Trim()),
                                                        new XAttribute("InvMode", 1),
                                                        new XAttribute("StatusId", 3)).ToString(SaveOptions.DisableFormatting));

                                                    General.ErrorLog("Failure invitation by mail Email : " + IndEmail[i]);
                                                }
                                                else
                                                {
                                                    General.ErrorLog("Success invitation by mail Email : " + IndEmail[i]);
                                                }
                                            }
                                        }

                                    }
                                }
                                //var sendingResult = oMEng.SendEMail(oME);

                            }
                        }

                        sb.Append("</Invitations>");

                        // update records, who were not recevied mail in Testinvitation table
                        if (sb.ToString().Contains("EmailId"))
                        {
                            InviteDC.IM_InsUpd_InvitationForTestIdEmailId(
                                CustomerId,
                                this.TestId,
                                sb.ToString(),
                                IsRemind,
                                ReminderFrequency,
                                NoOfReminders,

                                TimeZone,
                                Tag,
                                0,
                                TestLinkId,
                                out StartDate,
                                out EndDate,
                                out StartTime,
                                out EndTime,
                                out Flag,
                                out ContanstMailBody,
                                out ConstanstMailSubject,
                                out TestAliasName, out AccessTime, out Accesskey, out TimeZoneId, out TestDuration);//to insert bulk invitations
                        }
                    }


                    lst.Add(new KeyValuePair<string, string>("ApperedCandidateList", InvitationDatatTable.Rows[0]["ApperedCandidateList"].ToString().Trim()));
                    lst.Add(new KeyValuePair<string, string>("SendingFailed", MailSendingFail.Trim()));
                    lst.Add(new KeyValuePair<string, string>("NotAppearedCandidate", NotAppearedCandidate.Trim()));
                    lst.Add(new KeyValuePair<string, string>("AlreadyInvitedCandidateList", InvitationDatatTable.Rows[0]["AlreadyInvitedCandidateList"].ToString().Trim()));
                }

                if (InvitationDatatTable.Columns.Contains("InvitationIdList"))
                {
                    InvitationId = InvitationDatatTable.Rows[0]["InvitationIdList"].ToString();
                    InvitationId = InvitationId.Remove(InvitationId.Length - 1);
                    TestInvitationEvents.InviteCandidates(InvitationId, ApplState.AppEventEnvironment);
                }
                return lst;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/Mail.exception = " + ex.ToString());
                return new List<KeyValuePair<string, string>>();
            }
        }

        /// <summary>
        /// Get Enroll Employees details
        /// </summary>
        /// <param name="emailIds">emailIds</param>
        /// <returns>Returns Enroll Employees details</returns>
        internal List<Upskilling_EmployeeMaster> GetEnrollEmployeeData(List<string> emailIds)
        {
            List<Upskilling_EmployeeMaster> vaidEmailIds = new List<Upskilling_EmployeeMaster>();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                return db.Upskilling_EmployeeMaster.Where(p => p.CustomerId == UserSession.CustomerId && emailIds.Contains(p.Email)).ToList();
            }
        }

        private List<KeyValuePair<string, string>> MailForMicrosite(long UserId, long CustomerId, string CompanyName, string CustomTestURL, string LoginEmailId)
        {
            StringBuilder sb = new StringBuilder();
            string NotAppearedCandidate = "";

            try
            {
                string TestLink = "";
                string SupportMailId = "";
                //TODO : We can remove that
                if (CompanyName == "Nihilent")
                {
                    TestLink = "http://interviews.nihilent.com";
                    SupportMailId = "manish.bharade@nihilent.com";
                }
                else
                {
                    if (this.TestLink == 0)
                    {
                        TestLink = CustomTestURL + "AuthenticateKey?id=";
                        SupportMailId = "support@imocha.io";
                    }
                    else
                    {
                        if (CustomerId == 53078)  //FairCG
                        {
                            TestLink = "http://test.faircg.com/AuthenticateKey?id=";
                            SupportMailId = "support@imocha.io";
                        }
                    }
                }

                string SuccessfulInsertedCand = "";
                string MailSendingFail = "";

                sb.Append("<Invitations>");
                var selectedRecordInvitationArr = this.SelectedRecordForInvitationList.Split(',');
                var finalSelectedInvitationArr = selectedRecordInvitationArr.Take(selectedRecordInvitationArr.Count() - 1).ToArray();
                //int l = 123908;
                foreach (var inviteRecord in finalSelectedInvitationArr)
                {
                    var idAndEmailSeparationArr = inviteRecord.Split(':');
                    ////sb.Append("<Inv EmailId=" + idAndEmailSeparationArr[1] + "  InvMode='" + 1 + "'  StatusId='" + 1 + "'  micrositeListId=" + idAndEmailSeparationArr[0] + "/>");
                    sb.Append(new XElement("Inv",
                                   new XAttribute("EmailId", idAndEmailSeparationArr[1]),
                                   new XAttribute("InvMode", 1),
                                   new XAttribute("StatusId", 1),
                                   new XAttribute("micrositeListId", idAndEmailSeparationArr[0])
                                   ).ToString(SaveOptions.DisableFormatting));

                }

                sb = sb.Replace("\"", "'");
                sb.Append("</Invitations>");

                DataTable InvitationDatatTable = new DataTable();
                InviteDCL InviteDC = new InviteDCL();
                MicrositeDCL micrositeDCL = new MicrositeDCL();

                //  insert / update records in TestInvitaions table 
                string ContanstMailBody = "";
                string ConstanstMailSubject = "";

                string Flag = "";
                string TestAliasName = "";
                string InvitationId = "";
                DateTime? StartDate = null;
                DateTime? EndDate = null;
                DateTime? StartTime = null;
                DateTime? EndTime = null;                                        //added by gaurav
                int AccessTime = -1;
                string Accesskey = "";
                long TimeZoneId = 0;
                int TestDuration = 0;
                string startDateTimeForInvitationstr = "" + this.StartDateForMicrosite.ToString("yyyy-MM-dd") + " " + this.StartTimeForMicrosite.ToString("hh:mm tt");
                string endDateTimeForInvitationstr = "" + this.EndDateForMicrosite.ToString("yyyy-MM-dd") + " " + this.EndTimeForMicrosite.ToString("hh:mm tt");
                DateTime startDateTimeForInvitation = Convert.ToDateTime(startDateTimeForInvitationstr);
                DateTime endDateTimeForInvitation = Convert.ToDateTime(endDateTimeForInvitationstr);

                InvitationDatatTable = micrositeDCL.IM_InsUpd_MsTestInvitationForTestIdEmailId(
                    this.SendEmailToStakeHolder,
                    this.CampusId,
                    this.ProctoringType,
                    CustomerId,
                    this.TestId,
                    sb.ToString(),
                    IsRemind,
                    ReminderFrequency,
                    NoOfReminders,
                    this.AccessTimeInDays,
                    TimeZone,
                    Tag,
                    0,
                    TestLinkId,
                    startDateTimeForInvitation,
                    endDateTimeForInvitation,
                    out StartDate,
                     out EndDate,
                     out StartTime,
                     out EndTime,
                    out Flag,
                    out ContanstMailBody,
                    out ConstanstMailSubject,
                    out TestAliasName,
                    out AccessTime, out Accesskey, out TimeZoneId, out TestDuration);

                string StartDateString = "";
                string EndDateString = "";
                string StartTimeString = "";
                string EndTimeString = "";


                ContanstMailBody = HttpUtility.UrlDecode(string.IsNullOrEmpty(ContanstMailBody) ?
                    EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Body : ContanstMailBody.Trim());

                ConstanstMailSubject = HttpUtility.UrlDecode(string.IsNullOrEmpty(ConstanstMailSubject) ?
                    EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Subject : ConstanstMailSubject.Trim());

                List<KeyValuePair<string, string>> lst = new List<KeyValuePair<string, string>>();

                if (InvitationDatatTable != null && InvitationDatatTable.Rows.Count > 0)
                {
                    // Send mail to candidate, whose records are succesfully inserted and we were not atteded the test
                    if (InvitationDatatTable.Rows[0]["InvitedCandidateList"].ToString() != "")
                    {
                        sb = new StringBuilder();
                        sb.Append("<Invitations>");

                        SuccessfulInsertedCand = InvitationDatatTable.Rows[0]["InvitedCandidateList"].ToString();

                        string[] IndEmail = null;
                        string[] Invitations = null;
                        IndEmail = SuccessfulInsertedCand.Split(',');

                        for (int i = 0; i < IndEmail.Length; i++)
                        {
                            string MailBody = ContanstMailBody;
                            string MailSubject = ConstanstMailSubject;

                            NotAppearedCandidate = "Y";

                            if (IndEmail[i].Trim() != string.Empty)
                            {
                                // Send Email: Start
                                StringBuilder _emailTo = new StringBuilder(IndEmail[i].Trim());
                                MailEnt oME = new MailEnt();
                                MailEngine oMEng = new MailEngine();
                                XmlDocument xml = new XmlDocument();
                                XmlNodeList xnList;
                                //removed the previous condition for MailFormat and MailFormat1 from here and replaced that with this code
                                xml.LoadXml(MailFormat.ToString());
                                xnList = xml.SelectNodes("/Mail");
                                //removed the previous condition for MailFormat and MailFormat1 from here and replaced that with this code
                                //TODO : Can remove foreach
                                foreach (XmlNode xn in xnList)
                                {
                                    oME.EmailFrom = UserSession.CompanyEmailId;

                                    Regex rgx = new Regex("{COMPANY_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, LoginEmailId);

                                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, CompanyName);

                                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, CompanyName);

                                    rgx = new Regex("{TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, TestLink + Accesskey);

                                    rgx = new Regex("{TEST_LINK}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, TestLink);

                                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, IndEmail[i]);


                                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, IndEmail[i]);


                                    rgx = new Regex("{TEST_DURATION}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, TestDuration.ToString());

                                    rgx = new Regex("{TEST_DURATION}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, TestDuration.ToString());

                                    rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, TestAliasName);

                                    rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                                    MailSubject = rgx.Replace(MailSubject, TestAliasName);

                                    rgx = new Regex("{TEST_INVITATION_EMAILID}", RegexOptions.IgnoreCase);
                                    MailBody = rgx.Replace(MailBody, "<a href=\"mailto:" + UserSession.CommunicationEmailId + "\">" + UserSession.CommunicationEmailId + "</a>");

                                    oME.EmailSubject = MailSubject;
                                    string content = xn["Content"].InnerText;// +mailFormat;

                                    string Con = "";

                                    string mailFormatString = "";


                                    string TimeZoneName = InviteCandidateModel.GetTimeZoneName(TimeZoneId, UserId);
                                    if (AccessTime == 1 || AccessTime == 2)
                                    {

                                        if (StartDate != null && StartTime != null)
                                        {
                                            string sTime = StartTime.ToString();
                                            TimeSpan? Stime = InviteCandidateModel.StringToTimeSpan(sTime, UserId);
                                            DateTime SDate = StartDate.Value.Date + (TimeSpan)Stime;

                                            SDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, SDate);
                                            StartDateString = SDate.ToString("dd-MMM-yyyy");
                                            StartTimeString = SDate.ToString("hh:mm tt");
                                        }
                                        if (EndDate != null && EndTime != null)
                                        {

                                            string eTime = EndTime.ToString();
                                            TimeSpan? Etime = InviteCandidateModel.StringToTimeSpan(eTime, UserId);
                                            DateTime EDate = EndDate.Value.Date + (TimeSpan)Etime;

                                            EDate = IMTimeZone.ConvertUTCToTimeZone(TimeZoneName, EDate);

                                            EndDateString = EDate.ToString("dd-MMM-yyyy");
                                            EndTimeString = EDate.ToString("hh:mm tt");
                                        }

                                    }

                                    string contactEmailId = "";
                                    string signature = "";

                                    switch (CustomerId)
                                    {

                                        //TODO : Can remove code 78415
                                        case 80:
                                            contactEmailId = "hr@fredolsen.co.uk";
                                            signature = "<p>Kind Regards <br /> On behalf of Fred. Olsen</p>";
                                            break;
                                        case 78415:
                                            contactEmailId = "hr@fredolsen.co.uk";
                                            signature = "<p>Kind Regards</p><p>On behalf of Fred. Olsen</p>";
                                            break;
                                        default:
                                            contactEmailId = LoginEmailId;
                                            signature = CustomerId != 70742 ? "-- <br />" + CompanyName : "";   //Remove company signature for the optiver account
                                            break;
                                    }

                                    var safeAssessmentBrowserLink = SafeAssessmentBrowser == 1 ? "&isb=1" : "";


                                    var systemcheckurl = UserSession.CustomTestURL + "system-check";
                                    if (AccessTime == 1)
                                    {
                                        if (IdVerification == 1)
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + " " + StartTimeString + " (" + TimeZoneName + ") </b>" + " to  <b>" + EndDateString + " " + EndTimeString + " (" + TimeZoneName + ")</b>. The assessment link will be active in mentioned time period only.</td></tr>",
                                            "<tr><td style='padding-top: 10px;'><b>This test requires ID verification.</b> Remember to keep handy an original copy of any one government issued photo ID - Driver’s License/ Passport/ ID Card, etc.</td></tr>",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                        else
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + " " + StartTimeString + " (" + TimeZoneName + ") </b>" + " to  <b>" + EndDateString + " " + EndTimeString + " (" + TimeZoneName + ")</b>. The assessment link will be active in mentioned time period only.</td></tr>",
                                            "",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                    }
                                    else if (AccessTime == 2)
                                    {
                                        if (IdVerification == 1)
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + "</b> to <b>" + EndDateString + "</b>. This assessment will be active from <b>" + StartTimeString + "</b> to <b>" + EndTimeString + " (" + TimeZoneName + ")</b> time slot only.</td></tr>",
                                            "<tr><td style='padding-top: 10px;'><b>This test requires ID verification.</b> Remember to keep handy an original copy of any one government issued photo ID - Driver’s License/ Passport/ ID Card, etc.</td></tr>",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                        else
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "<tr><td style='padding-top: 10px;'><b>Assessment Validity:</b> This assessment link is valid from <b>" + StartDateString + "</b> to <b>" + EndDateString + "</b>. This assessment will be active from <b>" + StartTimeString + "</b> to <b>" + EndTimeString + " (" + TimeZoneName + ")</b> time slot only.</td></tr>",
                                            "",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                    }
                                    else if (AccessTime == 0)
                                    {
                                        if (IdVerification == 1)
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "",
                                            "<tr><td style='padding-top: 10px;'><b>This test requires ID verification.</b> Remember to keep handy an original copy of any one government issued photo ID - Driver’s License/ Passport/ ID Card, etc.</td></tr>",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                        else
                                        {
                                            mailFormatString = string.Format(content,
                                            TestAliasName,
                                            TestDuration,
                                            TestLink + Accesskey + safeAssessmentBrowserLink,
                                            "",
                                            "",
                                            contactEmailId,
                                            signature,
                                            StartDateString,
                                            StartTimeString,
                                            EndDateString,
                                            EndTimeString,
                                            TimeZoneName,
                                            systemcheckurl
                                            );
                                        }
                                    }
                                    Con += MailBody;
                                    Con += mailFormatString;

                                    oME.EmailContent = Con;
                                    oME.EmailSMTP = xn["smtp"].InnerText;
                                    oME.UserId = xn["id"].InnerText;
                                    oME.UserPassword = xn["password"].InnerText;

                                }
                                oME.EmailTo = _emailTo;
                                oME.EmailFromAlias = CompanyName;


                                string _strResult = string.Empty;
                                MailAddress mdFrom = new MailAddress(oME.EmailFrom, oME.EmailFromAlias);
                                string[] arrMdTo = oME.EmailTo.ToString().Split(new char[] { ',' });
                                string[] arrMdCC = oME.EmailCC.ToString().Split(new char[] { ',' });

                                if (arrMdTo.Length > 0)
                                {

                                    for (int j = 0; j < arrMdTo.Length; j++)
                                    {
                                        if (arrMdTo[j].Trim() != "")
                                        {
                                            InviteEmailArgumentData invite = new InviteEmailArgumentData();
                                            invite.CustomerId = UserSession.CustomerId;
                                            invite.UserId = UserSession.UserId;

                                            if (InvitationDatatTable.Columns.Contains("SendgridInvitationIdList"))
                                            {
                                                InvitationId = InvitationDatatTable.Rows[0]["SendgridInvitationIdList"].ToString();
                                                if (InvitationId != "")
                                                {
                                                    InvitationId = InvitationId.Remove(InvitationId.Length - 1);

                                                    Invitations = InvitationId.Split('|');

                                                    long Testinvitation = Convert.ToInt64(Invitations[i].Trim());
                                                    invite.TestInvitationId = Testinvitation;
                                                }

                                            }

                                            General.ErrorLog("Mail sent to: " + arrMdTo[j].Trim());
                                            General.ErrorLog("Mail sent from: " + oME.EmailFrom);
                                            General.ErrorLog("Mail Subject: " + oME.EmailSubject);

                                            var from = new EmailAddress(oME.EmailFrom);
                                            var subject = oME.EmailSubject;
                                            var to = new EmailAddress(arrMdTo[j].Trim());
                                            var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";

                                            //For hiding/showing Id verification and System check url
                                            var htmlContent = "";
                                            AdvanceSettingModel asm = new AdvanceSettingModel();
                                            var isSystemCheckTest = asm.IsSystemCheckRequiredInTest(invite.TestInvitationId);
                                            var IsVeriffInTest = asm.IsIdVerifyEnabledInTest(invite.TestInvitationId);

                                            var StartTagPosition_VerifBlock = oME.EmailContent.IndexOf("<IdVerificationBlock>");
                                            var EndTagPosition_VerifBlock = oME.EmailContent.IndexOf("</IdVerificationBlock>");
                                            var StartTaglength_VerifStr = "<IdVerificationBlock>".Length;
                                            var EndTaglength_VerifStr = "</IdVerificationBlock>".Length;
                                            var emailcontent = oME.EmailContent;
                                            if (IsVeriffInTest == 0)
                                            {
                                                if (StartTagPosition_VerifBlock != -1 && EndTagPosition_VerifBlock != -1)
                                                {
                                                    htmlContent = emailcontent.Substring(0, StartTagPosition_VerifBlock) + emailcontent.Substring(EndTagPosition_VerifBlock + EndTaglength_VerifStr, emailcontent.Length - EndTagPosition_VerifBlock - EndTaglength_VerifStr);
                                                }
                                            }
                                            else
                                            {
                                                if (StartTagPosition_VerifBlock != -1 && EndTagPosition_VerifBlock != -1)
                                                {
                                                    htmlContent = emailcontent.Substring(0, StartTagPosition_VerifBlock) + emailcontent.Substring(StartTagPosition_VerifBlock + StartTaglength_VerifStr, (EndTagPosition_VerifBlock - StartTagPosition_VerifBlock) - StartTaglength_VerifStr) + emailcontent.Substring(EndTagPosition_VerifBlock + EndTaglength_VerifStr, emailcontent.Length - EndTagPosition_VerifBlock - EndTaglength_VerifStr);
                                                }
                                            }

                                            //var safeAssessmentBrowserLink = SafeAssessmentBrowser == 1 ? "&isb=1" : "";

                                            var StartTagPosition_SystemBlock = htmlContent.IndexOf("<SystemCheckBlock>");
                                            var EndTagPosition_SystemBlock = htmlContent.IndexOf("</SystemCheckBlock>");
                                            var StartTaglength_SystemStr = "<SystemCheckBlock>".Length;
                                            var EndTaglength_SystemStr = "</SystemCheckBlock>".Length;

                                            var PositionOfParentOfProctoringElement = htmlContent.IndexOf("ParentProctoringTextElement");
                                            var StartTagPositionOfProctoringElement = 0;
                                            var EndTagPositionOfProctoringElement = 0;
                                            if (PositionOfParentOfProctoringElement != -1)
                                            {
                                                var htmlContentAfterProctoringFlag = htmlContent.Substring(PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length);
                                                StartTagPositionOfProctoringElement = PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length + htmlContentAfterProctoringFlag.IndexOf("<span");
                                                EndTagPositionOfProctoringElement = PositionOfParentOfProctoringElement + "ParentProctoringTextElement".Length + htmlContentAfterProctoringFlag.IndexOf("</span>") + "</span>".Length;

                                            }
                                            if (isSystemCheckTest == 0)
                                            {
                                                if (StartTagPosition_SystemBlock != -1 && EndTagPosition_SystemBlock != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPosition_SystemBlock) + htmlContent.Substring(EndTagPosition_SystemBlock + EndTaglength_SystemStr, htmlContent.Length - EndTagPosition_SystemBlock - EndTaglength_SystemStr);
                                                }
                                                if (PositionOfParentOfProctoringElement != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPositionOfProctoringElement) + htmlContent.Substring(EndTagPositionOfProctoringElement);
                                                }
                                            }
                                            else
                                            {
                                                if (StartTagPosition_SystemBlock != -1 && EndTagPosition_SystemBlock != -1)
                                                {
                                                    htmlContent = htmlContent.Substring(0, StartTagPosition_SystemBlock) + htmlContent.Substring(StartTagPosition_SystemBlock + StartTaglength_SystemStr, (EndTagPosition_SystemBlock - StartTagPosition_SystemBlock) - StartTaglength_SystemStr) + htmlContent.Substring(EndTagPosition_SystemBlock + EndTaglength_SystemStr, htmlContent.Length - EndTagPosition_SystemBlock - EndTaglength_SystemStr);
                                                }
                                            }
                                            //For hiding/showing Id verification and System check url

                                            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                                            msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);



                                            //TODO : outside of loop


                                            invite.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                                            var sendingResult = SendGridMailSend.SendInviteMailAsync(msg, invite);

                                            if (sendingResult != "true")
                                            {
                                                //collect failure records  
                                                MailSendingFail += IndEmail[i].ToString().Trim() + ",";
                                                ////sb.Append("<Inv EmailId='" + IndEmail[i].ToString().Trim() + "'  InvMode='" + 1 + "'  StatusId='" + 3 + "'/>");

                                                sb.Append(new XElement("Inv",
                                                    new XAttribute("EmailId", IndEmail[i].ToString().Trim()),
                                                    new XAttribute("InvMode", 1),
                                                    new XAttribute("StatusId", 3)).ToString(SaveOptions.DisableFormatting));

                                                General.ErrorLog("Failure invitation by mail Email : " + IndEmail[i]);
                                            }
                                            else
                                            {
                                                General.ErrorLog("Success invitation by mail Email : " + IndEmail[i]);
                                            }
                                        }

                                    }
                                }
                                //var sendingResult = oMEng.SendEMail(oME);

                            }
                        }

                        sb.Append("</Invitations>");

                        // update records, who were not recevied mail in Testinvitation table
                        if (sb.ToString().Contains("EmailId"))
                        {
                            InviteDC.IM_InsUpd_InvitationForTestIdEmailId(
                                CustomerId,
                                this.TestId,
                                sb.ToString(),
                                IsRemind,
                                ReminderFrequency,
                                NoOfReminders,

                                TimeZone,
                                Tag,
                                0,
                                TestLinkId,
                                out StartDate,
                                out EndDate,
                                out StartTime,
                                out EndTime,
                                out Flag,
                                out ContanstMailBody,
                                out ConstanstMailSubject,
                                out TestAliasName, out AccessTime, out Accesskey, out TimeZoneId, out TestDuration);//to insert bulk invitations
                        }
                    }


                    lst.Add(new KeyValuePair<string, string>("ApperedCandidateList", InvitationDatatTable.Rows[0]["ApperedCandidateList"].ToString().Trim()));
                    lst.Add(new KeyValuePair<string, string>("SendingFailed", MailSendingFail.Trim()));
                    lst.Add(new KeyValuePair<string, string>("NotAppearedCandidate", NotAppearedCandidate.Trim()));
                    lst.Add(new KeyValuePair<string, string>("AlreadyInvitedCandidateList", InvitationDatatTable.Rows[0]["AlreadyInvitedCandidateList"].ToString().Trim()));
                }
                //need to confirm about this code
                if (InvitationDatatTable.Columns.Contains("InvitationIdList"))
                {
                    InvitationId = InvitationDatatTable.Rows[0]["InvitationIdList"].ToString();
                    InvitationId = InvitationId.Remove(InvitationId.Length - 1);
                    TestInvitationEvents.InviteCandidates(InvitationId, ApplState.AppEventEnvironment);
                }
                //need to confirm about this code
                return lst;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/MailForMicrosite.exception = " + ex.ToString());
                return new List<KeyValuePair<string, string>>();
            }
        }

        /// <summary>
        /// Get whether IsMailEnabledTestAssessment email send
        /// </summary>
        /// <param name="TestId">TestId is required to check test leval template</param>
        /// <returns></returns>
        /// <returns>Returns bool value </returns>
        internal static bool IsMailEnabledTestAssessment(long TestId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    if (TestId > 0)
                    {
                        return db.TestSettings.Any(x => x.TestId == TestId && x.IsMailEnabledTestAssessment == 1);
                    }
                    else
                    {
                        return db.MasterTestSettings.Any(x => x.CustomerId == UserSession.CustomerId && x.Status == 1 && x.IsMailEnabledTestAssessment == 1);
                    }
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.IsMailEnabledTestAssessment.exception = " + ex.ToString());
                return false; // Return a safe default value in case of an error
            }
        }


        #endregion

        #region Mail Template

        public bool IM_InsUpdInvitationTemplate()
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {

                    TestSetting TS = db.TestSettings.FirstOrDefault(x => x.TestId == TestId);

                    if (TS != null)
                    {
                        TS.InvitationTemplate = InvitationMailTemplate == null ? "" : InvitationMailTemplate.Trim();
                        TS.ModifiedOn = DateTime.Now;

                        db.SaveChanges();

                        return true;
                    }

                    else
                    {
                        TS = new TestSetting();

                        TS.TestId = TestId;
                        TS.ShowWindowViolationPopup = 0;
                        TS.WindowViolationLimit = 0;
                        TS.TerminateOnWV = 0;
                        TS.InvitationTemplate = InvitationMailTemplate == null ? "" : InvitationMailTemplate.Trim();

                        db.TestSettings.Add(TS);

                        db.SaveChanges();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_InsUpdInvitationTemplate.exception - Testid = " + TestId + " : " + ex.ToString());
            }
            return false;
        }

        public void IM_GetInvitationTemplate()
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {

                    TestSetting TS = db.TestSettings.FirstOrDefault(x => x.TestId == TestId);

                    if (TS != null)
                    {
                        InvitationMailTemplate = HttpUtility.HtmlDecode(TS.InvitationTemplate);
                    }

                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_InsUpdInvitationTemplate.exception - Testid = " + TestId + " : " + ex.ToString());
                InvitationMailTemplate = "";
            }
        }

        #endregion

        #region Mail Template For Preview
        public PreviewInviteMail IM_GetMailTemplate(int EmailTypeId)
        {
            try
            {
                PreviewInviteMail previewMail = new PreviewInviteMail();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    TestSettingEmailTemplate result = db.TestSettingEmailTemplates.FirstOrDefault(x => x.CustomerId == UserSession.CustomerId && x.TestId == TestId && x.EmailTypeId == EmailTypeId && x.Status == 1);
                    if (result != null)
                    {
                        previewMail.MailSubject = HttpUtility.UrlDecode(result.Subject);
                        previewMail.MailTemplate = HttpUtility.UrlDecode(result.Body);
                    }
                    else
                    {
                        var mailTemplate = db.CustomerEmailFormats.Where(x => x.CustomerId == UserSession.CustomerId && x.EmailTypeId == EmailTypeId).Select(x => new { x.Body, x.Subject }).FirstOrDefault();
                        if (mailTemplate != null)
                        {
                            previewMail.MailSubject = HttpUtility.UrlDecode(string.IsNullOrEmpty(mailTemplate.Subject) ?
                            EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Subject : mailTemplate.Subject.Trim());
                            previewMail.MailTemplate = HttpUtility.UrlDecode(string.IsNullOrEmpty(mailTemplate.Body) ?
                            EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Body : mailTemplate.Body.Trim());

                        }
                        else
                        {
                            switch (EmailTypeId)
                            {
                                case (int)TestEmailTemplateEmailType.InviteCandidateEmail:
                                    previewMail.MailTemplate = HttpUtility.UrlDecode(EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Body).Replace("\n", "");
                                    previewMail.MailSubject = (EmailTemplates.DefaultEmailTemplates.TestInvitationEmailTemplate.Subject);
                                    break;
                                case (int)TestEmailTemplateEmailType.TestAssessmentAssignmentEmail:
                                    previewMail.MailTemplate = HttpUtility.UrlDecode(EmailTemplates.DefaultEmailTemplates.TestAssessmentAssignmentEmailTemplate.Body).Replace("\n", "");
                                    previewMail.MailSubject = HttpUtility.UrlDecode(EmailTemplates.DefaultEmailTemplates.TestAssessmentAssignmentEmailTemplate.Subject);
                                    break;
                                default:
                                    StringBuilder sb = new StringBuilder("Welcome to {COMPANY_NAME}| {TEST_ALIAS_NAME}");
                                    previewMail.MailSubject = sb.ToString();

                                    StringBuilder sb1 = new StringBuilder("<table cellpadding=\"0\" cellspacing=\"0\" id=\"MacchiatoBodyMain\" style=\"background-color:#F8F8FA; overflow:auto;\" width=\"100%\"><tbody><tr style=\"font-family:GothamSSm-Book,Helvetica,Arial,Sans-Serif;line-height:30px;\"><td>");
                                    sb1.Append("<table cellpadding=\"0\" cellspacing=\"0\" class=\"email-template-reuse-table-for-all\" style=\"margin:0 auto;\"><tbody><tr><td>");
                                    sb1.Append("<table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:16px; padding:25px; background-color:white; margin-top:10px; width:700px; padding-bottom:0px;\"><tbody><tr>");
                                    sb1.Append("<td><strong><u><em>Hi there,</em></u></strong></td></tr><tr><td><br>");
                                    sb1.Append("80% of the top-notch talents that we hired, loved our {TEST_ALIAS_NAME}</td></tr>");
                                    sb1.Append("<tr><td><br>It’s inventive, it’s fun, and will probably finish before you have drained the last drop of your favorite Mocha.</td></tr>");
                                    sb1.Append("<tr><td><br>The test is already set up for you. All you have to do is sit back, relax, and click the assessment link at the end of the email, whenever you are ready. Also, this is an <a href=\"https://help.imocha.io/my-test-mentions-image-proctoring-what-is-it\" style=\"color:blue;\" target=\"_blank\">image proctored test.</a> (oh we trust you, it’s just that we want to know your favorite Mocha :-)) (Please remove this line if it is not an image proctored test.)</td></tr>");
                                    sb1.Append("<tr><td><br>Know more about <a href=\"https://help.imocha.io/how-to-take-a-test-on-the-mocha-platform\" style=\"color:blue;\" target=\"_blank\">how to take a test</a> on Mocha. For any queries, send an email to {TEST_INVITATION_EMAILID}</td></tr>");
                                    sb1.Append("<tr><td><br>Level up your career,</td></tr>");
                                    sb1.Append("<tr><td> Best Luck!</td></tr>");
                                    sb1.Append("<tr><td> {COMPANY_NAME}</td ></tr>");
                                    sb1.Append("</tbody></table></td></tr></tbody></table></td></tr></tbody></table>");

                                    previewMail.MailTemplate = sb1.ToString();
                                    break;
                            }
                        }

                    }
                    return previewMail;
                }
            }
            catch (Exception e)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_GetMailTemplate.exception- UserID = " + UserSession.UserId + " : " + e.ToString());
            }
            return null;
        }

        #endregion

        #region Verify Bulk Invitation Excel
        public List<string> ImportExcel(HttpPostedFileBase[] file)
        {
            int excelVerification;

            List<string> ErrorList = new List<string>();

            if (file == null)
            {
                ErrorList.Add("EmptyExcel");
            }
            int verifyExtension = VerifyFileExtension(file);

            if (verifyExtension == 0)
            {
                ErrorList.Add("ExtnError");
            }

            DataTable dt = new DataTable();
            dt = firstTable;
            excelVerification = VerifyExcelColumns(dt, file);

            if (excelVerification == 0)
            {
                ErrorList.Add("InvalidFormat");
            }
            if (excelVerification == 3)
            {
                ErrorList.Add("NotMoreThan1500");
            }
            if (excelVerification == 4)
            {
                ErrorList.Add("EmptyExcel");
            }

            excelVerification = VerifyExcelFile(dt, file);
            if (excelVerification == 0)
            {
                foreach (string str in ErrorList)
                {
                    if (!ErrorList.Contains(str))
                        ErrorList.Add(str);
                }

            }

            if (ErrorList.Count == 0)
            {

                // Analyze Excel
                logDT = new DataTable("Logs");
                logDT.Columns.Add("Email Address");
                logDT.Columns.Add("Applicant ID (optional)");
                DataRow workRow;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    workRow = logDT.NewRow();
                    for (int j = 0; j < 2; j++)
                    {
                        workRow[j] = 0;
                    }
                    logDT.Rows.Add(workRow);

                }


                var testId = this.TestId;
                var testLink = this.TestLink;
                var isRemind = this.IsRemind;
                var reminderFrequency = this.ReminderFrequency;
                var noOfReminders = this.NoOfReminders;
                var testLinkId = this.TestLinkId;
                var blobName = ExportExcel(dt, logDT, file[0].FileName, testId, testLink, isRemind, reminderFrequency, noOfReminders, testLinkId);

                var queueMessage = $"{blobName} | {testLinkId} | {file[0].FileName}";

                //IMAzureQueue.AddMessageToQueue("bulkinvitationqueue", queueMessage);
                IMAzureQueue.AddMessageToQueue("bulkinvitationqueuestaging", queueMessage);
            }
            return ErrorList;
        }

        public int VerifyFileExtension(HttpPostedFileBase[] file)
        {
            IExcelDataReader excelReader = null;
            try
            {
                if (file != null)
                {
                    string extension = Path.GetExtension(file[0].FileName);

                    if (extension == ".xls" || extension == ".xlsx")
                    {
                        switch (extension)
                        {
                            case ".xls": //Excel 97-03.
                                         //1. Reading from a binary Excel file ('97-2003 format; *.xls)
                                excelReader = ExcelReaderFactory.CreateBinaryReader(file[0].InputStream);
                                break;

                            case ".xlsx": //Excel 07 and above.
                                          //2. Reading from a OpenXml Excel file (2007 format; *.xlsx)
                                excelReader = ExcelReaderFactory.CreateOpenXmlReader(file[0].InputStream);
                                break;
                        }
                    }
                    //3. DataSet - The result of each spreadsheet will be created in the result.Tables
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();

                    ds = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });

                    firstTable = ds.Tables[0];

                    sheetName = ds.Tables[0].TableName;

                    excelReader.Close();
                    return 1;
                }
                else
                    return 0;
            }

            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel/VerifyFileExtension/UserId-" + UserSession.UserId + ex.ToString().Trim());

                return 0;
            }

        }

        public int VerifyExcelColumns(DataTable excel, HttpPostedFileBase[] file)
        {
            string[] sExcelColumnheaderList = new string[] { "Email Address", "Applicant ID (optional)" };

            try
            {
                if (excel.Columns.Count >= 2)
                {
                    if (excel.Columns[0].ColumnName.ToLower().Trim() == "status")
                    {
                        return 0;
                    }
                    if (excel.Columns[1].ColumnName.ToLower().Trim() == "status")
                    {
                        return 0;
                    }
                    if (excel.Columns[0].ColumnName.ToLower().Trim() == "remarks")
                    {
                        return 0;
                    }
                    if (excel.Columns[1].ColumnName.ToLower().Trim() == "remarks")
                    {
                        return 0;
                    }
                    if (excel.Columns.Count > 2)
                    {
                        if (excel.Columns[2].ColumnName.ToLower().Trim() == "status")
                        {
                            return 0;
                        }
                        if (excel.Columns[3].ColumnName.ToLower().Trim() == "status")
                        {
                            return 0;
                        }
                        if (excel.Columns[2].ColumnName.ToLower().Trim() == "remarks")
                        {
                            return 0;
                        }
                        if (excel.Columns[3].ColumnName.ToLower().Trim() == "remarks")
                        {
                            return 0;
                        }
                    }
                    if (excel.Columns[0].ColumnName.ToLower().Trim() != "email address")
                    {
                        return 0;
                    }
                    if (excel.Columns[1].ColumnName.ToLower().Trim() != "applicant id (optional)")
                    {
                        return 0;
                    }
                }
                if (excel.Rows.Count == 0)
                {
                    return 4;
                }
                if (excel.Rows.Count > 1000)
                {
                    return 3;
                }

                int i = 0;
                //For Header Extraction
                for (i = 0; i < excel.Columns.Count && i < 2; i++)
                {
                    try
                    {
                        excel.Columns[sExcelColumnheaderList[i].ToString()].SetOrdinal(i);
                    }
                    catch (Exception ex)
                    {
                        General.ErrorLog("iMocha.Web/Models/InviteModel/VerifyExcelColumns/UserId-" + UserSession.UserId + ex.ToString().Trim());
                        return 0;
                    }
                }


                if (excel.Columns.Count > 2)
                {
                    if (i <= excel.Columns.Count)
                    {
                        for (; excel.Columns.Count > 2; i++)
                        {
                            try
                            {
                                if (excel.Columns.Count > 2)
                                {
                                    excel.Columns.RemoveAt(2);
                                }
                            }
                            catch (Exception ex)
                            {
                                General.ErrorLog("iMocha.Web/Models/InviteModel/VerifyExcelColumns/UserId-" + UserSession.UserId + ex.ToString().Trim());
                                return 0;
                            }
                        }
                    }
                }

                //if (excel.Columns.Count >= 2)
                //{
                //    if (excel.Columns[0].ColumnName.ToLower().Trim() != "status")
                //    {
                //        excel.Columns.Add("Status").SetOrdinal(2);
                //    }
                //    if (excel.Columns[1].ColumnName.ToLower().Trim() != "remarks")
                //    {
                //        excel.Columns.Add("Remarks").SetOrdinal(3);
                //    }
                //}
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel/VerifyExcelColumns/UserId-" + UserSession.UserId + ex.ToString().Trim());
                return 0;
            }
            return 1;
        }

        public int VerifyExcelFile(DataTable excel, HttpPostedFileBase[] file)
        {
            if (VerifyExcelColumns(excel, file) != 0)
            {
                return 1;
            }
            return 0;
        }

        public string ExportExcel(DataTable dt, DataTable logDT, string filename, long testId, long testLink, bool isRemind, int reminderFrequency, int noOfReminders, long testLinkId)
        {
            string TempFile = Guid.NewGuid().ToString();
            try
            {
                TempFile = TempFile.Substring(0, 8);

                TempFile = HttpContext.Current.Server.MapPath(@"~\Assets\Temp") + "\\" + TempFile + ".xlsx";

                File.Copy(HttpContext.Current.Server.MapPath(@"~\Assets\Temp\Sample") + "\\SampleExcel.xlsx", TempFile, true);

                //Get file info of temp excel file
                FileInfo newFile = new FileInfo(TempFile);

                //Create ExcelPackage for excel file
                ExcelPackage pck = new ExcelPackage(newFile);

                //Remove default sheet ("Sheet1")
                if (pck.Workbook.Worksheets.Count > 0)
                {
                    pck.Workbook.Worksheets.Delete("Sheet1");
                }

                //Add excel sheet with assessment name and category
                var ws = pck.Workbook.Worksheets.Add("Candidates");

                DataTable ETECandiateTable = dt;

                int ColumnCount = 1;        //Column counter for temp excel
                int RowCount = 1;           //Row counter for temp excel

                //Header : Add and set header of excel sheet (Candidate Details)
                ws.View.ShowHeaders = true;         //Show coloumn and row header (default header)
                foreach (DataColumn Column in ETECandiateTable.Columns)
                {
                    ws.Cells[RowCount, ColumnCount].Style.Font.Bold = true;
                    ws.Cells[RowCount, ColumnCount].Value = Column.ColumnName;

                    ColumnCount++;
                }


                // Store fields in worksheet
                foreach (DataRow Row in ETECandiateTable.Rows)
                {
                    RowCount++;
                    ColumnCount = 1;


                    foreach (object cell in Row.ItemArray)
                    {
                        ws.Cells[RowCount, ColumnCount].Value = cell.ToString().Trim();

                        ColumnCount++;
                    }
                }
                pck.Save();     //Save excel package

            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/ExportExcel.exception -  UserID = " + UserSession.UserId + " : " + Ex.ToString());
            }

            var blobName = SaveExcelInBlobStorage(TempFile, filename, testId, testLink, isRemind, reminderFrequency, noOfReminders, testLinkId);

            return blobName;
        }
        public string SaveExcelInBlobStorage(string tempFile, string fileName, long testId, long testLink, bool isRemind, int reminderFrequency, int noOfReminders, long testLinkId)
        {
            try
            {
                IMAzureBlob IMAzureBlob = new IMAzureBlob();

                fileName = fileName.Replace("_", "");

                //string shortFileName = UserSession.UserId + "_" + fileName + "_" + testId + "_" + testLink + "_" + testLinkId + "_" + isRemind + "_" + reminderFrequency + "_" + noOfReminders + "_" + DateTime.Now.ToString("ddMMMyyyy_HHmmss");
                //shortFileName = shortFileName + Path.GetExtension(fileName);

                string blobFileName = $"{testLinkId}_{fileName}_{DateTime.UtcNow.Ticks}{Path.GetExtension(fileName)}";

                IMAzureBlob.UploadBlobAsFile("imbulkinvitation", blobFileName, tempFile);

                return blobFileName;
            }

            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/SaveInExcelBlobStorage.exception= UserId- " + UserSession.UserId + ex.ToString().Trim());

                return "";
            }
        }


        /// <summary>
        /// Is Accessibility Allow MyAssessments On
        /// </summary>
        /// <param name="customerId">cCustomerId</param>
        /// <returns>Returns IsAccessibilityAllowMyAssessmentsOn flag value</returns>
        internal static bool IsAccessibilityAllowMyAssessmentsOn(long customerId)
        {
            bool isAccessibilityAllowMyAssessmentsOn = false;
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var customerSettings = db.CustomerSettingMappings.FirstOrDefault(x => x.CustomerId == customerId && x.CustomerSettingId == 14 && x.Status == 1); //// Here that 14 is ACCESSIBILITY_ALLOW_MY_ASSESSMENTS
                if (customerSettings != null && Convert.ToBoolean(customerSettings.ValueBool))
                {
                    isAccessibilityAllowMyAssessmentsOn = true;
                }
            }
            return isAccessibilityAllowMyAssessmentsOn;
        }

        #endregion
    }
    public class InviteModelList
    {
        #region Properties
        public long TestId { get; set; }
        public string TestName { get; set; }
        public string Accessskey { get; set; }
        public int AllCount { get; set; }
        public int PassCount { get; set; }
        public List<InviteModel> InviteList { get; set; }
        public string TestURL { get; set; }

        #endregion

        #region Constructor

        public InviteModelList()
        {
            TestName = "";
            InviteList = new List<InviteModel>();
        }
        #endregion
    }

    public class InvitationCancellationMocel
    {
        #region Properties
        public string InvitationLst { get; set; }
        public string InvitationIdLst { get; set; }
        public string Emails { get; set; }
        public string TestName { get; set; }
        public long TestId { get; set; }
        #endregion

        public InvitationCancellationMocel()
        {
            TestName = "";
            Emails = "";
            InvitationLst = "";
            InvitationIdLst = "";
        }

        #region Method

        public bool IM_CancelTestInvitations()
        {
            try
            {
                if (this.InvitationLst != string.Empty)
                {

                    Emails = Emails.Remove(Emails.IndexOf(','), 1).Trim();
                    InvitationLst = InvitationLst.Remove(InvitationLst.IndexOf(','), 1).Trim();

                    InviteDCL InviteDC = new InviteDCL();
                    string MailSubject = "";
                    string MailBody = "";
                    string Flag = "";
                    string TestAliasName = "";

                    int Result = InviteDC.IM_CancelTestInvitations(InvitationLst, UserSession.CustomerId, TestId, out Flag, out MailSubject, out MailBody, out TestAliasName);

                    MailBody = HttpUtility.UrlDecode(string.IsNullOrEmpty(MailBody) ?
                           EmailTemplates.DefaultEmailTemplates.CancelTestInvitationEmailTemplate.Body : MailBody.Trim());

                    MailSubject = HttpUtility.UrlDecode(string.IsNullOrEmpty(MailSubject) ?
                        EmailTemplates.DefaultEmailTemplates.CancelTestInvitationEmailTemplate.Subject : MailSubject.Trim());

                    if (Result > 0)
                    {
                        string[] str = Emails.Split(',');
                        if (UserSession.CustomerId != 258796)
                        {
                            // send mail to candidate, whose invitations were cancelled
                            SendMail(str, MailBody, MailSubject, Flag, TestAliasName);
                            //commented by namita as already removed | in send mail function
                            //InvitationIdLst = InvitationIdLst.Substring(0);   // remove first | from string 
                            im.events.TestInvitationEvents.CancelInvitation(InvitationIdLst, ApplState.AppEventEnvironment);
                        }
                        return true;
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/InviteModel.cs/IM_CancelTestInvitations.Exception- TestName = " + TestName + " : " + Ex.ToString());
            }

            return false;
        }

        public void SendMail(string[] str, string MailBody, string MailSubject, string Flag, string TestAliasName)
        {
            try
            {
                // Send Email: Start                  
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();

                XmlDocument xml = new XmlDocument();
                string path = "http://" + HttpContext.Current.Request.Url.Authority + "/Content/mailformat/CancelInvitations.xml";
                xml.Load(path);
                XmlNodeList xnList = xml.SelectNodes("/Mail");
                foreach (XmlNode xn in xnList)
                {
                    oME.EmailFrom = UserSession.CompanyEmailId;

                    Regex rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                    MailBody = rgx.Replace(MailBody, TestAliasName);

                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                    MailSubject = rgx.Replace(MailSubject, UserSession.CompanyName);

                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                    MailBody = rgx.Replace(MailBody, UserSession.CompanyName);

                    rgx = new Regex("{TEST_ALIAS_NAME}", RegexOptions.IgnoreCase);
                    MailSubject = rgx.Replace(MailSubject, TestAliasName);

                    rgx = new Regex("{TEST_INVITATION_EMAILID}", RegexOptions.IgnoreCase);
                    MailBody = rgx.Replace(MailBody, UserSession.CommunicationEmailId);

                    oME.EmailSMTP = xn["smtp"].InnerText;
                    oME.UserId = xn["id"].InnerText;
                    oME.UserPassword = xn["password"].InnerText;
                }

                oME.EmailFromAlias = UserSession.CompanyName;
                string[] CancleInvitations = null;
                int i = 0;
                InvitationIdLst = InvitationIdLst.Substring(1);
                foreach (string val in str)
                {
                    try
                    {
                        string Body = MailBody;
                        string Subject = MailSubject;

                        Regex rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                        oME.EmailSubject = rgx.Replace(Subject, val);

                        rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                        oME.EmailContent = rgx.Replace(Body, val);


                        oME.EmailTo = new StringBuilder();

                        string sendingResult = string.Empty;

                        General.ErrorLog("Mail sent to: " + val.Trim());
                        General.ErrorLog("Mail sent from: " + oME.EmailFrom);
                        General.ErrorLog("Mail Subject: " + oME.EmailSubject);

                        var from = new EmailAddress(oME.EmailFrom);
                        var subject = oME.EmailSubject;

                        var to = new EmailAddress(val.Trim());
                        var plainTextContent = "Hello, Email from the helper [SendSingleEmailAsync]!";
                        var htmlContent = oME.EmailContent;

                        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                        msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);

                        InviteEmailArgumentData invite = new InviteEmailArgumentData();
                        invite.CustomerId = UserSession.CustomerId;
                        invite.UserId = UserSession.UserId;

                        CancleInvitations = InvitationIdLst.Split('|');
                        long Testinvitation = Convert.ToInt64(CancleInvitations[i].Trim());
                        invite.TestInvitationId = Testinvitation;
                        i++;


                        invite.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                        sendingResult = SendGridMailSend.SendCancelInviteMailAsync(msg, invite);


                        //sendingResult = oMEng.SendEMail(oME);

                        if (sendingResult == "true")
                        {
                            General.ErrorLog("Invitation cancellation mail Success" + " : " + "Email Address : " + val.Trim());
                        }
                        else
                        {
                            General.ErrorLog("Invitation cancellation mail failure" + " : " + "Email Address : " + val.Trim());
                        }
                    }
                    catch (Exception exception)
                    {
                        General.ErrorLog(@"\iMocha.WebRole\Models\InviteModel.SendMail.Exception - Email = " + val + " : " + exception.ToString());
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog(@"\iMocha.WebRole\Models\InviteModel.SendMail.Exception - Email = " + str + " : " + Ex.ToString());
            }
        }

        #endregion


    }

    public class PreviewInviteMail
    {
        public string MailTemplate { get; set; }
        public string MailSubject { get; set; }
    }

}