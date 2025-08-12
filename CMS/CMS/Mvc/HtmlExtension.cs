using Microsoft.AspNet.Identity;
using CMS.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CMS;

namespace System.Web.Mvc
{
    public static class HtmlExtension
    {
        public static string GetAction(this HtmlHelper helper)
        {
            return helper.ViewContext.RouteData.Values["action"].ToString();
        }

        public static string GetController(this HtmlHelper helper)
        {
            return helper.ViewContext.RouteData.Values["controller"].ToString();
        }

        public static MvcHtmlString Menu(this HtmlHelper helper, string userID)
        {
            CMSEntities dbContext = new CMSEntities();
            //var userID = Microsoft.AspNet.Identity.User.Identity.GetUserId();
            List<Proc_Get_PermissionByUserId_Result> lPermission = dbContext.Proc_Get_PermissionByUserId(userID).ToList();

            var strAction = GetAction(helper);
            var strController = GetController(helper);
            var _filePath = helper.ViewContext.HttpContext.Server.MapPath("~/App_Data/menu.json");
            var _menuContent = string.Empty;

            if (File.Exists(_filePath))
            {
                _menuContent = File.ReadAllText(_filePath);
            }
            else
            {
                throw new Exception("Không có file cấu hình menu. Kiểm tra lại App_Data/menu.json");
            }

            var _data = JsonConvert.DeserializeObject<IList<MenuViewModel>>(_menuContent);

            if (_data.Count > 0)
            {
                var _sb = new StringBuilder();
                //_sb.Append("<ul class='nav navbar-nav'>");
                foreach (var item in _data)
                {
                    GenerateMenuItem(item, _sb, "", strAction, strController, lPermission);
                }
                //_sb.Append("</ul>");

                return new MvcHtmlString(_sb.ToString());
            }

            return new MvcHtmlString("");
        }

        private static void GenerateMenuItem(MenuViewModel item, StringBuilder sb, string itemClass, string action, string controller, List<Proc_Get_PermissionByUserId_Result> lPermission)
        {
            var lSplit = item.AccessPath.Split('/');

            var itemController = lSplit[1] != string.Empty ? lSplit[1] : "Home";
            var itemAction = lSplit.Count() > 2 && lSplit[2] != string.Empty ? lSplit[2] : "Index";

//            var itemAreas = lSplit[1] != string.Empty ? lSplit[1] : "Admin";
//            var itemController = lSplit.Count() > 2 && lSplit[2] != string.Empty ? lSplit[2] : "Home";

            var iCheck = lPermission.Where(x => x.AccessPath.Contains(itemController)).ToList();
            var iCheckParent = lPermission.Where(x => x.Description == item.ChildGroup).ToList();

            if (itemController == item.ChildGroup || iCheckParent.Count > 0 || iCheck.Count > 0)
            {
                if (item.Child.Count > 0 )
                {
                    if (lPermission.Count > 0)
                    {
                        sb.AppendFormat("<li class='{2}'><a href='javascript:;'>{1}<span class='title'>{0}</span><span class='arrow {3}'></span></a>", item.Name, !string.IsNullOrWhiteSpace(item.Icon) ? string.Format("<i class='{0}'></i>", item.Icon) : "", item.ChildGroup.Contains(controller) ? "active open" : "", item.ChildGroup.Contains(controller) ? "open" : "");
                        sb.Append("<ul class='sub-menu'>");
                        foreach (var child in item.Child)
                        {
                            GenerateMenuItem(child, sb, string.Empty, action, controller, lPermission);
                        }
                        sb.Append("</ul>");
                        sb.AppendFormat("</li>");
                    }
                }
                else
                {
                    sb.AppendFormat("<li class='{3}' data-container='body' data-placement='right' data-html='true' data-original-title={1}><a href='{0}'>{2} <span class='title'>{1}</span></a></li>", item.Url, item.Name, !string.IsNullOrWhiteSpace(item.Icon) ? string.Format("<i class='{0}'></i>", item.Icon) : "", itemController.ToLower() == controller.ToLower() ? "active" : "");
                }
            }
        }
    }
}
