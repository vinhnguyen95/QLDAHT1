using Microsoft.AspNet.Identity;
using CMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using Z.EntityFramework.Plus;

namespace CMS.Controllers
{
    [ValidateInput(false)]
    public class ViController : Controller
    {

        private CMSEntities dbContext;

        public ViController()
        {
            dbContext = new CMSEntities();
        }

        public ActionResult Index()
        {
            var model = dbContext.Contents.Where(x => x.Lang == "VI").OrderBy(x => x.Code).ToList();
            return View(model);
        }

        public ActionResult Create()
        {
            ViewBag.ListContents = dbContext.Contents.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Content model)
        {
            ViewBag.ListContents = dbContext.Contents.ToList();
            try
            {
                if (ModelState.IsValid)
                {
                    if (model.Upload != null)
                    {
                        var fileName = model.Upload.FileName;
                        string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                        string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                        model.Upload.SaveAs(path);
                        model.FileUpload = fileName;
                    }

                    model.Lang = "VI";
                    dbContext.Contents.Add(model);
                    dbContext.SaveChanges();
                    return RedirectToAction("Index", "Vi");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.ListContents = dbContext.Contents.ToList();
            var entity = dbContext.Contents.Find(id);
            return View(entity);
        }

        [HttpPost]
        public ActionResult Edit(Content model)
        {
            ViewBag.ListContents = dbContext.Contents.ToList();
            try
            {
                if (ModelState.IsValid)
                {

                    var entity = dbContext.Contents.Find(model.Id);

                    if (model.Upload != null)
                    {
                        var fileName = model.Upload.FileName;
                        string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                        string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                        model.Upload.SaveAs(path);
                        entity.FileUpload = fileName;
                    }

                    entity.ParentId = model.ParentId;
                    entity.Code = model.Code;
                    entity.Name = model.Name;
                    entity.Data = model.Data;
                    entity.DisplayOrder = model.DisplayOrder;
                    dbContext.SaveChanges();
                    return RedirectToAction("Index", "Vi");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            return View(model);
        }

        public ActionResult Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var entity = dbContext.Contents.Find(id);
                    dbContext.Contents.Remove(entity);
                    dbContext.SaveChanges();
                    return RedirectToAction("Index", "Vi");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            return View();
        }

        public ActionResult CheckPermission()
        {
            return View();
        }
    }
}