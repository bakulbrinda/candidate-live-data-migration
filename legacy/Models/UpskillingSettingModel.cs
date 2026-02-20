using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace iMocha.Web.Models
{
    public class UpskillingSettingModel
    {
        public long TestId { get; set; }
        public List<long> DepartmentGroupId { get; set; }
        public List<long> JobRoleGroupId { get; set; }

        public List<SelectListItem> DepartmentGroups { get; set; }
        public List<SelectListItem> JobRoleGroups { get; set; }

        public int? RetakeAllowedInUpskilling { get; set; }
        public int? TestRetakeWaitingPeriod { get; set; }

        #region Constructor

        public UpskillingSettingModel()
        {

            DepartmentGroups = new List<SelectListItem>();
            DepartmentGroupId = new List<long>();
            JobRoleGroupId = new List<long>();
        }
        #endregion

        #region Method
        public UpskillingSettingModel IM_GetUpskillingSettingForTestId()
        {
            UpskillingSettingModel UpskillingSettingM = new UpskillingSettingModel();

            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var department = db.Upskilling_TestToDepartmentMapping.Where(x => x.TestId == this.TestId && x.Status == 1)
                        .Select(s => new
                        {
                            DepartmentId = s.DepartmentId
                        }).ToList();
                if (department != null && department.Count() > 0)
                {
                    foreach (var Group in department)
                    {
                        UpskillingSettingM.DepartmentGroupId.Add(Convert.ToInt64(Group.DepartmentId));
                    }
                }

                var jobrole = db.Upskilling_TestToJobRoleMapping.Where(x => x.TestId == this.TestId && x.Status == 1)
                        .Select(s => new
                        {
                            JobRoleId = s.JobRoleId
                        }).ToList();
                if (jobrole != null && jobrole.Count() > 0)
                {
                    foreach (var Group in jobrole)
                    {
                        UpskillingSettingM.JobRoleGroupId.Add(Convert.ToInt64(Group.JobRoleId));
                    }
                }
                var testUpskillingSetting = db.TestSettings
                                            .Where(x => x.TestId == this.TestId)
                                            .Select(x => new
                                            {
                                                x.RetakeAllowedInUpskilling,
                                                x.TestRetakeWaitingPeriod
                                            })
                                            .FirstOrDefault();

                if (testUpskillingSetting != null)
                {
                    UpskillingSettingM.RetakeAllowedInUpskilling = Convert.ToInt32(testUpskillingSetting.RetakeAllowedInUpskilling);
                    UpskillingSettingM.TestRetakeWaitingPeriod = testUpskillingSetting.TestRetakeWaitingPeriod;
                }

                UpskillingSettingM.DepartmentGroups = db.Upskilling_DepartmentMaster.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).Select(x =>
                  new SelectListItem
                  {
                      Value = x.DepartmentId.ToString(),
                      Text = x.DepartmentName
                  }).ToList<SelectListItem>();

                UpskillingSettingM.JobRoleGroups = db.Upskilling_JobRoleMaster.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).Select(x =>
                  new SelectListItem
                  {
                      Value = x.JobRoleId.ToString(),
                      Text = x.JobRoleName
                  }).ToList<SelectListItem>();

            }

            return UpskillingSettingM;
        }

        public UpskillingSettingModel IM_SaveUpskillingSettingForTestId()
        {
            try
            {
                TestDCL TestDC = new TestDCL();
                TestSettingEntities UpskillingTestSettingE = new TestSettingEntities();

                UpskillingTestSettingE.TestId = this.TestId.ToString();


                string DepartmentGroupXML = "<DepartmentGroups>";
                foreach (long id in this.DepartmentGroupId)
                {
                    DepartmentGroupXML += "<Group DepartmentGroupId = '" + id + "'></Group>";
                }
                DepartmentGroupXML += "</DepartmentGroups>";

                UpskillingTestSettingE.DepartmentGroupXML = DepartmentGroupXML;

                string JobRoleGroupXML = "<JobRoleGroups>";
                foreach (long id in this.JobRoleGroupId)
                {
                    JobRoleGroupXML += "<Group JobRoleGroupId = '" + id + "'></Group>";
                }
                JobRoleGroupXML += "</JobRoleGroups>";

                UpskillingTestSettingE.JobRoleGroupXML = JobRoleGroupXML;
                var CustomerId = (int?)UserSession.CustomerId;
                var UserId = UserSession.UserId;
                List<Upskilling_EmployeeMaster> Model;

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var Mailsent = db.MasterTestSettings.AsNoTracking().FirstOrDefault(x => x.CustomerId == CustomerId && x.Status == 1);
                    //Existing department and jobrole
                    if (Mailsent.IsMailOnAssignedAssessment != null && Mailsent.IsMailOnAssignedAssessment == 1)
                    {

                        foreach (long id in this.DepartmentGroupId)
                        {
                            var department = db.Upskilling_TestToDepartmentMapping.Where(x => x.TestId == this.TestId && x.DepartmentId == id && x.Status == 1).Select(x => x.DepartmentId).ToList();

                            foreach (long jid in this.JobRoleGroupId)
                            {
                                var jobrole = db.Upskilling_TestToJobRoleMapping.Where(x => x.TestId == this.TestId && x.JobRoleId == jid && x.Status == 1).Select(x => x.JobRoleId).ToList();
                                if (department.Count() == 0 || jobrole.Count() == 0)
                                {
                                    Model = (from UEM in db.Upskilling_EmployeeMaster
                                             join EDM in db.Upskilling_EmployeeToDepartmentMapping on UEM.EmployeeId equals EDM.EmployeeId
                                             //  join UDM in db.Upskilling_DepartmentMaster on EDM.DepartmentId equals UDM.DepartmentId
                                             join EJM in db.Upskilling_EmployeeToJobRoleMapping on EDM.EmployeeId equals EJM.EmployeeId
                                             // join UJM in db.Upskilling_JobRoleMaster on EJM.JobRoleId equals UJM.JobRoleId
                                             join UM in db.UserMasters on UEM.CreatedBy equals UM.UserId
                                             where UEM.CustomerId == CustomerId && UEM.Status == 1 && UM.UserId == UserId
                                             && EDM.DepartmentId == id && EJM.JobRoleId == jid
                                             select UEM).ToList();
                                    if (Model.Count > 0 || Model != null)
                                    {
                                        foreach (var data in Model)

                                        {
                                            SendNewAssessmentAssignedMail(data);
                                        }
                                    }
                                }

                            }

                        }
                    }
                }
                TestSettingEntities ReturnedResult = TestDC.IM_SaveUpskillingTestSettingForTestId(UpskillingTestSettingE);


            }

            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/AdvanceSettingModel.cs/IM_SaveAdvanceSettingForTestId.Exception- TestId = " + TestId + " : " + Ex.ToString());
            }

            return null;
        }
        private int SendNewAssessmentAssignedMail(Upskilling_EmployeeMaster EnrollUser)
        {
            try
            {
                // Send Email: Start
                StringBuilder _emailTo = new StringBuilder(EnrollUser.Email.Trim());
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();
                StringBuilder sb = new StringBuilder();

                oME.EmailFrom = UserSession.CompanyEmailId;
                oME.EmailSubject = "iMocha Reminder - New Test Assigned.";
                sb.Append("<table cellpadding='0' cellspacing = '0' id='MacchiatoBodyMain' style ='overflow: auto;' width='100%'><tbody>");
                sb.Append("<tr style='font-family:'GothamSSm-Book',Helvetica,Arial,Sans-Serif;line-height:30px;'><td>");
                sb.Append("<table cellpadding='0' cellspacing='0' class='email-template-reuse-table-for-all' style='margin:0 auto;'>");
                sb.Append("<tbody><tr><td><table align ='center' border='0' cellpadding='0' cellspacing='0' style='font-size:16px;padding:25px;background-color:white;margin-top:10px;width:700px;padding-bottom:0px;'>");
                //sb.Append("<tbody><tr><td><br />Subject: iMocha reminder for pending assessment in your account</td></tr>");
                sb.Append("<tbody><tr><td><br />Hey,</td></tr>");
                sb.Append("<tr><td style='padding-bottom:10px;'>An test has been assigned to you.Please log on to the learner portal to view all your assigned test.</td></tr>");
                sb.Append("<tr><td style='text-align:center'>");
                sb.Append("<a href='" + UserSession.CustomUpskillingURL + "'style='display:block;width:270px;height:44px;font-size:18px;background:#40C0FA;text-align:center;border-radius:4px;border:1px solid #40C0FA; color:#fff;text-decoration:none;line-height:42px; margin:0px auto;'>View Test</a>");
                sb.Append("<p style='margin:12px 0px; font-size:14px;line-height:28.8px;margin:14px 0px;color:#74828a;'>or</p>");
                sb.Append("<a href = '" + UserSession.CustomUpskillingURL + "'style ='text-decoration:none;color:#40C0FA;'>" + UserSession.CustomUpskillingURL + "</a></td></tr>");
                sb.Append("<tr><td style='text-align:center;'><br />In case you are not able to access,<br/>contact us at <a href='mailto:support@imocha.io'style='text-decoration:none; color:#1084C6;'>support@imocha.io</a></td></tr>");
                sb.Append("</tbody></table>");
                sb.Append("</td></tr></tbody></table>");
                sb.Append("</td></tr></tbody></table>");

                oME.EmailContent = sb.ToString();

                oME.EmailSMTP = "smtp.sendgrid.net";
                oME.UserId = "iMocha";
                oME.UserPassword = "interview1234";
                //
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
                msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);
                emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.UPSKILLING_EMPLOYEE_EMAILNOTIFICATION);
                //oMEng.SendEMail(oME);
                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }

        public UpskillingSettingModel IM_SaveReattemptForTestId()
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var testSetting = db.TestSettings.FirstOrDefault(x => x.TestId == TestId);
                    testSetting.RetakeAllowedInUpskilling = this.RetakeAllowedInUpskilling;
                    testSetting.TestRetakeWaitingPeriod = this.TestRetakeWaitingPeriod;
                    testSetting.ModifiedOn = DateTime.UtcNow;
                    testSetting.ModifiedBy = UserSession.UserId;
                    db.SaveChanges();

                    return this;
                }


            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/AdvanceSettingModel.cs/IM_SaveTestNameAndTestAliseNameForTestId.Exception- TestId = " + TestId + " : " + Ex.ToString());
            }

            return null;
        }
        #endregion
    }
}