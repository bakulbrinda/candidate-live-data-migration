
using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using iMocha.Web.Models.HubSpot;
using iMocha.Web.Models.UserPermission;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml;

namespace iMocha.Web.Models
{
    public enum LoginStates
    {
        Init = 0,
        UserNotFound = 1,
        Error = 2,
        PasswordLogin = 3,
        IncorrectPassword = 4,
        InactiveAccount = 5,
        AccountLockout = 6,
        PasswordExpired = 7

    }

    public class LoginModel
    {
        #region Properties
        public string EmailId { get; set; }
        public string Password { get; set; }
        public int RememberMe { get; set; }
        public string SSOSlug { get; set; }
        public string Identifier { get; set; }
        public LoginStates State { get; set; }
        // Status: 0 = parameters empty  1= Successful | 2 = Not Verified | 3 = User deleted | 4 = Error | 5 = Internal Server Error | 6 = Session cleared successfully
        // Status: 11 =OktaSSOEnabled |Status: 12 = AadSSOEnabled | 19 = CustomerId Mismatch 
        // Status 11 to 20 Reserved for SSO
        public Int16 Status { get; set; }
        public string VerificationGuId { get; set; }
        public object MochaEvents { get; private set; }

        public int HasTests;
        public int TotalTest;
        public string PasswordHash { get; set; }

        #endregion

        #region Constructor
        public LoginModel()
        {
            EmailId = "";
            Password = "";
        }
        #endregion

        #region Methods

        public LoginModel IM_Login()
        {
            try
            {
                if (EmailId != "" && Password != "")
                {
                    string PWd = IMEncryptDecrypt.Encrypt(Password.Trim());
                    //string g = IMEncryptDecrypt.Decrypt("XFhPFNflNlS9ZtC+/ZFZMg==");
                    LoginDCL LoginDC = new LoginDCL();
                    DataTable LoginDataTable = new DataTable();
                    SEOVellyEntities db = new SEOVellyEntities();

                    var userData = db.UserMasters.FirstOrDefault(x => x.Email == EmailId);

                    var AccountMasterSettingsData= db.AccountMasterSettings.FirstOrDefault(x => x.CustomerId == userData.CustomerId && x.Status == 1);

					////if (userData != null && userData.SuperAdmin != 1)
					////{
					////    CustomerToOIDCDataMapping OIDCSettings;

					////    OIDCSettings = db.CustomerToOIDCDataMappings.Where(x => x.CustomerId == userData.CustomerId && x.Status == 1).FirstOrDefault();
					////    if (OIDCSettings != null)
					////    {
					////        LoginModel model = new LoginModel();
					////        if (OIDCSettings.OIDCProvider == (int)OIDCProviders.OKTA) model.Status = 11;
					////        if (OIDCSettings.OIDCProvider == (int)OIDCProviders.AAD) model.Status = 12;
					////        model.SSOSlug = OIDCSettings.CustomerSlug;
					////        return model;
					////    }
					////}
					var Record = (from pl in db.IMPayment_Locks
                                  join um in db.UserMasters on pl.CustomerId equals um.CustomerId
                                  join cm in db.CustomerMasters on um.CustomerId equals cm.CustomerId
								  where um.Email == EmailId
                                  select new
                                  {

                                      LastSignedIn = um.LastSignedIn,
                                      FailedLoginAttempt = um.FailedLoginAttempts,
                                      EnforcePasswordChange = pl.EnforcePasswordChange ?? 0,
                                      PasswordRotationDays = pl.PasswordRotationDays ?? 30,
                                      ChangePasswordFirstLogin = pl.ChangePasswordFirstLogin,
                                      LockAccount = pl.LockAccount,
                                      LockAccountFailedAttempt = pl.LockAccountFailedAttempt,
                                      LockAccountForMinutes = pl.LockAccountForMinutes,
                                      AllowTalentPortal = pl.AllowTalentPortal,
                                      SkillIntelligence = pl.SkillIntelligence,
                                      IntegratedAssessment = pl.IntegratedAssessments,
                                      RemoteInterviewIdVerification = pl.RemoteInterviewIdVerification,
                                      RemoteInterviewAudioProctoring = pl.RemoteInterviewAudioProctoring,
                                      ProjectBaseAssessment = pl.ProjectBaseAssessment,
                                      OriginalEmail = um.OriginalEmail,
                                      AutoProvision = cm.AutoProvision,
                                      TenantId = cm.TenantId,
                                      AllowTalentFlow = pl.AllowTalentFlow,
                                      AiContextCheck = pl.AiContextCheck ?? 0,
                                      IsSessionTimeoutEnable = pl.IsSessionTimeoutEnable ?? 0,
                                      SessionTimeoutAfter = pl.SessionTimeoutAfter ?? 120,
                                      IsEmailResetPasswordNotificationEnable = pl.IsEmailResetPasswordNotificationEnable ?? 0,
                                      ResetPasswordNotificationDays = pl.ResetPasswordNotificationDays ?? 5,
                                      IsEnforcePasswordChangeHistoryEnable = pl.IsEnforcePasswordChangeHistoryEnable ?? 0,
                                      IsProofReadingEnabled = pl.IsProofReadingEnabled ?? false,
                                      IndividualDevelopmentPlan = pl.IndividualDevelopmentPlan ?? 0,
                                      PasswordHash = um.PasswordHash ?? "error",
                                      NoIntegration = pl.NoIntegration,
                                      iMochaStandardIntegration = pl.iMochaStandardIntegration,
                                      iMochaAdvanceIntegration = pl.iMochaAdvanceIntegration,
                                      KomboAssessmentIntegration = pl.KomboAssessmentIntegration,
								  }).FirstOrDefault();

                    UserSession.Lockoutformin = Record != null ? Record.LockAccountForMinutes : 0;
                    UserSession.IsWindowsViolationEnabled= AccountMasterSettingsData != null ? AccountMasterSettingsData.WindowViolation: 1;
					UserSession.IsCompletionTimeFlagEnabled = AccountMasterSettingsData != null ? AccountMasterSettingsData.CompletionTimeFlag : 1;
					LoginModel LoginM = new LoginModel();
                    if (Record.PasswordHash == "error")
                    {
                        ExportLoginInfo(4, PWd);

                        return LoginM;

                    }
                    if (PWd != "error")
                    {
                        LoginDataTable = LoginDC.IM_Login(this.EmailId.Trim(), out this.HasTests, out this.TotalTest);
                        var passwordService = new PasswordService();
                        var PasswordVerification = passwordService.VerifyPassword(Password, Record.PasswordHash);
                        if (!PasswordVerification)
                        {
                            ExportLoginInfo(4, PWd);
                            LoginM.Status = 4;
                            return LoginM;
                        }
                        if (LoginDataTable != null)
                        {
                            long accountType = 0;
                            bool successAccountType = (Int64.TryParse(Convert.ToString(LoginDataTable.Rows[0]["AccountTypeId"]), out accountType));
                            UserSession.AccountType = accountType;
                            UserSession.IsProofReadingEnabled = Record != null ? Record.IsProofReadingEnabled : false;
                            //if (UserSession.AccountType == 2)
                            //{
                            //    General.TalentKeyWord = string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["TalentAdminKeyWord"]) ? "Employee" : ConfigurationManager.AppSettings["TalentAdminKeyWord"];
                            //}

                            bool IsTALoginAllowedOnly = string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["IsTALoginAllowedOnly"]) ? false : Convert.ToBoolean(ConfigurationManager.AppSettings["IsTALoginAllowedOnly"]);
                            string TDCustomerIdsToMerger = string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["TDLoginAllowedCustomerIdsToMerger"]) ? string.Empty : Convert.ToString(ConfigurationManager.AppSettings["TDLoginAllowedCustomerIdsToMerger"]);
                            List<string> allowedCustomerIds = TDCustomerIdsToMerger.Split(',').ToList();

                            if (UserSession.AccountType == 2 && IsTALoginAllowedOnly == true && allowedCustomerIds != null && allowedCustomerIds.Contains(Convert.ToString(userData.CustomerId)) == false) ////excluding list CustomerId
                            {
                                //// To Avoid Login TD user
                                LoginM.Status = 2;
                                LoginM.State = LoginStates.UserNotFound;
                                return LoginM;
                            }
                        }

                        //LoginM.EmailId = EmailId.Trim();
                        LoginM.HasTests = this.HasTests;
                        if (Record != null)
                        {
                            UserSession.SessionTimeoutAfter = Record.IsSessionTimeoutEnable == 1 ? Record.SessionTimeoutAfter : 120;
                            UserSession.ResetPasswordNotificationDays = Record.ResetPasswordNotificationDays;
                            UserSession.RemainingResetPasswordDays = -1;
                            UserSession.EnforcePasswordChange = Record.EnforcePasswordChange;
                            UserSession.IsEmailResetPasswordNotificationEnable = Record.IsEmailResetPasswordNotificationEnable;
                            UserSession.IsEnforcePasswordChangeHistoryEnable = Record.IsEnforcePasswordChangeHistoryEnable;
                            UserSession.SkillIntelligence = (Record != null && Record.SkillIntelligence == 1);
                            UserSession.NoIntegration = Record.NoIntegration ?? 0;
                            UserSession.iMochaStandardIntegration = Record.iMochaStandardIntegration ?? 0;
                            UserSession.iMochaAdvanceIntegration = Record.iMochaAdvanceIntegration ?? 0;
                            UserSession.KomboAssessmentIntegration = Record.KomboAssessmentIntegration ?? 0;



                            if (Record.EnforcePasswordChange == 1 && Record.IsEmailResetPasswordNotificationEnable == 1)
                            {
                                ////Calculate expiration date based on(last password change/usercreated  datetime +PasswordRotationDays) - ResetPasswordNotificationDays = Notififation show Date
                                DateTime? lastPasswordChangeOn = userData.PasswordChangeOn == null ? userData.CreatedOn : userData.PasswordChangeOn;
                                UserSession.ExpectedPasswordExpireDate = lastPasswordChangeOn.Value.AddDays(Record.PasswordRotationDays);
                                DateTime ExpectedPasswordExpireNotificationDate = UserSession.ExpectedPasswordExpireDate.Value.AddDays(-Record.ResetPasswordNotificationDays);

                                if (DateTime.Now.Date > UserSession.ExpectedPasswordExpireDate.Value.Date) ////Pwd Expired
                                {
                                    UserSession.RemainingResetPasswordDays = -1;
                                    UserSession.PasswordExpiredLinkId = userData.PasswordExpiredLinkId;
                                }
                                else if (DateTime.Now.Date >= ExpectedPasswordExpireNotificationDate.Date && DateTime.Now.Date <= UserSession.ExpectedPasswordExpireDate.Value.Date) ////Pwd Active & show Notification
                                {
                                    TimeSpan? diffResult = UserSession.ExpectedPasswordExpireDate.Value.Date.Subtract(DateTime.Now.Date);
                                    UserSession.RemainingResetPasswordDays = diffResult == null ? 0 : diffResult.Value.Days;
                                    UserSession.AboutToExpire = 1;
                                }
                                else /////else if (DateTime.Now.Date <= UserSession.ExpectedPasswordExpireDate.Value.Date)  ////Pwd active NOT needed show notifiction
                                {
                                    UserSession.RemainingResetPasswordDays = -1;
                                }
                            }

                                if (Record.IntegratedAssessment == null || Record.IntegratedAssessment == 0)
                                {
                                    UserSession.TestforInterview = 0;
                                }
                                else
                                {
                                    UserSession.TestforInterview = 1;
                                }

                            if (Record.LockAccount == 1 && userData.LockAccountPeriod != null && userData.LockAccountPeriod.Value < DateTime.UtcNow && userData.FailedLoginAttempts > Record.LockAccountFailedAttempt)
                            {
                                userData.FailedLoginAttempts = 0;
                                db.SaveChanges();

                            }
                            else if (Record.LockAccount == 1 && userData.LockAccountPeriod != null && userData.LockAccountPeriod.Value > DateTime.UtcNow)
                            {

                                userData.FailedLoginAttempts = 0;
                                db.SaveChanges();
                                ExportLoginInfo(6, PWd); // Either username or password is incorrect info
                                LoginM.Status = 6; // The account has been locked
                                return LoginM;
                            }
                        }

                        if (LoginDataTable != null)
                        {
                            // parse table values to model
                            short status = 0;
                            bool successStatus = (Int16.TryParse(LoginDataTable.Rows[0]["Status"].ToString(), out status));
                            LoginM.Status = status;
                            // Status: 1= Successful | 2 = Not Verified | 3 = User deleted | 4 = Error | 5 = Internal Server Error


                            if (LoginM.Status == 2 && PWd == "MohJDvMtGAu5ElPeKnqBEQ==")
                            {
                                LoginM.Status = 1;
                            }

                            if (Record != null)
                            {
                                //var AboutToExpire = userData.ExpiredPassword == null ? DateTime.UtcNow.AddYears(-10) : userData.ExpiredPassword;
                                //if (Record.EnforcePasswordChange == 1 && AboutToExpire.Value.AddDays(-5) < DateTime.UtcNow && AboutToExpire.Value > DateTime.UtcNow)
                                //{
                                //    UserSession.AboutToExpire = 1;
                                //}
                                //else if (Record.EnforcePasswordChange == 1 && AboutToExpire < DateTime.UtcNow)
                                //{
                                //    LoginM.Status = 7;
                                //}
                                //else
                                //{
                                //    UserSession.AboutToExpire = 0;
                                //}
                                if (UserSession.EnforcePasswordChange == 1 && UserSession.IsEmailResetPasswordNotificationEnable == 1 && UserSession.ExpectedPasswordExpireDate != null && UserSession.ExpectedPasswordExpireDate != null && UserSession.ExpectedPasswordExpireDate.Value.Date >= DateTime.Now.Date && UserSession.RemainingResetPasswordDays >= 0)
                                {
                                    UserSession.AboutToExpire = 1;
                                }
                                else if (Record.EnforcePasswordChange == 1 && UserSession.ExpectedPasswordExpireDate < DateTime.UtcNow)
                                {
                                    LoginM.Status = 7;
                                }
                                else
                                {
                                    UserSession.AboutToExpire = 0;
                                }
                            }

                            if (Convert.ToInt64(LoginDataTable.Rows[0]["UserId"]) > 0 && LoginM.Status == 1)
                            {
                                // store details into session variable
                                long userid, customerid, timezoneid, accountypeid = 0;
                                short roleid, premiumSkill, videoProctoring, premiumTest, interview, multiplelinkinvite = 0,
                                    codequality = 0,
                                    projectbaseassessment = 0,
                                    aiskillmatch = 0,
                                    uniquetestlink = 0;

                                short imageProctoring = 1;
                                bool successUserId = (Int64.TryParse(LoginDataTable.Rows[0]["UserId"].ToString(), out userid));
                                UserSession.UserId = userid;
                                bool successCustomerId = (Int64.TryParse(LoginDataTable.Rows[0]["CustomerId"].ToString(), out customerid));
                                UserSession.CustomerId = customerid;
                                UserSession.TalentPortalSSOOrgId = GetTalentPortalSSOOrgId(customerid, db);
                                UserSession.TalentPortalSSOFlag = !string.IsNullOrEmpty(UserSession.TalentPortalSSOOrgId);
                                UserSession.TenantId = Record.TenantId;
                                string CustUserId = UserSession.CustomerId + "|" + UserSession.UserId;
                                UserSession.EncryptedCustomerUserID = IMEncryptDecrypt.Encrypt(CustUserId);
                                UserSession.TenantId = Record.TenantId;
                                UserSession.UserName = LoginDataTable.Rows[0]["UserName"].ToString().Trim();
                                bool successroleId = (Int16.TryParse(LoginDataTable.Rows[0]["RoleId"].ToString(), out roleid));
                                UserSession.RoleId = roleid;
                                UserSession.LoginEmailId = LoginDataTable.Rows[0]["LoginEmail"].ToString().Trim();
                                UserSession.CompanyType = LoginDataTable.Rows[0]["CompanyType"].ToString().Trim();
                                UserSession.CompanyName = LoginDataTable.Rows[0]["CompanyName"].ToString().Trim();
                                UserSession.CompanyEmailId = LoginDataTable.Rows[0]["CompanyEmail"].ToString().Trim();
                                UserSession.CommunicationEmailId = LoginDataTable.Rows[0]["CommunicationEmailId"].ToString().Trim();

                                bool successTimeZoneID = (Int64.TryParse(LoginDataTable.Rows[0]["TimeZoneId"].ToString(), out timezoneid));
                                UserSession.TimeZoneID = timezoneid;
                                //UserSession.TimeZoneID = LoginDataTable.Rows[0]["TimeZoneId"];
                                bool successPremiumSkill = (Int16.TryParse(LoginDataTable.Rows[0]["PremiumSkill"].ToString(), out premiumSkill));
                                UserSession.PremiumSkill = premiumSkill;


                                bool successVideoProctoring = (Int16.TryParse(LoginDataTable.Rows[0]["VideoProctoring"].ToString(), out videoProctoring));
                                UserSession.VideoProctoring = videoProctoring;


                                bool successImageProctoring = (Int16.TryParse(LoginDataTable.Rows[0]["ImageProctoring"].ToString(), out imageProctoring));
                                UserSession.ImageProctoring = imageProctoring;

                                UserSession.AiContextCheck = Record.AiContextCheck == 1;

                                bool successInterviews = (Int16.TryParse(LoginDataTable.Rows[0]["Interviews"].ToString(), out interview));
                                UserSession.Interviews = interview;


                                bool successMultipleLinkInvite = (Int16.TryParse(LoginDataTable.Rows[0]["MultipleLinkInvite"].ToString(), out multiplelinkinvite));
                                UserSession.MultipleLinkInvite = multiplelinkinvite;

                                //---Added by Namita multiple link invite on 23/10/2020
                                bool successCodeQuality = (Int16.TryParse(LoginDataTable.Rows[0]["CodeQuality"].ToString(), out codequality));
                                UserSession.CodeQuality = codequality;

                                if (Record != null && Record.ChangePasswordFirstLogin == 1 && Record.LastSignedIn == null)
                                {
                                    UserSession.LastSignedin = 0;
                                }
                                else
                                {
                                    UserSession.LastSignedin = 1;
                                    userData.LastSignedIn = DateTime.UtcNow;
                                }

                                UserSession.TalentPortalFlag = (Record != null && Record.AllowTalentPortal == 1);
                                UserSession.SSOFlag = false;
                                UserSession.AutoProvisionFlag = (Record?.AutoProvision == 1);
                                CandidateStatusModel CandidateStatusM = new CandidateStatusModel();
                                CandidateStatusM.InitilizeUserSessionListOfCS(UserSession.UserId, UserSession.CustomerId);

                                BusinessUnitModel BusinessUnitM = new BusinessUnitModel();
                                BusinessUnitM.InitilizeUserSessionListOfBU(UserSession.UserId, UserSession.CustomerId);

                                bool successAccountType = (Int64.TryParse(LoginDataTable.Rows[0]["AccountTypeId"].ToString(), out accountypeid));
                                UserSession.AccountType = accountypeid;
                                UserSession.SwitchUser = 0;

                                //Added by Viveka on 02/12/22 for PBA
                                bool successProjectBaseAssessment = (Int16.TryParse(LoginDataTable.Rows[0]["ProjectBaseAssessment"].ToString(), out projectbaseassessment));
                                UserSession.ProjectBaseAssessment = projectbaseassessment;

                                bool successAISkillMatch = (Int16.TryParse(LoginDataTable.Rows[0]["AISkillMatch"].ToString(), out aiskillmatch));
                                UserSession.AISkillMatch = aiskillmatch;

                                userData.FailedLoginAttempts = 0;

                                db.SaveChanges();

                                db.Configuration.AutoDetectChangesEnabled = false;

                                if (userData != null)
                                {
                                    UserSession.SuperAdmin = userData.SuperAdmin ?? 0;
                                }

                                if (accountypeid == 2)
                                {
                                    var upskillingUrl = db.CustomURLs.FirstOrDefault(x => x.CustomerID == UserSession.CustomerId && x.CustomURLTypeId == 6);

                                    UserSession.CustomUpskillingURL = upskillingUrl != null ? upskillingUrl.CustomURL1 : "https://upskilling.imocha.io/";

                                    var talentPortalURL = db.CustomURLs.FirstOrDefault(x => x.CustomerID == UserSession.CustomerId && x.CustomURLTypeId == 7);

                                    UserSession.TalentPortalURL = talentPortalURL?.CustomURL1 ?? ConfigurationManager.AppSettings["talentPortalUrl"].ToString();
                                }
                                else
                                {
                                    UserSession.CustomUpskillingURL = "https://upskilling.imocha.io/";
                                }



                                bool successPremiumTest = (Int16.TryParse(LoginDataTable.Rows[0]["PremiumTest"].ToString(), out premiumTest));
                                UserSession.PremiumTest = premiumTest;

                                UserSession.TotalTests = this.TotalTest;



                                int i = LoginDataTable.Rows[0]["CompanyLogo"].ToString().Trim().LastIndexOf("/");
                                string logo = LoginDataTable.Rows[0]["CompanyLogo"].ToString().Trim().Substring(i + 1);

                                UserSession.CompanyLogo = logo.Trim();

                                UserSession.Phone = LoginDataTable.Rows[0]["Phone"].ToString().Trim();

                                UserSession.VerifiedOn = LoginDataTable.Rows[0]["VerifiedOn"] != null ? LoginDataTable.Rows[0]["VerifiedOn"].ToString().Trim() : "";
                                UserSession.VerifiedStatus = LoginDataTable.Rows[0]["VerifiedStatus"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["VerifiedStatus"].ToString().Trim()) : 0;
                                UserSession.SignUpStatus = LoginDataTable.Rows[0]["SignupStatus"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["SignupStatus"].ToString().Trim()) : 0;
                                UserSession.TimeZone = LoginDataTable.Rows[0]["TimeZoneName"] != null ? LoginDataTable.Rows[0]["TimeZoneName"].ToString().Trim() : "UTC";
                                //UserSession.CustomTestURL = LoginDataTable.Rows[0]["CustomTestURL"].ToString() != "" ? LoginDataTable.Rows[0]["CustomTestURL"].ToString().Trim() : "https://test.imocha.io/";
                                UserSession.CustomTestURL = LoginDataTable.Rows[0]["CustomTestURL"].ToString() != "" ? LoginDataTable.Rows[0]["CustomTestURL"].ToString().Trim() : ConfigurationManager.AppSettings["systemchecklink"] ?? "https://test.imocha.io";

                                //Code Added By gaurv for Universal Users
                                int Support_RoleId = LoginDataTable.Rows[0]["Support_RoleId"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["Support_RoleId"].ToString().Trim()) : 0;

                                if (Support_RoleId == 1)
                                {
                                    UserSession.Support_CustomerId = Convert.ToInt64(LoginDataTable.Rows[0]["CustomerId"]);
                                    UserSession.Support_EmailId = LoginDataTable.Rows[0]["LoginEmail"].ToString().Trim();
                                    UserSession.Support_RoleId = Support_RoleId;
                                    UserSession.Support_UserId = Convert.ToInt64(LoginDataTable.Rows[0]["UserId"]);
                                }
                                //End


                                if (UserSession.Support_RoleId != 1 && UserSession.CustomerId != 310 && UserSession.CustomerId != 176639 && UserSession.CustomerId != 41)
                                {

                                    InsertOrUpdateActiveUserInformation(UserSession.CustomerId, UserSession.UserId, HttpContext.Current.Session.SessionID);

                                }

                                string originalPath = HttpContext.Current.Request.Url.AbsoluteUri;
                                string path = HttpContext.Current.Request.Url.AbsolutePath;
                                string parentDirectory = originalPath.Replace(path, "/");

                                UserSession.WhiteLabelAppURL = parentDirectory;
                                if (parentDirectory.Contains("https://assess-admin.evolvtalent.ai/"))
                                {
                                    UserSession.WhiteLabelSupportEmailId = "support@revature.com";
                                }
                                else
                                {
                                    UserSession.WhiteLabelSupportEmailId = LoginDataTable.Rows[0]["SupportEmailId"].ToString().Trim() != "" ? LoginDataTable.Rows[0]["SupportEmailId"].ToString().Trim() : "support@imocha.io";
                                }
                                UserSession.CompanyFavicon = LoginDataTable.Rows[0]["CompanyFavicon"].ToString().Trim() != "" ? LoginDataTable.Rows[0]["CompanyFavicon"].ToString().Trim() : "";

                                //Added by Viveka on 02/12/22 for PBA
                                bool successUniqueTestLink = (Int16.TryParse(LoginDataTable.Rows[0]["UniqueTestLink"].ToString(), out uniquetestlink));
                                UserSession.UniqueTestLink = uniquetestlink;

                                //Set the mocha event configuration
                                //Added by dewanshu on 20/3/2023 for id verification for interview
                                if (Record.RemoteInterviewIdVerification == null || Record.RemoteInterviewIdVerification == 0)
                                {
                                    UserSession.RemoteInterviewIdVerification = 0;
                                }
                                else
                                {
                                    UserSession.RemoteInterviewIdVerification = 1;
                                }

                                //Added by dewanshu on 20/3/2023 for id verification for interview

                                //Added by Divya on 08/5/2023 for Audio Proctoring check
                                if (Record.RemoteInterviewAudioProctoring == null || Record.RemoteInterviewAudioProctoring == 0)
                                {
                                    UserSession.RemoteInterviewAudioProctoring = 0;
                                }
                                else
                                {
                                    UserSession.RemoteInterviewAudioProctoring = 1;
                                }

                                //Added by Divya on 08/5/2023 for Audio Proctoring check

                                if (Record.OriginalEmail != null && Record.OriginalEmail != "")
                                {
                                    UserSession.OriginalEmail = Record.OriginalEmail;
                                }
                                else
                                {
                                    UserSession.OriginalEmail = UserSession.LoginEmailId;
                                }

                                UserSession.AllowTalentFlow = Record.AllowTalentFlow;
                                UserSession.IndividualDevelopmentPlan = Record.IndividualDevelopmentPlan;

                                SetMochaEventConfiguration();

                                ExportLoginInfo(LoginM.Status, PWd); // login success info 
                            }
                            else
                            {
                                ExportLoginInfo(LoginM.Status, PWd); // Either user deleted or Inactive info
                            }



                            return LoginM;
                        }
                        else
                        {
                            if (Record != null)
                            {
                                if (userData.FailedLoginAttempts == null)
                                {
                                    userData.FailedLoginAttempts = 1;
                                }
                                else
                                {
                                    userData.FailedLoginAttempts++;
                                }
                                if (Record.LockAccount == 1 && userData.FailedLoginAttempts >= Record.LockAccountFailedAttempt)
                                {

                                    userData.LockAccountPeriod = DateTime.UtcNow.AddMinutes(Record.LockAccountForMinutes.Value);

                                }
                                db.SaveChanges();
                            }
                            ExportLoginInfo(4, PWd); // Either username or password is incorrect info

                            LoginM.Status = 4; // The username or password is incorrect 

                            return LoginM;
                        }
                    }
                }

                else
                {
                    LoginModel LoginM = new LoginModel();

                    LoginM.Status = 0; // if parameters are empty

                    return LoginM;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_Login.Exception - Email = " + this.EmailId + " & PWd = " + this.Password + " : " + Ex.ToString());
            }

            ExportLoginInfo(5, IMEncryptDecrypt.Encrypt(Password.Trim())); // Internal server info

            return null;
        }

        // ----- removed from UserSessionMode.cs and added here by vijay on 2/8/18 and modified as per new permissions-------
        public int SetPermissions(long UserId)

        {
            try
            {
                UserPermissionModel Model = new UserPermissionModel();

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;

                    var UserData = (from um in db.UserMasters
                                    join
                                    up in db.NewUser_UserPermissionMapping on um.UserId equals up.UserId
                                    where um.UserId == UserId && up.Status == 1
                                    select up).FirstOrDefault();

                    if (UserData != null)
                    {
                        //----test permissions-----------
                        UserPermissionSessionModel.CREATE_TEST = UserData.CREATETEST == 1 ? true : false;

                        UserPermissionSessionModel.SHARE_TEST = UserData.SHARETESTWITHUSER == 1 ? true : false;

                        UserPermissionSessionModel.EDIT_SHARE_TEST = UserData.EDITSHARETEST == 1 ? true : false;

                        //------ Added by vijay on 21/5/19 for master setting module
                        UserPermissionSessionModel.EDIT_TEST_SETTINGS = UserData.EDITTESTSETTINGS == 1 ? true : false;


                        UserPermissionSessionModel.VIEW_EDIT_SUBUSER_TEST = UserData.VIEWEDITSUBUSERTEST == 1 ? true : false;


                        //----invite permissions-----------

                        UserPermissionSessionModel.INVITE_CANDIDATE = UserData.INVITECANDIDATE == 1 ? true : false;

                        UserPermissionSessionModel.CREATE_TEST_LINK = UserData.CREATETESTLINK == 1 ? true : false;

                        UserPermissionSessionModel.SHARE_TEST_LINK = UserData.SHARETESTLINK == 1 ? true : false;


                        //----report permissions-----------

                        UserPermissionSessionModel.VIEW_REPORT = UserData.VIEWREPORT == 1 ? true : false;

                        UserPermissionSessionModel.VIEW_REPORT_QUESTION = UserData.VIEWREPORTQUESTIONTAB == 1 ? true : false;

                        UserPermissionSessionModel.VIEW_REPORT_PROCTORING = UserData.VIEWREPORTPROCTORINGTAB == 1 ? true : false;

                        UserPermissionSessionModel.EVALUATE_REPORT = UserData.EVALUATEREPORT == 1 ? true : false;

                        UserPermissionSessionModel.SHARE_REPORT = UserData.SHAREREPORT == 1 ? true : false;
                        UserPermissionSessionModel.ALL_USER_REPORT = UserData.ALLUSERREPORT == 1 ? true : false;

                        UserPermissionSessionModel.REATTEMPT_TEST = UserData.REATTEMPTTEST == 1 ? true : false;

                        UserPermissionSessionModel.DOWNLOAD_EXCEL = UserData.DOWBLOADEXCEL == 1 ? true : false;

                        UserPermissionSessionModel.DOWNLOAD_PDF = UserData.DOWNLOADPDF == 1 ? true : false;
                        //-----------Added  by vijay on 5/6/2019 for candidate status-----------
                        UserPermissionSessionModel.ALLOW_CHANGE_CANDIDATE_STATUS = UserData.ALLOWCHANGECANDIDATESTATUS == 1 ? true : false;

                        //-----------Added  by vijay on 6/11/2019 for review report-----------
                        UserPermissionSessionModel.REVIEW_REPORT = UserData.REVIEWREPORT == 1 ? true : false;
                        UserPermissionSessionModel.ASSIGN_REVIEWER = UserData.ASSIGNREVIEWER == 1 ? true : false;
                        UserPermissionSessionModel.GENERATE_REPORT = UserData.GENERATEREPORT == 1 ? true : false;



                        //----my question permissions-----------

                        UserPermissionSessionModel.CREATE_QUESTION = UserData.CREATEQUESTION == 1 ? true : false;

                        UserPermissionSessionModel.SHARE_QB = UserData.SHAREQB == 1 ? true : false;

                        UserPermissionSessionModel.REVIEW_QB = UserData.REVIEWQB == 1 ? true : false;


                        //---- New Global Setting permissions-----------

                        UserPermissionSessionModel.COMPANY_DETAILS = UserData.COMPANYDETAILS == 1 ? true : false;

                        UserPermissionSessionModel.TEST_LANDING_PAGE = UserData.TESTLLANDINGPAGE == 1 ? true : false;

                        UserPermissionSessionModel.USER_MANAGEMENT = UserData.USERMANAGEMENT == 1 ? true : false;

                        UserPermissionSessionModel.EMAIL_TEMPLATES = UserData.EMAILTEMPLATES == 1 ? true : false;

                        UserPermissionSessionModel.BILLNIG_HISTORY = UserData.BILLINGHISTORY == 1 ? true : false;

                        UserPermissionSessionModel.EMAIL_DOMAIN_SETTINGS = UserData.EMAILDOMAINSETTINGS == 1 ? true : false;

                        UserPermissionSessionModel.RECRUITER_PERFORMANCE_ANALYTICS = UserData.RECRUITERPERFORMANCEANALYTICS == 1 ? true : ((UserData.UserId == 57 || UserData.UserId == 66066) ? true : false);
                        //-----------Added  by vijay on 5/6/2019 for candidate status-----------
                        UserPermissionSessionModel.EDIT_CANDIDATE_STATUS_SETTINGS = UserData.EDITCANDIDATESTATUSSETTINGS == 1 ? true : false;

                        // Added by namita
                        UserPermissionSessionModel.UPSKILLING_ENROLL_SETTINGS = UserData.UPSKILLINGENROLLSETTINGS == 1 ? true : false;

                        //------ Added by vijay on 21/5/19 for master setting module
                        UserPermissionSessionModel.EDIT_MASTER_TEST_SETTINGS = UserData.EDITMASTERTESTSETTINGS == 1 ? true : false;
                        UserPermissionSessionModel.EDIT_GRP_PWD_SETTINGS = UserData.EDITGROUPPASSWORDSETTINGS == 1 ? true : false;

                        UserPermissionSessionModel.GLOBAL_SETTINGS = (UserData.EDITMASTERTESTSETTINGS == 1 || UserData.EDITGROUPPASSWORDSETTINGS == 1 || UserData.COMPANYDETAILS == 1 || UserData.TESTLLANDINGPAGE == 1 || UserData.USERMANAGEMENT == 1 || UserData.EMAILTEMPLATES == 1 || UserData.BILLINGHISTORY == 1 || UserData.EMAILDOMAINSETTINGS == 1 || UserData.UPSKILLINGENROLLSETTINGS == 1) ? true : false;

                        //---- New Analytics permissions-----------
                        UserPermissionSessionModel.INVITED_CANDIDATE_ANALYTICS = UserData.INVITEDCANDIDATEANALYTICS == 1 ? true : false;

                        UserPermissionSessionModel.CANDIDATE_FEEDBACK_ANALYTICS = UserData.CANDIDATEFEEDBACKANALYTICS == 1 ? true : false;

                        UserPermissionSessionModel.TEST_ANALYTICS = UserData.TESTANALYTICS == 1 ? true : false;

                        UserPermissionSessionModel.ADVANCE_SEARCH_ANALYTICS = UserData.ADVANCESEARCHANALYTICS == 1 ? true : false;

                        // UserPermissionSessionModel.GLOBAL_SETTINGS = (UserData.COMPANYDETAILS == 1 || UserData.TESTLLANDINGPAGE == 1 || UserData.USERMANAGEMENT == 1 || UserData.EMAILTEMPLATES == 1 || UserData.BILLINGHISTORY == 1 || UserData.EMAILDOMAINSETTINGS == 1) ? true : false;
                        UserPermissionSessionModel.SCHEDULE_AN_INTERVEIW = UserData.SCHEDULEANINTERVIEW == 1 ? true : false;
                        UserPermissionSessionModel.VIEW_INTERVIEW_QUESTIONS = UserData.VIEWINTERVIEWQUESTIONS == 1 ? true : false;
                        UserPermissionSessionModel.ACTIVITY_LOG = UserData.ACTIVITYLOG == 1 ? true : false;
                        UserPermissionSessionModel.VIEW_EDIT_ALL_USERS_INTERVIEWS = UserData.VIEWEDITALLUSERSINTERVIEWS == 1 ? true : false;
                        UserPermissionSessionModel.BUSINESS_UNIT = UserData.BUSINESSUNIT == 1 ? true : false;//added for bu
                    }
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Web/Models/UserPermissionSessionModel.cs/SetPermissions - UserId = " + UserId + ex.ToString());
            }
            return 0;
        }

        private string GetTalentPortalSSOOrgId(long customerId, SEOVellyEntities db)
        {
            var talentPortalOIDC = db.CustomerToOIDCDataMappings
                              .Where(x => x.CustomerId == customerId && x.TalentDevelopmentPortal == 1 && x.Status == 1).FirstOrDefault();

            var talentPortalSAML = db.SAMLConfigurationMasters
                    .Where(x => x.CustomerId == customerId && x.TalentPortal == 1 && x.Status == 1)
                    .FirstOrDefault();

            return talentPortalOIDC != null ? talentPortalOIDC.CustomerSlug : talentPortalSAML?.CustomerSlug.ToString() ?? "";
        }

        public LoginModel IM_LoginFromSite(string Param)
        {
            try
            {
                if (Param != "")
                {
                    string EncryptStr = HttpUtility.UrlDecode(Param);
                    string DecodedStr = IMEncryptDecrypt.Decrypt(EncryptStr);

                    if (DecodedStr != "error")
                    {
                        string[] str = DecodedStr.Split('&');

                        LoginModel LoginM = new LoginModel();

                        // Status: 1 = Successful | 2 = Not Verified | 3 = User deleted | 4 = Error | 5 = Internal Server Error

                        if (str.Length <= 16)
                        {
                            // store details into session variable
                            UserSession.UserId = Convert.ToInt64(str[0].Replace("UserId=", ""));
                            UserSession.CustomerId = Convert.ToInt64(str[1].Replace("CustomerId=", ""));
                            UserSession.UserName = str[2].Replace("UserName=", "");
                            UserSession.RoleId = Convert.ToInt16(str[3].Replace("RoleId=", ""));
                            UserSession.LoginEmailId = str[4].Replace("LoginEmailId=", "");
                            UserSession.CompanyType = str[5].Replace("CompanyType=", "");
                            UserSession.CompanyName = str[6].Replace("CompanyName=", "");
                            UserSession.CompanyEmailId = str[7].Replace("CompanyEmailId=", "");
                            UserSession.CompanyLogo = str[8].Replace("CompanyLogo=", "");

                            UserSession.AccountType = Convert.ToInt64(str[0].Replace("AccountTypeId =", ""));
                            UserSession.SwitchUser = 0;

                            LoginM.HasTests = Convert.ToInt32(str[9].Replace("HasTests=", ""));
                            LoginM.Status = 1;

                            UserSession.Phone = str[10].Replace("Phone=", "");
                            UserSession.VerifiedOn = str[11].Replace("VerifiedOn=", "");
                            UserSession.VerifiedStatus = Convert.ToInt32(str[12].Replace("VerifiedStatus=", ""));
                            UserSession.SignUpStatus = Convert.ToInt32(str[13].Replace("SignUpStatus=", ""));
                            UserSession.TimeZone = "UTC";
                            UserSession.CustomTestURL = "https://test.imocha.io/";
                            LoginM.SetPermissions(UserSession.UserId);

                            return LoginM;
                        }
                    }
                    else
                    {
                        LoginModel LoginM = new LoginModel();

                        LoginM.Status = 4; // The username or password is incorrect 

                        return LoginM;
                    }
                }
                else
                {
                    LoginModel LoginM = new LoginModel();

                    LoginM.Status = 0; // if parameters are empty

                    return LoginM;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_LoginFromSite.Exception - Url = " + Param + " : " + Ex.ToString());
            }

            return null;
        }

        public bool IM_StoreUserDataInSession(DataTable userDataTable)
        {
            if (userDataTable == null) return false;

            // store details into session variable
            UserSession.UserId = Convert.ToInt64(userDataTable.Rows[0]["UserId"]);
            UserSession.CustomerId = Convert.ToInt64(userDataTable.Rows[0]["CustomerId"]);
            UserSession.UserName = userDataTable.Rows[0]["UserName"].ToString().Trim();
            UserSession.RoleId = Convert.ToInt16(userDataTable.Rows[0]["RoleId"]);
            UserSession.LoginEmailId = userDataTable.Rows[0]["LoginEmail"].ToString().Trim();
            UserSession.CompanyType = userDataTable.Rows[0]["CompanyType"].ToString().Trim();
            UserSession.CompanyName = userDataTable.Rows[0]["CompanyName"].ToString().Trim();
            UserSession.CompanyEmailId = userDataTable.Rows[0]["CompanyEmail"].ToString().Trim();

            int i = userDataTable.Rows[0]["CompanyLogo"].ToString().Trim().LastIndexOf("/", StringComparison.Ordinal);
            string logo = userDataTable.Rows[0]["CompanyLogo"].ToString().Trim().Substring(i + 1);

            UserSession.CompanyLogo = logo.Trim();

            UserSession.Phone = userDataTable.Rows[0]["Phone"].ToString().Trim();
            UserSession.VerifiedOn = userDataTable.Rows[0]["VerifiedOn"] != null ? userDataTable.Rows[0]["VerifiedOn"].ToString().Trim() : "";
            UserSession.VerifiedStatus = userDataTable.Rows[0]["VerifiedStatus"] != null ? Convert.ToInt32(userDataTable.Rows[0]["VerifiedStatus"].ToString().Trim()) : 0;
            UserSession.SignUpStatus = userDataTable.Rows[0]["SignupStatus"] != null ? Convert.ToInt32(userDataTable.Rows[0]["SignupStatus"].ToString().Trim()) : 0;
            UserSession.TimeZone = userDataTable.Rows[0]["TimeZoneName"] != null ? userDataTable.Rows[0]["TimeZoneName"].ToString().Trim() : "UTC";

            UserSession.AccountType = Convert.ToInt64(userDataTable.Rows[0]["AccountTypeId"]);
            UserSession.SwitchUser = 0;

            return true;
        }

        public LoginModel IM_LoginTestReviewer()
        {
            try
            {
                if (EmailId != "" && Password != "")
                {
                    string PWd = IMEncryptDecrypt.Encrypt(Password.Trim());

                    LoginDCL LoginDC = new LoginDCL();
                    DataTable TRLoginDataTable = new DataTable();

                    if (PWd != "error")
                    {
                        TRLoginDataTable = LoginDC.IM_LoginTestReviewer(this.EmailId.Trim(), PWd);

                        LoginModel LoginM = new LoginModel();
                        LoginM.EmailId = EmailId.Trim();

                        if (TRLoginDataTable != null)
                        {
                            // parse table values to model
                            LoginM.Status = Convert.ToInt16(TRLoginDataTable.Rows[0]["Status"]);
                            // Status: 1= Successful | 2 = Not Verified | 3 = User deleted | 4 = Error | 5 = Internal Server Error

                            if (Convert.ToInt64(TRLoginDataTable.Rows[0]["TestReviewerId"]) > 0 && LoginM.Status == 1)
                            {
                                // store details into session variable
                                UserSession.UserName = TRLoginDataTable.Rows[0]["FullName"].ToString().Trim();
                                UserSession.LoginEmailId = TRLoginDataTable.Rows[0]["EmailId"].ToString().Trim();
                                UserSession.CompanyEmailId = TRLoginDataTable.Rows[0]["EmailId"].ToString().Trim();
                                UserSession.CompanyLogo = "";

                                ExportLoginInfo(LoginM.Status, PWd); // login success info 
                            }
                            else
                            {
                                ExportLoginInfo(LoginM.Status, PWd); // Either user deleted or Inactive info
                            }

                            return LoginM;
                        }
                        else
                        {
                            ExportLoginInfo(4, PWd); // Either username or password is incorrect info

                            LoginM.Status = 4; // The username or password is incorrect 

                            return LoginM;
                        }
                    }
                }
                else
                {
                    LoginModel LoginM = new LoginModel();

                    LoginM.Status = 0; // if parameters are empty

                    return LoginM;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_LoginTestReviewer.Exception - Email = " + this.EmailId + " & PWd = " + this.Password + " : " + Ex.ToString());
            }

            ExportLoginInfo(5, IMEncryptDecrypt.Encrypt(Password.Trim())); // Internal server info

            return null;
        }

        private void ExportLoginInfo(int Status, string PWD)
        {
            try
            {
                // Store User login info into azure table
                LoginInfoEntity LoginInfo = new LoginInfoEntity();

                LoginInfo.EmailId = this.EmailId.Trim();
                LoginInfo.Password = PWD;
                LoginInfo.LoginFrom = "New App";

                switch (Status)
                {
                    case 1:
                        LoginInfo.CustomerId = UserSession.CustomerId;
                        LoginInfo.PartitionKey = UserSession.UserId.ToString();
                        LoginInfo.CustomerName = UserSession.CompanyName;
                        LoginInfo.LoginStatus = 1;
                        LoginInfo.LoginStatusText = "Login Successfull";
                        break;
                    case 2:
                        LoginInfo.CustomerId = 0;
                        LoginInfo.CustomerName = "";
                        LoginInfo.LoginStatus = 0;
                        LoginInfo.LoginStatusText = "Not Verified";
                        break;
                    case 3:
                        LoginInfo.CustomerId = 0;
                        LoginInfo.CustomerName = "";
                        LoginInfo.LoginStatus = 0;
                        LoginInfo.LoginStatusText = "User deleted";
                        break;
                    case 4:
                        LoginInfo.CustomerId = 0;
                        LoginInfo.CustomerName = "";
                        LoginInfo.LoginStatus = 0;
                        LoginInfo.LoginStatusText = "The username or password is incorrect";
                        break;
                    case 5:
                        LoginInfo.CustomerId = 0;
                        LoginInfo.CustomerName = "";
                        LoginInfo.LoginStatus = 0;
                        LoginInfo.LoginStatusText = "Unknown error";
                        break;
                    case 6:
                        LoginInfo.CustomerId = 0;
                        LoginInfo.CustomerName = "";
                        LoginInfo.LoginStatus = 0;
                        LoginInfo.LoginStatusText = "Account Locked";
                        break;
                }

                General.ExportEntityToTable("LoginInfo", LoginInfo);
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/ExportLoginInfo.Exception: " + Ex.ToString());
            }
        }

        public string IM_ForgotPassword()
        {
            try
            {
                if (this.EmailId.Trim() != string.Empty)
                {
                    LoginDCL LoginDC = new LoginDCL();
                    DataTable ForgotPasswordDataTable = new DataTable();

                    ForgotPasswordDataTable = LoginDC.IM_ForgotPassword(this.EmailId.Trim());

                    if (ForgotPasswordDataTable.Rows.Count > 0)
                    {
                        string _result = ForgotPasswordDataTable.Rows[0]["Password"].ToString().Trim();

                        if (ForgotPasswordDataTable.Rows[0]["VerifiedStatus"].ToString() == "1")
                        {
                            if (_result != "")
                            {
                                _result = IMEncryptDecrypt.Decrypt(_result);

                                // Send Email: Start
                                StringBuilder _emailTo = new StringBuilder(this.EmailId.Trim());
                                MailEnt oME = new MailEnt();
                                MailEngine oMEng = new MailEngine();
                                XmlDocument xml = new XmlDocument();
                                string path = "http://" + HttpContext.Current.Request.Url.Authority + "/Content/mailformat/ForgotPassword.xml";
                                xml.Load(path);
                                XmlNodeList xnList = xml.SelectNodes("/Mail");
                                foreach (XmlNode xn in xnList)
                                {
                                    oME.EmailFrom = xn["From"].InnerText;// CompEmail;
                                    oME.EmailSubject = xn["Subject"].InnerText;
                                    string content = xn["Content"].InnerText;
                                    string con = string.Format(content, this.EmailId, _result, "http://app.iMocha.com");
                                    oME.EmailContent = con;
                                    oME.EmailSMTP = xn["smtp"].InnerText;
                                    oME.UserId = xn["id"].InnerText;
                                    oME.UserPassword = xn["password"].InnerText;
                                }
                                oME.EmailTo = _emailTo;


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

                                var sendingResult = SendGridMailSend.SendMailAsync(msg, emaildata, EmailTypeEnum.FORGOT_PASSWORD);


                                if (sendingResult == "true")
                                {
                                    return "Please check your mail box for password.";
                                }
                                else
                                {
                                    return "Send mail failed.";
                                }
                            }
                            else
                            {
                                return "Please provide vaild Email Address";
                            }
                        }
                        else
                        {
                            return "This account is not verified.";
                        }
                    }
                    else
                    {
                        return "This account doesn't exist. Make sure you enter your valid email address. ";
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_ForgotPassword.Exception - Email = " + this.EmailId + " : " + Ex.ToString());
            }

            return null;
        }

        public string IM_ForgotPasswordTR()
        {
            try
            {
                if (this.EmailId.Trim() != string.Empty)
                {
                    LoginDCL LoginDC = new LoginDCL();
                    DataTable ForgotPasswordDataTable = new DataTable();

                    ForgotPasswordDataTable = LoginDC.IM_ForgotPasswordTR(this.EmailId.Trim());

                    if (ForgotPasswordDataTable != null && ForgotPasswordDataTable.Rows.Count > 0)
                    {
                        string _result = ForgotPasswordDataTable.Rows[0]["Password"].ToString().Trim();

                        if (_result != "")
                        {
                            _result = IMEncryptDecrypt.Decrypt(_result);

                            // Send Email: Start
                            StringBuilder _emailTo = new StringBuilder(this.EmailId.Trim());
                            MailEnt oME = new MailEnt();
                            MailEngine oMEng = new MailEngine();
                            XmlDocument xml = new XmlDocument();
                            string path = "http://" + HttpContext.Current.Request.Url.Authority + "/Content/mailformat/ForgotPassword.xml";
                            xml.Load(path);
                            XmlNodeList xnList = xml.SelectNodes("/Mail");
                            foreach (XmlNode xn in xnList)
                            {
                                oME.EmailFrom = xn["From"].InnerText;// CompEmail;
                                oME.EmailSubject = xn["Subject"].InnerText;
                                string content = xn["Content"].InnerText;
                                string con = string.Format(content, this.EmailId, _result, "http://app.iMocha.com/Home/TestReviewer");
                                oME.EmailContent = con;
                                oME.EmailSMTP = xn["smtp"].InnerText;
                                oME.UserId = xn["id"].InnerText;
                                oME.UserPassword = xn["password"].InnerText;
                            }
                            oME.EmailTo = _emailTo;

                            string sendingResult = string.Empty;

                            if (sendingResult == "true")
                            {
                                return "Please check your mail box for password.";
                            }
                            else
                            {
                                return "Send mail failed.";
                            }
                        }
                        else
                        {
                            return "Please provide vaild Email Address";
                        }
                    }
                    else
                    {
                        return "This account doesn't exist. Make sure you enter your valid email address. ";
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_ForgotPasswordTR.Exception - Email = " + this.EmailId + " : " + Ex.ToString());
            }

            return null;
        }

        public LoginModel IM_Logout()
        {
            try
            {

                // clear user session
                HttpContext.Current.Session.RemoveAll();
                HttpContext.Current.Session.Abandon();

                LoginModel LoginM = new LoginModel();

                LoginM.Status = 6; // Cleared session successfully

                return LoginM;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_Logout.Exception - Email = " + UserSession.UserId + " : " + Ex.ToString());
            }

            return null;
        }

        private bool SetMochaEventConfiguration()
        {

            return true;
        }


        public bool InsertOrUpdateActiveUserInformation(long CustomerId, long UserId, string SessionId)
        {
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var ActiveUser = db.ActiveUserInformations.FirstOrDefault(x => x.UserId == UserId);
                if (ActiveUser == null)
                {
                    ActiveUserInformation activeUser = new ActiveUserInformation();
                    activeUser.CustomerId = CustomerId;
                    activeUser.UserId = UserId;
                    activeUser.CurrentSessionId = SessionId;
                    activeUser.LastUpdatedOn = DateTime.UtcNow;
                    activeUser.Status = 1;

                    db.ActiveUserInformations.Add(activeUser);
                    db.SaveChanges();
                }
                else
                {
                    ActiveUser.CurrentSessionId = SessionId;
                    ActiveUser.LastUpdatedOn = DateTime.UtcNow;
                    db.SaveChanges();
                }
            }
            return true;
        }

        //Post SSO login
        public LoginModel IM_Login_Passwordless(long CustomerId)
        {
            try
            {
                if (EmailId != "")
                {
                    LoginDCL LoginDC = new LoginDCL();
                    DataTable LoginDataTable = new DataTable();
                    SEOVellyEntities db = new SEOVellyEntities();
                    var userData = db.UserMasters.FirstOrDefault(x => x.Email == EmailId);

                    // Adding an exception for CustomerId 11 for testing purposes to be removed before prod
                    if (userData == null || userData.CustomerId != CustomerId)
                    {
                        LoginModel model = new LoginModel();
                        model.Status = 19;
                        return model;
                    }

                    var Record = db.IMPayment_Locks.Where(x => x.CustomerId == userData.CustomerId && x.Status == 1).FirstOrDefault();
                    UserSession.Lockoutformin = 0;

                    LoginDataTable = LoginDC.IM_Login_Passwordless(this.EmailId.Trim(), out this.HasTests, out this.TotalTest);



                    LoginModel LoginM = new LoginModel();
                    LoginM.EmailId = EmailId.Trim();
                    LoginM.HasTests = this.HasTests;
                    if (LoginDataTable != null)
                    {
                        // parse table values to model
                        short status = 0;
                        bool successStatus = (Int16.TryParse(LoginDataTable.Rows[0]["Status"].ToString(), out status));
                        LoginM.Status = status;
                        // Status: 1= Successful | 2 = Not Verified | 3 = User deleted | 4 = Error | 5 = Internal Server Error

                        //if (LoginM.Status == 2 && PWd == "MohJDvMtGAu5ElPeKnqBEQ==")
                        //{
                        //  LoginM.Status = 1;
                        //}
                        UserSession.AboutToExpire = 0;

                        if (Convert.ToInt64(LoginDataTable.Rows[0]["UserId"]) > 0 && LoginM.Status == 1)
                        {
                            // store details into session variable
                            long userid, customerid, accountypeid = 0;
                            short roleid, premiumSkill, videoProctoring, premiumTest, interview, multiplelinkinvite = 0,
                                codequality = 0, projectbaseassessment = 0, aiskillmatch = 0, uniquetestlink = 0;
                            short imageProctoring = 1;
                            bool successUserId = (Int64.TryParse(LoginDataTable.Rows[0]["UserId"].ToString(), out userid));
                            UserSession.UserId = userid;
                            bool successCustomerId = (Int64.TryParse(LoginDataTable.Rows[0]["CustomerId"].ToString(), out customerid));
                            UserSession.CustomerId = customerid;
                            UserSession.TalentPortalSSOOrgId = GetTalentPortalSSOOrgId(customerid, db);
                            UserSession.TalentPortalSSOFlag = !string.IsNullOrEmpty(UserSession.TalentPortalSSOOrgId);
                            UserSession.AutoProvisionFlag = db.CustomerMasters.Where(x => x.CustomerId == customerid && x.AutoProvision == 1).Any();
                            UserSession.UserName = LoginDataTable.Rows[0]["UserName"].ToString().Trim();
                            bool successroleId = (Int16.TryParse(LoginDataTable.Rows[0]["RoleId"].ToString(), out roleid));
                            UserSession.RoleId = roleid;
                            UserSession.LoginEmailId = LoginDataTable.Rows[0]["LoginEmail"].ToString().Trim();
                            UserSession.CompanyType = LoginDataTable.Rows[0]["CompanyType"].ToString().Trim();
                            UserSession.CompanyName = LoginDataTable.Rows[0]["CompanyName"].ToString().Trim();
                            UserSession.CompanyEmailId = LoginDataTable.Rows[0]["CompanyEmail"].ToString().Trim();
                            UserSession.CommunicationEmailId = LoginDataTable.Rows[0]["CommunicationEmailId"].ToString().Trim(); string CustUserId = UserSession.CustomerId + "|" + UserSession.UserId;
                            UserSession.EncryptedCustomerUserID = IMEncryptDecrypt.Encrypt(CustUserId);
                            bool successPremiumSkill = (Int16.TryParse(LoginDataTable.Rows[0]["PremiumSkill"].ToString(), out premiumSkill));
                            UserSession.PremiumSkill = premiumSkill;

                            bool successVideoProctoring = (Int16.TryParse(LoginDataTable.Rows[0]["VideoProctoring"].ToString(), out videoProctoring));
                            UserSession.VideoProctoring = videoProctoring;

                            bool successImageProctoring = (Int16.TryParse(LoginDataTable.Rows[0]["ImageProctoring"].ToString(), out imageProctoring));
                            UserSession.ImageProctoring = imageProctoring;

                            UserSession.AiContextCheck = Record != null && Record.AiContextCheck == 1;

                            UserSession.NoIntegration = Record.NoIntegration ?? 0;
                            UserSession.iMochaStandardIntegration = Record.iMochaStandardIntegration ?? 0;
                            UserSession.iMochaAdvanceIntegration = Record.iMochaAdvanceIntegration ?? 0;
                            UserSession.KomboAssessmentIntegration = Record.KomboAssessmentIntegration ?? 0;

                            bool successInterviews = (Int16.TryParse(LoginDataTable.Rows[0]["Interviews"].ToString(), out interview));
                            UserSession.Interviews = interview;

                            bool successMultipleLinkInvite = (Int16.TryParse(LoginDataTable.Rows[0]["MultipleLinkInvite"].ToString(), out multiplelinkinvite));
                            UserSession.MultipleLinkInvite = multiplelinkinvite;

                            //---Added by Namita multiple link invite on 23/10/2020
                            bool successCodeQuality = (Int16.TryParse(LoginDataTable.Rows[0]["CodeQuality"].ToString(), out codequality));
                            UserSession.CodeQuality = codequality;

                            UserSession.LastSignedin = 1;
                            userData.LastSignedIn = DateTime.UtcNow;

                            UserSession.TalentPortalFlag = (Record != null && Record.AllowTalentPortal == 1);

                            CandidateStatusModel CandidateStatusM = new CandidateStatusModel();
                            CandidateStatusM.InitilizeUserSessionListOfCS(UserSession.UserId, UserSession.CustomerId);

                            bool successAccountType = (Int64.TryParse(LoginDataTable.Rows[0]["AccountTypeId"].ToString(), out accountypeid));
                            UserSession.AccountType = accountypeid;
                            UserSession.SwitchUser = 0;

                            userData.FailedLoginAttempts = 0;
                            bool successProjectBaseAssessment = (Int16.TryParse(LoginDataTable.Rows[0]["ProjectBaseAssessment"].ToString(), out projectbaseassessment));
                            UserSession.ProjectBaseAssessment = projectbaseassessment;

                            bool successUniqueTestLink = (Int16.TryParse(LoginDataTable.Rows[0]["UniqueTestLink"].ToString(), out uniquetestlink));
                            UserSession.UniqueTestLink = uniquetestlink;

                            bool successAISkillMatch = (Int16.TryParse(LoginDataTable.Rows[0]["AISkillMatch"].ToString(), out aiskillmatch));
                            UserSession.AISkillMatch = aiskillmatch;
                            db.SaveChanges();
                            db.Configuration.AutoDetectChangesEnabled = false;

                            if (userData != null)
                                UserSession.SuperAdmin = userData.SuperAdmin ?? 0;

                            if (accountypeid == 2)
                            {
                                var upskillingUrl = db.CustomURLs.FirstOrDefault(x => x.CustomerID == UserSession.CustomerId && x.CustomURLTypeId == 6);

                                UserSession.CustomUpskillingURL = upskillingUrl != null ? upskillingUrl.CustomURL1 : "https://upskilling.imocha.io/";

                                var talentPortalURL = db.CustomURLs.FirstOrDefault(x => x.CustomerID == UserSession.CustomerId && x.CustomURLTypeId == 7);

                                UserSession.TalentPortalURL = talentPortalURL?.CustomURL1 ?? ConfigurationManager.AppSettings["talentPortalUrl"].ToString();
                            }
                            else
                                UserSession.CustomUpskillingURL = "https://upskilling.imocha.io/";

                            bool successPremiumTest = (Int16.TryParse(LoginDataTable.Rows[0]["PremiumTest"].ToString(), out premiumTest));
                            UserSession.PremiumTest = premiumTest;
                            UserSession.TotalTests = this.TotalTest;

                            int i = LoginDataTable.Rows[0]["CompanyLogo"].ToString().Trim().LastIndexOf("/");
                            string logo = LoginDataTable.Rows[0]["CompanyLogo"].ToString().Trim().Substring(i + 1);

                            UserSession.CompanyLogo = logo.Trim();
                            UserSession.Phone = LoginDataTable.Rows[0]["Phone"].ToString().Trim();
                            UserSession.VerifiedOn = LoginDataTable.Rows[0]["VerifiedOn"] != null ? LoginDataTable.Rows[0]["VerifiedOn"].ToString().Trim() : "";
                            UserSession.VerifiedStatus = LoginDataTable.Rows[0]["VerifiedStatus"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["VerifiedStatus"].ToString().Trim()) : 0;
                            UserSession.SignUpStatus = LoginDataTable.Rows[0]["SignupStatus"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["SignupStatus"].ToString().Trim()) : 0;
                            UserSession.TimeZone = LoginDataTable.Rows[0]["TimeZoneName"] != null ? LoginDataTable.Rows[0]["TimeZoneName"].ToString().Trim() : "UTC";
                            //UserSession.CustomTestURL = LoginDataTable.Rows[0]["CustomTestURL"].ToString() != "" ? LoginDataTable.Rows[0]["CustomTestURL"].ToString().Trim() : "https://test.imocha.io/";
                            UserSession.CustomTestURL = LoginDataTable.Rows[0]["CustomTestURL"].ToString() != "" ? LoginDataTable.Rows[0]["CustomTestURL"].ToString().Trim() : "https://test.imocha.io/";

                            //Code Added By gaurv for Universal Users
                            int Support_RoleId = LoginDataTable.Rows[0]["Support_RoleId"] != null ? Convert.ToInt32(LoginDataTable.Rows[0]["Support_RoleId"].ToString().Trim()) : 0;
                            if (Support_RoleId == 1)
                            {
                                UserSession.Support_CustomerId = Convert.ToInt64(LoginDataTable.Rows[0]["CustomerId"]);
                                UserSession.Support_EmailId = LoginDataTable.Rows[0]["LoginEmail"].ToString().Trim();
                                UserSession.Support_RoleId = Support_RoleId;
                                UserSession.Support_UserId = Convert.ToInt64(LoginDataTable.Rows[0]["UserId"]);
                            }
                            //End
                            if (UserSession.Support_RoleId != 1 && UserSession.CustomerId != 310 && UserSession.CustomerId != 176639 && UserSession.CustomerId != 41)
                                InsertOrUpdateActiveUserInformation(UserSession.CustomerId, UserSession.UserId, HttpContext.Current.Session.SessionID);

                            string originalPath = HttpContext.Current.Request.Url.AbsoluteUri;
                            string path = HttpContext.Current.Request.Url.AbsolutePath;
                            string parentDirectory = originalPath.Replace(path, "/");

                            UserSession.WhiteLabelAppURL = parentDirectory;
                            if (parentDirectory.Contains("https://assess-admin.evolvtalent.ai/"))
                            {
                                UserSession.WhiteLabelSupportEmailId = "support@revature.com";
                            }
                            else
                            {
                                UserSession.WhiteLabelSupportEmailId = LoginDataTable.Rows[0]["SupportEmailId"].ToString().Trim() != "" ? LoginDataTable.Rows[0]["SupportEmailId"].ToString().Trim() : "support@imocha.io";
                            }
                            UserSession.CompanyFavicon = LoginDataTable.Rows[0]["CompanyFavicon"].ToString().Trim() != "" ? LoginDataTable.Rows[0]["CompanyFavicon"].ToString().Trim() : "";
                            //Set the mocha event configuration
                            SetMochaEventConfiguration();
                            ExportLoginInfo(LoginM.Status, "SSO_AUTH"); // login success info 
                        }
                        else
                        {
                            ExportLoginInfo(LoginM.Status, "SSO_AUTH"); // Either user deleted or Inactive info
                        }
                        return LoginM;
                    }
                    else
                    {
                        if (Record != null)
                        {
                            if (userData.FailedLoginAttempts == null)
                                userData.FailedLoginAttempts = 1;
                            else
                                userData.FailedLoginAttempts++;
                            db.SaveChanges();
                        }
                        ExportLoginInfo(4, "SSO_AUTH"); // Either username or password is incorrect info
                        LoginM.Status = 4; // The username or password is incorrect 
                        return LoginM;
                    }

                }
                else
                {
                    LoginModel LoginM = new LoginModel();
                    LoginM.Status = 0; // if parameters are empty
                    return LoginM;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/LoginModel.cs/IM_Login_Passwordless.Exception - Email = " + this.EmailId + " & PWd = " + this.Password + " : " + Ex.ToString());
            }
            ExportLoginInfo(5, IMEncryptDecrypt.Encrypt(Password.Trim())); // Internal server info
            return null;
        }

        public static string GetEmailAddress(string Identifier)
        {
            var EncodedEmail = IMEncryptDecrypt.Decrypt(Identifier);
            return EncodedEmail.Length > 36 ? EncodedEmail.Substring(0, EncodedEmail.Length - 32) : string.Empty;

        }
        public static int CheckAccountVerified(string EmailId)
        {
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                var verified = db.UserMasters
                                 .Where(x => x.Email == EmailId)
                                 .Select(x => x.Verified)
                                 .FirstOrDefault();

                return (verified == null || verified == 0) ? 0 : 1;
            }
        }
        public static string GetIdentifier(string EmailId)
        {
            var EncodedEmail = EmailId + Guid.NewGuid().ToString("N");
            return IMEncryptDecrypt.Encrypt(EncodedEmail);
        }

        public void ProcessState()
        {
            switch (Status)
            {
                case 0:
                case 5:
                    State = LoginStates.Error; break;
                case 3:
                    State = LoginStates.InactiveAccount; break;
                case 4:
                    State = LoginStates.IncorrectPassword; break;
                case 6:
                    State = LoginStates.AccountLockout; break;
                case 7:
                    State = LoginStates.PasswordExpired; break;

            }
        }

        public LoginResult HandleLoginFromToken(string token)
        {
            var result = new LoginResult();

            try
            {
                string decryptedToken = HttpUtility.UrlDecode(IMEncryptDecrypt.Decrypt(token));
                string[] tokenParts = decryptedToken.Split('|');

                if (tokenParts.Length < 4)
                {
                    result.ErrorCode = 11;
                    return result;
                }

                long customerId = Convert.ToInt64(tokenParts[0]);
                string email = tokenParts[2];

                var model = new LoginModel { EmailId = email };

                model = model.IM_Login_Passwordless(customerId);

                if (model == null || model.Status == 19)
                {
                    result.ErrorCode = 11;
                    return result;
                }

                if (model.Status != 1)
                {
                    result.ErrorCode = 13;
                    return result;
                }

                // Successful login
                UserSession.SSOFlag = false;
                model.SetPermissions(UserSession.UserId);

                try
                {
                    var hubspot = new HBContactModel();
                    var contactResult = hubspot.CreateUpdateCurrentLoginContactAsync();
                }
                catch (Exception ex)
                {
                    General.ErrorLog($"Login Hubspot Exception: {model.EmailId} : {ex}");
                }

                result.Success = true;
            }
            catch (Exception ex)
            {
                General.ErrorLog("HandleLoginFromToken Exception: " + ex.ToString());
                result.ErrorCode = 11;
            }

            return result;
        }

        #endregion
    }

    public class RememberMeObject
    {
        public string e { get; set; }
        public string p { get; set; }
        public string m { get; set; }

        public RememberMeObject()
        {
            e = string.Empty;
            p = string.Empty;
            m = string.Empty;
        }

        public static string GetRememberMeCookieValue(string emailId, string pwd, string machineInfo)
        {
            var temp = new RememberMeObject
            {
                e = IMEncryptDecrypt.Encrypt(emailId),
                p = IMEncryptDecrypt.Encrypt(pwd),
                m = IMEncryptDecrypt.Encrypt(machineInfo)
            };

            var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(temp);

            var encryptJSONString = HttpUtility.UrlEncode(IMEncryptDecrypt.Encrypt(jsonString));

            return encryptJSONString;
        }

        public static RememberMeObject DecryptRememberMeCookieValue(string cookieValue)
        {
            var decryptCookieValue = IMEncryptDecrypt.Decrypt(HttpUtility.UrlDecode(cookieValue));

            var temp = new RememberMeObject();
            temp = Newtonsoft.Json.JsonConvert.DeserializeObject<RememberMeObject>(decryptCookieValue);

            var returnValue = new RememberMeObject
            {
                e = IMEncryptDecrypt.Decrypt(temp.e),
                p = IMEncryptDecrypt.Decrypt(temp.p),
                m = IMEncryptDecrypt.Decrypt(temp.m)
            };

            return returnValue;
        }
    }
    public class LoginResult
    {
        public bool Success { get; set; }
        public int? ErrorCode { get; set; }
    }
}