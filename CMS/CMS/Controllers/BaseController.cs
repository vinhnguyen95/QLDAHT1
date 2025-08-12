using System;
using System.Diagnostics;
using log4net;
using System.Web.Mvc;

namespace CMS
{
  public class BaseController : Controller
    {
        protected override void OnException(ExceptionContext filterContext)
        {
            Exception exception = filterContext.Exception;

            filterContext.ExceptionHandled = true;
            var controller = filterContext.RouteData.Values["controller"].ToString();
            var action = filterContext.RouteData.Values["action"].ToString();
            var result = this.View("Error", new HandleErrorInfo(exception, controller,action));
            ErrorLog(filterContext, controller, action);
            filterContext.Result = result;
        }

        public static void ErrorLog(ExceptionContext exception, string controller, string action)
        {
            var fileName = AppDomain.CurrentDomain.BaseDirectory + "Logs\\" + "LogErrors.txt";
            var sw = new System.IO.StreamWriter(fileName,true);
            sw.WriteLine(DateTime.Now.ToString() + ": "+ controller + "/" + action + " | " + exception.Exception.Message + " - " + exception.Exception.InnerException);
            sw.Close();
        }
    }
}