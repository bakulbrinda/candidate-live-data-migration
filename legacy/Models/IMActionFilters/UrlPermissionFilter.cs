using iMocha.Common;
using iMocha.Web.EDCL;
using iMocha.Web.Models.UserPermission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace iMocha.Web.Models.IMActionFilters
{
    public class UrlPermissionFilter : ActionFilterAttribute
    {
        public GlobalPermissionEnum UserGlobalPermission { get; set; }
        public SharedPermissionEnum SharedPermission { get; set; }
        public ResourceEnum Resource { get; set; }
        public string RenderPartialView { get; set; }

        //---- Modified by vijay on 10/8/18------
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Anonymous external report bypass: if action allows anonymous and no user/customer session, skip permission checks.
            if (UserSession.UserId == 0 && UserSession.CustomerId == 0 && 
                filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                base.OnActionExecuting(filterContext);
                return;
            }
            // Additional explicit bypass for external report question details where permission attribute still present
            if (UserSession.UserId == 0 && UserSession.CustomerId == 0)
            {
                string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToLower();
                string actionName = filterContext.ActionDescriptor.ActionName.ToLower();
                if (controllerName == "report" && (actionName == "generalquestiondetails"))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }

            //New logic

            //Permission flags
            bool globalPermission = false;
            bool myResource = false;
            bool sharePermissionAndResource = false;

            //check global permission
            globalPermission = ResourceAccessPermission.Permission(UserGlobalPermission);

            //if dont have global permission access denied
            if (globalPermission == false && (GlobalPermissionEnum.CREATE_TEST == UserGlobalPermission ? !(UserPermissionSessionModel.EDIT_SHARE_TEST) : true))
            {
                if (string.IsNullOrEmpty(RenderPartialView))
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { action = "E403", controller = "Error", area = "" }));
                    return;
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { action = "E403New", controller = "Error", area = "" }));
                    return;
                }

            }


            //check the user is owner or not
            switch (Resource)
            {
                case ResourceEnum.TEST:
                    long testId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    myResource = ResourceAccessPermission.MyTest(testId);
                    break;
                case ResourceEnum.CANDIDATEREPORT:
                    long testInvitationId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    myResource = ResourceAccessPermission.MyReport(testInvitationId);
                    break;
                case ResourceEnum.INVITECANDIDATE:
                    long testid = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    myResource = ResourceAccessPermission.MyTest(testid);
                    break;
                case ResourceEnum.MYQUESTION:
                    long queId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    myResource = ResourceAccessPermission.MyQuestion(queId);
                    break;
                case ResourceEnum.USERMANAGEMENT:
                    long UserId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    if (UserId == 0)
                    {
                        myResource = true;
                    }
                    else
                    {
                        myResource = ResourceAccessPermission.MyUser(UserId);
                    }
                    break;

                case ResourceEnum.SCHEDULEINTERVIEW:
                    long RemoteInterviewId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    if (RemoteInterviewId == 0)
                    {
                        myResource = true;
                    }
                    else
                    {
                        myResource = ResourceAccessPermission.MyRemoteInterview(RemoteInterviewId);
                    }
                    break;
                case ResourceEnum.SCHEDULEINTERVIEWREPORT:
                    long RemoteInterviewReportId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    if (RemoteInterviewReportId == 0)
                    {
                        myResource = true;
                    }
                    else
                    {
                        myResource = ResourceAccessPermission.MyRemoteInterview(RemoteInterviewReportId);
                    }
                    break;
                default:
                    myResource = true;
                    break;
            }



            if (globalPermission == true && myResource == true)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            //check is it shared with specific permission 
            switch (Resource)
            {
                case ResourceEnum.TEST:
                    long testId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    sharePermissionAndResource = ResourceAccessPermission.ShareTest(testId, SharedPermission);
                    if (sharePermissionAndResource == true)
                    {
                        sharePermissionAndResource = ResourceAccessPermission.CheckTestUserIsActive(testId);
                    }
                    break;
                case ResourceEnum.CANDIDATEREPORT:
                    long testInvitationId = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    sharePermissionAndResource = ResourceAccessPermission.ShareReport(testInvitationId);
                    break;
                case ResourceEnum.INVITECANDIDATE:
                    long testid = Convert.ToInt64(filterContext.ActionParameters["id"]);
                    sharePermissionAndResource = ResourceAccessPermission.ShareTest(testid, SharedPermission);
                    if (sharePermissionAndResource == true)
                    {
                        sharePermissionAndResource = ResourceAccessPermission.CheckTestUserIsActive(testid);
                    }
                    break;
                case ResourceEnum.MYQUESTION:
                    break;
                default:
                    sharePermissionAndResource = false;
                    break;
            }

            if (sharePermissionAndResource == true && (GlobalPermissionEnum.CREATE_TEST == UserGlobalPermission ? UserPermissionSessionModel.EDIT_SHARE_TEST : true))
            {
                base.OnActionExecuting(filterContext);
                return;

            }
            else
            {
                if (string.IsNullOrEmpty(RenderPartialView))
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { action = "E403", controller = "Error", area = "" }));
                    return;
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { action = "E403New", controller = "Error", area = "" }));
                    return;
                }
            }

        }


        public long CheckTestIsShared(long id)
        {
            SharedTest SharedTestModel = new SharedTest();
            return SharedTestModel.IsTestShared(id);
        }

        
        public bool Check_MyTest(long TestId)
        {
            CustTest Model;
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                Model = db.CustTests.AsNoTracking().FirstOrDefault(x => x.TestId == TestId && x.UserID == UserSession.UserId);
            }

            if (Model != null && Model.Status == 1)
                return true;

            return false;
        }

        public long FindTestId(long TestInvitationId)
        {
            try
            {
                TestInvitaion Model;
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    Model = db.TestInvitaions.FirstOrDefault(x => x.TestInvitationID == TestInvitationId);
                }
                if (Model != null)
                    return Model.TestID;
            }
            catch (Exception Ex)
            {

            }
            return 0;
        }
    }
}