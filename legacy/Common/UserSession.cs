using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;

namespace iMocha.Common
{
    public static class UserSession
    {
        #region Properties

        //property added by gaurav
        public static int PremiumSkill
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["PremiumSkill"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["PremiumSkill"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["PremiumSkill"] = value;
            }
        }
        public static bool TalentPortalFlag
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TalentPortalFlag"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["TalentPortalFlag"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["TalentPortalFlag"] = value;
            }
        }

        public static int VideoProctoring
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["VideoProctoring"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["VideoProctoring"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["VideoProctoring"] = value;
            }
        }

        public static int ImageProctoring
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ImageProctoring"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["ImageProctoring"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["ImageProctoring"] = value;
            }
        }

        public static int ScreenRecording
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ScreenRecording"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["ScreenRecording"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["ScreenRecording"] = value;
            }
        }

        public static int NoIntegration
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["NoIntegration"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["NoIntegration"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["NoIntegration"] = value;
            }
        }

        public static int iMochaStandardIntegration
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["iMochaStandardIntegration"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["iMochaStandardIntegration"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["iMochaStandardIntegration"] = value;
            }
        }

        public static int iMochaAdvanceIntegration
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["iMochaAdvanceIntegration"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["iMochaAdvanceIntegration"];
                }catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["iMochaAdvanceIntegration"] = value;
            }
        }
        public static int KomboAssessmentIntegration
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["KomboAssessmentIntegration"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["KomboAssessmentIntegration"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["KomboAssessmentIntegration"] = value;
            }

        }

        public static bool AiContextCheck
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["AiContextCheck"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["AiContextCheck"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["AiContextCheck"] = value;
            }
        }

        public static bool AiContextCheckUtility
        {
            get
            {
                return isAiContextCheckUtilityAllowed();
            }

            set
            {
                throw new NotSupportedException("This is an autocalculated value. You are not allowed to set it.");
            }
        }

        public static bool SkillIntelligence
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["SkillIntelligence"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["SkillIntelligence"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["SkillIntelligence"] = value;
            }
        }

        //Multiple Link Invite session
        public static int MultipleLinkInvite
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["MultipleLinkInvite"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["MultipleLinkInvite"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["MultipleLinkInvite"] = value;
            }
        }
        //---added by namita-----

        public static int Interviews
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Interviews"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["Interviews"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Interviews"] = value;
            }
        }

        //--- Added By Vijay ---------------
        public static int SuperAdmin
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["SuperAdmin"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["SuperAdmin"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["SuperAdmin"] = value;
            }
        }

        public static int PremiumTest
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["PremiumTest"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["PremiumTest"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["PremiumTest"] = value;
            }
        }
        public static int TotalTests
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TotalTests"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["TotalTests"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["TotalTests"] = value;
            }
        }

        //--- Commented By Vijay ---------------
        //public static int UsersAllowed
        //{
        //    get
        //    {
        //        try
        //        {
        //            if (HttpContext.Current.Session["UsersAllowed"] == null)
        //                return 0;
        //            else
        //                return (int)HttpContext.Current.Session["UsersAllowed"];
        //        }
        //        catch
        //        {
        //            return 0;
        //        }
        //    }
        //    set
        //    {
        //        HttpContext.Current.Session["UsersAllowed"] = value;
        //    }
        //}


        public static int Support_RoleId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Support_RoleId"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["Support_RoleId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Support_RoleId"] = value;
            }
        }
        public static long Support_UserId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Support_UserId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["Support_UserId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Support_UserId"] = value;
            }
        }
        public static long Support_CustomerId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Support_CustomerId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["Support_CustomerId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Support_CustomerId"] = value;
            }
        }
        public static string Support_EmailId
        {
            get
            {
                try
                {
                    if ((string)HttpContext.Current.Session["Support_EmailId"] == null)
                        return string.Empty;
                    else
                        return (string)HttpContext.Current.Session["Support_EmailId"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["Support_EmailId"] = value;
            }
        }

        public static int Count
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Count"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["Count"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Count"] = value;
            }
        }
        public static int LastSignedin
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["LastSignedin"] == null)
                        return 1;
                    else
                        return (int)HttpContext.Current.Session["LastSignedin"];
                }
                catch
                {
                    return 1;
                }
            }
            set
            {
                HttpContext.Current.Session["LastSignedin"] = value;
            }
        }

        public static long UserId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["UserId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["UserId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["UserId"] = value;
            }
        }
        public static long ShowNotifications
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ShowNotifications"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["ShowNotifications"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["ShowNotifications"] = value;
            }
        }

        public static long CustomerId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CustomerId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["CustomerId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["CustomerId"] = value;
            }
        }

        public static long TenantId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TenantId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["TenantId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["TenantId"] = value;
            }
        }

        public static string UserName
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["UserName"]?.ToString() == null)
                        return string.Empty;
                    else
                        return (string)HttpContext.Current.Session["UserName"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["UserName"] = value;
            }
        }

        public static Int16 RoleId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["RoleId"] == null)
                        return 0;
                    else
                        return (Int16)HttpContext.Current.Session["RoleId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["RoleId"] = value;
            }
        }

        public static string LoginEmailId
        {
            get
            {
                try
                {
                    var userType = (string)HttpContext.Current.Session["LoginEmail"];
                    if (userType == null)
                    {
                        return string.Empty;
                    }
                    if ((HttpContext.Current.Session["LoginEmail"].ToString() == null))
                    {
                        return string.Empty;
                    }
                    else
                        return HttpContext.Current.Session["LoginEmail"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["LoginEmail"] = value;
            }
        }

        public static string CompanyType
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CompanyType"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CompanyType"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CompanyType"] = value;
            }
        }

        public static string CompanyName
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CompanyName"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CompanyName"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CompanyName"] = value;
            }
        }

        public static string CompanyEmailId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CompanyEmail"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CompanyEmail"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CompanyEmail"] = value;
            }
        }

        public static string CommunicationEmailId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CommunicationEmailId"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CommunicationEmailId"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CommunicationEmailId"] = value;
            }
        }

        public static string CompanyLogo
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CompanyLogo"]?.ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CompanyLogo"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CompanyLogo"] = value;
            }
        }

        public static string RemainTests
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["RemainTests"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["RemainTests"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["RemainTests"] = value;
            }
        }

        public static DateTime ExpireDate
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ExpireDate"] == null)
                        return new DateTime().Date;
                    else
                        return Convert.ToDateTime(HttpContext.Current.Session["ExpireDate"].ToString()).Date;
                }
                catch
                {
                    return new DateTime().Date;
                }
            }
            set
            {
                HttpContext.Current.Session["ExpireDate"] = value;
            }
        }

        public static long TestReviewerId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TestReviewerId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["TestReviewerId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["TestReviewerId"] = value;
            }
        }

        public static string Phone
        {
            get
            {
                try
                {
                    if ((string)HttpContext.Current.Session["Phone"] == null)
                        return "";
                    else
                        return (string)HttpContext.Current.Session["Phone"];
                }
                catch
                {
                    return "";
                }
            }
            set
            {
                HttpContext.Current.Session["Phone"] = value;
            }
        }

        public static string VerifiedOn
        {
            get
            {
                try
                {
                    if ((string)HttpContext.Current.Session["VerifiedOn"] == null)
                        return "";
                    else
                        return (string)HttpContext.Current.Session["VerifiedOn"];
                }
                catch
                {
                    return "";
                }
            }
            set
            {
                HttpContext.Current.Session["VerifiedOn"] = value;
            }
        }

        public static int SignUpStatus
        {
            get
            {
                try
                {
                    return (int)HttpContext.Current.Session["SignUpStatus"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["SignUpStatus"] = value;
            }
        }  // 0 - Free | 1 - Customer

        public static int? Lockoutformin
        {
            get
            {
                try
                {
                    return (int)HttpContext.Current.Session["Lockoutformin"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["Lockoutformin"] = value;


            }
        }
        public static int VerifiedStatus
        {
            get
            {
                try
                {
                    return (int)HttpContext.Current.Session["VerifiedStatus"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["VerifiedStatus"] = value;


            }
        }
        public static int AboutToExpire
        {
            get
            {
                try
                {
                    if ((int?)HttpContext.Current.Session["AboutToExpire"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["AboutToExpire"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["AboutToExpire"] = value;


            }
        }     // 0 - Not Verified | 1 - Verified



        public static string TimeZone
        {
            get
            {
                try
                {
                    return (string)HttpContext.Current.Session["TimeZone"];
                }
                catch
                {
                    return "";
                }
            }
            set
            {
                HttpContext.Current.Session["TimeZone"] = value;
            }
        }

        public static long TimeZoneID
        {
            get
            {
                try
                {
                    return (long)HttpContext.Current.Session["TimeZoneId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["TimeZoneId"] = value;
            }
        }

        public static string CustomTestURL
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CustomTestURL"].ToString() == null)
                        return string.Empty;
                    else
                        return (string)HttpContext.Current.Session["CustomTestURL"];
                }
                catch
                {
                    return "";

                }
            }
            set
            {
                HttpContext.Current.Session["CustomTestURL"] = value;
            }
        }

        public static string TalentPortalSSOOrgId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TalentPortalSSOOrgId"].ToString() == null)
                        return string.Empty;
                    else
                        return (string)HttpContext.Current.Session["TalentPortalSSOOrgId"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["TalentPortalSSOOrgId"] = value;
            }
        }
        public static bool isAutoProvisionLinkEnabled
        {
            get
            {
                return TalentPortalFlag && AutoProvisionFlag && TalentPortalSSOFlag;
            }
            set
            {
                throw new NotSupportedException();
            }
        }
        public static bool AutoProvisionFlag
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["AutoProvisionFlag"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["AutoProvisionFlag"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["AutoProvisionFlag"] = value;
            }

        }
        public static bool TalentPortalSSOFlag
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TalentPortalSSOFlag"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["TalentPortalSSOFlag"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["TalentPortalSSOFlag"] = value;
            }

        }
        public static string TalentPortalURL
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TalentPortalURL"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["TalentPortalURL"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["TalentPortalURL"] = value;
            }
        }

        //-----------Added  by vijay on 5/6/2019 for candidate status-----------
        public static List<CandidateStatusSession> CandidateStatus
        {
            get
            {
                if (HttpContext.Current == null || HttpContext.Current.Session == null)
                    return new List<CandidateStatusSession>();

                var obj = HttpContext.Current.Session["CandidateStatus"];
                if (obj == null)
                    return new List<CandidateStatusSession>();

                var list = obj as List<CandidateStatusSession>;
                return list ?? new List<CandidateStatusSession>();
            }
            set
            {
                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session["CandidateStatus"] = value;
                }
            }
        }

        public static List<BusinessUnitSession> BusinessUnit
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["BusinessUnit"].ToString() == null)
                        return new List<BusinessUnitSession>();
                    else
                        return (List<BusinessUnitSession>)HttpContext.Current.Session["BusinessUnit"];
                }
                catch
                {
                    return new List<BusinessUnitSession>();

                }
            }
            set
            {
                HttpContext.Current.Session["BusinessUnit"] = value;
            }
        }

        public static long AccountType
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["AccountTypeId"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["AccountTypeId"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["AccountTypeId"] = value;
            }
        }
		public static bool ShowProductUpdatePopup
        {
			get
			{
				try
				{
					if (HttpContext.Current.Session["ShowProductUpdatePopup"] == null)
						return false;
					else
						return (bool)HttpContext.Current.Session["ShowProductUpdatePopup"];
				}
				catch
				{
					return false;
				}
			}
			set
			{
				HttpContext.Current.Session["ShowProductUpdatePopup"] = value;
			}
		}
		//-------Added by Viveka on 9/06/2020 for Switch User
		public static int SwitchUser
        {
            get
            {
                try
                {
                    return (int)HttpContext.Current.Session["SwitchUser"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["SwitchUser"] = value;


            }
        }

        //-------Added by Viveka on 15/07/2020 for (WhiteLabel) Custom App URL
        public static string WhiteLabelAppURL
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["WhiteLabelAppURL"]?.ToString() == null)
                        return string.Empty;
                    else
                        return (string)HttpContext.Current.Session["WhiteLabelAppURL"];
                }
                catch
                {
                    return "";

                }
            }
            set
            {
                HttpContext.Current.Session["WhiteLabelAppURL"] = value;
            }
        }

        public static string CompanyFavicon
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CompanyFavicon"]?.ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CompanyFavicon"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CompanyFavicon"] = value;
            }
        }

        public static string WhiteLabelSupportEmailId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["WhiteLabelSupportEmailId"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["WhiteLabelSupportEmailId"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["WhiteLabelSupportEmailId"] = value;
            }
        }

        //Added by Viveka on 3/12/20 for Upskilling Custom URL
        public static string CustomUpskillingURL
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CustomUpskillingURL"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["CustomUpskillingURL"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["CustomUpskillingURL"] = value;
            }
        }

        //Code Quality session
        public static int CodeQuality
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["CodeQuality"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["CodeQuality"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["CodeQuality"] = value;
            }
        }



        public static long TestforInterview
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["TestforInterview"] == null)
                        return 0;
                    else
                        return (long)HttpContext.Current.Session["TestforInterview"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["TestforInterview"] = value;
            }
        }
        //---added by namita-----

        public static bool SSOFlag
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["SSOFlag"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["SSOFlag"];
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                HttpContext.Current.Session["SSOFlag"] = value;
            }
        }



        //Added by Viveka on 02/12/22 for PBA Access
        public static int ProjectBaseAssessment
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ProjectBaseAssessment"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["ProjectBaseAssessment"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["ProjectBaseAssessment"] = value;
            }
        }

        public static int AISkillMatch
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["AISkillMatch"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["AISkillMatch"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["AISkillMatch"] = value;
            }
        }


        public static string EncryptedCustomerUserID
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["EncryptedCustomerUserID"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["EncryptedCustomerUserID"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["EncryptedCustomerUserID"] = value;
            }
        }


        //Added by Viveka on 25 Jan 2023 for Mena HR Unique Link
        public static int UniqueTestLink
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["UniqueTestLink"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["UniqueTestLink"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["UniqueTestLink"] = value;
            }
        }
        //Added by dewanshu on 20/3/2023 for id verification for interview
        public static int RemoteInterviewIdVerification
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["RemoteInterviewIdVerification"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["RemoteInterviewIdVerification"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["RemoteInterviewIdVerification"] = value;
            }
        }
        //Added by dewanshu on 20/3/2023 for id verification for interview

        //Added by Divya on 08/5/2023 for audio Proctoring Check
        public static int RemoteInterviewAudioProctoring
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["RemoteInterviewAudioProctoring"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["RemoteInterviewAudioProctoring"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["RemoteInterviewAudioProctoring"] = value;
            }
        }
        //Added by Divya on 08/5/2023 for audio Proctoring Check

        //Added by Divya on 10/5/2023 for get OriginalEmailId 
        public static string OriginalEmail
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["OriginalEmail"].ToString() == null)
                        return string.Empty;
                    else
                        return HttpContext.Current.Session["OriginalEmail"].ToString();
                }
                catch
                {
                    return string.Empty;
                }
            }
            set
            {
                HttpContext.Current.Session["OriginalEmail"] = value;
            }
        }

        //Added by Divya on 10/5/2023 for get OriginalEmailId

        public static int AllowTalentFlow
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["AllowTalentFlow"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["AllowTalentFlow"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["AllowTalentFlow"] = value;
            }
        }
        public static string RedirectUrl
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["Url"] == null)
                        return "";
                    else
                        return HttpContext.Current.Session["Url"].ToString();
                }
                catch
                {
                    return "";
                }
            }
            set
            {
                HttpContext.Current.Session["Url"] = value;
            }
        }


        /// <summary>
        /// Session Timeout After login
        /// </summary>
        public static int SessionTimeoutAfter
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["SessionTimeoutAfter"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["SessionTimeoutAfter"];
                }
                catch { return 0; }
            }
            set { HttpContext.Current.Session["SessionTimeoutAfter"] = value; }
        }

        /// <summary>
        /// Expected Password Expire Date(Nullable)
        /// </summary>
        public static DateTime? ExpectedPasswordExpireDate
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ExpectedPasswordExpireDate"] == null)
                        return new DateTime?();
                    else
                        return Convert.ToDateTime(HttpContext.Current.Session["ExpectedPasswordExpireDate"].ToString()).Date;
                }
                catch { return new DateTime?(); }
            }
            set { HttpContext.Current.Session["ExpectedPasswordExpireDate"] = value; }
        }

        /// <summary>
        /// Remaining Reset Password Days
        /// </summary>
        public static int RemainingResetPasswordDays
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["RemainingResetPasswordDays"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["RemainingResetPasswordDays"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["RemainingResetPasswordDays"] = value;
            }
        }

        /// <summary>
        /// Reset Password Notification in Days
        /// </summary>
        public static int ResetPasswordNotificationDays
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["ResetPasswordNotificationDays"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["ResetPasswordNotificationDays"];
                }
                catch { return 0; }
            }
            set { HttpContext.Current.Session["ResetPasswordNotificationDays"] = value; }
        }

        /// <summary>
        /// Password Expired Link Id
        /// </summary>
        public static string PasswordExpiredLinkId
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["PasswordExpiredLinkId"] == null)
                        return "";
                    else
                        return HttpContext.Current.Session["PasswordExpiredLinkId"].ToString();
                }
                catch { return ""; }
            }
            set { HttpContext.Current.Session["PasswordExpiredLinkId"] = value; }
        }

        /// <summary>
        /// Is Enforce Password Change History Enable
        /// </summary>
        public static int IsEnforcePasswordChangeHistoryEnable
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["IsEnforcePasswordChangeHistoryEnable"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["IsEnforcePasswordChangeHistoryEnable"];
                }
                catch { return 0; }
            }
            set { HttpContext.Current.Session["IsEnforcePasswordChangeHistoryEnable"] = value; }
        }

        /// <summary>
        /// Enforce Password Change value
        /// </summary>
        public static int EnforcePasswordChange
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["EnforcePasswordChange"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["EnforcePasswordChange"];
                }
                catch { return 0; }
            }
            set { HttpContext.Current.Session["EnforcePasswordChange"] = value; }
        }

        /// <summary>
        /// Is Email Reset Password Notification Enable
        /// </summary>
        public static int IsEmailResetPasswordNotificationEnable
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["IsEmailResetPasswordNotificationEnable"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["IsEmailResetPasswordNotificationEnable"];
                }
                catch { return 0; }
            }
            set { HttpContext.Current.Session["IsEmailResetPasswordNotificationEnable"] = value; }
        }

        /// <summary>
        /// Is ProofReading Enabled
        /// </summary>
        public static bool IsProofReadingEnabled
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["IsProofReadingEnabled"] == null)
                        return false;
                    else
                        return (bool)HttpContext.Current.Session["IsProofReadingEnabled"];
                }
                catch { return false; }
            }
            set { HttpContext.Current.Session["IsProofReadingEnabled"] = value; }
        }

        public static int IndividualDevelopmentPlan
        {
            get
            {
                try
                {
                    if (HttpContext.Current.Session["IndividualDevelopmentPlan"] == null)
                        return 0;
                    else
                        return (int)HttpContext.Current.Session["IndividualDevelopmentPlan"];
                }
                catch
                {
                    return 0;
                }
            }
            set
            {
                HttpContext.Current.Session["IndividualDevelopmentPlan"] = value;
            }
        }
		public static long TestLinkId
        {
			get
			{
				try
				{
					if (HttpContext.Current.Session["LinkId"] == null)
						return 0;
					else
						return (long)HttpContext.Current.Session["LinkId"];
				}
				catch { return 0; }
			}
			set { HttpContext.Current.Session["LinkId"] = value; }
		}
		public static string UserCountryCode
		{
			get
			{
				try
				{
					if ((string)HttpContext.Current.Session["UserCountryCode"] == null)
						return "";
					else
						return (string)HttpContext.Current.Session["UserCountryCode"];
				}
				catch
				{
					return "";
				}
			}
			set
			{
				HttpContext.Current.Session["UserCountryCode"] = value;
			}
		}
		public static string UserRegion
		{
			get
			{
				try
				{
					if ((string)HttpContext.Current.Session["UserRegion"] == null)
						return "";
					else
						return (string)HttpContext.Current.Session["UserRegion"];
				}
				catch
				{
					return "";
				}
			}
			set
			{
				HttpContext.Current.Session["UserRegion"] = value;
			}
		}
		public static int IsWindowsViolationEnabled
		{
			get
			{
				try
				{
					if (HttpContext.Current.Session["IsWindowsViolationEnabled"] == null)
						return 0;
					else
						return (int)HttpContext.Current.Session["IsWindowsViolationEnabled"];
				}
				catch { return 0; }
			}
			set { HttpContext.Current.Session["IsWindowsViolationEnabled"] = value; }
		}
		public static int IsCompletionTimeFlagEnabled
		{
			get
			{
				try
				{
					if (HttpContext.Current.Session["IsCompletionTimeFlagEnabled"] == null)
						return 0;
					else
						return (int)HttpContext.Current.Session["IsCompletionTimeFlagEnabled"];
				}
				catch { return 0; }
			}
			set { HttpContext.Current.Session["IsCompletionTimeFlagEnabled"] = value; }
		}
		public static int SheduleDemoClose
        {
			get
			{
				try
				{
					if (HttpContext.Current.Session["SheduleDemoClose"] == null)
						return 0;
					else
						return (int)HttpContext.Current.Session["SheduleDemoClose"];
				}
				catch { return 0; }
			}
			set { HttpContext.Current.Session["SheduleDemoClose"] = value; }
		}
		#endregion

		private static bool isAiContextCheckUtilityAllowed()
        {
            String Email = Convert.ToString(ConfigurationManager.AppSettings["AiContextCheckUtilityAccess"]);
            List<String> EmailIds = new List<String>(Email.Split(';'));
            return EmailIds.Contains(UserSession.LoginEmailId);
        }


    }

    //-----------Added  by vijay on 5/6/2019 for candidate status-----------
    [Serializable()]
    public class CandidateStatusSession
    {
        public long CandidateStatusId { get; set; }
        public string CandidateStatus { get; set; }
    }

    [Serializable()]
    public class BusinessUnitSession
    {
        public long BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; }
    }

    /// <summary>
    /// iMocha app environment status variables
    /// </summary>
    public class ApplState
    {
        static AppEnvironments a;
        static im.events.Environment b;

        /// <summary>
        /// The application environment type (local, alpha, production, etc.)
        /// </summary>
        public static AppEnvironments AppEnvironment
        {
            get
            {
                return a;
            }
            set
            {
                a = value;
            }
        }

        public static im.events.Environment AppEventEnvironment
        {
            get
            {
                return b;
            }
            set
            {
                b = value;
            }
        }
    }

    public enum AppEnvironments
    {
        LOCAL,
        ALPHA,
        PRODUCTION
    }

}
