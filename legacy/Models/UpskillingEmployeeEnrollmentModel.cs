using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using SendGrid.Helpers.Errors.Model;

namespace iMocha.Web.Models
{
    public class UpskillingEmployeeEnrollmentModel
    {
        StringBuilder MailFormat;

        #region Properties
        public string Email { get; set; }
        public long EmployeeId { get; set; }
        public long CustomerId { get; set; }
        public long TimeZoneId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? LastLogIn { get; set; }
        public int Status { get; set; }
        public long? CreatedBy { get; set; }
        public string CreatedOnString { get; set; }
        public string LastLoginString { get; set; }

        public long? DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public long? JobRoleId { get; set; }
        public string JobRoleName { get; set; }
        public string EnrolledEmailId { get; set; }

        List<DepartmentList> departmentlist { get; set; }
        List<JobRoleList> jobrolelist { get; set; }

        #endregion

        public UpskillingEmployeeEnrollmentModel()
        {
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
            MailFormat.Append("&lt;tbody&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;width:100%;&quot;&gt;");
            MailFormat.Append("&lt;div style=&quot;width:100%;font-size: 18px;font-weight:600;margin:0px 0px 4px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;&quot;&gt;");
            MailFormat.Append("Login Credentials");
            MailFormat.Append("&lt;/div&gt; &lt;/td&gt; &lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;p style=&quot;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("URL: ");
            MailFormat.Append("&lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;");
            MailFormat.Append("{0}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;p style=&quot;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("Login ID: ");
            MailFormat.Append("&lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;");
            MailFormat.Append("{1}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;p style=&quot;font-size:16px;font-family:Helvetica,Verdana, Arial,sans-serif; color: #444;margin: 17px 0px 0px;&quot;&gt;");
            MailFormat.Append("Password: ");
            MailFormat.Append("&lt;span style=&quot;font-weight: 600;opacity:1!important;color:#444;&quot;&gt;");
            MailFormat.Append("{2}");
            MailFormat.Append("&lt;/span&gt;");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td&gt;");
            MailFormat.Append("&lt;hr style=&quot;border:0.5px solid #f0f2f3;margin:24px 0px;&quot;&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/tbody&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;table border=&quot;0&quot; cellspacing=&quot;0&quot; cellpadding=&quot;0&quot; align=&quot;center&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td align=&quot;center&quot; style=&quot;border-radius: 4px; background-color:#55B40B;&quot;&gt;");
            MailFormat.Append("&lt;a href=&quot;{3}&quot; target=&quot;_blank&quot; style=&quot;font-size: 18px; font-family:Helvetica,Verdana, Arial,sans-serif;color: #ffffff; font-weight: bold; text-decoration: none;border-radius:4px; padding: 10px 50px; border: 1px solid #55B40B; display: inline-block;&quot;&gt;Login&lt;/a&gt;");
            MailFormat.Append("&lt;/td&gt;");
            MailFormat.Append("&lt;/tr&gt;");
            MailFormat.Append("&lt;/table&gt;");
            MailFormat.Append("&lt;table border=&quot;0&quot; cellspacing=&quot;0&quot; cellpadding=&quot;0&quot; align=&quot;center&quot;&gt;");
            MailFormat.Append("&lt;tr&gt;");
            MailFormat.Append("&lt;td style=&quot;text-align: center;&quot;&gt;");
            MailFormat.Append("&lt;p style=&quot;margin:12px 0px;font-size: 16px; font-family:Helvetica,Verdana, Arial,sans-serif; line-height: 28.8px;margin:14px 0px;color: #444;&quot;&gt;");
            MailFormat.Append("or");
            MailFormat.Append("&lt;/p&gt;");
            MailFormat.Append("&lt;a href=&quot;{3}&quot; style=&quot;font-weight:600;color:#1084C6;font-size:14px; font-family:Helvetica,Verdana, Arial,sans-serif&quot;&gt;");
            MailFormat.Append("https://upskilling.imocha.io/");
            MailFormat.Append("&lt;/a&gt;");
            MailFormat.Append("&lt;/td&gt; &lt;/tr&gt; &lt;/table&gt;");
            MailFormat.Append("&lt;/td&gt;&lt;/tr&gt;&lt;/table&gt;");
            MailFormat.Append("&lt;/td&gt;&lt;/tr&gt;&lt;/table&gt;");
            MailFormat.Append("</Content>");
            MailFormat.Append("<smtp>smtp.sendgrid.net</smtp>");
            MailFormat.Append("<id>iMocha</id>");
            MailFormat.Append("<password>interview1234</password>");
            MailFormat.Append("</Mail>");
        }
        public UpskillEnrollWrapper IM_GetUpskillEnrollmentForCustomerId(long CustomerId, UpskillEnrollRequestModel UpskillEnrollM)
        {
            UpskillEnrollWrapper EnrollUserList = new UpskillEnrollWrapper();
            List<UpskillingEmployeeEnrollmentModel> UpskillEnrollList = new List<UpskillingEmployeeEnrollmentModel>();
            DataTable AllDataTable = new DataTable();
            try
            {
                UpskillEnrollmentDCL UpskillEnrollDAL = new UpskillEnrollmentDCL();

                UpskillEnrollM = UpskillEnrollM.DateTimeProcessing(UpskillEnrollM);

                // Fiserv Changes
                if (UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
                {
                    AllDataTable = UpskillEnrollDAL.IM_GetAllUpskillEnrollByCustomerId(CustomerId, UpskillEnrollM.StartDateUTC, UpskillEnrollM.EndDateUTC, UpskillEnrollM.EmailSearch, UpskillEnrollM.Status, UpskillEnrollM.DepartmentId, UpskillEnrollM.JobRoleId, UpskillEnrollM.EnrolledBy);
                }
                if (AllDataTable.Rows.Count > 0 || UserSession.CustomerId == 254954 || UserSession.CustomerId == 255128)
                {
                    UpskillEnrollList = ConvertToModelList(AllDataTable, UpskillEnrollM);
                }

                if (UpskillEnrollM.Order == "3")
                {
                    if (UpskillEnrollM.OrderDirction == "asc")
                    {
                        UpskillEnrollList = UpskillEnrollList.OrderBy(x => x.LastLogIn).ToList();
                    }
                    else
                    {
                        UpskillEnrollList = UpskillEnrollList.OrderByDescending(x => x.LastLogIn).ToList();
                    }

                }
                else
                {
                    if (UpskillEnrollM.OrderDirction == "asc")
                    {
                        UpskillEnrollList = UpskillEnrollList.OrderBy(x => x.CreatedOn).ToList();
                    }
                    else
                    {
                        UpskillEnrollList = UpskillEnrollList.OrderByDescending(x => x.CreatedOn).ToList();
                    }
                }

                if (!UpskillEnrollM.IsForDownloadAsExcel)
                {
                    EnrollUserList.data = UpskillEnrollList.Skip(UpskillEnrollM.Start).Take(UpskillEnrollM.Length).ToList();

                }
                else
                {
                    EnrollUserList.data = UpskillEnrollList;
                }
                EnrollUserList.recordsTotal = UpskillEnrollList.Count;

            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Model/UserModel.cs/IM_GetMasterUpskillEnrollmentForCustomerId.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
            }
            return EnrollUserList;
        }
        public string IM_SaveMasterUpskillUsers(EmployeeModel EmployeeM, long CustomerId, long UserId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    if (EmployeeM.EmployeeEmails.Count != 0)
                    {
                        var emailList = "";
                        var count = 0;
                        var totalCount = 0;

                        for (int i = 0; i < EmployeeM.EmployeeEmails.Count; i++)
                        {
                            var email = EmployeeM.EmployeeEmails[i].ToString();
                            var employee = db.Upskilling_EmployeeMaster.FirstOrDefault(x => x.Email == email);

                            if (employee != null)
                            {
                                if (string.IsNullOrEmpty(emailList))
                                {
                                    emailList = employee.Email;
                                }
                                else
                                {
                                    emailList += ", " + employee.Email;
                                }
                            }
                            else
                            {
                                UserPermissionModel upm = new UserPermissionModel();
                                string password = upm.PasswordGenerator(8, true);
                                string EncryptPass = IMEncryptDecrypt.Encrypt(password);

                                employee = new Upskilling_EmployeeMaster();
                                employee.Email = EmployeeM.EmployeeEmails[i];
                                //employee.FullName = EmployeeM.EmployeeEmails[i];
                                employee.FullName = "";
                                employee.CustomerId = CustomerId;
                                employee.TimeZoneId = UserSession.TimeZoneID;
                                employee.CreatedBy = UserSession.UserId;
                                employee.CreatedOn = DateTime.UtcNow;
                                employee.Status = 1;
                                employee.Password = EncryptPass;

                                db.Upskilling_EmployeeMaster.Add(employee);
                                db.SaveChanges();

                                //Upskilling Employee Department Mapping
                                Upskilling_EmployeeToDepartmentMapping departmentmapping = new Upskilling_EmployeeToDepartmentMapping();
                                departmentmapping.DepartmentId = EmployeeM.DepartmentId;
                                departmentmapping.EmployeeId = employee.EmployeeId;
                                departmentmapping.CustomerId = UserSession.CustomerId;
                                departmentmapping.CreatedBy = UserSession.UserId;
                                departmentmapping.CreatedOn = DateTime.UtcNow;
                                departmentmapping.Status = 1;
                                db.Upskilling_EmployeeToDepartmentMapping.Add(departmentmapping);
                                db.SaveChanges();

                                //Upskilling Employee Job Role Mapping
                                Upskilling_EmployeeToJobRoleMapping jobrolemapping = new Upskilling_EmployeeToJobRoleMapping();
                                jobrolemapping.JobRoleId = EmployeeM.JobRoleId;
                                jobrolemapping.EmployeeId = employee.EmployeeId;
                                jobrolemapping.CustomerId = UserSession.CustomerId;
                                jobrolemapping.CreatedBy = UserSession.UserId;
                                jobrolemapping.CreatedOn = DateTime.UtcNow;
                                jobrolemapping.Status = 1;
                                db.Upskilling_EmployeeToJobRoleMapping.Add(jobrolemapping);
                                db.SaveChanges();

                                SendEmployeeEnrollmentInvitationMail(employee, EmployeeM.DepartmentId, EmployeeM.JobRoleId);
                                var Mailsent = db.MasterTestSettings.AsNoTracking().FirstOrDefault(x => x.CustomerId == CustomerId && x.Status == 1);

                                if (Mailsent.IsMailOnAssignedAssessment != null && Mailsent.IsMailOnAssignedAssessment == 1)
                                {
                                    Upskilling_EmployeeMaster Model;

                                    Model = (from CT in db.CustTests
                                             join UTD in db.Upskilling_TestToDepartmentMapping on CT.TestId equals UTD.TestId
                                             join UTJ in db.Upskilling_TestToJobRoleMapping on CT.TestId equals UTJ.TestId
                                             join UEM in db.Upskilling_EmployeeMaster on CT.CustomerId equals UEM.CustomerId
                                             where UEM.EmployeeId == employee.EmployeeId && UTD.DepartmentId == EmployeeM.DepartmentId && UTJ.JobRoleId == EmployeeM.JobRoleId
                                              && UTD.Status == 1 && UTJ.Status == 1 && CT.Status == 1 && UEM.Status == 1
                                             select UEM).FirstOrDefault();
                                    if (Model != null)
                                    {
                                        SendNewAssessmentAssignedMail(employee);
                                    }
                                }
                                count++;
                            }
                            totalCount++;
                        }
                        if (string.IsNullOrEmpty(emailList) && count > 0)
                        {
                            return "1 -" + count + "-" + totalCount;
                        }
                        else if (!string.IsNullOrEmpty(emailList) && count > 0)
                        {
                            return emailList + "-" + count + "-" + totalCount;
                        }
                        else if (!string.IsNullOrEmpty(emailList) && count == 0)
                        {
                            return emailList + "-" + count + "-" + totalCount;
                        }
                        else if (string.IsNullOrEmpty(emailList) && count == 0)
                        {
                            return "0";
                        }

                    }

                    return "1";
                }

                return "1";
            }

            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/MasterSettingModel.cs/IM_SaveMasterPerformanceCategoryForCustomerId.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }

            return "0";
        }
        private int SendEmployeeEnrollmentInvitationMail(Upskilling_EmployeeMaster EnrollUser, long? departmentId, long? jobRoleId)
        {
            try
            {
                // Send Email: Start
                StringBuilder _emailTo = new StringBuilder(EnrollUser.Email.Trim());
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();
                XmlDocument xml = new XmlDocument();
                CustomerEmailFormat emailSettings = new CustomerEmailFormat();

                var password = IMEncryptDecrypt.Decrypt(EnrollUser.Password);

                oME.EmailFrom = UserSession.CompanyEmailId;
                //oME.EmailSubject = UserSession.CompanyName + " - Upskilling Invite";

                var department = (dynamic)null;
                var jobRole = (dynamic)null;
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    emailSettings = db.CustomerEmailFormats.FirstOrDefault(x => x.CustomerId == UserSession.CustomerId && x.EmailTypeId == 8);

                    if (emailSettings == null)
                    {
                        emailSettings = new CustomerEmailFormat();
                    }

                    emailSettings.Body = HttpUtility.UrlDecode(string.IsNullOrEmpty(emailSettings.Body) ?
                        EmailTemplates.DefaultEmailTemplates.CandidateEnrollmentTemplate.Body : emailSettings.Body.Trim());

                    emailSettings.Subject = HttpUtility.UrlDecode(string.IsNullOrEmpty(emailSettings.Subject) ?
                        EmailTemplates.DefaultEmailTemplates.CandidateEnrollmentTemplate.Subject : emailSettings.Subject.Trim());

                    department = db.Upskilling_DepartmentMaster.Where(c => c.DepartmentId == departmentId).Select(x => x.DepartmentName).FirstOrDefault();
                    jobRole = db.Upskilling_JobRoleMaster.Where(c => c.JobRoleId == jobRoleId).Select(x => x.JobRoleName).FirstOrDefault();

                }
                xml.LoadXml(MailFormat.ToString());
                XmlNodeList xnList = xml.SelectNodes("/Mail");
                
                foreach (XmlNode xn in xnList)
                {

                    oME.EmailFrom = UserSession.CompanyEmailId;

                    //Updated by gaurav                   
                   
                    Regex rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, UserSession.CompanyName);

                    rgx = new Regex("{COMPANY_NAME}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, UserSession.CompanyName);

                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, _emailTo.ToString());

                    rgx = new Regex("{CANDIDATE_EMAIL_ID}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, _emailTo.ToString());

                    rgx = new Regex("{PASSWORD}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, password);

                    rgx = new Regex("{PASSWORD}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, password);

                    rgx = new Regex("{COMPETENCY}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, department);

                    rgx = new Regex("{COMPETENCY}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, department);

                    rgx = new Regex("{JOB_ROLE}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, jobRole);

                    rgx = new Regex("{JOB_ROLE}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, jobRole);

                    rgx = new Regex("{UPSKILL_URL}", RegexOptions.IgnoreCase);
                    emailSettings.Body = rgx.Replace(emailSettings.Body, UserSession.CustomUpskillingURL.ToString());

                    rgx = new Regex("{UPSKILL_URL}", RegexOptions.IgnoreCase);
                    emailSettings.Subject = rgx.Replace(emailSettings.Subject, UserSession.CustomUpskillingURL.ToString());

                    string content = xn["Content"].InnerText;

                    string mailFormatString = "";

                    mailFormatString = string.Format(content,
                                UserSession.CustomUpskillingURL,
                                _emailTo,
                                password,
                                UserSession.CustomUpskillingURL);

                    oME.EmailContent += emailSettings.Body;
                    oME.EmailContent += mailFormatString;

                    oME.EmailSubject = emailSettings.Subject;
                    oME.EmailSMTP = xn["smtp"].InnerText;
                    oME.UserId = xn["id"].InnerText;
                    oME.UserPassword = xn["password"].InnerText;

                    oME.EmailTo = _emailTo;
                    oME.EmailFromAlias = UserSession.CompanyName;

                    //string sendingResult = string.Empty;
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

                    var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.EMPLOYEE_ENROLLMENT_INVITATION);
                    //sendingResult = oMEng.SendEMail(oME);

                    if (sendingResult == "true")
                    {
                        General.ErrorLog("Reattempt Notification mail Success" + " : " + "Email Address : " + _emailTo);
                    }
                    else
                    {
                        General.ErrorLog("FreeSignUp Notification mail failure" + " : " + "Email Address : " + _emailTo);
                    }
                }
                return 1;

            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }

        public bool EditUser(long DepartmentId, long JobRoleID, long EmployeeID)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var result = db.Upskilling_EmployeeMaster.SingleOrDefault(b => b.EmployeeId == EmployeeID);
                    var CustomerId = UserSession.CustomerId;
                    if (result != null)
                    {

                        var department = db.Upskilling_EmployeeToDepartmentMapping.FirstOrDefault(a => a.EmployeeId == EmployeeID);
                      
                        var Jobrole = db.Upskilling_EmployeeToJobRoleMapping.FirstOrDefault(b => b.EmployeeId == EmployeeID);
                        var Mailsent = db.MasterTestSettings.AsNoTracking().FirstOrDefault(x => x.CustomerId == CustomerId && x.Status == 1);

                        if (Mailsent.IsMailOnAssignedAssessment != null && Mailsent.IsMailOnAssignedAssessment == 1)
                        {
                            //if user click on save button without actually changing departmentid or jobroleid then don't send mail
                            if (department.DepartmentId != DepartmentId || Jobrole.JobRoleId != JobRoleID)
                            {
                                Upskilling_EmployeeMaster Model;
                                Model = (from CT in db.CustTests
                                         join UTD in db.Upskilling_TestToDepartmentMapping on CT.TestId equals UTD.TestId
                                         join UTJ in db.Upskilling_TestToJobRoleMapping on CT.TestId equals UTJ.TestId
                                         join UEM in db.Upskilling_EmployeeMaster on CT.CustomerId equals UEM.CustomerId
                                         where UEM.EmployeeId == EmployeeID && CT.CustomerId == CustomerId
                                         && UTD.DepartmentId == DepartmentId && UTJ.JobRoleId == JobRoleID
                                         && UTD.Status == 1 && UTJ.Status == 1 && CT.Status == 1 && UEM.Status == 1

                                         select UEM).FirstOrDefault();
                                if (Model != null)
                                {
                                    SendNewAssessmentAssignedMail(Model);
                                }
                            }
                        }


                        if (department != null)
                        {
                            //Upskilling Employee Department Mapping
                            department.DepartmentId = DepartmentId;
                            department.EmployeeId = EmployeeID;
                            department.CustomerId = UserSession.CustomerId;
                            department.ModifiedBy = UserSession.UserId;
                            department.ModifiedOn = DateTime.UtcNow;

                            db.SaveChanges();
                        }
                        else
                        {
                            //Upskilling Employee Department Mapping
                            Upskilling_EmployeeToDepartmentMapping departmentmapping = new Upskilling_EmployeeToDepartmentMapping();
                            departmentmapping.DepartmentId = DepartmentId;
                            departmentmapping.EmployeeId = EmployeeID;
                            departmentmapping.CustomerId = UserSession.CustomerId;
                            departmentmapping.CreatedBy = UserSession.UserId;
                            departmentmapping.CreatedOn = DateTime.UtcNow;
                            departmentmapping.Status = 1;
                            db.Upskilling_EmployeeToDepartmentMapping.Add(departmentmapping);
                            db.SaveChanges();
                        }

                       
                        if (Jobrole != null)
                        {
                            //Upskilling Employee Job Role Mapping
                            Jobrole.JobRoleId = JobRoleID;
                            Jobrole.EmployeeId = EmployeeID;
                            Jobrole.CustomerId = UserSession.CustomerId;
                            Jobrole.ModifiedBy = UserSession.UserId;
                            Jobrole.ModifiedOn = DateTime.UtcNow;
                            db.SaveChanges();
                        }
                        else
                        {
                            // Upskilling Employee Job Role Mapping
                            Upskilling_EmployeeToJobRoleMapping jobrolemapping = new Upskilling_EmployeeToJobRoleMapping();
                            jobrolemapping.JobRoleId = JobRoleID;
                            jobrolemapping.EmployeeId = EmployeeID;
                            jobrolemapping.CustomerId = UserSession.CustomerId;
                            jobrolemapping.CreatedBy = UserSession.UserId;
                            jobrolemapping.CreatedOn = DateTime.UtcNow;
                            jobrolemapping.Status = 1;
                            db.Upskilling_EmployeeToJobRoleMapping.Add(jobrolemapping);
                            db.SaveChanges();
                        }
                    }
                }
                return true;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/EditUser.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return false;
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
                oME.EmailSubject = "iMocha Reminder - New Assessment Assigned.";
                sb.Append("<table cellpadding='0' cellspacing = '0' id='MacchiatoBodyMain' style ='overflow: auto;' width='100%'><tbody>");
                sb.Append("<tr style='font-family:'GothamSSm-Book',Helvetica,Arial,Sans-Serif;line-height:30px;'><td>");
                sb.Append("<table cellpadding='0' cellspacing='0' class='email-template-reuse-table-for-all' style='margin:0 auto;'>");
                sb.Append("<tbody><tr><td><table align ='center' border='0' cellpadding='0' cellspacing='0' style='font-size:16px;padding:25px;background-color:white;margin-top:10px;width:700px;padding-bottom:0px;'>");
                //sb.Append("<tbody><tr><td><br />Subject: iMocha reminder for pending assessment in your account</td></tr>");
                sb.Append("<tbody><tr><td><br />Hey,</td></tr>");
                sb.Append("<tr><td style='padding-bottom:10px;'>An assessment has been assigned to you.Please log on to the learner portal to view all your assigned assessments.</td></tr>");
                sb.Append("<tr><td><table border='0'cellspacing ='0'cellpadding ='0'align='center'><tr><td align='center'style='border-radius:4px; background-color:#40C0FA'>");
                sb.Append("<a href='https://upskilling.imocha.io/' target ='_blank'style='font-size:18px;color:#ffffff;font-weight:bold;text-decoration:none;border-radius:4px;padding:10px 95px;border:1px solid #40C0FA;display:inline-block;'>View Assessments</a>");
                sb.Append(" </td></tr></table></td></tr>");
                sb.Append("<tr><td style='text-align:center'>");
                // sb.Append("<a href='https://upskilling.imocha.io/'style='display:inline-block;padding: 5px 70px; font-weight:bold; font-size:18px;background:#40C0FA;text-align:center;border-radius:4px;border:1px solid #40C0FA; color:#fff;text-decoration:none;line-height:42px; margin:0px auto;'>View Assessment</a>");
                sb.Append("<p style='margin:12px 0px; font-size:14px;line-height:28.8px;margin:14px 0px;color:#74828a;'>or</p>");
                sb.Append("<a href = 'https://upskilling.imocha.io/'style ='text-decoration:none;color:#40C0FA;'>https://upskilling.imocha.io/</a></td></tr>");
                sb.Append("<tr><td style='text-align:center;'><br />In case you are not able to access,<br/>contact us at <a href='mailto:support@imocha.io'style='text-decoration:none; color:#1084C6;'>support@imocha.io</a></td></tr>");
                sb.Append("</tbody></table>");
                sb.Append("</td></tr></tbody></table>");
                sb.Append("</td></tr></tbody></table>");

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


        public int IM_Inactivate_UserDetails()
        {
            try
            {
                Upskilling_EmployeeMaster Model;
                // long ActiveUserCount = 0;
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    Model = db.Upskilling_EmployeeMaster.FirstOrDefault(x => x.EmployeeId == this.EmployeeId && x.CustomerId == this.CustomerId);
                    if (Model != null)
                    {
                        Model.Status = 3;
                        db.SaveChanges();

                        SendInactivationMail(Model);

                        return 1;
                    }
                    return 0;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/IM_Inactivate_UserDetails.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return 0;
        }

        public int IM_Activate_UserDetails()
        {
            try
            {
                Upskilling_EmployeeMaster Model;
                // long ActiveUserCount = 0;
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    Model = db.Upskilling_EmployeeMaster.FirstOrDefault(x => x.EmployeeId == this.EmployeeId && x.CustomerId == this.CustomerId);
                    if (Model != null)
                    {
                        Model.Status = 1;
                        db.SaveChanges();
                        SendActivationMail(Model);
                        return 1;
                    }
                    return 0;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/IM_Activate_UserDetails.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return 0;
        }

        private int SendInactivationMail(Upskilling_EmployeeMaster EnrollUser)
        {
            try
            {
                // Send Email: Start
                StringBuilder _emailTo = new StringBuilder(EnrollUser.Email.Trim());
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();
                StringBuilder sb = new StringBuilder();

                oME.EmailFrom = UserSession.CompanyEmailId;
                oME.EmailSubject = UserSession.CompanyName + " - User Inactivation";
                sb.Append("<div style=\"width:650px;margin:20px auto; border:1px solid #08165B;padding:15px;font-size:14px;font-family: 'Roboto', sans-serif; color:#08165B;\">");
                sb.Append("<p style=\"font-size:14px;line-height:180%;margin:0px;\"> Hey!</p><br/>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;margin:0px;\">" + UserSession.CompanyName + " has inactivated your Upskilling Account and you will no longer be able to access it.</p>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;\"> If you have any questions, please mail us at <br/>");
                if (UserSession.LoginEmailId == "danthy.nguyen@team.telstra.com") {
                    sb.Append("<p style=\"font-size:14px;line-height:180%;\"> F1702755@team.telstra.com <br/>");
                }
                else
                {
                    sb.Append("<p style=\"font-size:14px;line-height:180%;\"> " + UserSession.LoginEmailId + " <br/>");
                }
                sb.Append("<p>Team " + UserSession.CompanyName + "</p>");
                sb.Append("</div>");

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
                msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);
                emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.UPSKILLING_EMPLOYEE_INACTIVATION);
                //oMEng.SendEMail(oME);
                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }

        private int SendActivationMail(Upskilling_EmployeeMaster EnrollUser)
        {
            try
            {
                // Send Email: Start
                StringBuilder _emailTo = new StringBuilder(EnrollUser.Email.Trim());
                MailEnt oME = new MailEnt();
                MailEngine oMEng = new MailEngine();
                StringBuilder sb = new StringBuilder();
                string domainUrl = "";
                //string domainUrl = "https://app.iMocha.com";
                //string domainUrl = "http://localhost:29622/";
                //domainUrl = "http://immochaportal-qa.azurewebsites.net/"; //qa
                domainUrl = "https://upskilling.imocha.io/";
                oME.EmailFrom = UserSession.CompanyEmailId;
                oME.EmailSubject = UserSession.CompanyName + " - User Activation";
                sb.Append("<div style=\"width:650px;margin:20px auto; border:1px solid #08165B;padding:15px;font-size:14px;font-family: 'Roboto', sans-serif; color:#08165B\">");
                sb.Append("<p style=\"font-size:14px;line-height:180%;margin:0px;\"> Hey!</p><br/>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;margin:0px;\">" + UserSession.CompanyName + " has activated your Upskilling Account.</p><br/>");

                sb.Append("<a style=\"padding:5px 10px;margin:0px 32%;font-size:14px;color:#fff;background-color:#037dad;text-align:center;text-decoration:none;border-radius:4px;\" target=\"_blank\" href=\"" + domainUrl + "\">Login to your Account</a>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;\"> In case above button is not working, copy and paste, below URL in your browser <br/>");
                sb.Append("<a style=\"display:block; color:#ED6900\" href=\"" + domainUrl + "\">" + domainUrl + "</a>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;\"> If you have any questions, please mail us at <br/>");
                sb.Append("<p style=\"font-size:14px;line-height:180%;\"> " + UserSession.LoginEmailId + " <br/>");
                sb.Append("<p>Welcome abroad,</p>");
                sb.Append("<p>Team " + UserSession.CompanyName + "</p>");
                sb.Append("</div>");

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
                msg.SetFrom(oME.EmailFrom, oME.EmailFromAlias);
                emaildata.Environment = ApplSendgridState.AppSendgridEventEnvironment;

                var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.UPSKILLING_EMPLOYEE_ACTIVATION);
                //oMEng.SendEMail(oME);
                return 1;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/SendVerificationEmailToUser.Exception - UserId = " + UserSession.UserId + " : " + ex.ToString());
            }

            return 0;
        }
        public int IM_ResentCredentialMailToEmployee()
        {
            try
            {
                if (this.EmployeeId > 0)
                {
                    EmployeeModel EmployeeM = new EmployeeModel();
                    using (SEOVellyEntities db = new SEOVellyEntities())
                    {
                        var employee = db.Upskilling_EmployeeMaster.FirstOrDefault(x => x.EmployeeId == this.EmployeeId && x.CustomerId == this.CustomerId);

                        EmployeeM.DepartmentId = db.Upskilling_EmployeeToDepartmentMapping.Where(x => x.EmployeeId == this.EmployeeId && x.CustomerId == this.CustomerId).Select(x => x.DepartmentId).FirstOrDefault();
                        EmployeeM.JobRoleId = db.Upskilling_EmployeeToJobRoleMapping.Where(x => x.EmployeeId == this.EmployeeId && x.CustomerId == this.CustomerId).Select(x => x.JobRoleId).FirstOrDefault();
                        if (employee == null || EmployeeM.DepartmentId == null || EmployeeM.JobRoleId == null)
                        {
                            return -1;
                        }
                        else
                        {
                            return SendEmployeeEnrollmentInvitationMail(employee, EmployeeM.DepartmentId, EmployeeM.JobRoleId);
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/IM_SendVerificationEmailToUser.Exception- UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return 0;
        }
        private List<UpskillingEmployeeEnrollmentModel> ConvertToModelList(DataTable UpskillDataTable, UpskillEnrollRequestModel UpskillEnrollM)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    //Fiserv Changes
                    if (UserSession.CustomerId != 254954 && UserSession.CustomerId != 255128)
                    {
                        return (from user in UpskillDataTable.AsEnumerable()
                                select new UpskillingEmployeeEnrollmentModel()
                                {
                                    Email = user.Field<string>("Email").ToString(),
                                    EmployeeId = Convert.ToInt64(user.Field<Int64>("EmployeeId")),
                                    CreatedOn = Convert.ToDateTime(user.Field<DateTime>("CreatedOn")),
                                    CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(user.Field<DateTime>("CreatedOn")))) ?? "",
                                    LastLogIn = Convert.ToDateTime(user.Field<DateTime?>("LastLogIn") ?? new DateTime()),
                                    //LastLoginString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(user.Field<DateTime>("LastLogIn")))) ?? "",
                                    LastLoginString = string.IsNullOrEmpty(Convert.ToString(user.Field<DateTime?>("LastLogIn"))) ? "" : IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(user.Field<DateTime>("LastLogIn")))) ?? "",
                                    Status = Convert.ToInt32(user.Field<Int32>("Status")),
                                    CreatedBy = Convert.ToInt64(user.Field<Int64>("CreatedBy")),
                                    DepartmentName = string.IsNullOrEmpty(Convert.ToString(user.Field<string>("DepartmentName"))) ? "-" : user.Field<string>("DepartmentName").ToString(),
                                    JobRoleName = string.IsNullOrEmpty(Convert.ToString(user.Field<string>("JobRoleName"))) ? "-" : user.Field<string>("JobRoleName").ToString(),
                                    EnrolledEmailId = string.IsNullOrEmpty(Convert.ToString(user.Field<string>("EnrollEmailId"))) ? "-" : user.Field<string>("EnrollEmailId").ToString(),
                                    DepartmentId = user.Field<Int64?>("DepartmentId") == null ? -1 : Convert.ToInt64(user.Field<Int64?>("DepartmentId")),
                                    JobRoleId = user.Field<Int64?>("JobRoleId") == null ? -1 : Convert.ToInt64(user.Field<Int64?>("JobRoleId")),

                                }).ToList<UpskillingEmployeeEnrollmentModel>();
                    }
                    else
                    {
                        var test = (from employee in db.Upskilling_EmployeeMaster
                                    join metatdata in db.Upskilling_EmployeeMetadata on employee.EmployeeId equals metatdata.UpskillingEmployeeId
                                    //join userm in db.UserMasters on employee.CreatedBy equals userm.UserId
                                    where employee.CustomerId == UserSession.CustomerId
                                    && (employee.Status == UpskillEnrollM.Status || UpskillEnrollM.Status == 0)
                                    && (employee.Email.Contains(UpskillEnrollM.EmailSearch) || UpskillEnrollM.EmailSearch == null)
                                    && (employee.CreatedOn >= UpskillEnrollM.StartDateUTC && employee.CreatedOn <= UpskillEnrollM.EndDateUTC)
                                    //&& (userm.UserId==UpskillEnrollM.EnrolledBy || UpskillEnrollM.EnrolledBy==-1)
                                    select new UpskillingEmployeeEnrollmentModel
                                    {
                                        Email = employee.Email,
                                        EmployeeId = employee.EmployeeId,
                                        CreatedOn = employee.CreatedOn,
                                        //CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(CreatedOn))) ?? "",
                                        LastLogIn = employee.LastLogIn,
                                        //LastLoginString = string.IsNullOrEmpty(Convert.ToString(LastLogIn)) ? "" : IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(LastLogIn))) ?? "",
                                        LastLoginString = "",
                                        Status = employee.Status ?? 0,
                                        CreatedBy = employee.CreatedBy,
                                        DepartmentName = metatdata.Practice,
                                        JobRoleName = metatdata.Level,
                                        //EnrolledEmailId=userm.Email


                                    }).ToList();
                        foreach (var item in test)
                        {
                            item.CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(item.CreatedOn))) ?? "";
                            item.LastLoginString = string.IsNullOrEmpty(Convert.ToString(item.LastLogIn)) ? "" : IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(item.LastLogIn))) ?? "";
                        }
                        return test;
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Model/UserModel.cs/ConvertToModelList.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
            }
            return new List<UpskillingEmployeeEnrollmentModel>();
        }


        public List<JobProfileList> GetAllJobProfiles()
        {
            try
            {
                if (UserSession.TenantId == 0)
                    throw new BadRequestException("Cannot Process the request,TenantId is not present for your account");

                List<JobProfileList> listAllJobProfiles = new List<JobProfileList>();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    listAllJobProfiles = db.JobProfiles.Where(x => x.TenantId == UserSession.TenantId && x.Status == 1).OrderBy(x => x.JobProfileName).Select(x => new JobProfileList { JobProfileId = x.JobProfileId, JobProfileName = x.JobProfileName }).ToList();
                }
                return listAllJobProfiles;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/GetAllJobRoles.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return new List<JobProfileList>();

        }

        public List<DepartmentList> GetAllDepartments()
        {
            try
            {
                List<DepartmentList> listAllDepartments = new List<DepartmentList>();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    listAllDepartments = db.Upskilling_DepartmentMaster.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).OrderBy(x => x.DepartmentName).Select(x => new DepartmentList { DepartmentId = x.DepartmentId, DepartmentName = x.DepartmentName }).ToList();
                }
                return listAllDepartments;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/GetAllDepartments.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return new List<DepartmentList>();
        }

        public List<JobRoleList> GetAllJobRoles()
        {
            try
            {
                List<JobRoleList> listAllJobRoles = new List<JobRoleList>();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    listAllJobRoles = db.Upskilling_JobRoleMaster.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).OrderBy(x => x.JobRoleName).Select(x => new JobRoleList { JobRoleId = x.JobRoleId, JobRoleName = x.JobRoleName }).ToList();
                }
                return listAllJobRoles;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/GetAllJobRoles.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return new List<JobRoleList>();

        }

        public List<EnrolledList> GetAllEnrolledBy()
        {
            try
            {
                List<EnrolledList> listAllEnrolledBy = new List<EnrolledList>();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    listAllEnrolledBy = db.UserMasters.Where(x => x.CustomerId == UserSession.CustomerId && x.Status == 1).OrderBy(x => x.Email).Select(x => new EnrolledList { UserId = x.UserId, UserName = x.Email }).ToList();
                }
                return listAllEnrolledBy;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/UpskillingEmployeeEnrollmentModel.cs/GetAllEnrolledBy.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
            }
            return new List<EnrolledList>();
        }



        public static string DownloadCandidateEnrollment(string sortDir, string sortColumn, int Duration, int Competency, int JobRoles, long EnrolledBy, int Status, int start, int length, string EmailSearch, string startDate, string endDate, bool IsForDownloadAsExcel)
        {
            try
            {
                UpskillEnrollRequestModel reqModel = new UpskillEnrollRequestModel();
                reqModel.StartDateUTCString = startDate;
                reqModel.EndDateUTCString = endDate;
                reqModel.Order = sortColumn;
                reqModel.OrderDirction = sortDir;
                reqModel.Start = start;
                reqModel.Length = length;
                reqModel.DepartmentId = Competency;
                reqModel.JobRoleId = JobRoles;
                reqModel.EnrolledBy = EnrolledBy;
                reqModel.Status = Status;
                reqModel.Duration = Duration;
                reqModel.EmailSearch = EmailSearch;
                reqModel.IsForDownloadAsExcel = IsForDownloadAsExcel;

                UpskillingEmployeeEnrollmentModel UpskillEnrollWrapperM = new UpskillingEmployeeEnrollmentModel();
                var Model = UpskillEnrollWrapperM.IM_GetUpskillEnrollmentForCustomerId(UserSession.CustomerId, reqModel);

                if (Model.data != null && Model.data.Any())
                {
                    return Excel(Model.data);
                }
            }
            catch (Exception Ex)
            {

            }
            return string.Empty;
        }


        public static string Excel<T>(IEnumerable<T> Model)
        {
            try
            {

                if (Model != null && Model.Count() > 0)
                {
                    string TempFile = Guid.NewGuid().ToString();

                    TempFile = HttpContext.Current.Server.MapPath(@"~\Assets\Temp") + "\\" + TempFile + ".xlsx";
                    File.Copy(HttpContext.Current.Server.MapPath(@"~\Assets\Temp\Sample") + "\\SampleExcel.xlsx", TempFile, true);

                    //Get file info of temp excel file
                    FileInfo newFile = new FileInfo(TempFile);

                    //Create ExcelPackage for excel file
                    ExcelPackage pck = new ExcelPackage(newFile);
                    ExcelWorksheet ws = pck.Workbook.Worksheets[1];

                    //Remove default sheet ("Sheet1")
                    //Header : Add and set header of excel sheet (Candidate Details)

                    ws.View.ShowHeaders = true;
                    ws.Cells["A1"].Value = "Enrolled On";
                    ws.Column(1).Width = 25;
                    ws.Cells["B1"].Value = "Email Address";
                    ws.Column(2).Width = 35;
                    ws.Cells["C1"].Value = "Competency";
                    ws.Column(3).Width = 30;
                    ws.Cells["D1"].Value = "Job Role";
                    ws.Column(4).Width = 30;
                    ws.Cells["E1"].Value = "Enrolled By";
                    ws.Column(5).Width = 35;
                    ws.Cells["F1"].Value = "Status";
                    ws.Cells["F1"].AutoFitColumns();
                    ws.Cells["G1"].Value = "Last Login";
                    ws.Column(7).Width = 25;

                    char ExcCount = 'H';

                    ws.Row(1).Style.Font.Bold = true;

                    ws.View.FreezePanes(2, 1);
                    int rowIndex = 2;

                    List<UpskillingEmployeeEnrollmentModel> records = (List<UpskillingEmployeeEnrollmentModel>)Model;
                    foreach (UpskillingEmployeeEnrollmentModel record in records)
                    {
                        ws.Cells[rowIndex, 1].Value = record.CreatedOnString;
                        ws.Cells[rowIndex, 2].Value = record.Email ?? "";
                        ws.Cells[rowIndex, 3].Value = record.DepartmentName ?? "";
                        ws.Cells[rowIndex, 4].Value = record.JobRoleName;
                        ws.Cells[rowIndex, 5].Value = record.EnrolledEmailId;
                        ws.Cells[rowIndex, 6].Value = record.Status == 1 ? "Active" : "Inactive";
                        ws.Cells[rowIndex, 7].Value = record.LastLoginString == "" ? "Yet to login" : record.LastLoginString;

                        int ExcIntCount = 8;

                        ws.Row(rowIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        rowIndex++;
                    }
                    pck.Save();     //Save excel package
                    return TempFile;
                }
            }
            catch (Exception Ex)
            {

            }
            return "";
        }



    }
    public class DepartmentList
    {
        public long? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    public class JobRoleList
    {
        public long? JobRoleId { get; set; }
        public string JobRoleName { get; set; }
    }

    public class JobProfileList
    {
        public long JobProfileId { get; set; }
        public string JobProfileName { get; set; }
    }

    public class EnrolledList
    {
        public long? UserId { get; set; }
        public string UserName { get; set; }
    }

    public class DepartmentJobRoleListWrapperModel
    {
        public List<DepartmentList> DeartmentList { get; set; }
        public List<JobRoleList> JobRoleList { get; set; }
    }

    public class EmployeeModel
    {
        public List<string> EmployeeEmails { get; set; }

        public long? DepartmentId { get; set; }
        public long? JobRoleId { get; set; }
        public EmployeeModel()
        {
            EmployeeEmails = new List<string>();
        }
    }

    public class UpskillEnrollWrapper
    {
        public int recordsTotal { get; set; }
        public List<UpskillingEmployeeEnrollmentModel> data { get; set; }
    }
    public class UpskillEnrollRequestModel
    {
        #region Properties
        public long Duration { get; set; }
        public DateTime StartDateUTC { get; set; }
        public DateTime EndDateUTC { get; set; }
        public string StartDateUTCString { get; set; }
        public string EndDateUTCString { get; set; }
        public string EmailSearch { get; set; }
        public string Order { get; set; }
        public string OrderDirction { get; set; }
        public int Status { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public long DepartmentId { get; set; }
        public long JobRoleId { get; set; }
        public long EnrolledBy { get; set; }
        public bool IsForDownloadAsExcel { get; set; }
        #endregion
        public UpskillEnrollRequestModel()
        {
            Duration = 0;
        }
        public UpskillEnrollRequestModel DateTimeProcessing(UpskillEnrollRequestModel UpskillEnrollM)
        {
            DateTime StartDate;
            DateTime EndDate;
            if (UpskillEnrollM.Duration == 7)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddDays(-6);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else if (UpskillEnrollM.Duration == 30)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddDays(-29);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else if (UpskillEnrollM.Duration == 90)
            {
                DateTime tempDate = DateTime.UtcNow;
                tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59);
                StartDate = EndDate.AddMonths(-3).AddDays(1);
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0);
                EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, StartDate);
            }
            else
            {
                if (String.IsNullOrEmpty(UpskillEnrollM.StartDateUTCString))
                    StartDate = DateTime.UtcNow.AddYears(-8);
                else
                {
                    DateTime t = Convert.ToDateTime(UpskillEnrollM.StartDateUTCString).Date;
                    DateTime td = new DateTime(t.Year, t.Month, t.Day, 0, 0, 0);
                    StartDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, td);
                }
                if (String.IsNullOrEmpty(UpskillEnrollM.EndDateUTCString))
                {

                    DateTime tempDate = DateTime.UtcNow;
                    tempDate = IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, tempDate);
                    EndDate = new DateTime(tempDate.Year, tempDate.Month, tempDate.Day, 23, 59, 59).AddDays(1);
                    EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, EndDate);
                }
                else
                {
                    DateTime d = Convert.ToDateTime(UpskillEnrollM.EndDateUTCString).Date;
                    DateTime tempDate = new DateTime(d.Year, d.Month, d.Day, 23, 59, 59);
                    EndDate = IMTimeZone.ConvertTimeZoneToUTC(UserSession.TimeZone, tempDate);
                }
            }

            UpskillEnrollM.StartDateUTC = StartDate;
            UpskillEnrollM.EndDateUTC = EndDate;

            return UpskillEnrollM;
        }
    }
}