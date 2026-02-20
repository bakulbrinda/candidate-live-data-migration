
using iMocha.Common;
using iMocha.Web.EDCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iMocha.Web.Models.IMActionFilters
{
    public class SingleSessionActionFilter : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            //filterContext.Controller.ViewData.Add("loginmodel", 0);

            //Add UserId/CustomerId here to allow multiple logins
            if (UserSession.Support_RoleId != 1
                && UserSession.CustomerId != 256287
                && UserSession.CustomerId != 176639
                && UserSession.CustomerId != 255130 && UserSession.CustomerId != 256104 && UserSession.CustomerId != 310 && UserSession.CustomerId != 41 && UserSession.CustomerId != 176639 && UserSession.CustomerId != 254878 && !Check_User_SingleSession())
            {
                // clear user session
                HttpContext.Current.Session.RemoveAll();
                HttpContext.Current.Session.Abandon();

                filterContext.Result = new RedirectResult("~/Home/SingleSessionLogin", true);
                return;
            }

        }

        public bool Check_User_SingleSession()
        {
            ActiveUserInformation Model;
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                Model = db.ActiveUserInformations.AsNoTracking().FirstOrDefault(x => x.UserId == UserSession.UserId);
            }

            if (Model != null && Model.CurrentSessionId == HttpContext.Current.Session.SessionID)
                return true;

            return false;
        }
    }
}