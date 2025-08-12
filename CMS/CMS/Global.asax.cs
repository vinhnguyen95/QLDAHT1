//using CMS.Helpers.Extensions;
using CMS.Mvc;
using log4net.Config;
using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace CMS
{
    public class MvcApplication : System.Web.HttpApplication
    {
        static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected void Application_Start()
        {
            XmlConfigurator.Configure();
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            DefaultModelBinder.ResourceClassKey = "Global";

//            ModelBinders.Binders.Add(typeof(DateTime), new DateTimeModelBinder());
//            ModelBinders.Binders.Add(typeof(DateTime?), new NullableDateTimeModelBinder());
        }

        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new MyFirstCustomFilter());
        }

        protected void Application_PostAuthenticateRequest(Object sender, EventArgs e)
        {

        }
    }
}
