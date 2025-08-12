using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;

namespace CMS.Mvc
{
    public class AppAuthorizeFilter: AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            //You may fetch data from database here 
            //(ClaimsIdentity)User.Identity).FindFirstValue("authorizedPaths")
            var id = filterContext.RequestContext.HttpContext.User.Identity;
            //filterContext.Controller.ViewBag.GreetMesssage = "Hello Foo";

            if(id == null)
            {
                base.OnAuthorization(filterContext);
            }
            else
            {                
                var strAccessPath = ((ClaimsIdentity)id).FindFirstValue("authorizedPaths");
                var strController = filterContext.RouteData.Values["controller"].ToString().ToLower().Trim();
                if (strAccessPath == null || strAccessPath.Contains(strController))
                {
                    base.OnAuthorization(filterContext);
                }
                else
                {
                    filterContext.Result = new RedirectResult("~/Home/CheckPermission");
                }
            }
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var routeData = httpContext.Request.RequestContext.RouteData;
            var controller = routeData.GetRequiredString("controller");
            var action = routeData.GetRequiredString("action");
            var area = routeData.DataTokens["area"];
            var user = httpContext.User;
            if (area != null && area.ToString() == "Admin")
            {
                if (!user.Identity.IsAuthenticated)
                    return false;
            }
            return true;
        }
    }
}